namespace GlobalLogisticsManagementSystem.DesignPatterns.Strategies
{
    // The standard strategy
    public class StandardConversionStrategy : ICurrencyConversionStrategy
    {
        public decimal Convert(decimal amountUSD, decimal exchangeRate)
            => Math.Round(amountUSD * exchangeRate, 2);   // Round to 2 decimal places (cents)
    }
}