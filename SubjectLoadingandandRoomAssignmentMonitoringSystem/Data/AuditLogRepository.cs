using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class AuditLogRepository
    {
        private readonly DbConnectionFactory factory;
        public AuditLogRepository(DbConnectionFactory factory) { this.factory=factory; EnsureTable(); }
        public void Write(int? actorId, string actor, string module, string details, string outcome)
        {
            using(var connection=factory.CreateConnection()) using(var command=new SqlCommand("INSERT dbo.AuditLogs(ActorUserId,Actor,Module,Details,Outcome) VALUES(@id,@actor,@module,@details,@outcome)",connection))
            { command.Parameters.AddWithValue("@id",(object)actorId??DBNull.Value); command.Parameters.AddWithValue("@actor",actor??"System");command.Parameters.AddWithValue("@module",module??"");command.Parameters.AddWithValue("@details",details??"");command.Parameters.AddWithValue("@outcome",outcome??"Success");connection.Open();command.ExecuteNonQuery(); }
        }
        public List<AuditLog> GetAll()
        { var rows=new List<AuditLog>(); using(var connection=factory.CreateConnection())using(var command=new SqlCommand("SELECT AuditLogId,ActorUserId,Actor,Module,Details,Outcome,LoggedAt FROM dbo.AuditLogs ORDER BY LoggedAt DESC",connection)){connection.Open();using(var r=command.ExecuteReader())while(r.Read())rows.Add(new AuditLog{AuditLogId=r.GetInt32(0),ActorUserId=r.IsDBNull(1)?(int?)null:r.GetInt32(1),Actor=r.GetString(2),Module=r.GetString(3),Details=r.GetString(4),Outcome=r.GetString(5),LoggedAt=r.GetDateTime(6)});}return rows; }
        private void EnsureTable(){using(var connection=factory.CreateConnection())using(var command=new SqlCommand(@"IF OBJECT_ID('dbo.AuditLogs','U') IS NULL CREATE TABLE dbo.AuditLogs (AuditLogId INT IDENTITY(1,1) PRIMARY KEY,ActorUserId INT NULL,Actor NVARCHAR(150) NOT NULL,Module NVARCHAR(80) NOT NULL,Details NVARCHAR(1000) NOT NULL,Outcome NVARCHAR(30) NOT NULL,LoggedAt DATETIME NOT NULL DEFAULT GETDATE())",connection)){connection.Open();command.ExecuteNonQuery();}}
    }
}
