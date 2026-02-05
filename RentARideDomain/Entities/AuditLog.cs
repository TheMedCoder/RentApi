using System;

namespace RentARideDomain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // Insert, Update, Delete
        public string Changes { get; set; } = string.Empty; // JSON of changes
        public DateTime Timestamp { get; set; }
        public string? UserId { get; set; }
    }
}
