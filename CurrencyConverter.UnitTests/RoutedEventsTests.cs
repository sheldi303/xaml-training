namespace CurrencyConverter.UnitTests
{
    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class RoutedEventsTests
    {
        private CurrencyConverter _currencyConverter;

        [SetUp]
        public void Setup()
        {
            _currencyConverter = new CurrencyConverter();
        }

        [Test]
        public void SourceCurrencyChanged_ShouldRaiseEvent()
        {
            string? oldValue = null;
            string? newValue = null;
            bool raised = false;

            _currencyConverter.SourceCurrencyChanged += (_, args) =>
            {
                raised = true;
                oldValue = args.OldValue;
                newValue = args.NewValue;
            };

            _currencyConverter.SourceCurrency = "ALL";

            using (Assert.EnterMultipleScope())
            {
                Assert.That(raised, Is.True);
                Assert.That(oldValue, Is.EqualTo("USD"));
                Assert.That(newValue, Is.EqualTo("ALL"));
            }
        }

        [Test]
        public void TargetCurrencyChanged_ShouldRaiseEvent()
        {
            string? oldValue = null;
            string? newValue = null;
            bool raised = false;

            _currencyConverter.TargetCurrencyChanged += (_, args) =>
            {
                raised = true;
                oldValue = args.OldValue;
                newValue = args.NewValue;
            };

            _currencyConverter.TargetCurrency = "GBP";

            using (Assert.EnterMultipleScope())
            {
                Assert.That(raised, Is.True);
                Assert.That(oldValue, Is.EqualTo("EUR"));
                Assert.That(newValue, Is.EqualTo("GBP"));
            }
        }

        [Test]
        public void SourceValueChanged_ShouldRaiseEvent()
        {
            decimal ? oldValue = 0;
            decimal ? newValue = 0;
            bool raised = false;

            _currencyConverter.SourceValueChanged += (_, args) =>
            {
                raised = true;
                oldValue = args.OldValue;
                newValue = args.NewValue;
            };

            _currencyConverter.SourceValue = 1234m;
            
            using (Assert.EnterMultipleScope()) 
            {
                Assert.That(raised, Is.True);
                Assert.That(oldValue, Is.EqualTo(1.00m));
                Assert.That(newValue, Is.EqualTo(1234m));
            }
        }

        [Test]
        public void TargetValueChanged_ShouldRaiseEvent_WhenSourceValueChanged()
        {
            decimal? oldValue = 0;
            decimal ? newValue = 0;
            bool raised = false;

            _currencyConverter.TargetValueChanged += (_, args) => 
            {
                raised = true;
                oldValue = args.OldValue;
                newValue = args.NewValue;
            };

            _currencyConverter.SourceValue = 1234m;

            using (Assert.EnterMultipleScope())
            {
                Assert.That(raised, Is.True);
                Assert.That(oldValue, Is.EqualTo(1.00m));
                Assert.That(newValue, Is.EqualTo(1234m));
            }
        }
    }
}
