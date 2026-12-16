using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using MySqlConnector;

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
                SELECT s.SubjectId, s.Code, s.Title, s.LectureHours, s.LabHours,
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
            using (var cmd = new MySqlCommand(sql, con))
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
            if (subject == null || !Subject.HasWholeHours(subject.LectureHours, subject.LabHours))
                throw new ArgumentException("Lecture and lab hours must be whole numbers, and at least one must be greater than zero.");
            const string sql = @"INSERT INTO Subjects
                (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel,
                 PrerequisiteId, RequiresLab, ActiveThisTerm, Status)
                VALUES (@code, @title, @units, @lecture, @lab, @department, @year,
                        @prerequisite, @requiresLab, @active, @status)";
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                AddParameters(cmd, subject);
                con.Open();
                cmd.ExecuteNonQuery();
                return checked((int)cmd.LastInsertedId);
            }
        }

        public string GetNextGeneratedSubjectCode()
        {
            const string sql = "SELECT Code FROM Subjects WHERE UPPER(Code) LIKE @prefix";
            var codes = new List<string>();
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@prefix", "SUB-%");
                con.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        codes.Add(Convert.ToString(reader[0]));
            }

            int highest = codes.Select(ParseGeneratedSubjectNumber).DefaultIfEmpty(0).Max();
            return "SUB-" + checked(highest + 1).ToString("000");
        }

        public int AddWithGeneratedCode(Subject subject)
        {
            if (subject == null) throw new ArgumentNullException("subject");

            // Subjects.Code is UNIQUE. Regenerate if another user inserted the
            // previewed SUB code between display and save.
            for (int attempt = 0; attempt < 100; attempt++)
            {
                subject.Code = GetNextGeneratedSubjectCode();
                try
                {
                    return Add(subject);
                }
                catch (MySqlException ex)
                {
                    if (ex.Number != 1062)
                        throw;
                }
            }

            throw new InvalidOperationException("A unique subject code could not be generated. Please try again.");
        }

        private static int ParseGeneratedSubjectNumber(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || !code.StartsWith("SUB-", StringComparison.OrdinalIgnoreCase))
                return 0;
            int number;
            return int.TryParse(code.Substring(4), out number) && number > 0 ? number : 0;
        }

        public void Update(Subject subject)
        {
            const string sql = @"UPDATE Subjects SET Code = @code, Title = @title,
                Units = @units, LectureHours = @lecture, LabHours = @lab,
                DepartmentId = @department, YearLevel = @year, PrerequisiteId = @prerequisite,
                RequiresLab = @requiresLab, ActiveThisTerm = @active, Status = @status
                WHERE SubjectId = @id";
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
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
            using (var cmd = new MySqlCommand("DELETE FROM Subjects WHERE SubjectId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", subjectId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetStatus(int subjectId, string status)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand("UPDATE Subjects SET Status = @status WHERE SubjectId = @id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", subjectId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }

        private static void AddParameters(MySqlCommand cmd, Subject subject)
        {
            cmd.Parameters.AddWithValue("@code", subject.Code);
            cmd.Parameters.AddWithValue("@title", subject.Title);
            subject.Units = Convert.ToInt32(subject.TotalUnits);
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
            decimal lectureUnits = Convert.ToDecimal(reader["LectureHours"]);
            decimal labHours = Convert.ToDecimal(reader["LabHours"]);
            return new Subject
            {
                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                Code = Convert.ToString(reader["Code"]),
                Title = Convert.ToString(reader["Title"]),
                Units = Convert.ToInt32(lectureUnits + labHours),
                LectureUnits = lectureUnits,
                LabHours = labHours,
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
