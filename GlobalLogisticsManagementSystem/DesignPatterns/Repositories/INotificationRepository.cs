using GlobalLogisticsManagementSystem.Models;

namespace GlobalLogisticsManagementSystem.DesignPatterns.Repositories
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetUnreadForUserAsync(string userId);
        Task<IEnumerable<Notification>> GetAllForUserAsync(string userId);
        Task AddAsync(Notification notification);
        Task MarkReadAsync(int id);
        Task MarkAllReadForUserAsync(string userId);
    }

}