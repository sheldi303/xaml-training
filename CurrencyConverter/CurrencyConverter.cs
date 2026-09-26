using CurrencyConverter.Providers;
using System.Windows;
using System.Windows.Controls;

namespace CurrencyConverter
{
    /// <summary>
    /// A control that allows users to convert between different currencies.
    /// It provides properties for the source currency, target currency, source value, and target value.
    /// The control can be styled and templated to fit the application's design.
    /// </summary>
    public class CurrencyConverter : Control
    {
        static CurrencyConverter()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CurrencyConverter),
                new FrameworkPropertyMetadata(typeof(CurrencyConverter)));
        }

        /// <summary>
        /// Gets or sets the currency conversion provider used by this control
        /// </summary>
        public ICurrencyConversionProvider? ConversionProvider
        {
            get => (ICurrencyConversionProvider?)GetValue(ConversionProviderProperty);
            set => SetValue(ConversionProviderProperty, value);
        }

        /// <summary>
        /// Gets the currencies supported by the  current conversion provider
        /// </summary>
        public IReadOnlyCollection<string> SupportedCurrencies =>
            ConversionProvider?.SupportedCurrencies ?? Array.Empty<string>();

        /// <summary>
        /// Identifies the <see cref="ConversionProvider"/> dependency property
        /// </summary>
        public static readonly DependencyProperty ConversionProviderProperty = DependencyProperty.Register(
            nameof(ConversionProvider),
            typeof(ICurrencyConversionProvider),
            typeof(CurrencyConverter),
            new FrameworkPropertyMetadata(null, OnConversionProviderChange));

        /// <summary>
        /// Gets or sets the style applied to the source value TextBox
        /// </summary>
        public Style? SourceValueStyle
        {
            get => (Style?)GetValue(SourceValueStyleProperty);
            set => SetValue(SourceValueStyleProperty, value);
        }

        public static readonly DependencyProperty SourceValueStyleProperty = DependencyProperty.Register(
            nameof(SourceValueStyle),
            typeof(Style),
            typeof(CurrencyConverter));

        /// <summary>
        /// Gets or sets the style applied to the source currency ComboBox
        /// </summary>
        public Style? SourceCurrencyStyle
        {
            get => (Style?)GetValue(SourceCurrencyStyleProperty);
            set => SetValue(SourceCurrencyStyleProperty, value);
        }

        public static readonly DependencyProperty SourceCurrencyStyleProperty = DependencyProperty.Register(
            nameof(SourceCurrencyStyle),
            typeof(Style),
            typeof(CurrencyConverter));

        /// <summary>
        /// Gets or sets the style applied to the target value TextBlock
        /// </summary>
        public Style? TargetValueStyle
        {
            get => (Style?)GetValue(TargetValueStyleProperty);
            set => SetValue(TargetValueStyleProperty, value);
        }

        public static readonly DependencyProperty TargetValueStyleProperty = DependencyProperty.Register(
            nameof(TargetValueStyle),
            typeof(Style),
            typeof(CurrencyConverter));

        /// <summary>
        /// Gets or sets the style applied to the target currency ComboBox
        /// </summary>
        public Style? TargetCurrencyStyle
        {
            get => (Style?)GetValue(TargetCurrencyStyleProperty);
            set => SetValue(TargetCurrencyStyleProperty, value);
        }

        public static readonly DependencyProperty TargetCurrencyStyleProperty = DependencyProperty.Register(
            nameof(TargetCurrencyStyle),
            typeof(Style),
            typeof(CurrencyConverter));

        private static async void OnConversionProviderChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;
            await control.UpdateTargetValueAsync();
        }

        #region SourceCurrency
        /// <summary>
        /// Gets or sets the source currency for the conversion. Default is "USD".
        /// </summary>
        public string SourceCurrency
        {
            get => (string)GetValue(SourceCurrencyProperty);
            set => SetValue(SourceCurrencyProperty, value);
        }

        /// <summary>
        /// Identifies the <see cref="SourceCurrency"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty SourceCurrencyProperty =
            DependencyProperty.Register(
                nameof(SourceCurrency),
                typeof(string),
                typeof(CurrencyConverter),
                new FrameworkPropertyMetadata("USD", OnSourceCurrencyChanged));

        /// <summary>
        /// Occurs when the <see cref="SourceCurrency"/> property changes
        /// </summary>
        public event EventHandler<PropertyValueChangedEventArgs<string>>? SourceCurrencyChanged;

        private static async void OnSourceCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            await control.UpdateTargetValueAsync();

            control.SourceCurrencyChanged?.Invoke(control,
                new PropertyValueChangedEventArgs<string>(
                    (string)e.OldValue,
                    (string)e.NewValue));
        }
        #endregion

        #region TargetCurrency
        /// <summary>
        /// Gets or sets the target currency for the conversion. Default is "EUR".
        /// </summary>
        public string TargetCurrency
        {
            get => (string)GetValue(TargetCurrencyProperty);
            set => SetValue(TargetCurrencyProperty, value);
        }

        /// <summary>
        /// Identifies the <see cref="TargetCurrency"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty TargetCurrencyProperty =
            DependencyProperty.Register(
                nameof(TargetCurrency),
                typeof(string),
                typeof(CurrencyConverter),
                new FrameworkPropertyMetadata("EUR", OnTargetCurrencyChanged));

        /// <summary>
        /// Occurs when the <see cref="TargetCurrency"/> property changes
        /// </summary>
        public event EventHandler<PropertyValueChangedEventArgs<string>>? TargetCurrencyChanged;

        private static async void OnTargetCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            await control.UpdateTargetValueAsync();

            control.TargetCurrencyChanged?.Invoke(control,
                new PropertyValueChangedEventArgs<string>(
                    (string)e.OldValue,
                    (string)e.NewValue));
        }

        #endregion

        #region SourceValue
        /// <summary>
        /// Gets or sets the source value to be converted. Default is 1.00.
        /// </summary>
        public decimal SourceValue
        {
            get => (decimal)GetValue(SourceValueProperty);
            set => SetValue(SourceValueProperty, value);
        }

        /// <summary>
        /// Identifies the <see cref="SourceValue"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty SourceValueProperty =
            DependencyProperty.Register(
                nameof(SourceValue),
                typeof(decimal),
                typeof(CurrencyConverter),
                new FrameworkPropertyMetadata(1.00m, OnSourceValueChanged));

        /// <summary>
        /// Occurs when the <see cref="SourceValue"/> property changes
        /// </summary>
        public event EventHandler<PropertyValueChangedEventArgs<decimal>>? SourceValueChanged;

        private static async void OnSourceValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            await control.UpdateTargetValueAsync();

            control.SourceValueChanged?.Invoke(control,
                new PropertyValueChangedEventArgs<decimal>(
                    (decimal)e.OldValue,
                    (decimal)e.NewValue));
        }

        #endregion

        #region TargetValue
        /// <summary>
        /// Gets the converted target value
        /// </summary>
        public decimal TargetValue
        {
            get => (decimal)GetValue(TargetValueProperty);
        }

        private static readonly DependencyPropertyKey TargetValuePropertyKey =
            DependencyProperty.RegisterReadOnly(
                nameof(TargetValue),
                typeof(decimal),
                typeof(CurrencyConverter),
                new FrameworkPropertyMetadata(1.00m, OnTargetValueChanged));

        /// <summary>
        /// Identifies the <see cref="TargetValue"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty TargetValueProperty =
            TargetValuePropertyKey.DependencyProperty;

        /// <summary>
        /// Occurs when the <see cref="TargetValue"/> property changes
        /// </summary>
        public event EventHandler<PropertyValueChangedEventArgs<decimal>>? TargetValueChanged;

        private static void OnTargetValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            control.TargetValueChanged?.Invoke(control,
                new PropertyValueChangedEventArgs<decimal>(
                    (decimal)e.OldValue,
                    (decimal)e.NewValue));
        }

        #endregion

        /// <summary>
        /// Converts a currency amount using the current conversion provider
        /// </summary>
        /// <param name="sourceCurrency">The source currency code</param>
        /// <param name="targetCurrency">The target currency code</param>
        /// <param name="amount">The amount to be convert</param>
        /// <returns>
        /// A task that represents the asynchronous conversion operation.
        /// The tasl result contains the converted amount
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when no conversion provider has been configured</exception>
        public async Task<decimal> ConvertAsync(string sourceCurrency, string targetCurrency, decimal amount)
        {
            if (ConversionProvider is null)
            {
                throw new InvalidOperationException("No currency conversion provider has been configured");
            }

            return await ConversionProvider.ConvertAsync(sourceCurrency, targetCurrency, amount);
        }

        private async Task UpdateTargetValueAsync()
        {
            if (ConversionProvider is null)
            {
                SetValue(TargetValuePropertyKey, SourceValue);
                return;
            }

            decimal value = await ConversionProvider.ConvertAsync(
                SourceCurrency,
                TargetCurrency,
                SourceValue);

            SetValue(TargetValuePropertyKey, value);
        }
    }
}
