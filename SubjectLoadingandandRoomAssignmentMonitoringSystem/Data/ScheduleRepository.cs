using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class ScheduleRepository
    {
        private readonly DbConnectionFactory factory;

        public ScheduleRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            new SubjectRepository(factory);
            EnsureTable();
        }

        public List<Schedule> Search(string keyword, int? facultyId, string selection, string room, string status)
        {
            const string sql = @"
                SELECT s.ScheduleId, s.SubjectId, sub.Code AS SubjectCode, sub.Title AS SubjectTitle,
                       s.FacultyId, u.FullName AS FacultyName, s.Section, s.Days,
                       s.StartTime, s.EndTime, s.Room, s.Status
                FROM Schedules s
                INNER JOIN Subjects sub ON sub.SubjectId = s.SubjectId
                INNER JOIN Users u ON u.UserId = s.FacultyId
                WHERE (@keyword = '' OR sub.Code LIKE @likeKeyword OR sub.Title LIKE @likeKeyword
                       OR s.Section LIKE @likeKeyword OR u.FullName LIKE @likeKeyword)
                  AND (@facultyId = 0 OR s.FacultyId = @facultyId)
                  AND (@selection = '' OR s.Section = @selection)
                  AND (@room = '' OR s.Room = @room)
                  AND (@status = '' OR s.Status = @status)
                ORDER BY sub.Code, s.Section, s.StartTime";

            var list = new List<Schedule>();
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@keyword", keyword ?? "");
                cmd.Parameters.AddWithValue("@likeKeyword", "%" + (keyword ?? "") + "%");
                cmd.Parameters.AddWithValue("@facultyId", facultyId ?? 0);
                cmd.Parameters.AddWithValue("@selection", selection ?? "");
                cmd.Parameters.AddWithValue("@room", room ?? "");
                cmd.Parameters.AddWithValue("@status", status ?? "");
                con.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read()) list.Add(Map(reader));
            }
            return list;
        }

        public List<Schedule> GetAll()
        {
            return Search("", null, "", "", "");
        }

        public List<Schedule> FindConflicts(Schedule candidate, int excludedId = 0)
        {
            return GetAll().Where(existing => existing.ScheduleId != excludedId &&
                candidate.Overlaps(existing) &&
                (string.Equals(candidate.Room, existing.Room, StringComparison.OrdinalIgnoreCase) ||
                 candidate.FacultyId == existing.FacultyId ||
                 string.Equals(candidate.Section, existing.Section, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        public int Add(Schedule schedule)
        {
            List<Schedule> conflicts = FindConflicts(schedule);
            schedule.Status = conflicts.Count == 0 ? "Draft" : "Conflict";
            const string sql = @"INSERT INTO Schedules
                (SubjectId, FacultyId, Section, Days, StartTime, EndTime, Room, Status)
                OUTPUT INSERTED.ScheduleId
                VALUES (@subject, @faculty, @section, @days, @start, @end, @room, @status)";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, schedule);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void SetStatus(int scheduleId, string status)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE Schedules SET Status = @status WHERE ScheduleId = @id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", scheduleId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int RecheckConflicts()
        {
            List<Schedule> schedules = GetAll();
            int conflicts = 0;
            foreach (Schedule schedule in schedules)
            {
                bool hasConflict = FindConflicts(schedule, schedule.ScheduleId).Count > 0;
                string status = hasConflict ? "Conflict" :
                    (schedule.StatusText == "Published" ? "Published" : "Draft");
                if (hasConflict) conflicts++;
                SetStatus(schedule.ScheduleId, status);
            }
            return conflicts;
        }

        public void Delete(int scheduleId)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Schedules WHERE ScheduleId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", scheduleId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            const string sql = @"IF OBJECT_ID('dbo.Schedules', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Schedules
                    (
                        ScheduleId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        SubjectId INT NOT NULL,
                        FacultyId INT NOT NULL,
                        Section NVARCHAR(50) NOT NULL,
                        Days NVARCHAR(100) NOT NULL,
                        StartTime TIME NOT NULL,
                        EndTime TIME NOT NULL,
                        Room NVARCHAR(50) NOT NULL,
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Draft'
                    )
                END";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParameters(SqlCommand cmd, Schedule schedule)
        {
            cmd.Parameters.AddWithValue("@subject", schedule.SubjectId);
            cmd.Parameters.AddWithValue("@faculty", schedule.FacultyId);
            cmd.Parameters.AddWithValue("@section", schedule.Section);
            cmd.Parameters.AddWithValue("@days", schedule.Days);
            cmd.Parameters.AddWithValue("@start", schedule.StartTime);
            cmd.Parameters.AddWithValue("@end", schedule.EndTime);
            cmd.Parameters.AddWithValue("@room", schedule.Room);
            cmd.Parameters.AddWithValue("@status", schedule.Status);
        }

        private static Schedule Map(SqlDataReader reader)
        {
            return new Schedule
            {
                ScheduleId = (int)reader["ScheduleId"],
                SubjectId = (int)reader["SubjectId"],
                SubjectCode = Convert.ToString(reader["SubjectCode"]),
                SubjectTitle = Convert.ToString(reader["SubjectTitle"]),
                FacultyId = (int)reader["FacultyId"],
                FacultyName = Convert.ToString(reader["FacultyName"]),
                Section = Convert.ToString(reader["Section"]),
                Days = Convert.ToString(reader["Days"]),
                StartTime = (TimeSpan)reader["StartTime"],
                EndTime = (TimeSpan)reader["EndTime"],
                Room = Convert.ToString(reader["Room"]),
                Status = Convert.ToString(reader["Status"])
            };
        }
    }
}
