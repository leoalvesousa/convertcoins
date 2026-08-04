namespace ExchangeRateApi.Models;

public class ExchangeRate
{
    public string FromCurrency { get; private set; }
    public string ToCurrency { get; private set; }
    public decimal Rate { get; private set; }

    public ExchangeRate(string fromCurrency, string toCurrency, decimal rate)
    {
        FromCurrency = fromCurrency;
        ToCurrency = toCurrency;
        Rate = rate;
    }
}