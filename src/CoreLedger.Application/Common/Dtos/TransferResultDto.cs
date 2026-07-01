namespace CoreLedger.Application.Common.Dtos;

public sealed record TransferResultDto(Guid TransferId, AccountDto From, AccountDto To);
