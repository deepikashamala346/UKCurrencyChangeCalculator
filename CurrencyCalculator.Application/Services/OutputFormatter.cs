using CurrencyCalculator.Application.Interfaces;
using CurrencyCalculator.Domain.Models;

namespace CurrencyCalculator.Application.Services;

public class OutputFormatter : IOutputFormatter
{
    public void DisplayChange(ChangeResult changeResult)
    {
        if (!changeResult.Items.Any())
        {
            Console.WriteLine("No change.");
            Console.WriteLine();
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Your change is:");
        Console.WriteLine("----------------");

        foreach (var item in changeResult.Items)
        {
            Console.WriteLine($"{item.Quantity} x {item.Denomination}");
        }

        Console.WriteLine();
    }

    public void DisplayError(string errorMessage)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(errorMessage);
        Console.ResetColor();
        Console.WriteLine();
    }
}