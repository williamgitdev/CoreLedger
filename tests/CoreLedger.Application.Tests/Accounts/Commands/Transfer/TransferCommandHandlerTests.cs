using FluentAssertions;
using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Accounts.Commands.Transfer;
using CoreLedger.Application.Common.Exceptions;
using CoreLedger.Domain;
using CoreLedger.Domain.Accounts;
using CoreLedger.Domain.Idempotency;
using CoreLedger.Domain.Ledger;
using NSubstitute;
using Xunit;

namespace CoreLedger.Application.Tests.Accounts.Commands.Transfer;

public class TransferCommandHandlerTests
{
    private readonly IAccountRepository _accounts = Substitute.For<IAccountRepository>();
    private readonly IIdempotencyStore _idempotencyStore = Substitute.For<IIdempotencyStore>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    private TransferCommandHandler CreateHandler() => new(_accounts, _idempotencyStore, _unitOfWork);

    private (Account From, Account To) CreateFundedAccountPair(decimal fromBalance = 100m)
    {
        var from = Account.Open("Alice", "BRL");
        from.Deposit(Money.Positive(fromBalance, "BRL"));
        var to = Account.Open("Bob", "BRL");

        _accounts.GetOrderedPairAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(from.Id < to.Id ? (from, to) : (to, from));

        return (from, to);
    }

    [Fact]
    public async Task Handle_WithNewIdempotencyKey_MovesFundsBetweenAccounts()
    {
        var (from, to) = CreateFundedAccountPair();
        _idempotencyStore.FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((IdempotencyKey?)null);

        var handler = CreateHandler();
        var command = new TransferCommand(from.Id, to.Id, 30m, "BRL", "key-1");

        var result = await handler.Handle(command, CancellationToken.None);

        result.From.Balance.Should().Be(70m);
        result.To.Balance.Should().Be(30m);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithRepeatedIdempotencyKey_ReturnsCachedResultWithoutMovingFundsAgain()
    {
        var (from, to) = CreateFundedAccountPair();

        var cachedResult = new CoreLedger.Application.Common.Dtos.TransferResultDto(
            Guid.NewGuid(),
            new CoreLedger.Application.Common.Dtos.AccountDto(from.Id, from.Owner, 70m, "BRL", from.CreatedAtUtc),
            new CoreLedger.Application.Common.Dtos.AccountDto(to.Id, to.Owner, 30m, "BRL", to.CreatedAtUtc));

        var existingKey = new IdempotencyKey(
            "key-1", "/transfers", 200, System.Text.Json.JsonSerializer.Serialize(cachedResult));

        _idempotencyStore.FindAsync("key-1", Arg.Any<CancellationToken>()).Returns(existingKey);

        var handler = CreateHandler();
        var command = new TransferCommand(from.Id, to.Id, 30m, "BRL", "key-1");

        var result = await handler.Handle(command, CancellationToken.None);

        result.From.Balance.Should().Be(70m);
        await _accounts.DidNotReceive().GetOrderedPairAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenConcurrencyConflictOccursOnce_RetriesAndSucceeds()
    {
        var (from, to) = CreateFundedAccountPair();
        _idempotencyStore.FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((IdempotencyKey?)null);

        var callCount = 0;
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(_ =>
        {
            callCount++;
            if (callCount == 1)
            {
                throw new ConcurrencyConflictException("conflito simulado");
            }

            return Task.CompletedTask;
        });

        var handler = CreateHandler();
        var command = new TransferCommand(from.Id, to.Id, 30m, "BRL", "key-1");

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        await _unitOfWork.Received(2).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenConcurrencyConflictPersists_ThrowsAfterMaxRetries()
    {
        var (from, to) = CreateFundedAccountPair();
        _idempotencyStore.FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((IdempotencyKey?)null);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns<Task>(_ => throw new ConcurrencyConflictException("conflito simulado"));

        var handler = CreateHandler();
        var command = new TransferCommand(from.Id, to.Id, 30m, "BRL", "key-1");

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ConcurrencyConflictException>();
        await _unitOfWork.Received(3).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenFromAccountDoesNotExist_ThrowsNotFoundException()
    {
        var to = Account.Open("Bob", "BRL");
        var missingId = Guid.NewGuid();

        _accounts.GetOrderedPairAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(missingId < to.Id ? ((Account?)null, to) : (to, (Account?)null));
        _idempotencyStore.FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((IdempotencyKey?)null);

        var handler = CreateHandler();
        var command = new TransferCommand(missingId, to.Id, 30m, "BRL", "key-1");

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
