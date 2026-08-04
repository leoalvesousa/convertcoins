using ExchangeRateApi.Interfaces;
using ExchangeRateApi.Models;
using System.Text.Json;
using ExchangeRateApi.Dtos;


namespace ExchangeRateApi.Clients;

public class ExchangeClient : IExchangeClient
{
    private readonly HttpClient _httpClient;

    public ExchangeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency)
{
    var response = await _httpClient.GetAsync($"latest/{fromCurrency}");

    response.EnsureSuccessStatusCode();

    var content = await response.Content.ReadAsStringAsync();

    var exchangeResponse = JsonSerializer.Deserialize<ExchangeApiResponseDto>(content);

    if (exchangeResponse == null)
    {
        throw new Exception("Invalid API response.");
    }

    if (!exchangeResponse.Rates.TryGetValue(toCurrency, out var rate))
{
    throw new Exception(
        $"Currency {toCurrency} not found. Available currencies: {string.Join(", ", exchangeResponse.Rates.Keys)}"
    );
}

    return new ExchangeRate(
    fromCurrency,
    toCurrency,
    rate
    );

}
}