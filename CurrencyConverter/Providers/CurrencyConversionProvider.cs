namespace CurrencyConverter.Providers
{
    public class CurrencyConversionProvider : ICurrencyConversionProvider
    {
        public IReadOnlyCollection<string> SupportedCurrencies => throw new NotImplementedException();

        public decimal Convert(string sourceCurrency, string targetCurrency, decimal amount)
        {
            throw new NotImplementedException();
        }
    }
}
