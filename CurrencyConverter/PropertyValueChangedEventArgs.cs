namespace CurrencyConverter
{
    /// <summary>
    /// Provides data for a property changes event
    /// </summary>
    /// <typeparam name="T">The property type</typeparam>
    /// <param name="oldValue"></param>
    /// <param name="newValue"></param>
    public sealed class PropertyValueChangedEventArgs<T>(T oldValue, T newValue) : EventArgs
    {
        /// <summary>
        /// The previous property value
        /// </summary>
        public T OldValue { get; } = oldValue;
        
        /// <summary>
        /// The new property value
        /// </summary>
        public T NewValue { get; } = newValue;
    }
}
