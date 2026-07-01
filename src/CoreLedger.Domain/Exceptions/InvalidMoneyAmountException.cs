namespace CoreLedger.Domain.Exceptions;

public sealed class InvalidMoneyAmountException(decimal amount)
    : DomainException($"O valor monetário deve ser maior que zero, recebido {amount}.")
{
    public decimal Amount { get; } = amount;
}
