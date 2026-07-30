using System.Threading.Tasks;

namespace CurrencyConverter.Providers
{
    /// <summary>
    /// Defines a provider capable of converting monetary amounts between currencies
    /// </summary>
    public interface ICurrencyConversionProvider
    {
        /// <summary>
        /// Gets the collection of currency codes supported by the provider
        /// </summary>
        IReadOnlyCollection<string> SupportedCurrencies { get; }

        /// <summary>
        /// Converts a monetary amount from one currency to another
        /// </summary>
        /// <param name="sourceCurrency">The ISO 4217 code of the source currency</param>
        /// <param name="targetCurrency">The ISO 4217 code of the target currency</param>
        /// <param name="amount">The amount to convert</param>
        /// <returns>
        /// A Task that represents the asynchronous conversion operation.
        /// The converted amount expressed in the target currency
        /// </returns>
        Task<decimal> ConvertAsync(
            string sourceCurrency,
            string targetCurrency,
            decimal amount);
    }
}
