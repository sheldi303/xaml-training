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
        private const int CurrencyCodeColumnIndex = 3;
        #endregion

        /// <summary>
        /// Lazily initializes the collection of supported currencies
        /// </summary>
        private static readonly Lazy<IReadOnlyCollection<string>> _supportedCurrencies = new(LoadCurrencies);

        /// <summary>
        /// Gets the collection od supported currency codes
        /// </summary>
        public static IReadOnlyCollection<string> SupportedCurrencies => _supportedCurrencies.Value;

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
    }
}
