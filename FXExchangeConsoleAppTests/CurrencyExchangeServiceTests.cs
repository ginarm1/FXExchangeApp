using FXExchangeConsoleApp;

namespace FXExchangeConsoleAppTests;

public class CurrencyExchangeServiceTests
{
    private readonly CurrencyExchangeService _currencyExchange = new(new ExchangeRateProvider(new Dictionary<string, decimal>
    {
        ["DKK"] = 100.00m,
        ["EUR"] = 743.94m,
        ["USD"] = 663.11m,
        ["GBP"] = 852.85m,
        ["SEK"] = 76.10m,
        ["NOK"] = 78.40m,
        ["CHF"] = 683.58m,
        ["JPY"] = 5.9740m
    }));

    [Fact]
    public void Convert_FromEurToDkk_ReturnsExpectedAmount()
    {
        var result = _currencyExchange.Convert("EUR/DKK", 1m);

        Assert.Equal(7.4394m, result);
    }

    [Fact]
    public void Convert_FromDkkToEur_ReturnsExpectedAmount()
    {
        var result = _currencyExchange.Convert("DKK/EUR", 743.94m);

        Assert.Equal(100m, result);
    }

    [Fact]
    public void Convert_FromEurToUsd_ReturnsExpectedRoundAmount()
    {
        var result = _currencyExchange.Convert("EUR/USD", 100m);

        Assert.Equal(112.189531148678m, Math.Round(result, 12));
    }

    [Fact]
    public void Convert_CurrenciesAreSame_ReturnsInputAmount()
    {
        var result = _currencyExchange.Convert("EUR/EUR", 17m);

        Assert.Equal(17m, result);
    }

    [Fact]
    public void Convert_CurrencyIsUnknown_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => _currencyExchange.Convert("ABC/ABC", 17m));

        Assert.Equal("Unknown currency: ABC", exception.Message);
    }

    [Fact]
    public void Convert_CurrencyPairFormatIsInvalid_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => _currencyExchange.Convert("EUR-DKK", 17m));

        Assert.Equal("Currency pair must be in format EUR/DKK.", exception.Message);
    }
}
