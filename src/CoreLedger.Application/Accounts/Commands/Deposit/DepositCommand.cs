using CoreLedger.Application.Common.Dtos;
using MediatR;

namespace CoreLedger.Application.Accounts.Commands.Deposit;

public sealed record DepositCommand(Guid AccountId, decimal Amount, string Currency) : IRequest<AccountDto>;
