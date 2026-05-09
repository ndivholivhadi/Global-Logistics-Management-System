using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.States
{
    // The ContractService uses this to get the right state without caring about the details.
    public static class ContractStateFactory
    {
        public static IContractState GetState(ContractStatus status) => status switch
        {
            ContractStatus.Draft => new DraftState(),
            ContractStatus.Active => new ActiveState(),
            ContractStatus.Expired => new ExpiredState(),
            ContractStatus.OnHold => new OnHoldState(),

            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }
}
