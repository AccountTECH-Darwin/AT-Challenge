using System;

namespace net.Models
{
    public class Agent
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
