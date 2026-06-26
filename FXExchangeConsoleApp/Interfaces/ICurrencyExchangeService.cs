namespace FXExchangeConsoleApp.Interfaces;

public interface ICurrencyExchangeService
{
    decimal Convert(string currencyPair, decimal amount);
}

