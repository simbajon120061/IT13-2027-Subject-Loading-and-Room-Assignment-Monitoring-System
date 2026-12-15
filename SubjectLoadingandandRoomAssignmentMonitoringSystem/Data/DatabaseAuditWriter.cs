using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class DatabaseAuditWriter : IAuditWriter
    {
        private readonly DbConnectionFactory factory;

        public DatabaseAuditWriter(DbConnectionFactory factory)
        {
            this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public void Write(int? actorId, string actor, string module, string details, string outcome)
        {
            new AuditLogRepository(factory).Write(actorId, actor, module, details, outcome);
        }
    }
}
