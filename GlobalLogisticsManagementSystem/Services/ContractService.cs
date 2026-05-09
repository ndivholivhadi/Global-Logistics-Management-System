using GlobalLogisticsManagementSystem.DesignPatterns.Events;
using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.DesignPatterns.States;
using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.Services
{
    public class ContractService
    {
        private readonly IContractRepository _repo;
        private readonly IEnumerable<IEventHandler<ContractExpiredEvent>> _expiredHandlers;
        private readonly NotificationService _notificationService;

        public ContractService(
            IContractRepository repo,
            IEnumerable<IEventHandler<ContractExpiredEvent>> expiredHandlers,
            NotificationService notificationService)
        {
            _repo = repo;
            _expiredHandlers = expiredHandlers;
            _notificationService = notificationService;
        }


        // State Pattern: transitions a contract to a new status using the appropriate state object.
        // Observer Pattern: after transition, notifies the client via NotificationService.
        public async Task TransitionStatusAsync(int contractId, ContractStatus newStatus)
        {
            var contract = await _repo.GetByIdAsync(contractId)
                ?? throw new KeyNotFoundException($"Contract {contractId} not found.");

            // State Pattern, get the correct state object for the current status
            var state = ContractStateFactory.GetState(contract.Status);

            switch (newStatus)
            {
                case ContractStatus.Active: state.Activate(contract); break;
                case ContractStatus.Expired: state.Expire(contract); break;
                case ContractStatus.OnHold: state.PutOnHold(contract); break;
                case ContractStatus.Draft: state.SetDraft(contract); break;
                default: throw new ArgumentException($"Unhandled target status: {newStatus}");
            }

            await _repo.UpdateAsync(contract);

            // Observer Pattern: notify the linked client that status changed
            await _notificationService.NotifyClientOfStatusChangeAsync(contract, newStatus);

            // Observer Pattern: if expired, fire all registered event handlers (e.g. logger)
            if (newStatus == ContractStatus.Expired)
            {
                var ev = new ContractExpiredEvent
                {
                    ContractId = contract.Id,
                    ClientName = contract.Client?.Name ?? "Unknown"
                };
                foreach (var handler in _expiredHandlers)
                    await handler.HandleAsync(ev);
            }
        }

        // Called when a client uploads their signed agreement.
        // Sets contract status to Draft (signed, awaiting admin activation) and
        // notifies all LogisticsManagers via the Observer pattern.
        public async Task RecordSignedUploadAsync(int contractId, string signedAgreementPath, string clientName)
        {
            var contract = await _repo.GetByIdAsync(contractId)
                ?? throw new KeyNotFoundException($"Contract {contractId} not found.");

            contract.SignedAgreementPath = signedAgreementPath;
            contract.Status = ContractStatus.Draft;

            await _repo.UpdateAsync(contract);

            // Observer Pattern notify admins that the client uploaded the signed agreement
            await _notificationService.NotifyAdminsOfSignedUploadAsync(contract, clientName);
        }

        // Called when a client submits a service request.
        // Uses State pattern to activate the contract if it is currently Draft.
        public async Task ActivateOnServiceRequestAsync(int contractId)
        {
            var contract = await _repo.GetByIdAsync(contractId)
                ?? throw new KeyNotFoundException($"Contract {contractId} not found.");

            // Only activate if currently Draft (signed but not yet active)
            if (contract.Status == ContractStatus.Draft)
            {
                var state = ContractStateFactory.GetState(contract.Status);
                state.Activate(contract);
                await _repo.UpdateAsync(contract);

                // Notify the client their contract is now active
                await _notificationService.NotifyClientOfStatusChangeAsync(contract, ContractStatus.Active);
            }
        }
        public bool CanApproveContract(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return false;

            return status.Equals("Pending", StringComparison.OrdinalIgnoreCase);
        }
    }
}
