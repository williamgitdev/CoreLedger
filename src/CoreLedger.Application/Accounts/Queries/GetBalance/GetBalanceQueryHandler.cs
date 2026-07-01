using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Common.Dtos;
using CoreLedger.Application.Common.Exceptions;
using MediatR;

namespace CoreLedger.Application.Accounts.Queries.GetBalance;

public sealed class GetBalanceQueryHandler(IAccountRepository accounts) : IRequestHandler<GetBalanceQuery, AccountDto>
{
    public async Task<AccountDto> Handle(GetBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.AccountId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Accounts.Account), request.AccountId);

        return new AccountDto(account.Id, account.Owner, account.Balance.Amount, account.Balance.Currency, account.CreatedAtUtc);
    }
}
