namespace GlobalLogisticsManagementSystem.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ContractStatus Status { get; set; } = ContractStatus.Draft;
        public string ServiceLevel { get; set; } = string.Empty;

        // Foreign key 
        public int ClientId { get; set; }

        // Navigation properties
        public Client? Client { get; set; }
        public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

        // For the PDF file upload
        public string? SignedAgreementPath { get; set; }
    }
}
