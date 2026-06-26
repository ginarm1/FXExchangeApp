using System.ComponentModel.DataAnnotations;

namespace FXExchangeWebApp.Requests;

public class CurrencyRequest
{
    [Required]
    public string CurrencyFrom { get; init; } = string.Empty;

    [Required]
    public string CurrencyTo { get; init; } = string.Empty;

    [Required]
    public decimal Amount { get; init; }
}
