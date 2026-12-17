using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class AcademicTermRepository
    {
        private readonly DbConnectionFactory factory;
        public AcademicTermRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            factory.EnsureSchema();
        }

        public List<AcademicTerm> GetAll()
        {
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                return ReadTerms(connection, null, false);
            }
        }

        public void Save(AcademicTerm term)
        {
            if (term == null || string.IsNullOrWhiteSpace(term.Name) || term.Name.Trim().Length > 80 || term.EndDate.Date <= term.StartDate.Date)
                throw new ArgumentException("Enter a term name of at most 80 characters and an end date after the start date.");
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    var terms = ReadTerms(connection, transaction, true);
                    var existing = terms.FirstOrDefault(t => t.AcademicTermId == term.AcademicTermId);
                    if (term.AcademicTermId > 0 && existing == null) throw new InvalidOperationException("The academic term no longer exists.");
                    string sql = term.AcademicTermId == 0
                        ? "INSERT INTO AcademicTerms (Name,StartDate,EndDate,IsCurrent) VALUES (@name,@start,@end,0)"
                        : "UPDATE AcademicTerms SET Name=@name,StartDate=@start,EndDate=@end WHERE AcademicTermId=@id";
                    int id;
                    using (var command = new MySqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@name", term.Name.Trim());
                        command.Parameters.AddWithValue("@start", term.StartDate.Date);
                        command.Parameters.AddWithValue("@end", term.EndDate.Date);
                        command.Parameters.AddWithValue("@id", term.AcademicTermId);
                        command.ExecuteNonQuery();
                        id = term.AcademicTermId > 0 ? term.AcademicTermId : checked((int)command.LastInsertedId);
                    }
                    if (term.IsCurrent) SwitchCurrent(id, connection, transaction);
                    else if (existing != null && existing.IsCurrent) SaveCurrentSetting(term.Name.Trim(), connection, transaction);
                    transaction.Commit();
                    term.AcademicTermId = id;
                }
            }
        }

        public void SwitchCurrent(int termId)
        {
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    SwitchCurrent(termId, connection, transaction);
                    transaction.Commit();
                }
            }
        }

        private static void SwitchCurrent(int termId, MySqlConnection connection, MySqlTransaction transaction)
        {
            var terms = ReadTerms(connection, transaction, true);
            var target = terms.FirstOrDefault(t => t.AcademicTermId == termId);
            if (target == null) throw new InvalidOperationException("The academic term no longer exists.");
            var source = terms.FirstOrDefault(t => t.IsCurrent);
            int sourceId = source == null ? termId : source.AcademicTermId;
            // Older application versions left schedules without a term. Preserve their original assignments.
            Execute("UPDATE Schedules SET AcademicTermId=@source WHERE AcademicTermId IS NULL", connection, transaction, sourceId, termId);
            bool prepared;
            using (var command = new MySqlCommand("SELECT SchedulesInitialized OR EXISTS(SELECT 1 FROM Schedules WHERE AcademicTermId=@id) FROM AcademicTerms WHERE AcademicTermId=@id", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", termId);
                prepared = Convert.ToBoolean(command.ExecuteScalar());
            }
            if (!prepared && sourceId != termId)
            {
                Execute(@"INSERT INTO SubjectOfferings (SubjectId,TermSubjectCode,AcademicTermId,ProgramId,YearLevel,Sections,Status)
                    SELECT o.SubjectId,s.Code,@target,o.ProgramId,o.YearLevel,o.Sections,'Active' FROM SubjectOfferings o
                    INNER JOIN Subjects s ON s.SubjectId=o.SubjectId
                    WHERE o.AcademicTermId=@source AND o.Status NOT IN ('Cancelled','Inactive')
                    AND NOT EXISTS (SELECT 1 FROM SubjectOfferings n WHERE n.AcademicTermId=@target
                        AND n.SubjectId=o.SubjectId AND n.ProgramId=o.ProgramId AND n.YearLevel=o.YearLevel AND n.Sections=o.Sections)", connection, transaction, sourceId, termId);
                // An already scheduled term is historical data: reuse it without replacing assignments.
                Execute(@"INSERT INTO Schedules (SubjectId,FacultyId,AcademicTermId,Section,Days,StartTime,EndTime,Room,ExpectedEnrollment,Status)
                    SELECT s.SubjectId,NULL,@target,s.Section,s.Days,s.StartTime,s.EndTime,s.Room,s.ExpectedEnrollment,'Draft'
                    FROM Schedules s WHERE s.AcademicTermId=@source AND s.Status <> 'Cancelled'
                    AND NOT EXISTS (SELECT 1 FROM Schedules n WHERE n.AcademicTermId=@target)", connection, transaction, sourceId, termId);
            }
            Execute("UPDATE AcademicTerms SET IsCurrent=(AcademicTermId=@target), SchedulesInitialized=IF(AcademicTermId IN (@source,@target),1,SchedulesInitialized)", connection, transaction, sourceId, termId);
            SaveCurrentSetting(target.Name, connection, transaction);
        }

        private static void SaveCurrentSetting(string name, MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var command = new MySqlCommand("INSERT INTO ApplicationSettings (SettingKey,SettingValue) VALUES ('CurrentTerm',@name) ON DUPLICATE KEY UPDATE SettingValue=@name", connection, transaction))
            {
                command.Parameters.AddWithValue("@name", name);
                command.ExecuteNonQuery();
            }
        }

        private static void Execute(string sql, MySqlConnection connection, MySqlTransaction transaction, int source, int target)
        {
            using (var command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@source", source);
                command.Parameters.AddWithValue("@target", target);
                command.ExecuteNonQuery();
            }
        }

        private static List<AcademicTerm> ReadTerms(MySqlConnection connection, MySqlTransaction transaction, bool lockRows)
        {
            var terms = new List<AcademicTerm>();
            string sql = "SELECT AcademicTermId,Name,StartDate,EndDate,IsCurrent FROM AcademicTerms ORDER BY AcademicTermId" + (lockRows ? " FOR UPDATE" : "");
            using (var command = new MySqlCommand(sql, connection, transaction))
            using (var reader = command.ExecuteReader())
                while (reader.Read()) terms.Add(new AcademicTerm { AcademicTermId = reader.GetInt32(0), Name = reader.GetString(1), StartDate = reader.GetDateTime(2), EndDate = reader.GetDateTime(3), IsCurrent = reader.GetBoolean(4) });
            return terms.OrderByDescending(t => t.StartDate).ToList();
        }
    }
}
