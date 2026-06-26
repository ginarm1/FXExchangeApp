using FXExchangeWebApp.Interfaces;
using FXExchangeWebApp.Responses;
using System.Net;

namespace FXExchangeWebApp;

public class ExternalExchangeRateProvider(HttpClient httpClient) : IExchangeRateProvider
{
    private const string BaseCurrency = "DKK";
    private readonly HttpClient _httpClient = httpClient;

    public async Task<decimal> GetRateAsync(string currency, CancellationToken cancellationToken = default)
    {
        currency = currency.Trim().ToUpperInvariant();

        if (currency == BaseCurrency)
            return 100.00m;

        var requestUri = $"v2/rate/{Uri.EscapeDataString(currency)}/{BaseCurrency}";
        using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

        if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.NotFound or (HttpStatusCode)422)
            throw new ArgumentException($"Unknown currency: {currency}");

        response.EnsureSuccessStatusCode();

        var rateResponse = await response.Content.ReadFromJsonAsync<ExchangeRateResponse>(
            cancellationToken: cancellationToken);

        if (rateResponse is null)
            throw new InvalidOperationException("The exchange rate response was empty.");

        return rateResponse.Rate * 100m;
    }
}
