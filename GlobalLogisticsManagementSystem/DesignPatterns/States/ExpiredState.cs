using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.States
{
    public class ExpiredState : IContractState
    {
        // Expired contracts are terminal 
        public void Activate(Contract contract)
            => throw new InvalidOperationException("An Expired contract cannot be reactivated.");

        public void Expire(Contract contract)
            => throw new InvalidOperationException("Contract is already Expired.");

        public void PutOnHold(Contract contract)
            => throw new InvalidOperationException("An Expired contract cannot be put On Hold.");

        public void SetDraft(Contract contract)
            => throw new InvalidOperationException("Expired contract cannot return to Draft.");

        public string GetAllowedTransitions() => "None — contract is terminal";
    }

}
