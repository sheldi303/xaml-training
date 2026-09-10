using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CurrencyConverterSampleApp.Models
{
    public class Product : INotifyPropertyChanged
    {
        public string Name 
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged();
                }
            }
        } = string.Empty;

        public decimal PriceUsd 
        {
            get;
            set
            {
                if (field != value)
                {
                    field = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal PriceTarget 
        {
            get;
            set 
            {
                if (field != value) 
                {
                    field = value;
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
