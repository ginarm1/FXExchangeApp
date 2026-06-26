using FXExchangeConsoleApp.Interfaces;

namespace FXExchangeConsoleApp;

public class CurrencyExchangeService(IExchangeRateProvider exchangeRateProvider) : ICurrencyExchangeService
{
    private readonly IExchangeRateProvider _exchangeRateProvider = exchangeRateProvider;

    public decimal Convert(string currencyPair, decimal amount)
    {
        var (fromCurrency, toCurrency) = ParseCurrencyPair(currencyPair);

        var fromRate = _exchangeRateProvider.GetRate(fromCurrency);
        var toRate = _exchangeRateProvider.GetRate(toCurrency);

        if (fromCurrency == toCurrency)
            return amount;

        return amount * fromRate / toRate;
    }

    private static (string from, string to) ParseCurrencyPair(string currencyPair)
    {
        var parts = currencyPair.Split('/');

        if (parts.Length != 2)
            throw new ArgumentException("Currency pair must be in format EUR/DKK.");

        return (
            parts[0].Trim().ToUpperInvariant(),
            parts[1].Trim().ToUpperInvariant()
        );
    }
}
