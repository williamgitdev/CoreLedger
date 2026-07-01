using CoreLedger.Application.Common.Dtos;
using MediatR;

namespace CoreLedger.Application.Accounts.Commands.CreateAccount;

public sealed record CreateAccountCommand(string Owner, string Currency) : IRequest<AccountDto>;
