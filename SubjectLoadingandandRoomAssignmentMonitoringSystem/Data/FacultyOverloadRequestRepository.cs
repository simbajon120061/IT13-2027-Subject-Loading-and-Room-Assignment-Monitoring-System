using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class FacultyOverloadRequestRepository
    {
        private readonly DbConnectionFactory factory;

        public FacultyOverloadRequestRepository(DbConnectionFactory connectionFactory)
        {
            this.factory = connectionFactory;
            this.factory.EnsureSchema();
        }

        public int Create(FacultyOverloadRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");
            if (request.FacultyId <= 0 || request.SubjectId <= 0) throw new ArgumentException("Select a valid faculty account and subject.");
            if (request.RequestedUnits <= 0 || string.IsNullOrWhiteSpace(request.Reason)) throw new ArgumentException("Units and a justification are required.");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO FacultyOverloadRequests
                (FacultyId,SubjectId,RequestedUnits,CurrentUnits,MaximumUnits,Reason)
                VALUES (@faculty,@subject,@units,@current,@maximum,@reason)", connection))
            {
                command.Parameters.AddWithValue("@faculty", request.FacultyId);
                command.Parameters.AddWithValue("@subject", request.SubjectId);
                command.Parameters.AddWithValue("@units", request.RequestedUnits);
                command.Parameters.AddWithValue("@current", request.CurrentUnits);
                command.Parameters.AddWithValue("@maximum", request.MaximumUnits);
                command.Parameters.AddWithValue("@reason", request.Reason.Trim());
                connection.Open(); command.ExecuteNonQuery();
                return checked((int)command.LastInsertedId);
            }
        }

        public List<FacultyOverloadRequest> GetForFaculty(int facultyId) { return Query("WHERE r.FacultyId=@faculty", facultyId); }
        public List<FacultyOverloadRequest> GetAll() { return Query("", null); }

        public void SetStatus(int requestId, string status)
        {
            if (status != "Approved" && status != "Rejected") throw new ArgumentException("Invalid overload request status.");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("UPDATE FacultyOverloadRequests SET Status=@status, ReviewedAt=CURRENT_TIMESTAMP WHERE RequestId=@id AND Status='Pending'", connection))
            {
                command.Parameters.AddWithValue("@status", status); command.Parameters.AddWithValue("@id", requestId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("This overload request has already been reviewed.");
            }
        }

        private List<FacultyOverloadRequest> Query(string filter, int? facultyId)
        {
            string sql = @"SELECT r.RequestId,r.FacultyId,r.SubjectId,
                TRIM(CONCAT_WS(' ', u.first_name, NULLIF(u.middle_name, ''), u.last_name)),s.Code,s.Title,r.RequestedUnits,
                r.CurrentUnits,r.MaximumUnits,r.Reason,r.Status,r.SubmittedAt
                FROM FacultyOverloadRequests r
                INNER JOIN Users u ON u.UserId=r.FacultyId
                INNER JOIN Subjects s ON s.SubjectId=r.SubjectId " + filter + " ORDER BY r.SubmittedAt DESC";
            var list = new List<FacultyOverloadRequest>();
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                if (facultyId.HasValue) command.Parameters.AddWithValue("@faculty", facultyId.Value);
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) list.Add(new FacultyOverloadRequest
                    {
                        RequestId = reader.GetInt32(0), FacultyId = reader.GetInt32(1), SubjectId = reader.GetInt32(2),
                        FacultyName = reader.GetString(3), SubjectCode = reader.GetString(4), SubjectTitle = reader.GetString(5),
                        RequestedUnits = reader.GetInt32(6), CurrentUnits = reader.GetInt32(7), MaximumUnits = reader.GetInt32(8),
                        Reason = reader.GetString(9), Status = reader.GetString(10), SubmittedAt = reader.GetDateTime(11)
                    });
            }
            return list;
        }
    }
}
