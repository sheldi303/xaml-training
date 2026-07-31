using CurrencyConverter.Providers;
using CurrencyConverterSampleApp.Models;
using System.Collections.ObjectModel;

namespace CurrencyConverterSampleApp.ViewModels
{
    public class MainWindowViewModel
    {
        private readonly ICurrencyConversionProvider _provider;
        public ObservableCollection<Product> Products { get; }

        public MainWindowViewModel(ICurrencyConversionProvider provider)
        {
            _provider = provider;

            Products =
            [
                new() { Name = "Apples", PriceUsd = 1.00m },
                new() { Name = "Oranges", PriceUsd = 2.00m },
                new() { Name = "Bananas", PriceUsd = 1.50m },
                new() { Name = "Tomatoes", PriceUsd = 3.00m },
                new() { Name = "Cucumbers", PriceUsd = 1.80m },
                new() { Name = "Onions", PriceUsd = 3.30m },
                new() { Name = "Garlics", PriceUsd = 5.00m },
            ];
        }

        public async Task UpdatePriceAsync(string targetCurrency)
        {
            foreach (var product in Products) 
            {
                product.PriceTarget = await _provider.ConvertAsync("USD", targetCurrency, product.PriceUsd);
            }
        }
    }
}
