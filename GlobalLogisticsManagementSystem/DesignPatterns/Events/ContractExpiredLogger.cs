namespace GlobalLogisticsManagementSystem.DesignPatterns.Events
{
    public class ContractExpiredLogger : IEventHandler<ContractExpiredEvent>
    {
        private readonly ILogger<ContractExpiredLogger> _logger;

        public ContractExpiredLogger(ILogger<ContractExpiredLogger> logger)
            => _logger = logger;

        public Task HandleAsync(ContractExpiredEvent e)
        {
            _logger.LogWarning(
                "Contract {ContractId} for client '{ClientName}' expired at {ExpiredAt}",
                e.ContractId, e.ClientName, e.ExpiredAt);
            return Task.CompletedTask;
        }
    }
}
