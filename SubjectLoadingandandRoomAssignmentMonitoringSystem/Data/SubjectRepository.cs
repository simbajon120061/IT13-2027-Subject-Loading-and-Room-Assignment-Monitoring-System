using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class SubjectRepository
    {
        private readonly DbConnectionFactory factory;

        public SubjectRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            EnsureTable();
        }

        public List<Subject> Search(string keyword, string department, string yearLevel, string status)
        {
            var subjects = new List<Subject>();
            const string sql = @"
                SELECT s.SubjectId, s.Code, s.Title, s.Units, s.LectureHours, s.LabHours,
                       s.DepartmentId, d.Name AS DepartmentName, s.YearLevel, s.PrerequisiteId,
                       p.Code AS PrerequisiteCode, s.RequiresLab, s.ActiveThisTerm, s.Status
                FROM Subjects s
                LEFT JOIN Departments d ON d.DepartmentId = s.DepartmentId
                LEFT JOIN Subjects p ON p.SubjectId = s.PrerequisiteId
                WHERE (@keyword = '' OR s.Code LIKE @likeKeyword OR s.Title LIKE @likeKeyword)
                  AND (@department = '' OR d.Name = @department)
                  AND (@yearLevel = '' OR s.YearLevel = @yearLevel)
                  AND (@status = '' OR s.Status = @status)
                ORDER BY s.Code";

            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@keyword", keyword ?? "");
                cmd.Parameters.AddWithValue("@likeKeyword", "%" + (keyword ?? "") + "%");
                cmd.Parameters.AddWithValue("@department", department ?? "");
                cmd.Parameters.AddWithValue("@yearLevel", yearLevel ?? "");
                cmd.Parameters.AddWithValue("@status", status ?? "");
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) subjects.Add(Map(reader));
                }
            }
            return subjects;
        }

        public int Add(Subject subject)
        {
            const string sql = @"INSERT INTO Subjects
                (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel,
                 PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
                OUTPUT INSERTED.SubjectId
                VALUES (@code, @title, @units, @lecture, @lab, @department, @year,
                        @prerequisite, @requiresLab, @active, @status)";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, subject);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Subject subject)
        {
            const string sql = @"UPDATE Subjects SET Code = @code, Title = @title,
                Units = @units, LectureHours = @lecture, LabHours = @lab,
                DepartmentId = @department, YearLevel = @year, PrerequisiteId = @prerequisite,
                RequiresLab = @requiresLab, ActiveThisTerm = @active, Status = @status
                WHERE SubjectId = @id";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, subject);
                cmd.Parameters.AddWithValue("@id", subject.SubjectId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int subjectId)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Subjects WHERE SubjectId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", subjectId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetStatus(int subjectId, string status)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE Subjects SET Status = @status WHERE SubjectId = @id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", subjectId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            string sql = @"IF OBJECT_ID('dbo.Subjects', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Subjects
                    (
                        SubjectId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Code NVARCHAR(30) NOT NULL UNIQUE,
                        Title NVARCHAR(150) NOT NULL,
                        Units INT NOT NULL DEFAULT 0,
                        LectureHours DECIMAL(5,2) NOT NULL DEFAULT 0,
                        LabHours DECIMAL(5,2) NOT NULL DEFAULT 0,
                        DepartmentId INT NULL,
                        YearLevel NVARCHAR(30) NULL,
                        PrerequisiteId INT NULL,
                        RequiresLab BIT NOT NULL DEFAULT 0,
                        ActiveThisTerm BIT NOT NULL DEFAULT 1,
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Active'
                    )
                END";
            sql += @"
                IF COL_LENGTH('dbo.Subjects', 'LectureHours') IS NULL
                    ALTER TABLE dbo.Subjects ADD LectureHours DECIMAL(5,2) NOT NULL CONSTRAINT DF_Subjects_LectureHours DEFAULT 0;
                IF COL_LENGTH('dbo.Subjects', 'LabHours') IS NULL
                    ALTER TABLE dbo.Subjects ADD LabHours DECIMAL(5,2) NOT NULL CONSTRAINT DF_Subjects_LabHours DEFAULT 0;
                IF COL_LENGTH('dbo.Subjects', 'YearLevel') IS NULL
                    ALTER TABLE dbo.Subjects ADD YearLevel NVARCHAR(30) NULL;
                IF COL_LENGTH('dbo.Subjects', 'PrerequisiteId') IS NULL
                    ALTER TABLE dbo.Subjects ADD PrerequisiteId INT NULL;
                IF COL_LENGTH('dbo.Subjects', 'RequiresLab') IS NULL
                    ALTER TABLE dbo.Subjects ADD RequiresLab BIT NOT NULL CONSTRAINT DF_Subjects_RequiresLab DEFAULT 0;
                IF COL_LENGTH('dbo.Subjects', 'ActiveThisTerm') IS NULL
                    ALTER TABLE dbo.Subjects ADD ActiveThisTerm BIT NOT NULL CONSTRAINT DF_Subjects_ActiveThisTerm DEFAULT 1;
                IF COL_LENGTH('dbo.Subjects', 'Status') IS NULL
                    ALTER TABLE dbo.Subjects ADD Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Subjects_Status DEFAULT 'Active';";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParameters(SqlCommand cmd, Subject subject)
        {
            cmd.Parameters.AddWithValue("@code", subject.Code);
            cmd.Parameters.AddWithValue("@title", subject.Title);
            cmd.Parameters.AddWithValue("@units", subject.Units);
            cmd.Parameters.AddWithValue("@lecture", subject.LectureHours);
            cmd.Parameters.AddWithValue("@lab", subject.LabHours);
            cmd.Parameters.AddWithValue("@department", (object)subject.DepartmentId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@year", (object)subject.YearLevel ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@prerequisite", (object)subject.PrerequisiteId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@requiresLab", subject.RequiresLab);
            cmd.Parameters.AddWithValue("@active", subject.ActiveThisTerm);
            cmd.Parameters.AddWithValue("@status", subject.Status ?? "Active");
        }

        private static Subject Map(IDataRecord reader)
        {
            return new Subject
            {
                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                Code = Convert.ToString(reader["Code"]),
                Title = Convert.ToString(reader["Title"]),
                Units = Convert.ToInt32(reader["Units"]),
                LectureHours = Convert.ToDecimal(reader["LectureHours"]),
                LabHours = Convert.ToDecimal(reader["LabHours"]),
                DepartmentId = reader["DepartmentId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["DepartmentId"]),
                DepartmentName = reader["DepartmentName"] == DBNull.Value ? "" : Convert.ToString(reader["DepartmentName"]),
                YearLevel = reader["YearLevel"] == DBNull.Value ? "" : Convert.ToString(reader["YearLevel"]),
                PrerequisiteId = reader["PrerequisiteId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PrerequisiteId"]),
                PrerequisiteCode = reader["PrerequisiteCode"] == DBNull.Value ? "" : Convert.ToString(reader["PrerequisiteCode"]),
                RequiresLab = Convert.ToBoolean(reader["RequiresLab"]),
                ActiveThisTerm = Convert.ToBoolean(reader["ActiveThisTerm"]),
                Status = Convert.ToString(reader["Status"])
            };
        }
    }
}
