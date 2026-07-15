namespace CurrencyConverter.Providers
{
    public interface ICurrencyConversionProvider
    {
        IReadOnlyCollection<string> SupportedCurrencies { get; }

        decimal Convert(
            string sourceCurrency,
            string targetCurrency,
            decimal amount);
    }
}
