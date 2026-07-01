using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Common.Dtos;
using CoreLedger.Domain.Accounts;
using MediatR;

namespace CoreLedger.Application.Accounts.Commands.CreateAccount;

public sealed class CreateAccountCommandHandler(IAccountRepository accounts, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = Account.Open(request.Owner, request.Currency);
        accounts.Add(account);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AccountDto(account.Id, account.Owner, account.Balance.Amount, account.Balance.Currency, account.CreatedAtUtc);
    }
}
