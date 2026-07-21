using System.Text.Json.Serialization;

namespace CurrencyConverter.Providers.Models
{
    internal sealed class CurrencyLayerResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; init; }

        [JsonPropertyName("source")]
        public string Source { get; init; } = string.Empty;

        [JsonPropertyName("quotes")]
        public Dictionary<string, decimal> Quotes { get; init; } = [];

        [JsonPropertyName("error")]
        public CurrencyLayerError? Error { get; init; }
    }
}
