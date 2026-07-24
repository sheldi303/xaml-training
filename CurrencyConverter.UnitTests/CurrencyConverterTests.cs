using CurrencyConverter.Providers;
using NSubstitute;

namespace CurrencyConverter.UnitTests
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class CurrencyConverterTests
    {
        [Test]
        public void Convert_ShouldDelegateToConversionProvider()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.Convert("USD", "EUR", 100m).Returns(92m);

            var converter = new CurrencyConverter { ConversionProvider = provider };

            // Act
            decimal result = converter.Convert("USD", "EUR", 100m);

            // Assert
            Assert.That(result, Is.EqualTo(92m));
            provider.Received(1).Convert("USD", "EUR", 100m);
        }

        [Test]
        public void SupportedCurrencies_ShouldReturnProviderSupportedCurrencies()
        {
            // Arrange
            IReadOnlyCollection<string> supportedCurerrencies = ["USD", "EUR", "GBP", "asqer"];

            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.SupportedCurrencies.Returns(supportedCurerrencies);

            var converter = new CurrencyConverter { ConversionProvider = provider };

            // Act & Assert
            Assert.That(converter.SupportedCurrencies, Is.EqualTo(supportedCurerrencies));
        }

        [Test]
        public void SupportedCurrencies_ShouldReturnEmptyCollection_WhenConversionIsNukl()
        {
            // Arrange
            var converter = new CurrencyConverter();

            // Assert
            Assert.That(converter.SupportedCurrencies, Is.Empty);
        }

        [Test]
        public void Convert_ShouldThrow_WhenConversionProviderIsNull()
        {
            // Arrange
            var converter = new CurrencyConverter();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => converter.Convert("USD", "EUR", 100m));
        }

        [Test]
        public void SourceValue_ShouldRecalculateTargetValue()
        {
            // Arrange
            var providet = Substitute.For<ICurrencyConversionProvider>();

            providet.Convert("USD", "EUR", 10m).Returns(9m);

            var converter = new CurrencyConverter { ConversionProvider = providet };

            providet.ClearReceivedCalls();

            // Act
            converter.SourceValue = 10m;

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(9m));
            providet.Received(1).Convert("USD", "EUR", 10m);
        }

        [Test]
        public void SourceCurrency_ShouldRecalculateTargetValue()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.Convert("GBP", "EUR", 1m).Returns(1.15m);

            var converter = new CurrencyConverter { ConversionProvider = provider };

            provider.ClearReceivedCalls();

            // Act
            converter.SourceCurrency = "GBP";

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(1.15m));

            provider.Received(1).Convert("GBP", "EUR", 1m);
        }

        [Test]
        public void TargetCurrency_ShouldRecalculateTargetValue()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.Convert("USD", "GBP", 1m).Returns(0.79m);

            var converter = new CurrencyConverter { ConversionProvider = provider };

            provider.ClearReceivedCalls();

            // Act
            converter.TargetCurrency = "GBP";

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(0.79m));

            provider.Received(1).Convert("USD", "GBP", 1m);
        }

        [Test]
        public void ConversionProvider_ShouldRecalculateTargetValue()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.Convert("USD", "EUR", 1m).Returns(0.92m);

            var converter = new CurrencyConverter();

            provider.ClearReceivedCalls();

            // Act
            converter.ConversionProvider = provider;

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(0.92m));

            provider.Received(1).Convert("USD", "EUR", 1m);
        }
    }
}
