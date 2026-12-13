using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Audit failures must not prevent sign-in or account recovery.</summary>
    public sealed class BestEffortAuditWriter : IAuditWriter
    {
        private readonly IAuditWriter inner;

        public BestEffortAuditWriter(IAuditWriter inner)
        {
            this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public void Write(int? actorId, string actor, string module, string details, string outcome)
        {
            try { inner.Write(actorId, actor, module, details, outcome); }
            catch { /* Preserve availability when the audit store is unavailable. */ }
        }
    }
}
