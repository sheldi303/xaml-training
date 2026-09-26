using System.IO;
using System.Windows;
using System.Windows.Resources;

namespace CurrencyConverter.Resources
{
    /// <summary>
    /// Provides access to the currencies supported by the currency converter
    /// </summary>
    internal static class CurrencyResourceReader
    {
        #region Private consts
        private const string CurrencyMappingResourceUri =
            "pack://application:,,,/CurrencyConverter;component/Resources/CurrencyMappings.csv";
        private const int CountryCodeColumnIndex = 1;
        private const int CurrencyCodeColumnIndex = 3;
        #endregion

        /// <summary>
        /// Lazily initializes the collection of supported currencies
        /// </summary>
        private static readonly Lazy<IReadOnlyCollection<string>> _supportedCurrencies = new(LoadCurrencies);

        /// <summary>
        /// Lazily initializes the mapping between currency codes and contry codes
        /// </summary>
        private static readonly Lazy<IReadOnlyDictionary<string, string>> _currencyCountryCodes = new(LoadCurrencyCountryCodes);

        /// <summary>
        /// Gets the collection od supported currency codes
        /// </summary>
        public static IReadOnlyCollection<string> SupportedCurrencies => _supportedCurrencies.Value;

        /// <summary>
        /// Gets the country code associated with the specified currency code.
        /// When a currency is used by multiple countries, the first country encountered
        /// in the mapping resource is used.
        /// </summary>
        /// <param name="currencyCode">The currency code</param>
        /// <returns>The corresponding country code, or <see langword="null"/> if no mapping exists.</returns>
        public static string? GetCountryCodes(string currencyCode)
        {
            return _currencyCountryCodes.Value.TryGetValue(currencyCode, out string? countryCode)
                ? countryCode
                : null;
        }

        /// <summary>
        /// Loads the supported currency codes from the embedded CSV resource
        /// </summary>
        /// <returns>A read-only collection containing the supported currency codes</returns>
        private static IReadOnlyCollection<string> LoadCurrencies()
        {
            var resourceUri = new Uri(CurrencyMappingResourceUri, UriKind.Absolute);

            StreamResourceInfo? resourceInfo = Application.GetResourceStream(resourceUri)
                ?? throw new InvalidOperationException($"Unable to load the embedded resource '{CurrencyMappingResourceUri}'");

            using StreamReader reader = new(resourceInfo.Stream);
            _ = reader.ReadLine();

            HashSet<string> currencies = [];

            while (reader.ReadLine() is string line)
            {
                string[] columns = line.Split(',');

                if (columns.Length <= CurrencyCodeColumnIndex)
                {
                    continue;
                }

                currencies.Add(columns[CurrencyCodeColumnIndex]);
            }

            return currencies;
        }

        /// <summary>
        /// Loads the mapping between currency codes and country codes
        /// </summary>
        /// <returns>A read-only dictionary containing the first country code associated with each currency code</returns>
        private static IReadOnlyDictionary<string, string> LoadCurrencyCountryCodes()
        {
            var resourceUri = new Uri(CurrencyMappingResourceUri, UriKind.Absolute);

            StreamResourceInfo? resourceInfo = Application.GetResourceStream(resourceUri)
                ?? throw new InvalidOperationException($"Unable to load the embedded resource '{CurrencyMappingResourceUri}'.");

            using StreamReader reader = new(resourceInfo.Stream);
            _ = reader.ReadLine();

            Dictionary<string, string> currencyCountryCodes = [];

            while (reader.ReadLine() is string line)
            {
                string[] columns = line.Split(',');

                if (columns.Length <= CurrencyCodeColumnIndex || columns.Length <= CountryCodeColumnIndex)
                {
                    continue;
                }

                string countryCode = columns[CountryCodeColumnIndex];
                string currencyCode = columns[CurrencyCodeColumnIndex];
                // keep the first country encountered for each currency
                currencyCountryCodes.TryAdd(currencyCode, countryCode);
            }

            return currencyCountryCodes;
        }
    }
}
