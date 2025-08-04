using System.Text.Json.Serialization;

namespace TicketingSystem.Models
{
    public enum Role
    {
        Employee,
        Admin
    }

    public class User
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public Role Role { get; set; }

        [JsonIgnore]
        public ICollection<Ticket> CreatedTickets { get; set; }
        public ICollection<Ticket> AssignedTickets { get; set; }
    }

}

