namespace GlobalLogisticsManagementSystem.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal CostUSD { get; set; }     // The USD amount entered by the user
        public decimal CostZAR { get; set; }     // Calculated from the exchange rate
        public string Status { get; set; } = "Pending";

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

    }
}
