using CurrencyConverter.Providers.Models;
using CurrencyConverter.Resources;
using System.Net.Http;
using System.Text.Json;

namespace CurrencyConverter.Providers
{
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

        public required string ApiAccessKey { get; init; }
        public IReadOnlyCollection<string> SupportedCurrencies => CurrencyResourceReader.SupportedCurrencies;
        public decimal Convert(string sourceCurrency, string targetCurrency, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(sourceCurrency);
            ArgumentNullException.ThrowIfNull(targetCurrency);

            if (sourceCurrency == targetCurrency)
            {
                return amount;
            }

            Dictionary<string, decimal> rates = GetExchangeRates();

            if (sourceCurrency == SourceCurrency)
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

            string json = _httpClient.GetStringAsync(requestUri)
                .GetAwaiter()
                .GetResult();

            CurrencyLayerResponse? response = JsonSerializer.Deserialize<CurrencyLayerResponse>(json)
                ?? throw new InvalidOperationException("Unable to deserialize the CurrencyLayer response");
            
            if (!response.Success)
            {
                throw new InvalidOperationException(response.Error?.Info ?? "CurrencyLayer returned an unknown error");
            }

            return new ExchangeRateCache
            {
                Rates = response.Quotes,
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

        private decimal GetRate(
            Dictionary<string, decimal> rates,
            string currencyCode)
        {
            string quote = $"{SourceCurrency}{currencyCode}";

            if (!rates.TryGetValue(quote, out decimal rate))
            {
                throw new InvalidOperationException($"The exchange rate '{quote}' was not returned by the CurrencyLayer API");
            }

            return rate;
        }

        private bool IsCacheExpired()
        {
            return _cache is null || DateTimeOffset.UtcNow - _cache.LastUpdated >= CacheDuration;
        }
        #endregion
    }
}
