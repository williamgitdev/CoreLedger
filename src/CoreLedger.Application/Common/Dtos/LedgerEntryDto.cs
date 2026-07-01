namespace CoreLedger.Application.Common.Dtos;

public sealed record LedgerEntryDto(
    Guid Id,
    Guid AccountId,
    Guid TransferId,
    string Direction,
    decimal Amount,
    string Currency,
    DateTime CreatedAtUtc);
