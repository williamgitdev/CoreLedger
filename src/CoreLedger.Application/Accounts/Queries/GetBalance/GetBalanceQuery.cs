using CoreLedger.Application.Common.Dtos;
using MediatR;

namespace CoreLedger.Application.Accounts.Queries.GetBalance;

public sealed record GetBalanceQuery(Guid AccountId) : IRequest<AccountDto>;
