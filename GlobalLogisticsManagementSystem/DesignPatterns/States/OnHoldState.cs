using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.States
{
    public class OnHoldState : IContractState
    {
        public void Activate(Contract contract)
        {
            contract.Status = ContractStatus.Active;
        }

        public void Expire(Contract contract)
        {
            contract.Status = ContractStatus.Expired;
        }

        public void PutOnHold(Contract contract)
        {
            throw new InvalidOperationException("Contract is already on hold.");
        }
        public void SetDraft(Contract contract)
            => contract.Status = ContractStatus.Draft;

        public string GetAllowedTransitions()
        {
            return "Active, Expired";
        }
    }
}