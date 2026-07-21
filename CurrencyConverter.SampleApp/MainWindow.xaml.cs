using System.Windows;
using CurrencyConverter.Providers;
using static CurrencyConverterSampleApp.App;

namespace CurrencyConverterSampleApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            currencyConverter.ConversionProvider = new CurrencyConversionProvider
            {
                ApiAccessKey = ApiKeys.CurrencyLayer
            };
        }
    }
}