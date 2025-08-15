using System.Collections.Generic;

namespace AuditLogger
{
    public class AuditLogEntry
    {
        public string UserId { get; set; }
        public string Action { get; set; } // Create / Update / Delete / Login / etc
        public string TableName { get; set; }
        public string ItemId { get; set; }
        public Dictionary<string, Change> Changes { get; set; } = new Dictionary<string, Change>(); // JSON { field: { old: "x", new: "y" } }
        public string Origin { get; set; } // Optional: app name, ip, etc.
        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>(); // Optional: add any additional data
    }
}