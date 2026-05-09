namespace GlobalLogisticsManagementSystem.DesignPatterns.Strategies
{
    public interface ICurrencyConversionStrategy
    {
        // Given a USD amount and a rate, and return the ZAR amount
        decimal Convert(decimal amountUSD, decimal exchangeRate);
    }
}
