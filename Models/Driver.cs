namespace BlueLineTransit_FinalProject.Models
{
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Status { get; set; } = "available";
        public DateTime HiredDate { get; set; }
        public int CreatedBy { get; set; }
    }
}