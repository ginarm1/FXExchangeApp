using FXExchangeWebApp.Interfaces;
using FXExchangeWebApp.Requests;
using FXExchangeWebApp.Responses;
using Microsoft.AspNetCore.Mvc;

namespace FXExchangeWebApp.Controllers;

[ApiController]
[Route("v1/[controller]")]
public class CurrencyExchangeController(ICurrencyExchangeService currencyExchangeService) : ControllerBase
{
    private readonly ICurrencyExchangeService _currencyExchangeService = currencyExchangeService;

    /// <summary>
    /// Get the exchange rate for a given currency pair and amount.
    /// </summary>
    /// <param name="currencyRequest"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>Amount of exchanged currency.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(CurrencyExchangeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CurrencyExchangeResponse>> GetExchangeRate(
        [FromQuery] CurrencyRequest currencyRequest,
        CancellationToken cancellationToken)
    {
        try
        {
            string currencyPair = $"{currencyRequest.CurrencyFrom.ToUpper()}/{currencyRequest.CurrencyTo.ToUpper()}";

            var result = await _currencyExchangeService.ConvertAsync(
                currencyPair,
                currencyRequest.Amount,
                cancellationToken);

            return Ok(new CurrencyExchangeResponse(currencyPair, currencyRequest.Amount, result));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
