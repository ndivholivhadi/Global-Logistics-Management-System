using GlobalLogisticsManagementSystem.DesignPatterns.Strategies;

namespace GlobalLogisticsManagementSystem.Services
{
    // Registered as a singleton 
    // This means the cached rate is shared across all requests .
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ICurrencyConversionStrategy _conversionStrategy;

        // In-memory cache  shared because this service is a singleton
        private decimal _cachedRate = 0;
        private DateTime _cacheExpiry = DateTime.MinValue;

        public CurrencyService(HttpClient httpClient, ICurrencyConversionStrategy conversionStrategy)
        {
            _httpClient = httpClient;
            _conversionStrategy = conversionStrategy;
        }

        // this method runs asynchronously and eventually returns a decimal
        public async Task<decimal> GetUsdToZarRateAsync()
        {
            // Return cached rate if it's less than 1 hour old
            if (_cachedRate > 0 && DateTime.UtcNow < _cacheExpiry)
                return _cachedRate;

            var response = await _httpClient.GetFromJsonAsync<ExchangeRateResponse>(
                "https://open.er-api.com/v6/latest/USD");

            _cachedRate = response?.Rates.TryGetValue("ZAR", out var rate) == true ? rate : 18.5m;
            _cacheExpiry = DateTime.UtcNow.AddHours(1);
            return _cachedRate;
        }

        public async Task<decimal> ConvertAsync(decimal amountUSD)
        {
            var rate = await GetUsdToZarRateAsync();
            // Strategy Pattern, delegate the actual math to the injected strategy
            return _conversionStrategy.Convert(amountUSD, rate);
        }

        public decimal ConvertUsdToZar(decimal usdAmount, decimal exchangeRate)
        {
            if (usdAmount < 0)
                throw new ArgumentException("USD amount cannot be negative");

            if (exchangeRate <= 0)
                throw new ArgumentException("Exchange rate must be greater than zero");

            return usdAmount * exchangeRate;
        }
    }

    // Simple class to deserialize the API JSON response
    public class ExchangeRateResponse
    {
        public Dictionary<string, decimal> Rates { get; set; } = new();
    }


}
