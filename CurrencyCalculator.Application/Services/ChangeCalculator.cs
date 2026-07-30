using CurrencyCalculator.Application.Interfaces;
using CurrencyCalculator.Domain.Models;

namespace CurrencyCalculator.Application.Services;

public class ChangeCalculator : IChangeCalculator
{
    private static readonly List<Denomination> Denominations =
    [
        new() { ValueInPence = 5000, DisplayName = "£50" },
        new() { ValueInPence = 2000, DisplayName = "£20" },
        new() { ValueInPence = 1000, DisplayName = "£10" },
        new() { ValueInPence = 500, DisplayName = "£5" },
        new() { ValueInPence = 200, DisplayName = "£2" },
        new() { ValueInPence = 100, DisplayName = "£1" },
        new() { ValueInPence = 50, DisplayName = "50p" },
        new() { ValueInPence = 20, DisplayName = "20p" },
        new() { ValueInPence = 10, DisplayName = "10p" },
        new() { ValueInPence = 5, DisplayName = "5p" },
        new() { ValueInPence = 2, DisplayName = "2p" },
        new() { ValueInPence = 1, DisplayName = "1p" }
    ];

    public ChangeResult CalculateChange(decimal amountPaid, decimal purchasePrice)
    {
        int remainingPence = (int)((amountPaid - purchasePrice) * 100);

        var result = new ChangeResult();

        if (remainingPence == 0)
        {
            return result;
        }

        foreach (var denomination in Denominations)
        {
            int quantity = remainingPence / denomination.ValueInPence;

            if (quantity == 0)
            {
                continue;
            }

            result.Items.Add(new ChangeItem
            {
                Denomination = denomination.DisplayName,
                Quantity = quantity
            });

            remainingPence %= denomination.ValueInPence;
        }

        return result;
    }
}