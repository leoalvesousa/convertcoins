using ExchangeRateApi.Dtos;
using ExchangeRateApi.Interfaces;
using ExchangeRateApi.Models;   

namespace ExchangeRateApi.Services;

public class ExchangeService : IExchangeService
{
    private readonly IExchangeClient _exchangeClient;

    public ExchangeService(IExchangeClient exchangeClient)
    {
        _exchangeClient = exchangeClient;
    }

    public async Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency)
    {
        fromCurrency = fromCurrency.ToUpper();
        toCurrency = toCurrency.ToUpper();

        if(fromCurrency == toCurrency)
{
            throw new ArgumentException("From and to currencies must be different");
}

        if(string.IsNullOrEmpty(fromCurrency) || string.IsNullOrEmpty(toCurrency))
        {
            throw new ArgumentException("Currencies cannot be null or empty");
        }

        if(fromCurrency.Length != 3 || toCurrency.Length != 3)
        {
            throw new ArgumentException("Currencies must be 3 characters long");
        }
        return await _exchangeClient.GetExchangeRateAsync(fromCurrency, toCurrency);
    }
    
  public async Task<ConversionResponseDto> ConvertAsync(
    decimal amount,
    string fromCurrency,
    string toCurrency)
{
    fromCurrency = fromCurrency.ToUpper();
    toCurrency = toCurrency.ToUpper();

    var exchange = await GetExchangeRateAsync(
        fromCurrency,
        toCurrency);

    return new ConversionResponseDto
    {
        Amount = amount,
        FromCurrency = fromCurrency,
        ToCurrency = toCurrency,
        Rate = exchange.Rate,
        ConvertedValue = amount * exchange.Rate
    };
}
}