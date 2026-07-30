namespace CurrencyCalculator.Domain.Models;

public class ChangeResult
{
    public List<ChangeItem> Items { get; set; } = new();
}