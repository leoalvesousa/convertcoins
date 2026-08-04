namespace ExchangeRateApi.Dtos;

public class ConversionResponseDto
{
    public decimal Amount { get; set; }
    public string FromCurrency { get; set; } = string.Empty;
    public string ToCurrency { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal ConvertedValue { get; set; }
}