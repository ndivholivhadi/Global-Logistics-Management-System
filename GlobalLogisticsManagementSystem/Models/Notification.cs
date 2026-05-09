namespace GlobalLogisticsManagementSystem.Models
{
     //Implementing the observer pattern
    public class Notification
    {
        public int Id { get; set; }

        // Who receives this notification
        public string RecipientUserId { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Optional link back to the related contract
        public int? ContractId { get; set; }
        public Contract? Contract { get; set; }
    }
}
