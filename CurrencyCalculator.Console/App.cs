using CurrencyCalculator.Application.Interfaces;

namespace CurrencyCalculator.Console;

public class App
{
    private readonly IInputValidator _validator;
    private readonly IChangeCalculator _calculator;
    private readonly IOutputFormatter _formatter;

    public App(
        IInputValidator validator,
        IChangeCalculator calculator,
        IOutputFormatter formatter)
    {
        _validator = validator;
        _calculator = calculator;
        _formatter = formatter;
    }

    public void Run()
    {
        DisplayWelcomeMessage();

        bool continueRunning = true;

        while (continueRunning)
        {
            ProcessCalculation();
            continueRunning = ShouldContinue();
        }

        System.Console.WriteLine();
        System.Console.WriteLine("Thank you for using the UK Currency Change Calculator.");
    }

    private void ProcessCalculation()
    {
        System.Console.Write("Enter amount paid (£): ");
        string? amountInput = System.Console.ReadLine();

        System.Console.Write("Enter purchase price (£): ");
        string? purchaseInput = System.Console.ReadLine();

        if (!_validator.TryValidate(
                amountInput,
                purchaseInput,
                out decimal amountPaid,
                out decimal purchasePrice,
                out string errorMessage))
        {
            _formatter.DisplayError(errorMessage);
            return;
        }

        var changeResult = _calculator.CalculateChange(amountPaid, purchasePrice);

        _formatter.DisplayChange(changeResult);

        System.Console.WriteLine();
    }

    private bool ShouldContinue()
    {
        while (true)
        {
            System.Console.Write("Would you like to perform another calculation? (Y/N): ");

            string? input = System.Console.ReadLine()?.Trim().ToUpperInvariant();

            switch (input)
            {
                case "Y":
                    System.Console.WriteLine();
                    return true;

                case "N":
                    return false;

                default:
                    System.Console.WriteLine("Invalid input. Please enter Y or N.");
                    break;
            }
        }
    }

    private static void DisplayWelcomeMessage()
    {
        System.Console.WriteLine("========================================");
        System.Console.WriteLine("    UK Currency Change Calculator");
        System.Console.WriteLine("========================================");
        System.Console.WriteLine();
    }
}