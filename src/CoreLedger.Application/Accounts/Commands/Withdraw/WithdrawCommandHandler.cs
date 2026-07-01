using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Common.Dtos;
using CoreLedger.Application.Common.Exceptions;
using CoreLedger.Domain;
using MediatR;

namespace CoreLedger.Application.Accounts.Commands.Withdraw;

public sealed class WithdrawCommandHandler(IAccountRepository accounts, IUnitOfWork unitOfWork)
    : IRequestHandler<WithdrawCommand, AccountDto>
{
    public async Task<AccountDto> Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.AccountId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Accounts.Account), request.AccountId);

        account.Withdraw(Money.Positive(request.Amount, request.Currency));
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountDto(account.Id, account.Owner, account.Balance.Amount, account.Balance.Currency, account.CreatedAtUtc);
    }
}
