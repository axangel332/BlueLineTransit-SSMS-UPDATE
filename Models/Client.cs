namespace BlueLineTransit_FinalProject.Models
{
    public class Client
    {
        public int ClientId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public int CreatedBy { get; set; }
    }
}