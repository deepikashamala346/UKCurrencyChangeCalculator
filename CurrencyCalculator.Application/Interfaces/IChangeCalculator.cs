using CurrencyCalculator.Domain.Models;

namespace CurrencyCalculator.Application.Interfaces;

public interface IChangeCalculator
{
    ChangeResult CalculateChange(decimal amountPaid, decimal purchasePrice);
}