using SQLite;

namespace BlueLineTransit_FinalProject.Models
{
    public class Vehicle
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string VehicleId { get; set; } = string.Empty; // VH-001, VH-002, etc.

        [NotNull, Unique]
        public string PlateNumber { get; set; } = string.Empty;

        [NotNull]
        public string Model { get; set; } = string.Empty;

        [NotNull]
        public string Type { get; set; } = string.Empty; // Van, Truck, etc.

        public int Capacity { get; set; } // Capacity in kg

        public DateTime LastMaintenance { get; set; } = DateTime.Now;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Active"; // Active, Maintenance, Archived
    }
}

