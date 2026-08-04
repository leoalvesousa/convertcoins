using ExchangeRateApi.Models;

namespace ExchangeRateApi.Interfaces;

public interface IExchangeClient
{
    Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency);
}