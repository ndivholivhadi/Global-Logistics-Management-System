using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.States
{
    public class DraftState : IContractState
    {
        // A Draft can be Activated
        public void Activate(Contract contract)
            => contract.Status = ContractStatus.Active;

        // A Draft cannot be Expired directly 
        public void Expire(Contract contract)
            => throw new InvalidOperationException("A Draft contract cannot be expired directly. Activate it first.");
        public void SetDraft(Contract contract)
            => throw new InvalidOperationException("Contract is already Draft.");

        public void PutOnHold(Contract contract)
            => contract.Status = ContractStatus.OnHold;

        public string GetAllowedTransitions() => "Activate, Put On Hold";
    }
}

