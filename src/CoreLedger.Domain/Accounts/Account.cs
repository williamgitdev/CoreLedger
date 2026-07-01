using CoreLedger.Domain.Accounts.Events;
using CoreLedger.Domain.Common;
using CoreLedger.Domain.Exceptions;

namespace CoreLedger.Domain.Accounts;

public sealed class Account : Entity
{
    public Guid Id { get; private set; }
    public string Owner { get; private set; } = null!;
    public Money Balance { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    private Account() { }

    public static Account Open(string owner, string currency)
    {
        if (string.IsNullOrWhiteSpace(owner))
        {
            throw new ArgumentException("O titular da conta é obrigatório.", nameof(owner));
        }

        return new Account
        {
            Id = Guid.NewGuid(),
            Owner = owner,
            Balance = Money.Zero(currency),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Deposit(Money amount)
    {
        Balance += amount;
        Raise(new AccountCredited(Id, amount, DateTime.UtcNow));
    }

    public void Withdraw(Money amount)
    {
        if (Balance < amount)
        {
            throw new InsufficientFundsException(Id, Balance.Amount, amount.Amount);
        }

        Balance -= amount;
        Raise(new AccountDebited(Id, amount, DateTime.UtcNow));
    }
}
