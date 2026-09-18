using CurrencyConverter.Resources;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace CurrencyConverter
{
    internal sealed class CurrencyToFlagConverter : IValueConverter
    {
        private const string FlagResourceUri =
            "pack://application:,,,/CurrencyConverter;component/Resources/Flags/{0}.png";

        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not string currencyCode)
            {
                return null;
            }

            string? countryCode = CurrencyResourceReader.GetCountryCodes(currencyCode);

            if (countryCode is null)
            {
                return null;
            }

            Uri resourceUri = new(
                string.Format(
                    CultureInfo.InvariantCulture,
                    FlagResourceUri,
                    countryCode.ToLowerInvariant()),
                UriKind.Absolute);

            return new BitmapImage(resourceUri);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
