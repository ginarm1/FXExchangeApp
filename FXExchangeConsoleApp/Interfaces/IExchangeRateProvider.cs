namespace FXExchangeConsoleApp.Interfaces;

public interface IExchangeRateProvider
{
    decimal GetRate(string currency);
}
