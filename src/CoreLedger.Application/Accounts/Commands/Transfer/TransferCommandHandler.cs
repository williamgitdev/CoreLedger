using System.Text.Json;
using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Common.Dtos;
using CoreLedger.Application.Common.Exceptions;
using CoreLedger.Domain;
using CoreLedger.Domain.Idempotency;
using CoreLedger.Domain.Ledger;
using MediatR;

namespace CoreLedger.Application.Accounts.Commands.Transfer;

public sealed class TransferCommandHandler(IAccountRepository accounts, IIdempotencyStore idempotencyStore, IUnitOfWork unitOfWork)
    : IRequestHandler<TransferCommand, TransferResultDto>
{
    private const int MaxConcurrencyRetries = 3;
    private const string RequestPath = "/transfers";

    public async Task<TransferResultDto> Handle(TransferCommand request, CancellationToken cancellationToken)
    {
        var existing = await idempotencyStore.FindAsync(request.IdempotencyKey, cancellationToken);
        if (existing is not null)
        {
            return JsonSerializer.Deserialize<TransferResultDto>(existing.ResponseBody)!;
        }

        for (var attempt = 1; attempt <= MaxConcurrencyRetries; attempt++)
        {
            var (left, right) = await accounts.GetOrderedPairAsync(request.FromAccountId, request.ToAccountId, cancellationToken);

            var fromAccount = left?.Id == request.FromAccountId ? left : right?.Id == request.FromAccountId ? right : null;
            var toAccount = left?.Id == request.ToAccountId ? left : right?.Id == request.ToAccountId ? right : null;

            if (fromAccount is null)
            {
                throw new NotFoundException(nameof(Domain.Accounts.Account), request.FromAccountId);
            }

            if (toAccount is null)
            {
                throw new NotFoundException(nameof(Domain.Accounts.Account), request.ToAccountId);
            }

            var money = Money.Positive(request.Amount, request.Currency);
            var transferId = Guid.NewGuid();

            fromAccount.Withdraw(money);
            toAccount.Deposit(money);

            accounts.AddLedgerEntries(
            [
                new LedgerEntry(fromAccount.Id, transferId, LedgerDirection.Debit, money),
                new LedgerEntry(toAccount.Id, transferId, LedgerDirection.Credit, money)
            ]);

            var result = new TransferResultDto(
                transferId,
                new AccountDto(fromAccount.Id, fromAccount.Owner, fromAccount.Balance.Amount, fromAccount.Balance.Currency, fromAccount.CreatedAtUtc),
                new AccountDto(toAccount.Id, toAccount.Owner, toAccount.Balance.Amount, toAccount.Balance.Currency, toAccount.CreatedAtUtc));

            idempotencyStore.Save(new IdempotencyKey(
                request.IdempotencyKey,
                RequestPath,
                StatusCodes.Status200OK,
                JsonSerializer.Serialize(result)));

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return result;
            }
            catch (ConcurrencyConflictException) when (attempt < MaxConcurrencyRetries)
            {
                // Outra transferência alterou uma dessas contas concorrentemente; recarrega os
                // agregados do zero e tenta novamente a partir de um estado consistente.
            }
        }

        throw new ConcurrencyConflictException(
            $"A transferência entre {request.FromAccountId} e {request.ToAccountId} falhou após {MaxConcurrencyRetries} tentativas devido a atualizações concorrentes.");
    }
}

file static class StatusCodes
{
    public const int Status200OK = 200;
}
