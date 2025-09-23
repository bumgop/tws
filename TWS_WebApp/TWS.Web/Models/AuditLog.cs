using System;

namespace TWS.Web.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? Username { get; set; }
        public string Action { get; set; } = string.Empty; // the action performed (e.g., "Create", "Update", "Delete")
        public string TableName { get; set; } = string.Empty; // the database table affected
        public string KeyValues { get; set; } = string.Empty; // primary key values of the affected record(s)
        public string? OldValues { get; set; } // JSON representation of the old values (for updates)
        public string? NewValues { get; set; } // JSON representation of the new values (for updates and creates)
        public string? Details { get; set; } // additional details about the action
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? CorrelationId { get; set; } // to trace related actions across requests
    }
}
