using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Linq;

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
                FROM AcademicSections WHERE IsActive = 1 ORDER BY SectionCode";
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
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

        public List<AcademicSection> GetActive(string programCode, string yearLevel)
        {
            var sections = new List<AcademicSection>();
            const string sql = @"SELECT SectionId, SectionCode, ProgramCode, ProgramName,
                    YearLevel, MaxCapacity, IsActive
                FROM AcademicSections
                WHERE IsActive = 1 AND ProgramCode = @programCode AND YearLevel = @yearLevel
                ORDER BY SectionCode";
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@programCode", (programCode ?? string.Empty).Trim());
                command.Parameters.AddWithValue("@yearLevel", (yearLevel ?? string.Empty).Trim());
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

        public string GetNextSectionCode(string programCode, int yearNumber)
        {
            string prefix = BuildSectionPrefix(programCode, yearNumber);
            List<string> existingCodes = GetSectionCodes(prefix);
            int highest = existingCodes.Select(code => LetterSuffixValue(code, prefix)).DefaultIfEmpty(0).Max();
            return prefix + LetterSuffix(highest + 1);
        }

        public AcademicSection AddNext(AcademicSection section, int yearNumber)
        {
            if (section == null) throw new ArgumentNullException("section");
            if (string.IsNullOrWhiteSpace(section.ProgramCode) || string.IsNullOrWhiteSpace(section.ProgramName))
                throw new ArgumentException("Academic program is required.");
            if (string.IsNullOrWhiteSpace(section.YearLevel))
                throw new ArgumentException("Year level is required.");
            if (section.MaxCapacity <= 0)
                throw new ArgumentOutOfRangeException("section", "Maximum capacity must be greater than zero.");

            // SectionCode has a UNIQUE constraint in MySqlSchema.sql. If another
            // registrar inserts the previewed code first, recalculate and retry.
            for (int attempt = 0; attempt < 100; attempt++)
            {
                section.SectionCode = GetNextSectionCode(section.ProgramCode, yearNumber);
                try
                {
                    Add(section);
                    return section;
                }
                catch (MySqlException ex)
                {
                    if (ex.Number != 1062)
                        throw;
                }
            }

            throw new InvalidOperationException("A unique section code could not be generated. Please try again.");
        }

        private List<string> GetSectionCodes(string prefix)
        {
            var codes = new List<string>();
            const string sql = @"SELECT SectionCode FROM AcademicSections
                WHERE UPPER(LEFT(SectionCode, CHAR_LENGTH(@prefix))) = UPPER(@prefix)";
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@prefix", prefix);
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        codes.Add(Convert.ToString(reader[0]));
            }
            return codes;
        }

        private static string BuildSectionPrefix(string programCode, int yearNumber)
        {
            if (string.IsNullOrWhiteSpace(programCode))
                throw new ArgumentException("Academic program is required.", "programCode");
            if (yearNumber < 1 || yearNumber > 9)
                throw new ArgumentOutOfRangeException("yearNumber");
            return programCode.Trim().ToUpperInvariant() + "-" + yearNumber;
        }

        private static int LetterSuffixValue(string code, string prefix)
        {
            if (string.IsNullOrWhiteSpace(code) || !code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return 0;
            string suffix = code.Substring(prefix.Length).Trim().ToUpperInvariant();
            if (suffix.Length == 0 || suffix.Any(character => character < 'A' || character > 'Z'))
                return 0;
            int value = 0;
            foreach (char character in suffix)
                value = checked(value * 26 + character - 'A' + 1);
            return value;
        }

        private static string LetterSuffix(int value)
        {
            var result = new System.Text.StringBuilder();
            while (value > 0)
            {
                value--;
                result.Insert(0, (char)('A' + value % 26));
                value /= 26;
            }
            return result.ToString();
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

            const string sql = @"INSERT INTO AcademicSections
                    (SectionCode, ProgramCode, ProgramName, YearLevel, MaxCapacity, IsActive)
                VALUES (@code, @programCode, @programName, @yearLevel, @capacity, 1)";
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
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
            factory.EnsureSchema();
        }
    }
}
