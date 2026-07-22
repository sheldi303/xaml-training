using CurrencyConverter.Providers.Models;
using CurrencyConverter.Resources;
using System.Net.Http;
using System.Text.Json;

namespace CurrencyConverter.Providers
{
    /// <summary>
    /// Provides currency conversion using the CurrencyLayer API
    /// </summary>
    public class CurrencyConversionProvider : ICurrencyConversionProvider
    {
        #region Private fields
        private static readonly HttpClient _httpClient = new();
        private ExchangeRateCache? _cache;
        #endregion
        
        #region Private constants
        private const string BaseUri = "https://api.currencylayer.com/";
        private const string LiveEndPoint = "live";
        private const string SourceCurrency = "USD";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromDays(1);
        #endregion

        /// <summary>
        /// Gets the CurrencyLayer API access key
        /// </summary>
        public required string ApiAccessKey { get; init; }

        /// <inheritdoc/>
        public IReadOnlyCollection<string> SupportedCurrencies => CurrencyResourceReader.SupportedCurrencies;
        
        /// <inheritdoc />
        public decimal Convert(string sourceCurrency, string targetCurrency, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(sourceCurrency);
            ArgumentNullException.ThrowIfNull(targetCurrency);

            ValidateCurrency(sourceCurrency);
            ValidateCurrency(targetCurrency);

            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount cannot be negative");
            }

            if (string.Equals(
                sourceCurrency,
                targetCurrency,
                StringComparison.OrdinalIgnoreCase))
            {
                return amount;
            }

            Dictionary<string, decimal> rates = GetExchangeRates();

            if (string.Equals(
                sourceCurrency,
                SourceCurrency,
                StringComparison.OrdinalIgnoreCase))
            {
                return amount * GetRate(rates, targetCurrency);
            }

            decimal sourceRate = GetRate(rates, sourceCurrency);
            decimal targetRate = GetRate(rates, targetCurrency);

            return amount / sourceRate * targetRate;
        }

        #region Private methods
        private ExchangeRateCache DownloadExchangeRates()
        {
            if (string.IsNullOrWhiteSpace(ApiAccessKey))
            {
                throw new InvalidOperationException("The CurrencyLayer API access key has not been configured.");
            }

            string requestUri = $"{BaseUri}{LiveEndPoint}?access_key={ApiAccessKey}";

            using HttpResponseMessage response = _httpClient
                .GetAsync(requestUri)
                .GetAwaiter()
                .GetResult();

            response.EnsureSuccessStatusCode();

            string json = response.Content
                .ReadAsStringAsync()
                .GetAwaiter()
                .GetResult();

            CurrencyLayerResponse? currencyLayerResponse = JsonSerializer.Deserialize<CurrencyLayerResponse>(json)
                ?? throw new InvalidOperationException("Unable to deserialize the CurrencyLayer response");
            
            if (!currencyLayerResponse.Success)
            {
                CurrencyLayerError? error = currencyLayerResponse.Error;

                throw new InvalidOperationException(error is null ? "CurrencyLayer returned an unknown error."
                    : $"CurrencyLayer error {error.Code}: {error.Info}");
            }

            if (!string.Equals(
                currencyLayerResponse.Source,
                SourceCurrency,
                StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Unexpected source currency '{currencyLayerResponse.Source}'");
            }

            return new ExchangeRateCache
            {
                Rates = currencyLayerResponse.Quotes,
                LastUpdated = DateTimeOffset.UtcNow
            };
        }

        private Dictionary<string, decimal> GetExchangeRates()
        {
            if (IsCacheExpired())
            {
                _cache = DownloadExchangeRates();
            }

            return _cache!.Rates;
        }

        private static decimal GetRate(
            IReadOnlyDictionary<string, decimal> rates,
            string currencyCode)
        {
            string quote = $"{SourceCurrency}{currencyCode.ToUpperInvariant()}";

            if (!rates.TryGetValue(quote, out decimal rate))
            {
                throw new InvalidOperationException($"The exchange rate '{quote}' was not returned by the CurrencyLayer API");
            }

            return rate;
        }

        private void ValidateCurrency(string currencyCode)
        {
            if (!SupportedCurrencies.Contains(
                currencyCode,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"'{currencyCode}' is not a supported currency", nameof(currencyCode));
            }
        }

        private bool IsCacheExpired()
        {
            return _cache is null || DateTimeOffset.UtcNow - _cache.LastUpdated >= CacheDuration;
        }
        #endregion
    }
}
