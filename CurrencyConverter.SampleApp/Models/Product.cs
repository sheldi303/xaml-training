using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CurrencyConverterSampleApp.Models
{
    public class Product : INotifyPropertyChanged
    {
        private decimal _priceTarget;
        public string Name { get; set; } = string.Empty;
        public decimal PriceUsd { get; set; }
        public decimal PriceTarget 
        {
            get => _priceTarget;
            set 
            {
                if (_priceTarget != value) 
                {
                    _priceTarget = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName]string? propertyName = null) 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
