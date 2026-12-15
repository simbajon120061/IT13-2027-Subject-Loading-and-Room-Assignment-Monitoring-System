using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using MySqlConnector;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class SubjectOfferingRepository
    {
        private readonly DbConnectionFactory factory;
        public SubjectOfferingRepository(DbConnectionFactory factory) { this.factory = factory; EnsureTable(); }

        public List<SubjectOffering> GetAll()
        {
            const string sql = @"SELECT o.SubjectOfferingId,o.SubjectId,o.AcademicTermId,o.ProgramId,o.YearLevel,o.Sections,o.Status,o.ClassCode,o.Days,o.StartTime,o.EndTime,o.Room,COALESCE(NULLIF(o.Units, 0), CAST(s.LectureHours + s.LabHours / 3 AS SIGNED)),
 s.Code,s.Title,CAST(s.LectureHours + s.LabHours / 3 AS SIGNED),t.Name,p.Code,p.Name FROM SubjectOfferings o
 INNER JOIN Subjects s ON s.SubjectId=o.SubjectId INNER JOIN AcademicTerms t ON t.AcademicTermId=o.AcademicTermId
 INNER JOIN Programs p ON p.ProgramId=o.ProgramId ORDER BY t.StartDate DESC,p.Code,o.YearLevel,s.Code";
            var items = new List<SubjectOffering>();
            using (var connection=factory.CreateConnection()) using(var command=new MySqlCommand(sql,connection))
            { connection.Open(); using(var reader=command.ExecuteReader()) while(reader.Read()) items.Add(Map(reader)); }
            return items;
        }

        public void Save(SubjectOffering offering)
        {
            if (offering == null || offering.SubjectId <= 0 || offering.AcademicTermId <= 0 || offering.ProgramId <= 0 || string.IsNullOrWhiteSpace(offering.YearLevel))
                throw new ArgumentException("Subject, academic term, program, and year level are required.");
            string sql = offering.SubjectOfferingId == 0
                ? "INSERT INTO SubjectOfferings (SubjectId,AcademicTermId,ProgramId,YearLevel,Sections,ClassCode,Days,StartTime,EndTime,Room,Units,Status) VALUES(@subject,@term,@program,@year,@sections,@classCode,@days,@startTime,@endTime,@room,@units,@status)"
                : "UPDATE SubjectOfferings SET SubjectId=@subject,AcademicTermId=@term,ProgramId=@program,YearLevel=@year,Sections=@sections,ClassCode=@classCode,Days=@days,StartTime=@startTime,EndTime=@endTime,Room=@room,Units=@units,Status=@status WHERE SubjectOfferingId=@id";
            using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand(sql,connection))
            { AddParameters(command,offering); if(offering.SubjectOfferingId != 0) command.Parameters.AddWithValue("@id",offering.SubjectOfferingId); connection.Open(); command.ExecuteNonQuery(); }
        }

        public void Delete(int id)
        { using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand("DELETE FROM SubjectOfferings WHERE SubjectOfferingId=@id",connection)) { command.Parameters.AddWithValue("@id",id); connection.Open(); command.ExecuteNonQuery(); } }

        public void Cancel(int id)
        { using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand("UPDATE SubjectOfferings SET Status='Cancelled' WHERE SubjectOfferingId=@id",connection)) { command.Parameters.AddWithValue("@id",id); connection.Open(); command.ExecuteNonQuery(); } }

        public void Publish(IEnumerable<int> ids)
        {
            UpdateSelection(ids, "UPDATE SubjectOfferings SET Status='Published' WHERE SubjectOfferingId IN ({0})", null);
        }

        public void SetStatus(int id, string status)
        {
            UpdateSelection(new[] { id }, "UPDATE SubjectOfferings SET Status=@status WHERE SubjectOfferingId IN ({0})", status);
        }

        public void ChangeTerm(IEnumerable<int> ids, int academicTermId)
        {
            List<int> selected = (ids ?? Enumerable.Empty<int>()).Distinct().ToList();
            if (selected.Count == 0 || academicTermId <= 0) return;
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("UPDATE SubjectOfferings SET AcademicTermId=@term WHERE SubjectOfferingId IN (" + string.Join(",", selected.Select((id, index) => "@id" + index)) + ")", connection))
            {
                command.Parameters.AddWithValue("@term", academicTermId);
                for (int index = 0; index < selected.Count; index++) command.Parameters.AddWithValue("@id" + index, selected[index]);
                connection.Open(); command.ExecuteNonQuery();
            }
        }

        private void UpdateSelection(IEnumerable<int> ids, string statement, string status)
        {
            List<int> selected = (ids ?? Enumerable.Empty<int>()).Distinct().ToList();
            if (selected.Count == 0) return;
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(string.Format(statement, string.Join(",", selected.Select((id, index) => "@id" + index))), connection))
            {
                if (status != null) command.Parameters.AddWithValue("@status", status);
                for (int index = 0; index < selected.Count; index++) command.Parameters.AddWithValue("@id" + index, selected[index]);
                connection.Open(); command.ExecuteNonQuery();
            }
        }

        public string GetNextClassCode()
        {
            const string sql = @"SELECT COALESCE(MAX(CAST(ClassCode AS UNSIGNED)), 0) + 1
                FROM SubjectOfferings WHERE ClassCode REGEXP '^[0-9]{4}$'";
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                int next = Convert.ToInt32(command.ExecuteScalar());
                if (next > 9999)
                    throw new InvalidOperationException("All four-digit class codes have been used.");
                return next.ToString("0000");
            }
        }

        private void EnsureTable()
        {
            factory.EnsureSchema();
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"ALTER TABLE SubjectOfferings
                ADD COLUMN IF NOT EXISTS ClassCode VARCHAR(60) NOT NULL DEFAULT '',
                ADD COLUMN IF NOT EXISTS Days VARCHAR(100) NOT NULL DEFAULT '',
                ADD COLUMN IF NOT EXISTS StartTime TIME NULL,
                ADD COLUMN IF NOT EXISTS EndTime TIME NULL,
                ADD COLUMN IF NOT EXISTS Room VARCHAR(100) NOT NULL DEFAULT '',
                ADD COLUMN IF NOT EXISTS Units INT NOT NULL DEFAULT 0", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static void AddParameters(MySqlCommand command, SubjectOffering item)
        { command.Parameters.AddWithValue("@subject",item.SubjectId);command.Parameters.AddWithValue("@term",item.AcademicTermId);command.Parameters.AddWithValue("@program",item.ProgramId);command.Parameters.AddWithValue("@year",item.YearLevel.Trim());command.Parameters.AddWithValue("@sections",item.Sections??"");command.Parameters.AddWithValue("@classCode",item.ClassCode??"");command.Parameters.AddWithValue("@days",item.Days??"");command.Parameters.AddWithValue("@startTime",item.StartTime.HasValue ? (object)item.StartTime.Value : DBNull.Value);command.Parameters.AddWithValue("@endTime",item.EndTime.HasValue ? (object)item.EndTime.Value : DBNull.Value);command.Parameters.AddWithValue("@room",item.Room??"");command.Parameters.AddWithValue("@units",item.Units);command.Parameters.AddWithValue("@status",item.Status??"Draft"); }
        private static SubjectOffering Map(MySqlDataReader r) { return new SubjectOffering { SubjectOfferingId=r.GetInt32(0),SubjectId=r.GetInt32(1),AcademicTermId=r.GetInt32(2),ProgramId=r.GetInt32(3),YearLevel=r.GetString(4),Sections=r.GetString(5),Status=r.GetString(6),ClassCode=r.GetString(7),Days=r.GetString(8),StartTime=r.IsDBNull(9) ? (TimeSpan?)null : r.GetTimeSpan(9),EndTime=r.IsDBNull(10) ? (TimeSpan?)null : r.GetTimeSpan(10),Room=r.GetString(11),Units=r.GetInt32(12),SubjectCode=r.GetString(13),SubjectTitle=r.GetString(14),TermName=r.GetString(16),ProgramCode=r.GetString(17),ProgramName=r.GetString(18) }; }
    }
}
