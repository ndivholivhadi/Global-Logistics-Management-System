namespace GlobalLogisticsManagementSystem.DesignPatterns.Events
{
    public class ContractExpiredEvent
    {
        public int ContractId { get; init; }
        public string ClientName { get; init; } = string.Empty;
        public DateTime ExpiredAt { get; init; } = DateTime.UtcNow;
    }
}
