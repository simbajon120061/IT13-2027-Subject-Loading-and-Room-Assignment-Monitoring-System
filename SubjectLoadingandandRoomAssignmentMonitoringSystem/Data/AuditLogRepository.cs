using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class AuditLogRepository
    {
        private readonly DbConnectionFactory factory;
        public AuditLogRepository(DbConnectionFactory factory) { this.factory=factory; EnsureTable(); }
        public void Write(int? actorId, string actor, string module, string details, string outcome)
        {
            using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand("INSERT INTO AuditLogs (ActorUserId,Actor,Module,Details,Outcome) VALUES(@id,@actor,@module,@details,@outcome)",connection))
            { command.Parameters.AddWithValue("@id",(object)actorId??DBNull.Value); command.Parameters.AddWithValue("@actor",actor??"System");command.Parameters.AddWithValue("@module",module??"");command.Parameters.AddWithValue("@details",details??"");command.Parameters.AddWithValue("@outcome",outcome??"Success");connection.Open();command.ExecuteNonQuery(); }
        }
        public List<AuditLog> GetAll()
        { var rows=new List<AuditLog>(); using(var connection=factory.CreateConnection())using(var command=new MySqlCommand("SELECT AuditLogId,ActorUserId,Actor,Module,Details,Outcome,LoggedAt FROM AuditLogs ORDER BY LoggedAt DESC",connection)){connection.Open();using(var r=command.ExecuteReader())while(r.Read())rows.Add(new AuditLog{AuditLogId=r.GetInt32(0),ActorUserId=r.IsDBNull(1)?(int?)null:r.GetInt32(1),Actor=r.GetString(2),Module=r.GetString(3),Details=r.GetString(4),Outcome=r.GetString(5),LoggedAt=r.GetDateTime(6)});}return rows; }
        private void EnsureTable(){
            factory.EnsureSchema();
        }
    }
}
