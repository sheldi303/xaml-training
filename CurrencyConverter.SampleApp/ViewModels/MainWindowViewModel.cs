using CurrencyConverter.Providers;
using CurrencyConverterSampleApp.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CurrencyConverterSampleApp.ViewModels
{
    /// <summary>
    /// Represents the main window's view model
    /// </summary>
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly ICurrencyConversionProvider _provider;
        private bool _isBusy;

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Product> Products { get; }

        public MainWindowViewModel(ICurrencyConversionProvider provider)
        {
            ArgumentNullException.ThrowIfNull(provider);

            _provider = provider;

            Products =
            [
                new() { Name = "Apples",    PriceUsd = 1.00m },
                new() { Name = "Oranges",   PriceUsd = 2.00m },
                new() { Name = "Bananas",   PriceUsd = 1.50m },
                new() { Name = "Tomatoes",  PriceUsd = 3.00m },
                new() { Name = "Cucumbers", PriceUsd = 1.80m },
                new() { Name = "Onions",    PriceUsd = 3.30m },
                new() { Name = "Garlics",   PriceUsd = 5.00m },
            ];
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsReady));
                }
            }
        }

        public bool IsReady => !IsBusy;

        /// <summary>
        /// Updates the converted prices of all products using the specified target currency
        /// </summary>
        /// <param name="targetCurrency">The target currency code</param>
        public async Task UpdatePriceAsync(string targetCurrency)
        {
            IsBusy = true;

            try
            {
                foreach (Product product in Products)
                {
                    product.PriceTarget = await _provider.ConvertAsync("USD", targetCurrency, product.PriceUsd);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
