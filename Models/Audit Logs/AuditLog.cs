namespace LMSEAPSYSTEM.Models.Audit_Logs
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public string UserId { get; set; } // Employee/User who made the change
        public string Action { get; set; } // Create, Update, Delete
        public string EntityName { get; set; }
        public string EntityId { get; set; }
        public string OldValues { get; set; } // JSON
        public string NewValues { get; set; } // JSON
        public string IpAddress { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
