namespace ExchangeRateApi.Dtos;

public class ExchangeRateResponseDto
{
    public string FromCurrency { get; set; } = string.Empty;

    public string ToCurrency { get; set; } = string.Empty;

    public decimal Rate { get; set; }

    public DateTime RetrievedAt { get; set; }
}