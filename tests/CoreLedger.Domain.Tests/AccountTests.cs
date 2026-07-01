using FluentAssertions;
using CoreLedger.Domain;
using CoreLedger.Domain.Accounts;
using CoreLedger.Domain.Exceptions;
using Xunit;

namespace CoreLedger.Domain.Tests;

public class AccountTests
{
    [Fact]
    public void Open_CreatesAccountWithZeroBalance()
    {
        var account = Account.Open("Alice", "BRL");

        account.Balance.Amount.Should().Be(0m);
        account.Balance.Currency.Should().Be("BRL");
        account.Owner.Should().Be("Alice");
    }

    [Fact]
    public void Open_WithEmptyOwner_ThrowsArgumentException()
    {
        var act = () => Account.Open("", "BRL");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Deposit_IncreasesBalance()
    {
        var account = Account.Open("Alice", "BRL");

        account.Deposit(Money.Positive(100m, "BRL"));

        account.Balance.Amount.Should().Be(100m);
    }

    [Fact]
    public void Deposit_RaisesAccountCreditedDomainEvent()
    {
        var account = Account.Open("Alice", "BRL");

        account.Deposit(Money.Positive(100m, "BRL"));

        account.DomainEvents.Should().ContainSingle();
    }

    [Fact]
    public void Withdraw_WithSufficientBalance_DecreasesBalance()
    {
        var account = Account.Open("Alice", "BRL");
        account.Deposit(Money.Positive(100m, "BRL"));

        account.Withdraw(Money.Positive(40m, "BRL"));

        account.Balance.Amount.Should().Be(60m);
    }

    [Fact]
    public void Withdraw_WithInsufficientBalance_ThrowsInsufficientFundsException()
    {
        var account = Account.Open("Alice", "BRL");
        account.Deposit(Money.Positive(50m, "BRL"));

        var act = () => account.Withdraw(Money.Positive(100m, "BRL"));

        act.Should().Throw<InsufficientFundsException>();
    }

    [Fact]
    public void Withdraw_ExactBalance_LeavesZeroBalance()
    {
        var account = Account.Open("Alice", "BRL");
        account.Deposit(Money.Positive(50m, "BRL"));

        account.Withdraw(Money.Positive(50m, "BRL"));

        account.Balance.Amount.Should().Be(0m);
    }
}
