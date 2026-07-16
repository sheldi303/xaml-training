using System.IO;
using System.Windows;
using System.Windows.Resources;

namespace CurrencyConverter.Resources
{
    public static class CurrencyResourceReader
    {
        private const string CurrencyMappingResourceUri =
            "pack://application:,,,/CurrencyConverter;component/Resources/CurrencyMappings.csv";
        private const int CurrencyCodeColumnIndex = 3;

        private static readonly Lazy<IReadOnlyCollection<string>> _supportedCurrencies = new(LoadCurrencies);

        public static IReadOnlyCollection<string> SupportedCurrencies => _supportedCurrencies.Value;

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
