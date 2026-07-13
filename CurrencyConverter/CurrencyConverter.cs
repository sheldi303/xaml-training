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

        private static void OnSourceCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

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

        private static void OnTargetCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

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

        private static void OnSourceValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            control.UpdateTargetValue();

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

        private void UpdateTargetValue()
        {
            // For now just mirroring SourceValue.
            SetValue(TargetValuePropertyKey, SourceValue);
        }
    }
}
