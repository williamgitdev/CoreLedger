using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Common.Dtos;
using MediatR;

namespace CoreLedger.Application.Accounts.Queries.GetStatement;

public sealed class GetStatementQueryHandler(IAccountRepository accounts)
    : IRequestHandler<GetStatementQuery, PagedResult<LedgerEntryDto>>
{
    public async Task<PagedResult<LedgerEntryDto>> Handle(GetStatementQuery request, CancellationToken cancellationToken)
    {
        var entries = await accounts.GetStatementPageAsync(request.AccountId, request.PageNumber, request.PageSize, cancellationToken);
        var totalCount = await accounts.GetStatementCountAsync(request.AccountId, cancellationToken);

        var items = entries
            .Select(e => new LedgerEntryDto(e.Id, e.AccountId, e.TransferId, e.Direction.ToString(), e.Amount, e.Currency, e.CreatedAtUtc))
            .ToList();

        return new PagedResult<LedgerEntryDto>(items, request.PageNumber, request.PageSize, totalCount);
    }
}
