namespace CurrencyConverter.Providers.Models
{
    /// <summary>
    /// Represents a cached collection of exchange rates
    /// </summary>
    internal sealed class ExchangeRateCache
    {
        /// <summary>
        /// Gets the cached exchange rates
        /// </summary>
        public required Dictionary<string, decimal> Rates { get; init; }

        /// <summary>
        /// Gets the time at which the exchange rates were retrieved
        /// </summary>
        public required DateTimeOffset LastUpdated { get; init; }
    }
}
