namespace CoreLedger.Application.Common.Dtos;

public sealed record AccountDto(Guid Id, string Owner, decimal Balance, string Currency, DateTime CreatedAtUtc);
