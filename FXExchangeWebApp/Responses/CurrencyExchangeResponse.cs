namespace FXExchangeWebApp.Responses;

public record CurrencyExchangeResponse(
    string CurrencyPair,
    decimal Amount,
    decimal ExchangedAmount);
