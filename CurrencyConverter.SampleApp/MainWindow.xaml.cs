using System.Windows;
using CurrencyConverter;
using CurrencyConverter.Providers;
using CurrencyConverterSampleApp.ViewModels;
using static CurrencyConverterSampleApp.App;

namespace CurrencyConverterSampleApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _viewModel;
        public MainWindow()
        {
            InitializeComponent();

            var provider = new CurrencyConversionProvider
            {
                ApiAccessKey = ApiKeys.CurrencyLayer
            };
            currencyConverter.ConversionProvider = provider;
            _viewModel = new MainWindowViewModel(provider);
            DataContext = _viewModel;

            currencyConverter.TargetCurrencyChanged += CurrencyConverter_TargetCurrencyChanged;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await RefreshTargetPricesAsync(currencyConverter.TargetCurrency);
        }

        private async void CurrencyConverter_TargetCurrencyChanged(object? sender, PropertyValueChangedEventArgs<string> e)
        {
            await RefreshTargetPricesAsync(e.NewValue);
        }

        private async Task RefreshTargetPricesAsync(string targetCurrency)
        {
            TargetPrice.Header = targetCurrency;
            await _viewModel.UpdatePriceAsync(targetCurrency);
        }
    }
}