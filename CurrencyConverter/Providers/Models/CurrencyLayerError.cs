using System.Text.Json.Serialization;

namespace CurrencyConverter.Providers.Models
{
    internal sealed class CurrencyLayerError
    {
        /// <summary>
        /// Gets the CurrencyLayer error code
        /// </summary>
        [JsonPropertyName("code")]
        public int Code { get; init; }

        /// <summary>
        /// Gets the description of the error
        /// </summary>
        [JsonPropertyName("info")]
        public string Info { get; init; } = string.Empty;
    }
}
