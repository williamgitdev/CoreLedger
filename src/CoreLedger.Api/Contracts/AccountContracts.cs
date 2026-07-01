namespace CoreLedger.Api.Contracts;

public sealed record CreateAccountRequest(string Owner, string Currency);

public sealed record DepositRequest(decimal Amount, string Currency);

public sealed record WithdrawRequest(decimal Amount, string Currency);

public sealed record TransferRequest(Guid FromAccountId, Guid ToAccountId, decimal Amount, string Currency);
