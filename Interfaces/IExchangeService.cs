using ExchangeRateApi.Models;
using ExchangeRateApi.Dtos;

namespace ExchangeRateApi.Interfaces;

public interface IExchangeService
{
    Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency);
    Task<ConversionResponseDto> ConvertAsync(decimal amount, string fromCurrency, string toCurrency);
}