using FluentAssertions;
using CoreLedger.Domain;
using CoreLedger.Domain.Exceptions;
using Xunit;

namespace CoreLedger.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void Constructor_WithNegativeAmount_ThrowsInvalidMoneyAmountException()
    {
        var act = () => new Money(-10m, "BRL");

        act.Should().Throw<InvalidMoneyAmountException>();
    }

    [Fact]
    public void Constructor_WithZeroAmount_Succeeds()
    {
        var money = new Money(0m, "BRL");

        money.Amount.Should().Be(0m);
    }

    [Fact]
    public void Positive_WithZeroAmount_ThrowsInvalidMoneyAmountException()
    {
        var act = () => Money.Positive(0m, "BRL");

        act.Should().Throw<InvalidMoneyAmountException>();
    }

    [Fact]
    public void Positive_WithNegativeAmount_ThrowsInvalidMoneyAmountException()
    {
        var act = () => Money.Positive(-5m, "BRL");

        act.Should().Throw<InvalidMoneyAmountException>();
    }

    [Fact]
    public void Addition_WithSameCurrency_SumsAmounts()
    {
        var a = new Money(10m, "BRL");
        var b = new Money(5m, "BRL");

        var result = a + b;

        result.Amount.Should().Be(15m);
        result.Currency.Should().Be("BRL");
    }

    [Fact]
    public void Addition_WithDifferentCurrencies_ThrowsCurrencyMismatchException()
    {
        var a = new Money(10m, "BRL");
        var b = new Money(5m, "USD");

        var act = () => a + b;

        act.Should().Throw<CurrencyMismatchException>();
    }

    [Fact]
    public void Currency_IsNormalizedToUpperInvariant()
    {
        var money = new Money(10m, "brl");

        money.Currency.Should().Be("BRL");
    }

    [Fact]
    public void GreaterThanOperator_WithDifferentCurrencies_ThrowsCurrencyMismatchException()
    {
        var a = new Money(10m, "BRL");
        var b = new Money(5m, "USD");

        var act = () => a > b;

        act.Should().Throw<CurrencyMismatchException>();
    }
}
