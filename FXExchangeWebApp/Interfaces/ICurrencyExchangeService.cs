namespace FXExchangeWebApp.Interfaces;

public interface ICurrencyExchangeService
{
    Task<decimal> ConvertAsync(string currencyPair, decimal amount, CancellationToken cancellationToken = default);
}
