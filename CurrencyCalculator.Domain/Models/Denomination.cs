namespace CurrencyCalculator.Domain.Models;

public class Denomination
{
    public int ValueInPence { get; init; }

    public string DisplayName { get; init; } = string.Empty;
}