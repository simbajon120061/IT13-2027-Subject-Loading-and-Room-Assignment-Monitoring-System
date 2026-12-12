using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class AcademicSectionRepository
    {
        private readonly DbConnectionFactory factory;

        public AcademicSectionRepository(DbConnectionFactory factory)
        {
            this.factory = factory ?? throw new ArgumentNullException("factory");
            EnsureTable();
        }

        public List<AcademicSection> GetActive()
        {
            var sections = new List<AcademicSection>();
            const string sql = @"SELECT SectionId, SectionCode, ProgramCode, ProgramName,
                    YearLevel, MaxCapacity, IsActive
                FROM dbo.AcademicSections WHERE IsActive = 1 ORDER BY SectionCode";
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sections.Add(new AcademicSection
                        {
                            SectionId = Convert.ToInt32(reader["SectionId"]),
                            SectionCode = Convert.ToString(reader["SectionCode"]),
                            ProgramCode = Convert.ToString(reader["ProgramCode"]),
                            ProgramName = Convert.ToString(reader["ProgramName"]),
                            YearLevel = Convert.ToString(reader["YearLevel"]),
                            MaxCapacity = Convert.ToInt32(reader["MaxCapacity"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return sections;
        }

        public void Add(AcademicSection section)
        {
            if (section == null) throw new ArgumentNullException("section");
            if (string.IsNullOrWhiteSpace(section.SectionCode))
                throw new ArgumentException("Section code is required.");
            if (string.IsNullOrWhiteSpace(section.ProgramCode) || string.IsNullOrWhiteSpace(section.ProgramName))
                throw new ArgumentException("Academic program is required.");
            if (string.IsNullOrWhiteSpace(section.YearLevel))
                throw new ArgumentException("Year level is required.");
            if (section.MaxCapacity <= 0)
                throw new ArgumentOutOfRangeException("section", "Maximum capacity must be greater than zero.");

            const string sql = @"INSERT INTO dbo.AcademicSections
                    (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
                VALUES (@code, @programCode, @programName, @yearLevel, @capacity, 1)";
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@code", section.SectionCode.Trim().ToUpperInvariant());
                command.Parameters.AddWithValue("@programCode", section.ProgramCode.Trim().ToUpperInvariant());
                command.Parameters.AddWithValue("@programName", section.ProgramName.Trim());
                command.Parameters.AddWithValue("@yearLevel", section.YearLevel.Trim());
                command.Parameters.AddWithValue("@capacity", section.MaxCapacity);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            const string sql = @"IF OBJECT_ID(N'dbo.AcademicSections', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.AcademicSections
                    (
                        SectionId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        SectionCode NVARCHAR(40) NOT NULL,
                        ProgramCode NVARCHAR(20) NOT NULL,
                        ProgramName NVARCHAR(120) NOT NULL,
                        YearLevel NVARCHAR(30) NOT NULL,
                        MaxCapacity INT NOT NULL,
                        IsActive BIT NOT NULL CONSTRAINT DF_AcademicSections_IsActive DEFAULT (1),
                        CONSTRAINT UQ_AcademicSections_SectionCode UNIQUE (SectionCode),
                        CONSTRAINT CK_AcademicSections_MaxCapacity CHECK (MaxCapacity > 0)
                    );
                END";
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
