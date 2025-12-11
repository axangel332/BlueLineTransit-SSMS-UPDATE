
namespace BlueLineTransit_FinalProject.Models
{

    public class DriverPerformance
    {
        public string DriverId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int CompletedOrders { get; set; }
        public double CompletionRate { get; set; }
    }

}