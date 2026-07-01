namespace CoreLedger.Domain.Exceptions;

public sealed class CurrencyMismatchException(string expected, string actual)
    : DomainException($"Moeda incompatível: esperado {expected}, recebido {actual}.")
{
    public string Expected { get; } = expected;
    public string Actual { get; } = actual;
}
