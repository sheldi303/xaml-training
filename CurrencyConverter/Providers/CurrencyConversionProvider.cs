using CurrencyConverter.Resources;

namespace CurrencyConverter.Providers
{
    public class CurrencyConversionProvider : ICurrencyConversionProvider
    {
        public IReadOnlyCollection<string> SupportedCurrencies => CurrencyResourceReader.SupportedCurrencies;

        public decimal Convert(string sourceCurrency, string targetCurrency, decimal amount)
        {
            throw new NotImplementedException();
        }
    }
}
