namespace CurrencyConverter.UnitTests
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class DefaultValueTests
    {
        private CurrencyConverter _currencyConverter;

        [SetUp]
        public void Setup()
        {
            _currencyConverter = new CurrencyConverter();
        }


        [Test]
        public void SourceCurrency_ShouldHaveDefaultValue_USD()
        {
            Assert.That(_currencyConverter.SourceCurrency, Is.EqualTo("USD"));
        }

        [Test]
        public void TargetCurrency_ShouldHaveDefaultValue_EUR()
        {
            Assert.That(_currencyConverter.TargetCurrency, Is.EqualTo("EUR"));
        }

        [Test]
        public void SourceValue_ShouldHaveDefaultValue_One()
        {
            Assert.That(_currencyConverter.SourceValue, Is.EqualTo(1.00m));
        }

        [Test]
        public void TargetValue_ShouldHaveDefaultValue_One()
        {
            Assert.That(_currencyConverter.TargetValue, Is.EqualTo(1.00m));
        }
    }
}
