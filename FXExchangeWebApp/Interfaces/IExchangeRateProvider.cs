namespace FXExchangeWebApp.Interfaces;

public interface IExchangeRateProvider
{
    Task<decimal> GetRateAsync(string currency, CancellationToken cancellationToken = default);
}
