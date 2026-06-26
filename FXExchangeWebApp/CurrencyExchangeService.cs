using FXExchangeWebApp.Interfaces;

namespace FXExchangeWebApp;

public class CurrencyExchangeService(IExchangeRateProvider exchangeRateProvider) : ICurrencyExchangeService
{
    private readonly IExchangeRateProvider _exchangeRateProvider = exchangeRateProvider;

    public async Task<decimal> ConvertAsync(
        string currencyPair,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        var (fromCurrency, toCurrency) = ParseCurrencyPair(currencyPair);

        var fromRate = await _exchangeRateProvider.GetRateAsync(fromCurrency, cancellationToken);
        var toRate = await _exchangeRateProvider.GetRateAsync(toCurrency, cancellationToken);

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
