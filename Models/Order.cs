using SQLite;

namespace BlueLineTransit_FinalProject.Models
{
    public class Order
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string OrderId { get; set; } = string.Empty;

        public string ClientName { get; set; } = string.Empty;

        public string ClientPhone { get; set; } = string.Empty;

        public string ServiceType { get; set; } = "Pick Up";

        public string PickupAddress { get; set; } = string.Empty;

        public string DropoffBranch { get; set; } = string.Empty;

        public string Origin { get; set; } = string.Empty;

        public string Destination { get; set; } = string.Empty;

        public string CargoDescription { get; set; } = string.Empty;

        public double CargoWeight { get; set; }

        public DateTime ScheduledDate { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public decimal Amount { get; set; }

        public string Status { get; set; } = "Pending";

        public string AdditionalNotes { get; set; } = string.Empty;

        public string DriverName { get; set; } = string.Empty;

        public string VehicleName { get; set; } = string.Empty;
    }
}

