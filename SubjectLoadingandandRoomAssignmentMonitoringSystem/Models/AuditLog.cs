using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class AuditLog
    {
        public int AuditLogId { get; set; }
        public int? ActorUserId { get; set; }
        public string Actor { get; set; }
        public string Module { get; set; }
        public string Details { get; set; }
        public string Outcome { get; set; }
        public DateTime LoggedAt { get; set; }
    }
}
