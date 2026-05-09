using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.States
{
    public class ActiveState : IContractState
    {
        public void Activate(Contract contract)
            => throw new InvalidOperationException("Contract is already Active.");

        public void Expire(Contract contract)
            => contract.Status = ContractStatus.Expired;

        public void PutOnHold(Contract contract)
            => contract.Status = ContractStatus.OnHold;

        public void SetDraft(Contract contract)
            => throw new InvalidOperationException("Active contract cannot return to Draft.");

        public string GetAllowedTransitions()
            => "Expire, Put On Hold";
    }
}