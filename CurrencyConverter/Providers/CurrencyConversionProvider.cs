using CurrencyConverter.Providers.Models;
using CurrencyConverter.Resources;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CurrencyConverter.Providers
{
    /// <summary>
    /// Provides currency conversion using the CurrencyLayer API
    /// </summary>
    public class CurrencyConversionProvider : ICurrencyConversionProvider
    {
        #region Private fields
        private static readonly HttpClient _httpClient = new();
        private ExchangeRateCache? _cache;
        #endregion
        
        #region Private constants
        private const string BaseUri = "https://api.currencylayer.com/";
        private const string LiveEndPoint = "live";
        private const string SourceCurrency = "USD";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromDays(1);
        #endregion

        /// <summary>
        /// Gets the CurrencyLayer API access key
        /// </summary>
        public required string ApiAccessKey { get; init; }

        /// <inheritdoc/>
        public IReadOnlyCollection<string> SupportedCurrencies => CurrencyResourceReader.SupportedCurrencies;

        /// <inheritdoc />
        public async Task<decimal> ConvertAsync(string sourceCurrency, string targetCurrency, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(sourceCurrency);
            ArgumentNullException.ThrowIfNull(targetCurrency);

            ValidateCurrency(sourceCurrency);
            ValidateCurrency(targetCurrency);

            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount cannot be negative");
            }

            if (string.Equals(
                sourceCurrency,
                targetCurrency,
                StringComparison.OrdinalIgnoreCase))
            {
                return amount;
            }

            Dictionary<string, decimal> rates = await GetExchangeRatesAsync();

            if (string.Equals(
                sourceCurrency,
                SourceCurrency,
                StringComparison.OrdinalIgnoreCase))
            {
                return amount * GetRate(rates, targetCurrency);
            }

            decimal sourceRate = GetRate(rates, sourceCurrency);
            decimal targetRate = GetRate(rates, targetCurrency);

            return amount / sourceRate * targetRate;
        }

        #region Private methods
        private async Task<ExchangeRateCache> DownloadExchangeRatesAsync()
        {
            string json;
            if (string.IsNullOrWhiteSpace(ApiAccessKey))
            {
                // use test data instead to save API usages
                json = "{\"success\":true,\"terms\":\"https:\\/\\/currencylayer.com\\/terms\",\"privacy\":\"https:\\/\\/currencylayer.com\\/privacy\",\"timestamp\":1689947043,\"source\":\"USD\",\"quotes\":{\"USDAED\":3.67303,\"USDAFN\":85.700157,\"USDALL\":90.894788,\"USDAMD\":386.480146,\"USDANG\":1.802702,\"USDAOA\":827.492896,\"USDARS\":269.400097,\"USDAUD\":1.483525,\"USDAWG\":1.8,\"USDAZN\":1.696482,\"USDBAM\":1.75837,\"USDBBD\":2.019635,\"USDBDT\":108.572713,\"USDBGN\":1.75899,\"USDBHD\":0.376943,\"USDBIF\":2830.928298,\"USDBMD\":1,\"USDBND\":1.329467,\"USDBOB\":6.911898,\"USDBRL\":4.767597,\"USDBSD\":1.000225,\"USDBTC\":3.3489947e-5,\"USDBTN\":82.014349,\"USDBWP\":13.161609,\"USDBYN\":2.524792,\"USDBYR\":19600,\"USDBZD\":2.016273,\"USDCAD\":1.320205,\"USDCDF\":2480.00025,\"USDCHF\":0.86474,\"USDCLF\":0.029677,\"USDCLP\":818.989832,\"USDCNY\":7.182104,\"USDCOP\":3974.79,\"USDCRC\":536.380555,\"USDCUC\":1,\"USDCUP\":26.5,\"USDCVE\":99.129716,\"USDCZK\":21.584998,\"USDDJF\":178.098449,\"USDDKK\":6.69508,\"USDDOP\":56.128206,\"USDDZD\":134.710999,\"USDEGP\":30.797899,\"USDERN\":15,\"USDETB\":55.077071,\"USDEUR\":0.898597,\"USDFJD\":2.218296,\"USDFKP\":0.778294,\"USDGBP\":0.77773,\"USDGEL\":2.565017,\"USDGGP\":0.778294,\"USDGHS\":11.603141,\"USDGIP\":0.778294,\"USDGMD\":59.704465,\"USDGNF\":8602.382558,\"USDGTQ\":7.852375,\"USDGYD\":209.442724,\"USDHKD\":7.817155,\"USDHNL\":24.622397,\"USDHRK\":6.723859,\"USDHTG\":136.534053,\"USDHUF\":341.25201,\"USDIDR\":15019.75,\"USDILS\":3.61498,\"USDIMP\":0.778294,\"USDINR\":82.025797,\"USDIQD\":1310.316925,\"USDIRR\":42250.00004,\"USDISK\":131.459756,\"USDJEP\":0.778294,\"USDJMD\":154.368299,\"USDJOD\":0.709097,\"USDJPY\":141.513498,\"USDKES\":141.850474,\"USDKGS\":87.869796,\"USDKHR\":4130.366374,\"USDKMF\":439.049495,\"USDKPW\":899.95041,\"USDKRW\":1287.159981,\"USDKWD\":0.30702,\"USDKYD\":0.833536,\"USDKZT\":445.861991,\"USDLAK\":19092.22906,\"USDLBP\":15013.598134,\"USDLKR\":328.352439,\"USDLRD\":184.750297,\"USDLSL\":17.860346,\"USDLTL\":2.95274,\"USDLVL\":0.60489,\"USDLYD\":4.737117,\"USDMAD\":9.692477,\"USDMDL\":17.403969,\"USDMGA\":4433.216307,\"USDMKD\":55.309814,\"USDMMK\":2100.606878,\"USDMNT\":3453.920695,\"USDMOP\":8.05362,\"USDMRO\":356.999828,\"USDMUR\":45.920134,\"USDMVR\":15.40406,\"USDMWK\":1053.68678,\"USDMXN\":16.9074,\"USDMYR\":4.561499,\"USDMZN\":63.249987,\"USDNAD\":17.860401,\"USDNGN\":784.590157,\"USDNIO\":36.583502,\"USDNOK\":10.048435,\"USDNPR\":131.222045,\"USDNZD\":1.615755,\"USDOMR\":0.385021,\"USDPAB\":1.000315,\"USDPEN\":3.587233,\"USDPGK\":3.621488,\"USDPHP\":54.793503,\"USDPKR\":286.820885,\"USDPLN\":4.00785,\"USDPYG\":7276.977366,\"USDQAR\":3.64101,\"USDRON\":4.435598,\"USDRSD\":105.317543,\"USDRUB\":90.695038,\"USDRWF\":1170.600135,\"USDSAR\":3.750748,\"USDSBD\":8.347827,\"USDSCR\":12.983222,\"USDSDG\":600.50203,\"USDSEK\":10.384655,\"USDSGD\":1.329055,\"USDSHP\":1.21675,\"USDSLE\":20.546507,\"USDSLL\":19749.999993,\"USDSOS\":569.501674,\"USDSRD\":38.26696,\"USDSTD\":20697.981008,\"USDSVC\":8.752529,\"USDSYP\":2512.434176,\"USDSZL\":18.00944,\"USDTHB\":34.442494,\"USDTJS\":10.957968,\"USDTMT\":3.5,\"USDTND\":3.029497,\"USDTOP\":2.342649,\"USDTRY\":26.933697,\"USDTTD\":6.788789,\"USDTWD\":31.314504,\"USDTZS\":2444.999834,\"USDUAH\":36.76134,\"USDUGX\":3642.068544,\"USDUYU\":38.021002,\"USDUZS\":11613.396269,\"USDVEF\":2884215.762281,\"USDVES\":28.842802,\"USDVND\":23657.5,\"USDVUV\":117.845256,\"USDWST\":2.708418,\"USDXAF\":589.756799,\"USDXAG\":0.040407,\"USDXAU\":0.000509,\"USDXCD\":2.70255,\"USDXDR\":0.738503,\"USDXOF\":589.740893,\"USDXPF\":106.749941,\"USDYER\":250.305105,\"USDZAR\":17.897398,\"USDZMK\":9001.207442,\"USDZMW\":19.47972,\"USDZWL\":321.999592}}";
                //throw new InvalidOperationException("The CurrencyLayer API access key has not been configured.");
            }
            else
            {
                string requestUri = $"{BaseUri}{LiveEndPoint}?access_key={ApiAccessKey}";

                using HttpResponseMessage response = await _httpClient
                    .GetAsync(requestUri);

                response.EnsureSuccessStatusCode();

                json = await response.Content
                    .ReadAsStringAsync();
            }

            CurrencyLayerResponse? currencyLayerResponse = JsonSerializer.Deserialize<CurrencyLayerResponse>(json)
                ?? throw new InvalidOperationException("Unable to deserialize the CurrencyLayer response");

            if (!currencyLayerResponse.Success)
            {
                CurrencyLayerError? error = currencyLayerResponse.Error;

                throw new InvalidOperationException(error is null ? "CurrencyLayer returned an unknown error."
                    : $"CurrencyLayer error {error.Code}: {error.Info}");
            }

            if (!string.Equals(
                currencyLayerResponse.Source,
                SourceCurrency,
                StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Unexpected source currency '{currencyLayerResponse.Source}'");
            }

            return new ExchangeRateCache
            {
                Rates = currencyLayerResponse.Quotes,
                LastUpdated = DateTimeOffset.UtcNow
            };
        }

        private async Task<Dictionary<string, decimal>> GetExchangeRatesAsync()
        {
            if (IsCacheExpired()) 
            {
                _cache = await DownloadExchangeRatesAsync();
            }

            return _cache!.Rates;
        }

        private static decimal GetRate(
            IReadOnlyDictionary<string, decimal> rates,
            string currencyCode)
        {
            string quote = $"{SourceCurrency}{currencyCode.ToUpperInvariant()}";

            if (!rates.TryGetValue(quote, out decimal rate))
            {
                throw new InvalidOperationException($"The exchange rate '{quote}' was not returned by the CurrencyLayer API");
            }

            return rate;
        }

        private void ValidateCurrency(string currencyCode)
        {
            if (!SupportedCurrencies.Contains(
                currencyCode,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"'{currencyCode}' is not a supported currency", nameof(currencyCode));
            }
        }

        private bool IsCacheExpired()
        {
            return _cache is null || DateTimeOffset.UtcNow - _cache.LastUpdated >= CacheDuration;
        }
        #endregion
    }
}
