namespace CurrencyCalculator.Domain.Models;

public class ChangeItem
{
    public string Denomination { get; set; } = string.Empty;

    public int Quantity { get; set; }
}