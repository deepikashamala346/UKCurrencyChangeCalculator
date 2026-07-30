using CurrencyCalculator.Application.Services;

namespace CurrencyCalculator.Tests;

public class ChangeCalculatorTests
{
    private readonly ChangeCalculator _calculator = new();

    [Fact]
    public void CalculateChange_ShouldReturnNoChange_WhenAmountEqualsPurchasePrice()
    {
        // Arrange
        decimal amountPaid = 10m;
        decimal purchasePrice = 10m;

        // Act
        var result = _calculator.CalculateChange(amountPaid, purchasePrice);

        // Assert
        Assert.Empty(result.Items);
    }

    [Fact]
    public void CalculateChange_ShouldReturnOnePound_ForOnePoundChange()
    {
        // Arrange
        decimal amountPaid = 2m;
        decimal purchasePrice = 1m;

        // Act
        var result = _calculator.CalculateChange(amountPaid, purchasePrice);

        // Assert
        Assert.Single(result.Items);
        Assert.Equal("£1", result.Items[0].Denomination);
        Assert.Equal(1, result.Items[0].Quantity);
    }

    [Fact]
    public void CalculateChange_ShouldCalculateCorrectDenominations()
    {
        // Arrange
        decimal amountPaid = 20m;
        decimal purchasePrice = 5.50m;

        // Act
        var result = _calculator.CalculateChange(amountPaid, purchasePrice);

        // Assert
        Assert.Equal(3, result.Items.Count);

        Assert.Equal("£10", result.Items[0].Denomination);
        Assert.Equal(1, result.Items[0].Quantity);

        Assert.Equal("£2", result.Items[1].Denomination);
        Assert.Equal(2, result.Items[1].Quantity);

        Assert.Equal("50p", result.Items[2].Denomination);
        Assert.Equal(1, result.Items[2].Quantity);
    }

    [Fact]
    public void CalculateChange_ShouldReturnCorrectChange_ForNinetyNinePence()
    {
        var result = _calculator.CalculateChange(1.00m, 0.01m);
        Assert.Equal(4, result.Items.Count);

        Assert.Equal("50p", result.Items[0].Denomination);
        Assert.Equal(1, result.Items[0].Quantity);

        Assert.Equal("20p", result.Items[1].Denomination);
        Assert.Equal(2, result.Items[1].Quantity);

        Assert.Equal("5p", result.Items[2].Denomination);
        Assert.Equal(1, result.Items[2].Quantity);

        Assert.Equal("2p", result.Items[3].Denomination);
        Assert.Equal(2, result.Items[3].Quantity);
    }

    [Fact]
    public void CalculateChange_ShouldReturnFiftyPoundNote()
    {
        var result = _calculator.CalculateChange(50m, 0m);

        Assert.Single(result.Items);

        Assert.Equal("£50", result.Items[0].Denomination);
        Assert.Equal(1, result.Items[0].Quantity);
    }

    [Fact]
    public void CalculateChange_ShouldHandleLargeAmounts()
    {
        var result = _calculator.CalculateChange(100m, 0m);

        Assert.Single(result.Items);

        Assert.Equal("£50", result.Items[0].Denomination);
        Assert.Equal(2, result.Items[0].Quantity);
    }
}