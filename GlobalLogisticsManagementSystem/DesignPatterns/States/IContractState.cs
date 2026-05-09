using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.States
{
    // Each concrete state must implement these methods.
    // The method either performs the transition or throws an exception explaining why it can't.
    public interface IContractState
    {
        void Activate(Contract contract);
        void Expire(Contract contract);
        void PutOnHold(Contract contract);
        void SetDraft(Contract contract);
        string GetAllowedTransitions();
    }

}