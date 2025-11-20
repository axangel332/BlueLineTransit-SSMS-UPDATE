using SQLite;

namespace BlueLineTransit_FinalProject.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty; // USR-001, USR-002, etc.

        [NotNull, Unique]
        public string Email { get; set; } = string.Empty;

        [NotNull]
        public string Password { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = "Staff"; // Staff, Dispatcher, Admin

        public string Status { get; set; } = "Active"; // Active, Archived

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

