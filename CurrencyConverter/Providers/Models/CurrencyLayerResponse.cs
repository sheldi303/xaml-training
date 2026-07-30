using System.Text.Json.Serialization;

namespace CurrencyConverter.Providers.Models
{
    /// <summary>
    /// Represents the response returned by the CurrencyLayer live exchange rates endpoint
    /// </summary>
    internal sealed class CurrencyLayerResponse
    {
        /// <summary>
        /// Gets a value indicating whether the request completed successfully
        /// </summary>
        [JsonPropertyName("success")]
        public bool Success { get; init; }

        /// <summary>
        /// Gets the source currency used to produce the returned exchange rates
        /// </summary>
        [JsonPropertyName("source")]
        public string Source { get; init; } = string.Empty;

        /// <summary>
        /// Gets the collection of exchange rates returned by the CurrencyLayer API
        /// </summary>
        [JsonPropertyName("quotes")]
        public Dictionary<string, decimal> Quotes { get; init; } = [];

        /// <summary>
        /// Gets the error returned by the CurrencyLayer API when the request is unsuccessful
        /// </summary>
        [JsonPropertyName("error")]
        public CurrencyLayerError? Error { get; init; }
    }
}
