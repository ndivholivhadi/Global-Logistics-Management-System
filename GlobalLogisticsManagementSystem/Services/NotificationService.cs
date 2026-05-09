using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace GlobalLogisticsManagementSystem.Services
{
    // Observer pattern, this service acts as the notification hub.
    // It creates Notification records in the DB so recipients see pop-ups on their next page load.
    public class NotificationService
    {
        private readonly INotificationRepository _notifications;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationService(
            INotificationRepository notifications,
            UserManager<ApplicationUser> userManager)
        {
            _notifications = notifications;
            _userManager = userManager;
        }

        // Notify the client that their contract status has changed.
        // Called when LogisticsManager transitions a contract status.
        public async Task NotifyClientOfStatusChangeAsync(
            Contract contract,
            ContractStatus newStatus)
        {
            var clientUser = (await _userManager.GetUsersInRoleAsync("Client"))
                .FirstOrDefault(u => u.ClientId == contract.ClientId);

            if (clientUser == null)
                return;

            var notification = new Notification
            {
                RecipientUserId = clientUser.Id,
                Message = $"Your contract #{contract.Id} status changed to \"{newStatus}\".",
                ContractId = contract.Id,
                CreatedAt = DateTime.UtcNow
            };

            await _notifications.AddAsync(notification);
        }

        // Notify all LogisticsManagers when a client uploads a signed agreement.
        public async Task NotifyAdminsOfSignedUploadAsync(
            Contract contract,
            string clientName)
        {
            var managers = await _userManager.GetUsersInRoleAsync("LogisticsManager");

            foreach (var manager in managers)
            {
                var notification = new Notification
                {
                    RecipientUserId = manager.Id,
                    Message = $"Client \"{clientName}\" uploaded a signed agreement for contract #{contract.Id}.",
                    ContractId = contract.Id,
                    CreatedAt = DateTime.UtcNow
                };

                await _notifications.AddAsync(notification);
            }
        }
    }
}