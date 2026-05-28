namespace CurrencyConverter.UnitTests
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class PropertyChangeTests
    {
        private CurrencyConverter _currencyConverter;

        [SetUp]
        public void Setup()
        {
            _currencyConverter = new CurrencyConverter();
        }

        [Test]
        public void SourceCurrency_ShouldUpdateValue()
        {
            _currencyConverter.SourceCurrency = "ALL";

            Console.WriteLine(_currencyConverter.SourceCurrency);
            Assert.That(_currencyConverter.SourceCurrency, Is.EqualTo("ALL"));
        }

        [Test]
        public void TargetCurrency_ShouldUpdateValue()
        {
            _currencyConverter.TargetCurrency = "GBP";
            Assert.That(_currencyConverter.TargetCurrency, Is.EqualTo("GBP"));
        }

        [Test]
        public void SourceValue_ShouldUpdateValue()
        {
            _currencyConverter.SourceValue = 1234m;
            Assert.That(_currencyConverter.SourceValue, Is.EqualTo(1234));
        }

        [Test]
        public void TargetValue_ShouldReflectSourceValue()
        {
            _currencyConverter.SourceValue = 1234m;
            Assert.That(_currencyConverter.TargetValue, Is.EqualTo(1234));
        }
    }
}
