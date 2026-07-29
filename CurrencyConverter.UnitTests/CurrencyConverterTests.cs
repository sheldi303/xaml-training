using CurrencyConverter.Providers;
using NSubstitute;

namespace CurrencyConverter.UnitTests
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class CurrencyConverterTests
    {
        [Test]
        public async Task Convert_ShouldDelegateToConversionProvider()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.ConvertAsync("USD", "EUR", 100m).Returns(92m);

            var converter = new CurrencyConverter { ConversionProvider = provider };

            provider.ClearReceivedCalls();

            // Act
            decimal result = await converter.ConvertAsync("USD", "EUR", 100m);

            // Assert
            Assert.That(result, Is.EqualTo(92m));
            await provider.Received(1).ConvertAsync("USD", "EUR", 100m);
        }

        [Test]
        public void SupportedCurrencies_ShouldReturnProviderSupportedCurrencies()
        {
            // Arrange
            IReadOnlyCollection<string> supportedCurerrencies = ["USD", "EUR", "GBP"];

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
        public async Task Convert_ShouldThrow_WhenConversionProviderIsNull()
        {
            // Arrange
            var converter = new CurrencyConverter();

            // Act & Assert
            InvalidOperationException exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await converter.ConvertAsync("USD", "EUR", 100m));

            Assert.That(exception.Message, Is.EqualTo("No currency conversion provider has been configured"));
        }

        [Test]
        public async Task SourceValue_ShouldRecalculateTargetValue()
        {
            // Arrange
            var providet = Substitute.For<ICurrencyConversionProvider>();

            providet.ConvertAsync("USD", "EUR", 10m).Returns(Task.FromResult(9m));

            var converter = new CurrencyConverter { ConversionProvider = providet };

            providet.ClearReceivedCalls();

            // Act
            converter.SourceValue = 10m;

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(9m));
            await providet.Received(1).ConvertAsync("USD", "EUR", 10m);
        }

        [Test]
        public async Task SourceCurrency_ShouldRecalculateTargetValue()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.ConvertAsync("GBP", "EUR", 1m).Returns(Task.FromResult(1.15m));

            var converter = new CurrencyConverter { ConversionProvider = provider };

            provider.ClearReceivedCalls();

            // Act
            converter.SourceCurrency = "GBP";

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(1.15m));

            await provider.Received(1).ConvertAsync("GBP", "EUR", 1m);
        }

        [Test]
        public async Task TargetCurrency_ShouldRecalculateTargetValue()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.ConvertAsync("USD", "GBP", 1m).Returns(Task.FromResult(0.79m));

            var converter = new CurrencyConverter { ConversionProvider = provider };

            provider.ClearReceivedCalls();

            // Act
            converter.TargetCurrency = "GBP";

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(0.79m));

            await provider.Received(1).ConvertAsync("USD", "GBP", 1m);
        }

        [Test]
        public async Task ConversionProvider_ShouldRecalculateTargetValue()
        {
            // Arrange
            var provider = Substitute.For<ICurrencyConversionProvider>();

            provider.ConvertAsync("USD", "EUR", 1m).Returns(Task.FromResult(0.92m));

            var converter = new CurrencyConverter();

            provider.ClearReceivedCalls();

            // Act
            converter.ConversionProvider = provider;

            // Assert
            Assert.That(converter.TargetValue, Is.EqualTo(0.92m));

            await provider.Received(1).ConvertAsync("USD", "EUR", 1m);
        }
    }
}
