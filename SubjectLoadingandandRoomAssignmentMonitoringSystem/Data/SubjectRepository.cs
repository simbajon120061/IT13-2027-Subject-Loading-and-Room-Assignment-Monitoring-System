using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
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
                SELECT s.SubjectId, s.Code, s.Title, s.LectureHours, s.LabHours / 3 AS LabUnits,
                       s.DepartmentId, d.Name AS DepartmentName, s.YearLevel, s.PrerequisiteId,
                       p.Code AS PrerequisiteCode, s.RequiresLab, s.ActiveThisTerm, s.Status, s.ProgramId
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
                    while (reader.Read())
                        subjects.Add(Map(reader));
                }
            }

            return subjects;
        }

        public int Add(Subject subject)
        {
            const string sql = @"INSERT INTO Subjects
                (Code, Title, Units, LectureHours, LabHours, DepartmentId, YearLevel,
                 PrerequisiteId, RequiresLab, ActiveThisTerm, Status, ProgramId)
                VALUES (@code, @title, @units, @lecture, @lab, @department, @year,
                        @prerequisite, @requiresLab, @active, @status, @program)";
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                AddParameters(cmd, subject);
                con.Open();
                cmd.ExecuteNonQuery();
                return checked((int)cmd.LastInsertedId);
            }
        }

        public void Update(Subject subject)
        {
            const string sql = @"UPDATE Subjects SET Code = @code, Title = @title,
                Units = @units, LectureHours = @lecture, LabHours = @lab,
                DepartmentId = @department, YearLevel = @year, PrerequisiteId = @prerequisite,
                RequiresLab = @requiresLab, ActiveThisTerm = @active, Status = @status, ProgramId = @program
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
            cmd.Parameters.AddWithValue("@units", subject.Units);
            cmd.Parameters.AddWithValue("@lecture", subject.LectureUnits);
            cmd.Parameters.AddWithValue("@lab", subject.LabUnits * 3m);
            cmd.Parameters.AddWithValue("@department", (object)subject.DepartmentId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@program", (object)subject.ProgramId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@year", (object)subject.YearLevel ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@prerequisite", (object)subject.PrerequisiteId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@requiresLab", subject.RequiresLab);
            cmd.Parameters.AddWithValue("@active", subject.ActiveThisTerm);
            cmd.Parameters.AddWithValue("@status", subject.Status ?? "Active");
        }

        private static Subject Map(IDataRecord reader)
        {
            decimal lectureUnits = Convert.ToDecimal(reader["LectureHours"]);
            decimal labUnits = Convert.ToDecimal(reader["LabUnits"]);
            return new Subject
            {
                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                ProgramId = reader["ProgramId"] == DBNull.Value ? (int? )null : Convert.ToInt32(reader["ProgramId"]),
                Code = Convert.ToString(reader["Code"]),
                Title = Convert.ToString(reader["Title"]),
                Units = Convert.ToInt32(lectureUnits + labUnits),
                LectureUnits = lectureUnits,
                LabUnits = labUnits,
                DepartmentId = reader["DepartmentId"] == DBNull.Value ? (int? )null : Convert.ToInt32(reader["DepartmentId"]),
                DepartmentName = reader["DepartmentName"] == DBNull.Value ? "" : Convert.ToString(reader["DepartmentName"]),
                YearLevel = reader["YearLevel"] == DBNull.Value ? "" : Convert.ToString(reader["YearLevel"]),
                PrerequisiteId = reader["PrerequisiteId"] == DBNull.Value ? (int? )null : Convert.ToInt32(reader["PrerequisiteId"]),
                PrerequisiteCode = reader["PrerequisiteCode"] == DBNull.Value ? "" : Convert.ToString(reader["PrerequisiteCode"]),
                RequiresLab = Convert.ToBoolean(reader["RequiresLab"]),
                ActiveThisTerm = Convert.ToBoolean(reader["ActiveThisTerm"]),
                Status = Convert.ToString(reader["Status"])
            };
        }
    }
}
