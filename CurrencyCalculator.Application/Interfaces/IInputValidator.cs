public interface IInputValidator
{
    bool TryValidate(
        string? amountInput,
        string? purchaseInput,
        out decimal amountPaid,
        out decimal purchasePrice,
        out string errorMessage);
}