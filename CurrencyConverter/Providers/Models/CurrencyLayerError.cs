using System.Text.Json.Serialization;

namespace CurrencyConverter.Providers.Models
{
    internal sealed class CurrencyLayerError
    {
        [JsonPropertyName("code")]
        public int Code { get; init; }

        [JsonPropertyName("info")]
        public string Info { get; init; } = string.Empty;
    }
}
