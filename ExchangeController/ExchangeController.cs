using ExchangeRateApi.Interfaces;
using Microsoft.AspNetCore.Mvc;
using ExchangeRateApi.Services;

namespace ExchangeRateApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExchangeController : ControllerBase
{
    private readonly IExchangeService _exchangeService;

    public ExchangeController(IExchangeService exchangeService)
    {
        _exchangeService = exchangeService;
    }

    [HttpGet("exchange-rate")]
    public async Task<IActionResult> GetExchangeRate(string fromCurrency, string toCurrency)
    {
        var exchangeRate = await _exchangeService.GetExchangeRateAsync(fromCurrency, toCurrency);
        return Ok(exchangeRate);
    }
    [HttpGet("convert")]
public async Task<IActionResult> Convert(
    decimal amount,
    string fromCurrency,
    string toCurrency)
{
    var result = await _exchangeService.ConvertAsync(
        amount,
        fromCurrency,
        toCurrency);

    return Ok(result);
}
}