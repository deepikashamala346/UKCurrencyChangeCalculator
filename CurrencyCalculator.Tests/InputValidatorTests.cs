using CurrencyCalculator.Application.Services;

namespace CurrencyCalculator.Tests;

public class InputValidatorTests
{
    private readonly InputValidator _validator = new();

    [Fact]
    public void ShouldReturnTrue_ForValidInput()
    {
        var result = _validator.TryValidate(
            "20",
            "5.50",
            out _,
            out _,
            out _);

        Assert.True(result);
    }

    [Fact]
    public void ShouldFail_WhenAmountIsEmpty()
    {
        var result = _validator.TryValidate(
            "",
            "5",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Amount paid is required.", error);
    }

    [Fact]
    public void ShouldFail_WhenAmountIsNotNumeric()
    {
        var result = _validator.TryValidate(
            "abc",
            "5",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Amount paid must be a valid number.", error);
    }

    [Fact]
    public void ShouldFail_WhenPurchasePriceExceedsAmountPaid()
    {
        var result = _validator.TryValidate(
            "5",
            "10",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Purchase price cannot exceed amount paid.", error);
    }

    [Fact]
    public void ShouldFail_WhenAmountIsNegative()
    {
        var result = _validator.TryValidate(
            "-10",
            "5",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Amount paid must be greater than zero.", error);
    }

    [Fact]
    public void ShouldFail_WhenPurchasePriceIsEmpty()
    {
        var result = _validator.TryValidate(
            "10",
            "",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Purchase price is required.", error);
    }

    [Fact]
    public void ShouldFail_WhenPurchasePriceIsNotNumeric()
    {
        var result = _validator.TryValidate(
            "10",
            "abc",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Purchase price must be a valid number.", error);
    }

    [Fact]
    public void ShouldFail_WhenPurchasePriceIsNegative()
    {
        var result = _validator.TryValidate(
            "10",
            "-1",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Purchase price cannot be negative.", error);
    }

    [Fact]
    public void ShouldFail_WhenAmountHasMoreThanTwoDecimalPlaces()
    {
        var result = _validator.TryValidate(
            "10.123",
            "5",
            out _,
            out _,
            out var error);

        Assert.False(result);
        Assert.Equal("Amount paid cannot have more than 2 decimal places.", error);
    }
}