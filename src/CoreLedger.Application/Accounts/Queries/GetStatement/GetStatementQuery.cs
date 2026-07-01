using CoreLedger.Application.Common.Dtos;
using MediatR;

namespace CoreLedger.Application.Accounts.Queries.GetStatement;

public sealed record GetStatementQuery(Guid AccountId, int PageNumber, int PageSize) : IRequest<PagedResult<LedgerEntryDto>>;
