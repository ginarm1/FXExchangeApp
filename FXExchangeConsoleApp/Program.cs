using FXExchangeConsoleApp;

if (args.Length != 2)
{
    Console.WriteLine("Usage: Exchange <currency pair> <amount to exchange>");
    return;
}

var currencyPair = args[0];

if (!decimal.TryParse(args[1], out var amount))
{
    Console.WriteLine("Invalid amount.");
    return;
}

try
{
    var exchangeRateProvider = new ExchangeRateProvider(GetRates());
    var currencyExchange = new CurrencyExchangeService(exchangeRateProvider);

    var result = currencyExchange.Convert(currencyPair, amount);

    Console.WriteLine(result);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

static Dictionary<string, decimal> GetRates()
{
    return new Dictionary<string, decimal>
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
}
