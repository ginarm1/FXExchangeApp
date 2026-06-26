using FXExchangeWebApp;
using FXExchangeWebApp.Interfaces;

namespace FXExchangeWebAppTests;

public class CurrencyExchangeServiceTests
{
    private readonly CurrencyExchangeService _service = new(new TestExchangeRateProvider());

    [Fact]
    public async Task Convert_FromEurToDkk_ReturnsExpectedAmount()
    {
        var result = await _service.ConvertAsync("EUR/DKK", 1m);

        Assert.Equal(7.4394m, result);
    }

    [Fact]
    public async Task Convert_FromDkkToEur_ReturnsExpectedAmount()
    {
        var result = await _service.ConvertAsync("DKK/EUR", 743.94m);

        Assert.Equal(100m, result);
    }

    [Fact]
    public async Task Convert_FromEurToUsd_ReturnsExpectedAmount()
    {
        var result = await _service.ConvertAsync("EUR/USD", 100m);

        Assert.Equal(112.189531148678m, Math.Round(result, 12));
    }

    [Fact]
    public async Task Convert_CurrenciesAreSame_ReturnsInputAmount()
    {
        var result = await _service.ConvertAsync("EUR/EUR", 17m);

        Assert.Equal(17m, result);
    }

    [Fact]
    public async Task Convert_CurrencyPairFormatIsInvalid_ThrowsArgumentException()
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ConvertAsync("EUR-DKK", 1m));

        Assert.Equal("Currency pair must be in format EUR/DKK.", exception.Message);
    }

    [Fact]
    public async Task Convert_CurrencyIsUnknown_ThrowsArgumentException()
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ConvertAsync("ABC/DKK", 1m));

        Assert.Equal("Unknown currency: ABC", exception.Message);
    }

    [Fact]
    public async Task Convert_SameUnknownCurrency_ThrowsArgumentException()
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _service.ConvertAsync("ABC/ABC", 1m));

        Assert.Equal("Unknown currency: ABC", exception.Message);
    }

    private class TestExchangeRateProvider : IExchangeRateProvider
    {
        private readonly Dictionary<string, decimal> _rates = new()
        {
            ["DKK"] = 100.00m,
            ["EUR"] = 743.94m,
            ["USD"] = 663.11m,
            ["GBP"] = 852.85m,
            ["SEK"] = 76.10m,
            ["NOK"] = 78.40m,
            ["CHF"] = 683.58m,
            ["JPY"] = 5.9740m
        };

        public Task<decimal> GetRateAsync(
            string currency,
            CancellationToken cancellationToken = default)
        {
            currency = currency.Trim().ToUpperInvariant();

            if (!_rates.TryGetValue(currency, out var rate))
                throw new ArgumentException($"Unknown currency: {currency}");

            return Task.FromResult(rate);
        }
    }
}
