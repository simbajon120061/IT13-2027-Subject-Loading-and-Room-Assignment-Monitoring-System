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
            return GetForTerm(null);
        }

        public List<SubjectOffering> GetForTerm(int? termId)
        {
            const string sql = @"SELECT o.SubjectOfferingId,o.SubjectId,o.AcademicTermId,o.ProgramId,o.YearLevel,o.Sections,o.Status,
 o.TermSubjectCode,s.Code,s.Title,CAST(s.LectureHours + s.LabHours AS SIGNED),t.Name,p.Code,p.Name FROM SubjectOfferings o
 INNER JOIN Subjects s ON s.SubjectId=o.SubjectId INNER JOIN AcademicTerms t ON t.AcademicTermId=o.AcademicTermId
 INNER JOIN Programs p ON p.ProgramId=o.ProgramId
 WHERE p.IsActive=1 AND o.AcademicTermId=COALESCE(@termId,(SELECT AcademicTermId FROM AcademicTerms WHERE IsCurrent=1 LIMIT 1))
 ORDER BY t.StartDate DESC,p.Code,o.YearLevel,o.TermSubjectCode";
            var items = new List<SubjectOffering>();
            using (var connection=factory.CreateConnection()) using(var command=new MySqlCommand(sql,connection))
            { command.Parameters.AddWithValue("@termId", (object)termId ?? DBNull.Value); connection.Open(); using(var reader=command.ExecuteReader()) while(reader.Read()) items.Add(Map(reader)); }
            return items;
        }

        public void Save(SubjectOffering offering)
        {
            if (offering == null || offering.SubjectId <= 0 || offering.AcademicTermId <= 0 || offering.ProgramId <= 0 || string.IsNullOrWhiteSpace(offering.YearLevel))
                throw new ArgumentException("Subject, academic term, program, and year level are required.");
            if (string.IsNullOrWhiteSpace(offering.TermSubjectCode))
                offering.TermSubjectCode = GetCatalogCode(offering.SubjectId);
            offering.TermSubjectCode = offering.TermSubjectCode.Trim();
            if (offering.TermSubjectCode.Length > 30)
                throw new ArgumentException("The term subject code cannot exceed 30 characters.");

            string sql = offering.SubjectOfferingId == 0
                ? "INSERT INTO SubjectOfferings (SubjectId,TermSubjectCode,AcademicTermId,ProgramId,YearLevel,Sections,Status) VALUES(@subject,@code,@term,@program,@year,@sections,@status)"
                : "UPDATE SubjectOfferings SET SubjectId=@subject,TermSubjectCode=@code,AcademicTermId=@term,ProgramId=@program,YearLevel=@year,Sections=@sections,Status=@status WHERE SubjectOfferingId=@id";
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    LockTerm(offering.AcademicTermId, connection, transaction);
                    EnsureActiveProgram(offering.ProgramId, connection, transaction);
                    EnsureCodeAvailable(offering.AcademicTermId, offering.SubjectId, offering.TermSubjectCode, connection, transaction);
                    EnsureNoDuplicateOffering(offering, connection, transaction);
                    using (var command = new MySqlCommand(sql, connection, transaction))
                    {
                        AddParameters(command, offering);
                        if (offering.SubjectOfferingId != 0) command.Parameters.AddWithValue("@id", offering.SubjectOfferingId);
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }
        }

        public int CopySelectedFromTerm(int sourceTermId, int targetTermId, IEnumerable<SubjectOffering> selectedOfferings, out int skippedCount)
        {
            if (sourceTermId <= 0 || targetTermId <= 0 || sourceTermId == targetTermId)
                throw new ArgumentException("Choose a previous term and a different current term.");
            List<SubjectOffering> selected = (selectedOfferings ?? Enumerable.Empty<SubjectOffering>()).ToList();
            if (selected.Count == 0)
                throw new ArgumentException("Select at least one offering to copy.");

            skippedCount = 0;
            int copiedCount = 0;
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    LockTerm(targetTermId, connection, transaction);
                    foreach (SubjectOffering source in selected)
                    {
                        if (source.AcademicTermId != sourceTermId || source.SubjectId <= 0 || source.ProgramId <= 0)
                            throw new InvalidOperationException("A selected offering no longer belongs to the chosen previous term.");
                        EnsureActiveProgram(source.ProgramId, connection, transaction);
                        List<string> requestedSections = SplitSections(source.Sections);
                        if (requestedSections.Count == 0)
                            throw new InvalidOperationException("An offering has no sections to copy.");

                        HashSet<string> existingSections = GetOfferedSections(source.SubjectId, targetTermId, connection, transaction);
                        List<string> missingSections = requestedSections.Where(sectionCode => !existingSections.Contains(sectionCode)).ToList();
                        if (missingSections.Count == 0)
                        {
                            skippedCount++;
                            continue;
                        }

                        string code = (source.TermSubjectCode ?? string.Empty).Trim();
                        if (code.Length == 0)
                            code = GetCatalogCode(source.SubjectId, connection, transaction);
                        if (code.Length > 30)
                            throw new InvalidOperationException("Term subject codes cannot exceed 30 characters.");
                        EnsureCodeAvailable(targetTermId, source.SubjectId, code, connection, transaction);

                        const string insertSql = @"INSERT INTO SubjectOfferings
                            (SubjectId,TermSubjectCode,AcademicTermId,ProgramId,YearLevel,Sections,Status)
                            VALUES(@subject,@code,@term,@program,@year,@sections,@status)";
                        using (var command = new MySqlCommand(insertSql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@subject", source.SubjectId);
                            command.Parameters.AddWithValue("@code", code);
                            command.Parameters.AddWithValue("@term", targetTermId);
                            command.Parameters.AddWithValue("@program", source.ProgramId);
                            command.Parameters.AddWithValue("@year", source.YearLevel ?? string.Empty);
                            command.Parameters.AddWithValue("@sections", string.Join(", ", missingSections));
                            command.Parameters.AddWithValue("@status", source.StatusText);
                            command.ExecuteNonQuery();
                        }
                        copiedCount++;
                    }
                    transaction.Commit();
                }
            }
            return copiedCount;
        }

        private static void EnsureNoDuplicateOffering(SubjectOffering offering, MySqlConnection connection, MySqlTransaction transaction)
        {
            var selectedSections = new HashSet<string>(SplitSections(offering.Sections), StringComparer.OrdinalIgnoreCase);
            if (selectedSections.Count == 0)
                throw new ArgumentException("Select at least one section for this offering.");

            const string sql = @"SELECT Sections FROM SubjectOfferings
                WHERE SubjectId = @subject AND AcademicTermId = @term AND SubjectOfferingId <> @id";
            using (var command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@subject", offering.SubjectId);
                command.Parameters.AddWithValue("@term", offering.AcademicTermId);
                command.Parameters.AddWithValue("@id", offering.SubjectOfferingId);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        List<string> existingSections = SplitSections(reader.IsDBNull(0) ? string.Empty : reader.GetString(0));
                        if (existingSections.Any(selectedSections.Contains))
                            throw new InvalidOperationException("This subject is already offered to one or more selected sections for this academic term.");
                    }
                }
            }
        }

        private static void EnsureCodeAvailable(int termId, int subjectId, string code, MySqlConnection connection, MySqlTransaction transaction)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Enter a subject code for this academic term.");
            using (var command = new MySqlCommand(@"SELECT COUNT(1) FROM SubjectOfferings
                WHERE AcademicTermId=@term AND SubjectId<>@subject AND UPPER(TermSubjectCode)=UPPER(@code)", connection, transaction))
            {
                command.Parameters.AddWithValue("@term", termId);
                command.Parameters.AddWithValue("@subject", subjectId);
                command.Parameters.AddWithValue("@code", code.Trim());
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("That subject code is already used by a different subject in this academic term.");
            }
        }

        private static HashSet<string> GetOfferedSections(int subjectId, int termId, MySqlConnection connection, MySqlTransaction transaction)
        {
            var sections = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var command = new MySqlCommand("SELECT Sections FROM SubjectOfferings WHERE SubjectId=@subject AND AcademicTermId=@term", connection, transaction))
            {
                command.Parameters.AddWithValue("@subject", subjectId);
                command.Parameters.AddWithValue("@term", termId);
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        foreach (string code in SplitSections(reader.IsDBNull(0) ? string.Empty : reader.GetString(0)))
                            sections.Add(code);
            }
            return sections;
        }

        private static void LockTerm(int termId, MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var command = new MySqlCommand("SELECT AcademicTermId FROM AcademicTerms WHERE AcademicTermId=@term FOR UPDATE", connection, transaction))
            {
                command.Parameters.AddWithValue("@term", termId);
                if (command.ExecuteScalar() == null)
                    throw new InvalidOperationException("The selected academic term no longer exists.");
            }
        }

        private string GetCatalogCode(int subjectId)
        {
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                return GetCatalogCode(subjectId, connection, null);
            }
        }

        private static string GetCatalogCode(int subjectId, MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var command = new MySqlCommand("SELECT Code FROM Subjects WHERE SubjectId=@id", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", subjectId);
                object value = command.ExecuteScalar();
                if (value == null || value == DBNull.Value)
                    throw new InvalidOperationException("The catalog subject could not be found.");
                return Convert.ToString(value);
            }
        }

        private static List<string> SplitSections(string sections)
        {
            return (sections ?? string.Empty).Split(',').Select(code => code.Trim())
                .Where(code => code.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }

        public void Delete(int id)
        { using(var connection=factory.CreateConnection()) using(var command=new MySqlCommand("DELETE FROM SubjectOfferings WHERE SubjectOfferingId=@id",connection)) { command.Parameters.AddWithValue("@id",id); connection.Open(); command.ExecuteNonQuery(); } }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }

        private static void AddParameters(MySqlCommand command, SubjectOffering item)
        { command.Parameters.AddWithValue("@subject",item.SubjectId);command.Parameters.AddWithValue("@code",item.TermSubjectCode);command.Parameters.AddWithValue("@term",item.AcademicTermId);command.Parameters.AddWithValue("@program",item.ProgramId);command.Parameters.AddWithValue("@year",item.YearLevel.Trim());command.Parameters.AddWithValue("@sections",item.Sections??"");command.Parameters.AddWithValue("@status",item.Status??"Active"); }
        private static void EnsureActiveProgram(int programId, MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var command = new MySqlCommand("SELECT IsActive FROM Programs WHERE ProgramId=@program FOR UPDATE", connection, transaction))
            {
                command.Parameters.AddWithValue("@program", programId);
                object active = command.ExecuteScalar();
                if (active == null || !Convert.ToBoolean(active))
                    throw new InvalidOperationException("The selected program is inactive or no longer exists.");
            }
        }

        private static SubjectOffering Map(MySqlDataReader r) { string termCode = r.GetString(7); return new SubjectOffering { SubjectOfferingId=r.GetInt32(0),SubjectId=r.GetInt32(1),AcademicTermId=r.GetInt32(2),ProgramId=r.GetInt32(3),YearLevel=r.GetString(4),Sections=r.GetString(5),Status=r.GetString(6),TermSubjectCode=termCode,SubjectCode=termCode,CatalogSubjectCode=r.GetString(8),SubjectTitle=r.GetString(9),Units=Convert.ToInt32(r.GetValue(10)),TermName=r.GetString(11),ProgramCode=r.GetString(12),ProgramName=r.GetString(13) }; }
    }
}
