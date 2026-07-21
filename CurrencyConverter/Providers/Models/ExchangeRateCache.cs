namespace CurrencyConverter.Providers.Models
{
    internal sealed class ExchangeRateCache
    {
        public required Dictionary<string, decimal> Rates { get; init; }
        public required DateTimeOffset LastUpdated { get; init; }
    }
}
