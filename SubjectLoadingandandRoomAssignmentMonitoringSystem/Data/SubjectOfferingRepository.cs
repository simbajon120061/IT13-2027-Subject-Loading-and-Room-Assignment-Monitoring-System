using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class SubjectOfferingRepository
    {
        private readonly DbConnectionFactory factory;
        public SubjectOfferingRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            EnsureTable();
        }

        public List<SubjectOffering> GetAll()
        {
            const string sql = @"SELECT o.SubjectOfferingId,o.SubjectId,o.AcademicTermId,o.ProgramId,o.YearLevel,o.Sections,o.Status,
 s.Code,s.Title,CAST(s.LectureHours + s.LabHours / 3 AS SIGNED),t.Name,p.Code,p.Name,p.DepartmentId,d.Name FROM SubjectOfferings o
 INNER JOIN Subjects s ON s.SubjectId=o.SubjectId INNER JOIN AcademicTerms t ON t.AcademicTermId=o.AcademicTermId
 INNER JOIN Programs p ON p.ProgramId=o.ProgramId INNER JOIN Departments d ON d.DepartmentId=p.DepartmentId ORDER BY t.StartDate DESC,p.Code,o.YearLevel,s.Code";
            var items = new List<SubjectOffering>();
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        items.Add(Map(reader));
            }

            return items;
        }

        public void Save(SubjectOffering offering)
        {
            using (var write = new SchedulingWriteLock(factory))
            using (var transaction = write.Connection.BeginTransaction())
            {
                SaveRecord(offering, write.Connection, transaction);
                if (offering.Status != "Active")
                    CancelSchedules(offering.SubjectOfferingId, write.Connection, transaction);
                transaction.Commit();
            }
        }

        public void Delete(int id)
        {
            using (var write = new SchedulingWriteLock(factory))
            using (var transaction = write.Connection.BeginTransaction())
            {
                using (var command = new MySqlCommand("UPDATE SubjectOfferings SET Status='Cancelled' WHERE SubjectOfferingId=@id", write.Connection, transaction))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }

                CancelSchedules(id, write.Connection, transaction);
                transaction.Commit();
            }
        }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }

        private static void AddParameters(MySqlCommand command, SubjectOffering item)
        {
            command.Parameters.AddWithValue("@subject", item.SubjectId);
            command.Parameters.AddWithValue("@term", item.AcademicTermId);
            command.Parameters.AddWithValue("@program", item.ProgramId);
            command.Parameters.AddWithValue("@year", item.YearLevel.Trim());
            command.Parameters.AddWithValue("@sections", item.Sections ?? "");
            command.Parameters.AddWithValue("@status", item.Status ?? "Active");
        }

        private static SubjectOffering Map(MySqlDataReader r)
        {
            return new SubjectOffering
            {
                SubjectOfferingId = r.GetInt32(0),
                SubjectId = r.GetInt32(1),
                AcademicTermId = r.GetInt32(2),
                ProgramId = r.GetInt32(3),
                YearLevel = r.GetString(4),
                Sections = r.GetString(5),
                Status = r.GetString(6),
                SubjectCode = r.GetString(7),
                SubjectTitle = r.GetString(8),
                Units = Convert.ToInt32(r.GetValue(9)),
                TermName = r.GetString(10),
                ProgramCode = r.GetString(11),
                ProgramName = r.GetString(12),
                DepartmentId = r.GetInt32(13),
                DepartmentName = r.GetString(14)
            };
        }

        private void SaveRecord(SubjectOffering offering, MySqlConnection connection, MySqlTransaction transaction)
        {
            if (offering == null || offering.SubjectId <= 0 || offering.AcademicTermId <= 0 || offering.ProgramId <= 0 || string.IsNullOrWhiteSpace(offering.YearLevel))
                throw new ArgumentException("Subject, academic term, program, and year level are required.");
            if (offering.Status == "Active")
            {
                using (var check = new MySqlCommand(@"SELECT COUNT(*) FROM Subjects s JOIN Programs p ON p.ProgramId=@program
                    JOIN AcademicTerms t ON t.AcademicTermId=@term WHERE s.SubjectId=@subject AND s.Status='Active'
                    AND p.IsActive=1 AND t.IsCurrent=1 AND (s.DepartmentId IS NULL OR s.DepartmentId=p.DepartmentId)
                    AND (s.ProgramId IS NULL OR s.ProgramId=p.ProgramId)", connection, transaction))
                {
                    AddParameters(check, offering);
                    if (Convert.ToInt32(check.ExecuteScalar()) != 1)
                        throw new InvalidOperationException("Select the active academic term, an active program, and a subject available to that program.");
                }
            }

            string sql = offering.SubjectOfferingId == 0 ? "INSERT INTO SubjectOfferings (SubjectId,AcademicTermId,ProgramId,YearLevel,Sections,Status) VALUES(@subject,@term,@program,@year,@sections,@status)" : "UPDATE SubjectOfferings SET SubjectId=@subject,AcademicTermId=@term,ProgramId=@program,YearLevel=@year,Sections=@sections,Status=@status WHERE SubjectOfferingId=@id";
            using (var command = new MySqlCommand(sql, connection, transaction))
            {
                AddParameters(command, offering);
                if (offering.SubjectOfferingId != 0)
                    command.Parameters.AddWithValue("@id", offering.SubjectOfferingId);
                command.ExecuteNonQuery();
                if (offering.SubjectOfferingId == 0)
                    offering.SubjectOfferingId = checked((int)command.LastInsertedId);
            }
        }

        private static void CancelSchedules(int id, MySqlConnection connection, MySqlTransaction transaction)
        {
            using (var command = new MySqlCommand("UPDATE Schedules SET Status='Cancelled' WHERE SubjectOfferingId=@id", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        public void SaveWithSchedules(SubjectOffering offering, IList<Schedule> meetings)
        {
            if (offering == null || meetings == null)
                throw new ArgumentNullException("offering");
            using (var write = new SchedulingWriteLock(factory))
            {
                var repository = new ScheduleRepository(factory);
                var all = repository.GetAll(0, true);
                var previous = all.Where(item => offering.SubjectOfferingId > 0 && item.SubjectOfferingId == offering.SubjectOfferingId).ToList();
                var retained = all.Where(item => item.StatusText != "Cancelled" && !previous.Any(old => old.ScheduleId == item.ScheduleId)).ToList();
                var sectionNames = (offering.Sections ?? "").Split(',').Select(value => value.Trim()).Where(value => value.Length > 0).ToList();
                if (offering.Status == "Active" && meetings.Count == 0 && offering.SubjectOfferingId == 0)
                    throw new InvalidOperationException("Add at least one schedule block before creating the offering.");
                foreach (Schedule meeting in meetings)
                {
                    Schedule original = previous.FirstOrDefault(item => item.ScheduleId == meeting.ScheduleId);
                    if (meeting.ScheduleId > 0 && original == null)
                        throw new InvalidOperationException("A schedule block no longer belongs to this offering.");
                    if (!sectionNames.Contains(meeting.Section, StringComparer.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Each schedule block must belong to a selected section.");
                    if (original != null)
                        meeting.FacultyId = original.FacultyId;
                    meeting.SubjectId = offering.SubjectId;
                    meeting.AcademicTermId = offering.AcademicTermId;
                    if (offering.Status == "Active")
                        repository.ValidateForSave(meeting, meeting.ScheduleId, retained);
                    retained.Add(meeting);
                }

                using (var transaction = write.Connection.BeginTransaction())
                {
                    SaveRecord(offering, write.Connection, transaction);
                    CancelSchedules(offering.SubjectOfferingId, write.Connection, transaction);
                    foreach (Schedule meeting in meetings)
                    {
                        string sql = meeting.ScheduleId == 0 ? @"INSERT INTO Schedules (SubjectId,FacultyId,AcademicTermId,SubjectOfferingId,Section,Days,StartTime,EndTime,Room,ExpectedEnrollment,Status)
                            VALUES(@subject,@faculty,@term,@offering,@section,@days,@start,@end,@room,@count,@status)" : @"UPDATE Schedules SET SubjectId=@subject,AcademicTermId=@term,Section=@section,Days=@days,StartTime=@start,EndTime=@end,Room=@room,ExpectedEnrollment=@count,Status=@status WHERE ScheduleId=@id";
                        using (var command = new MySqlCommand(sql, write.Connection, transaction))
                        {
                            command.Parameters.AddWithValue("@id", meeting.ScheduleId);
                            command.Parameters.AddWithValue("@subject", offering.SubjectId);
                            command.Parameters.AddWithValue("@term", offering.AcademicTermId);
                            command.Parameters.AddWithValue("@offering", offering.SubjectOfferingId);
                            command.Parameters.AddWithValue("@faculty", meeting.FacultyId > 0 ? (object)meeting.FacultyId : DBNull.Value);
                            command.Parameters.AddWithValue("@section", meeting.Section.Trim());
                            command.Parameters.AddWithValue("@days", string.Join(",", meeting.DayTokens()));
                            command.Parameters.AddWithValue("@start", meeting.StartTime);
                            command.Parameters.AddWithValue("@end", meeting.EndTime);
                            command.Parameters.AddWithValue("@room", string.IsNullOrWhiteSpace(meeting.Room) ? (object)DBNull.Value : meeting.Room);
                            command.Parameters.AddWithValue("@count", meeting.ExpectedEnrollment);
                            command.Parameters.AddWithValue("@status", offering.Status == "Active" ? "Draft" : "Cancelled");
                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }
    }
}
