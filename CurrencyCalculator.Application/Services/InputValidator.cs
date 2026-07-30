namespace CurrencyCalculator.Application.Services;

public class InputValidator : IInputValidator
{
    public bool TryValidate(
        string? amountInput,
        string? purchaseInput,
        out decimal amountPaid,
        out decimal purchasePrice,
        out string errorMessage)
    {
        amountPaid = 0;
        purchasePrice = 0;
        errorMessage = string.Empty;

        // Amount Paid

        if (string.IsNullOrWhiteSpace(amountInput))
        {
            errorMessage = "Amount paid is required.";
            return false;
        }

        if (!decimal.TryParse(amountInput, out amountPaid))
        {
            errorMessage = "Amount paid must be a valid number.";
            return false;
        }

        if (amountPaid <= 0)
        {
            errorMessage = "Amount paid must be greater than zero.";
            return false;
        }

        if (decimal.Round(amountPaid, 2, MidpointRounding.ToEven) != amountPaid)
        {
            errorMessage = "Amount paid cannot have more than 2 decimal places.";
            return false;
        }

        // Purchase Price

        if (string.IsNullOrWhiteSpace(purchaseInput))
        {
            errorMessage = "Purchase price is required.";
            return false;
        }

        if (!decimal.TryParse(purchaseInput, out purchasePrice))
        {
            errorMessage = "Purchase price must be a valid number.";
            return false;
        }

        if (purchasePrice < 0)
        {
            errorMessage = "Purchase price cannot be negative.";
            return false;
        }

        if (decimal.Round(purchasePrice, 2) != purchasePrice)
        {
            errorMessage = "Purchase price cannot have more than 2 decimal places.";
            return false;
        }

        if (purchasePrice > amountPaid)
        {
            errorMessage = "Purchase price cannot exceed amount paid.";
            return false;
        }

        return true;
    }
}