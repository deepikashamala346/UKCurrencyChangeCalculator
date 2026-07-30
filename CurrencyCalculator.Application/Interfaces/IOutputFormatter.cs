using CurrencyCalculator.Domain.Models;

namespace CurrencyCalculator.Application.Interfaces;

public interface IOutputFormatter
{
    void DisplayChange(ChangeResult changeResult);

    void DisplayError(string errorMessage);
}