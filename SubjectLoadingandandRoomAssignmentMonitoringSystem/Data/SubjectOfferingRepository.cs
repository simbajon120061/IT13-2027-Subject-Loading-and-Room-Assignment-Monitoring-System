using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class SubjectOfferingRepository
    {
        private readonly DbConnectionFactory factory;
        public SubjectOfferingRepository(DbConnectionFactory factory) { this.factory = factory; EnsureTable(); }

        public List<SubjectOffering> GetAll()
        {
            return GetForTerm(null);
        }

        public List<SubjectOffering> GetForTerm(int? termId)
        {
            const string sql = @"SELECT o.SubjectOfferingId,o.SubjectId,o.AcademicTermId,o.ProgramId,o.YearLevel,o.Sections,o.Status,
 s.Code,s.Title,CAST(s.LectureHours + s.LabHours / 3 AS SIGNED),t.Name,p.Code,p.Name FROM SubjectOfferings o
 INNER JOIN Subjects s ON s.SubjectId=o.SubjectId INNER JOIN AcademicTerms t ON t.AcademicTermId=o.AcademicTermId
 INNER JOIN Programs p ON p.ProgramId=o.ProgramId
 WHERE o.AcademicTermId=COALESCE(@termId,(SELECT AcademicTermId FROM AcademicTerms WHERE IsCurrent=1 LIMIT 1))
 ORDER BY t.StartDate DESC,p.Code,o.YearLevel,s.Code";
            var items = new List<SubjectOffering>();
            using (var connection=factory.CreateConnection()) using(var command=new MySqlCommand(sql,connection))
            { command.Parameters.AddWithValue("@termId", (object)termId ?? DBNull.Value); connection.Open(); using(var reader=command.ExecuteReader()) while(reader.Read()) items.Add(Map(reader)); }
            return items;
        }

        public void Save(SubjectOffering offering)
        {
            if (offering == null || offering.SubjectId <= 0 || offering.AcademicTermId <= 0 || offering.ProgramId <= 0 || string.IsNullOrWhiteSpace(offering.YearLevel))
                throw new ArgumentException("Subject, academic term, program, and year level are required.");
            string sql = offering.SubjectOfferingId == 0
                ? "INSERT INTO SubjectOfferings (SubjectId,AcademicTermId,ProgramId,YearLevel,Sections,Status) VALUES(@subject,@term,@program,@year,@sections,@status)"
                : "UPDATE SubjectOfferings SET SubjectId=@subject,AcademicTermId=@term,ProgramId=@program,YearLevel=@year,Sections=@sections,Status=@status WHERE SubjectOfferingId=@id";
            using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand(sql,connection))
            { AddParameters(command,offering); if(offering.SubjectOfferingId != 0) command.Parameters.AddWithValue("@id",offering.SubjectOfferingId); connection.Open(); command.ExecuteNonQuery(); }
        }

        public void Delete(int id)
        { using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand("DELETE FROM SubjectOfferings WHERE SubjectOfferingId=@id",connection)) { command.Parameters.AddWithValue("@id",id); connection.Open(); command.ExecuteNonQuery(); } }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }

        private static void AddParameters(MySqlCommand command, SubjectOffering item)
        { command.Parameters.AddWithValue("@subject",item.SubjectId);command.Parameters.AddWithValue("@term",item.AcademicTermId);command.Parameters.AddWithValue("@program",item.ProgramId);command.Parameters.AddWithValue("@year",item.YearLevel.Trim());command.Parameters.AddWithValue("@sections",item.Sections??"");command.Parameters.AddWithValue("@status",item.Status??"Active"); }
        private static SubjectOffering Map(MySqlDataReader r) { return new SubjectOffering { SubjectOfferingId=r.GetInt32(0),SubjectId=r.GetInt32(1),AcademicTermId=r.GetInt32(2),ProgramId=r.GetInt32(3),YearLevel=r.GetString(4),Sections=r.GetString(5),Status=r.GetString(6),SubjectCode=r.GetString(7),SubjectTitle=r.GetString(8),Units=Convert.ToInt32(r.GetValue(9)),TermName=r.GetString(10),ProgramCode=r.GetString(11),ProgramName=r.GetString(12) }; }
    }
}
