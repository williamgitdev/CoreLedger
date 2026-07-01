namespace CoreLedger.Domain.Exceptions;

public sealed class InsufficientFundsException(Guid accountId, decimal balance, decimal requested)
    : DomainException($"A conta {accountId} não possui saldo suficiente: saldo {balance}, solicitado {requested}.")
{
    public Guid AccountId { get; } = accountId;
    public decimal Balance { get; } = balance;
    public decimal Requested { get; } = requested;
}
