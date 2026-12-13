using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class SubjectOfferingRepository
    {
        private readonly DbConnectionFactory factory;
        public SubjectOfferingRepository(DbConnectionFactory factory) { this.factory = factory; EnsureTable(); }

        public List<SubjectOffering> GetAll()
        {
            const string sql = @"SELECT o.SubjectOfferingId,o.SubjectId,o.AcademicTermId,o.ProgramId,o.YearLevel,o.Sections,o.Status,
 s.Code,s.Title,s.Units,t.Name,p.Code,p.Name FROM dbo.SubjectOfferings o
 INNER JOIN dbo.Subjects s ON s.SubjectId=o.SubjectId INNER JOIN dbo.AcademicTerms t ON t.AcademicTermId=o.AcademicTermId
 INNER JOIN dbo.Programs p ON p.ProgramId=o.ProgramId ORDER BY t.StartDate DESC,p.Code,o.YearLevel,s.Code";
            var items = new List<SubjectOffering>();
            using (var connection=factory.CreateConnection()) using(var command=new SqlCommand(sql,connection))
            { connection.Open(); using(var reader=command.ExecuteReader()) while(reader.Read()) items.Add(Map(reader)); }
            return items;
        }

        public void Save(SubjectOffering offering)
        {
            if (offering == null || offering.SubjectId <= 0 || offering.AcademicTermId <= 0 || offering.ProgramId <= 0 || string.IsNullOrWhiteSpace(offering.YearLevel))
                throw new ArgumentException("Subject, academic term, program, and year level are required.");
            string sql = offering.SubjectOfferingId == 0
                ? "INSERT dbo.SubjectOfferings(SubjectId,AcademicTermId,ProgramId,YearLevel,Sections,Status) VALUES(@subject,@term,@program,@year,@sections,@status)"
                : "UPDATE dbo.SubjectOfferings SET SubjectId=@subject,AcademicTermId=@term,ProgramId=@program,YearLevel=@year,Sections=@sections,Status=@status WHERE SubjectOfferingId=@id";
            using(var connection=factory.CreateConnection()) using(var command=new SqlCommand(sql,connection))
            { AddParameters(command,offering); if(offering.SubjectOfferingId != 0) command.Parameters.AddWithValue("@id",offering.SubjectOfferingId); connection.Open(); command.ExecuteNonQuery(); }
        }

        public void Delete(int id)
        { using(var connection=factory.CreateConnection()) using(var command=new SqlCommand("DELETE dbo.SubjectOfferings WHERE SubjectOfferingId=@id",connection)) { command.Parameters.AddWithValue("@id",id); connection.Open(); command.ExecuteNonQuery(); } }

        private void EnsureTable()
        {
            new SubjectRepository(factory);
            new AcademicProgramRepository(factory);
            using(var connection=factory.CreateConnection()) using(var command=new SqlCommand(@"IF OBJECT_ID('dbo.SubjectOfferings','U') IS NULL
 CREATE TABLE dbo.SubjectOfferings(SubjectOfferingId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,SubjectId INT NOT NULL,AcademicTermId INT NOT NULL,ProgramId INT NOT NULL,YearLevel NVARCHAR(30) NOT NULL,Sections NVARCHAR(400) NOT NULL DEFAULT '',Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
 CONSTRAINT FK_SubjectOfferings_Subjects FOREIGN KEY(SubjectId) REFERENCES dbo.Subjects(SubjectId), CONSTRAINT FK_SubjectOfferings_Terms FOREIGN KEY(AcademicTermId) REFERENCES dbo.AcademicTerms(AcademicTermId), CONSTRAINT FK_SubjectOfferings_Programs FOREIGN KEY(ProgramId) REFERENCES dbo.Programs(ProgramId))",connection)) { connection.Open(); command.ExecuteNonQuery(); }
        }

        private static void AddParameters(SqlCommand command, SubjectOffering item)
        { command.Parameters.AddWithValue("@subject",item.SubjectId);command.Parameters.AddWithValue("@term",item.AcademicTermId);command.Parameters.AddWithValue("@program",item.ProgramId);command.Parameters.AddWithValue("@year",item.YearLevel.Trim());command.Parameters.AddWithValue("@sections",item.Sections??"");command.Parameters.AddWithValue("@status",item.Status??"Active"); }
        private static SubjectOffering Map(SqlDataReader r) { return new SubjectOffering { SubjectOfferingId=r.GetInt32(0),SubjectId=r.GetInt32(1),AcademicTermId=r.GetInt32(2),ProgramId=r.GetInt32(3),YearLevel=r.GetString(4),Sections=r.GetString(5),Status=r.GetString(6),SubjectCode=r.GetString(7),SubjectTitle=r.GetString(8),Units=r.GetInt32(9),TermName=r.GetString(10),ProgramCode=r.GetString(11),ProgramName=r.GetString(12) }; }
    }
}
