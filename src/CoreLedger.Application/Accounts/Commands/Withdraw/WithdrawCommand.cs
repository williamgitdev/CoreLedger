using CoreLedger.Application.Common.Dtos;
using MediatR;

namespace CoreLedger.Application.Accounts.Commands.Withdraw;

public sealed record WithdrawCommand(Guid AccountId, decimal Amount, string Currency) : IRequest<AccountDto>;
