namespace CoreLedger.Domain.Ledger;

/// <summary>
/// Um lado de um lançamento de partida dobrada. Toda transferência gera exatamente duas entradas
/// (um Debit e um Credit) com o mesmo TransferId, cujos valores somam zero.
/// </summary>
public sealed class LedgerEntry
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid TransferId { get; private set; }
    public LedgerDirection Direction { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    private LedgerEntry() { }

    public LedgerEntry(Guid accountId, Guid transferId, LedgerDirection direction, Money amount)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        TransferId = transferId;
        Direction = direction;
        Amount = amount.Amount;
        Currency = amount.Currency;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
