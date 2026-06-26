using FXExchangeConsoleApp.Interfaces;

namespace FXExchangeConsoleApp;

public class ExchangeRateProvider(Dictionary<string, decimal> rates) : IExchangeRateProvider
{
    private readonly Dictionary<string, decimal> _rates = rates;

    public decimal GetRate(string currency)
    {
        if (!_rates.TryGetValue(currency, out var rate))
            throw new ArgumentException($"Unknown currency: {currency}");

        return rate;
    }
}