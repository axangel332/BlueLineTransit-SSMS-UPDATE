using SQLite;

namespace BlueLineTransit_FinalProject.Models
{
    public class Driver
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string DriverId { get; set; } = string.Empty; // DRV-001, DRV-002, etc.

        [NotNull]
        public string Name { get; set; } = string.Empty;

        [NotNull, Unique]
        public string LicenseNumber { get; set; } = string.Empty;

        [NotNull]
        public string Phone { get; set; } = string.Empty;

        public string Status { get; set; } = "Active"; // Active, On Leave, Archived

        public DateTime HiredDate { get; set; } = DateTime.UtcNow;
    }
}

