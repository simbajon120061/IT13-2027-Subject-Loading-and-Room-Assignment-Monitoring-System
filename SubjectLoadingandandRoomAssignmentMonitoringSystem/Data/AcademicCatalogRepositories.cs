using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class AcademicProgramRepository
    {
        private readonly DbConnectionFactory factory;
        public AcademicProgramRepository(DbConnectionFactory factory) { this.factory = factory; EnsureTable(); }

        public List<AcademicProgram> GetByDepartment(int departmentId)
        {
            var items = new List<AcademicProgram>();
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("SELECT ProgramId, DepartmentId, Code, Name, IsActive FROM Programs WHERE DepartmentId=@departmentId ORDER BY Code", connection))
            {
                command.Parameters.AddWithValue("@departmentId", departmentId); connection.Open();
                using (var reader = command.ExecuteReader()) while (reader.Read()) items.Add(Map(reader));
            }
            return items;
        }

        public void Save(AcademicProgram program)
        {
            if (program == null || program.DepartmentId <= 0 || string.IsNullOrWhiteSpace(program.Code) || string.IsNullOrWhiteSpace(program.Name))
                throw new ArgumentException("Program code, name, and department are required.");
            string sql = program.ProgramId == 0
                ? "INSERT INTO Programs (DepartmentId,Code,Name,IsActive) VALUES (@departmentId,@code,@name,@active)"
                : "UPDATE Programs SET Code=@code,Name=@name,IsActive=@active WHERE ProgramId=@id";
            using (var connection = factory.CreateConnection()) using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@departmentId", program.DepartmentId); command.Parameters.AddWithValue("@code", program.Code.Trim().ToUpperInvariant());
                command.Parameters.AddWithValue("@name", program.Name.Trim()); command.Parameters.AddWithValue("@active", program.IsActive);
                if (program.ProgramId != 0) command.Parameters.AddWithValue("@id", program.ProgramId);
                connection.Open(); command.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }
        private static AcademicProgram Map(MySqlDataReader reader) { return new AcademicProgram { ProgramId=reader.GetInt32(0), DepartmentId=reader.GetInt32(1), Code=reader.GetString(2), Name=reader.GetString(3), IsActive=reader.GetBoolean(4) }; }
    }

    public sealed class AcademicTermRepository
    {
        private readonly DbConnectionFactory factory;
        public AcademicTermRepository(DbConnectionFactory factory) { this.factory = factory; EnsureTable(); }
        public List<AcademicTerm> GetAll()
        {
            var items = new List<AcademicTerm>();
            using (var connection = factory.CreateConnection()) using (var command = new MySqlCommand("SELECT AcademicTermId,Name,StartDate,EndDate,IsCurrent FROM AcademicTerms ORDER BY StartDate DESC", connection))
            { connection.Open(); using (var reader=command.ExecuteReader()) while(reader.Read()) items.Add(new AcademicTerm { AcademicTermId=reader.GetInt32(0),Name=reader.GetString(1),StartDate=reader.GetDateTime(2),EndDate=reader.GetDateTime(3),IsCurrent=reader.GetBoolean(4) }); }
            return items;
        }
        public void Save(AcademicTerm term)
        {
            if (term == null || string.IsNullOrWhiteSpace(term.Name) || term.EndDate.Date <= term.StartDate.Date) throw new ArgumentException("A term name and valid date range are required.");
            using (var connection=factory.CreateConnection()) { connection.Open(); using (var transaction=connection.BeginTransaction())
            { using (var clear=new MySqlCommand("UPDATE AcademicTerms SET IsCurrent=0 WHERE IsCurrent=1",connection,transaction)) clear.ExecuteNonQuery();
              string sql=term.AcademicTermId==0 ? "INSERT INTO AcademicTerms (Name,StartDate,EndDate,IsCurrent) VALUES(@name,@start,@end,1)" : "UPDATE AcademicTerms SET Name=@name,StartDate=@start,EndDate=@end,IsCurrent=1 WHERE AcademicTermId=@id";
              using(var command=new MySqlCommand(sql,connection,transaction)) { command.Parameters.AddWithValue("@name",term.Name.Trim());command.Parameters.AddWithValue("@start",term.StartDate.Date);command.Parameters.AddWithValue("@end",term.EndDate.Date);if(term.AcademicTermId!=0) command.Parameters.AddWithValue("@id",term.AcademicTermId); command.ExecuteNonQuery(); }
              transaction.Commit(); } }
        }
        private void EnsureTable()
        {
            factory.EnsureSchema();
        }
    }
}
