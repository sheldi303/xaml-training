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
        public event RoutedPropertyChangedEventHandler<string> SourceCurrencyChanged
        {
            add => AddHandler(SourceCurrencyChangedEvent, value);
            remove => RemoveHandler(SourceCurrencyChangedEvent, value);
        }

        /// <summary>
        /// Identifies the SourceCurrencyChanged event
        /// </summary>
        public static readonly RoutedEvent SourceCurrencyChangedEvent = EventManager.RegisterRoutedEvent(
            nameof(SourceCurrencyChanged),
            RoutingStrategy.Bubble,
            typeof(RoutedPropertyChangedEventHandler<string>),
            typeof(CurrencyConverter));

        private static void OnSourceCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;
            var args = new RoutedPropertyChangedEventArgs<string>(
                (string)e.OldValue,
                (string)e.NewValue,
                SourceCurrencyChangedEvent);

            control.RaiseEvent(args);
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
        public event RoutedPropertyChangedEventHandler<string> TargetCurrencyChanged
        {
            add => AddHandler(TargetCurrencyChangedEvent, value);
            remove => RemoveHandler(TargetCurrencyChangedEvent, value);
        }

        /// <summary>
        /// Identifies the TargetCurrencyChanged event
        /// </summary>
        public static readonly RoutedEvent TargetCurrencyChangedEvent = EventManager.RegisterRoutedEvent(
            nameof(TargetCurrencyChanged),
            RoutingStrategy.Bubble,
            typeof(RoutedPropertyChangedEventHandler<string>),
            typeof(CurrencyConverter));

        private static void OnTargetCurrencyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;
            var args = new RoutedPropertyChangedEventArgs<string>(
                (string)e.OldValue,
                (string)e.NewValue,
                TargetCurrencyChangedEvent);

            control.RaiseEvent(args);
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
        public event RoutedPropertyChangedEventHandler<decimal> SourceValueChanged
        {
            add => AddHandler(SourceValueChangedEvent, value);
            remove => RemoveHandler(SourceValueChangedEvent, value);
        }

        /// <summary>
        /// Identifies the SourceValueChanged event
        /// </summary>
        public static readonly RoutedEvent SourceValueChangedEvent = EventManager.RegisterRoutedEvent(
            nameof(SourceValueChanged),
            RoutingStrategy.Bubble,
            typeof(RoutedPropertyChangedEventHandler<decimal>),
            typeof(CurrencyConverter));

        private static void OnSourceValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            control.UpdateTargetValue();

            var args = new RoutedPropertyChangedEventArgs<decimal>(
                (decimal)e.OldValue,
                (decimal)e.NewValue,
                SourceValueChangedEvent);

            control.RaiseEvent(args);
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

        /// <summary>
        /// Identifies the <see cref="TargetValue"/> dependency property.
        /// </summary>
        private static readonly DependencyProperty TargetValueProperty =
            DependencyProperty.Register(
                nameof(TargetValue),
                typeof(decimal),
                typeof(CurrencyConverter),
                new FrameworkPropertyMetadata(1.00m, OnTargetValueChanged));

        /// <summary>
        /// Occurs when the <see cref="TargetValue"/> property changes
        /// </summary>
        public event RoutedPropertyChangedEventHandler<decimal> TargetValueChanged
        {
            add => AddHandler(TargetValueChangedEvent, value);
            remove => RemoveHandler(TargetValueChangedEvent, value);
        }

        /// <summary>
        /// Identifies the TargetValueChanged event
        /// </summary>
        public static readonly RoutedEvent TargetValueChangedEvent = EventManager.RegisterRoutedEvent(
            nameof(TargetValueChanged),
            RoutingStrategy.Bubble,
            typeof(RoutedPropertyChangedEventHandler<decimal>),
            typeof(CurrencyConverter));

        private static void OnTargetValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (CurrencyConverter)d;

            var args = new RoutedPropertyChangedEventArgs<decimal>(
                (decimal)e.OldValue,
                (decimal)e.NewValue,
                TargetValueChangedEvent);

            control.RaiseEvent(args);
        }

        #endregion

        private void UpdateTargetValue()
        {
            // For now just mirroring SourceValue.
            SetValue(TargetValueProperty, SourceValue);
        }
    }
}
