using System;

namespace net.Models
{
    public class Session
    {
        public Guid Id { get; set; }
        public int AgentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
