namespace BlueLineTransit_FinalProject.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public int ClientId { get; set; }
        public int VehicleId { get; set; }
        public int DriverId { get; set; }
        public string TransactionCode { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int CreatedBy { get; set; }
    }
}