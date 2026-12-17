using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;

// Run only with a fresh, disposable MySQL database. See Database/README.md.
internal static class MySqlIntegration
{
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
        Console.WriteLine("PASS: " + message);
    }

    public static int Main()
    {
        try
        {
            var factory = DbConnectionFactory.Default;
            var options = new MySqlConnectionStringBuilder(factory.ConnectionString);
            if (!options.Database.StartsWith("slrams_test_", StringComparison.Ordinal))
                throw new Exception("Tests require a disposable database named slrams_test_... .");
            factory.EnsureSchema();
            var hoursSettings = new SystemSettingsStore(factory);
            Check(hoursSettings.Get("DayEnd", "") == SchedulingHours.DefaultDayEnd, "New databases use a 9:30 PM closing time");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("UPDATE ApplicationSettings SET SettingValue='17:00' WHERE SettingKey='DayEnd'; DELETE FROM ApplicationSettings WHERE SettingKey='DayEnd2130Applied'", connection))
            { connection.Open(); command.ExecuteNonQuery(); }
            new DbConnectionFactory(factory.ConnectionString + ";ConnectionTimeout=16;").EnsureSchema();
            Check(hoursSettings.Get("DayEnd", "") == "21:30", "Existing 5 PM closing setting upgrades to 9:30 PM");
            hoursSettings.Save(new Dictionary<string, string> { { "DayEnd", "20:00" } });
            new DbConnectionFactory(factory.ConnectionString + ";ConnectionTimeout=17;").EnsureSchema();
            Check(hoursSettings.Get("DayEnd", "") == "20:00", "Hours upgrade runs once and preserves later Admin edits");
            hoursSettings.Save(new Dictionary<string, string> { { "DayEnd", SchedulingHours.DefaultDayEnd } });
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var command = new MySqlCommand("SELECT COUNT(*) FROM information_schema.tables WHERE table_schema=DATABASE()", connection))
                    Check(Convert.ToInt32(command.ExecuteScalar()) == 17, "All 17 tables created from an empty database");
            }
            var users = new UserRepository(factory);
            var manager = new UserManager(users);
            manager.EnsureDefaultAdmin();
            manager.EnsureDefaultAdmin();
            Check(users.GetAll().Count == 1, "Default admin creation is idempotent");
            string error;
            Check(manager.Authenticate("admin", "admin@123", out error) != null, "Admin username/password login");
            Check(manager.Authenticate("admin@school.edu", "admin@123", out error) != null, "Email login");
            Check(manager.Authenticate("admin", "invalid-password", out error) == null, "Incorrect password rejected");
            Check(users.GetByUsername("admin").FailedAttempts == 1, "Failed login counter updated");
            manager.Authenticate("admin", "admin@123", out error);
            Check(users.GetByUsername("admin").FailedAttempts == 0, "Successful login resets failed counter");
            var departments = new DepartmentRepository(factory);
            departments.Save(new Department { Code = "TEST", Name = "Test Department" });
            int departmentId = departments.GetAll().Single().DepartmentId;
            var programs = new AcademicProgramRepository(factory);
            programs.Save(new AcademicProgram { DepartmentId = departmentId, Code = "BSIT", Name = "IT", IsActive = true });
            var program = programs.GetByDepartment(departmentId).Single();
            var terms = new AcademicTermRepository(factory);
            terms.Save(new AcademicTerm { Name = "Test Term", StartDate = new DateTime(2026, 6, 1), EndDate = new DateTime(2026, 10, 1), IsCurrent = true });
            var term = terms.GetAll().Single();
            Check(term.IsCurrent && program.IsActive, "Programs and terms round-trip boolean/date values");
            var sections = new AcademicSectionRepository(factory);
            sections.Add(new AcademicSection { SectionCode = "IT-1A", ProgramCode = "BSIT", ProgramName = "IT", YearLevel = "1", MaxCapacity = 30 });
            Check(sections.GetActive().Count == 1, "Section creation and retrieval");
            var faculty = new Faculty { Username = "teacher", FullName = "Test Teacher", Email = "teacher@school.edu", DepartmentId = departmentId };
            faculty.UserId = manager.CreateUser(faculty, "Teacher@123");
            Check(users.GetById(faculty.UserId).DepartmentId == departmentId, "Faculty creation and mapping");
            bool duplicate = false;
            try { manager.CreateUser(faculty, "Teacher@123"); }
            catch (ValidationException) { duplicate = true; }
            Check(duplicate, "Duplicate account produces a validation error");
            var subjects = new SubjectRepository(factory);
            var subject = new Subject { Code = "IT101", Title = "Introduction", Units = 3, LectureHours = 3, DepartmentId = departmentId, YearLevel = "1", ActiveThisTerm = true, Status = "Active" };
            subject.SubjectId = subjects.Add(subject);
            subject.Title = "Introduction to IT";
            subjects.Update(subject);
            Check(subjects.Search("IT101", "", "", "").Single().Title == subject.Title, "Subject identity, update, search, decimals and booleans");
            var offerings = new SubjectOfferingRepository(factory);
            offerings.Save(new SubjectOffering { SubjectId = subject.SubjectId, AcademicTermId = term.AcademicTermId, ProgramId = program.ProgramId, YearLevel = "1", Sections = "IT-1A", Status = "Active" });
            Check(offerings.GetAll().Count == 1, "Subject offering joins");
            var settings = new SystemSettingsStore(factory);
            settings.Save(new Dictionary<string, string> { { "TestKey", "first" } });
            settings.Save(new Dictionary<string, string> { { "TestKey", "updated" } });
            Check(settings.Get("TestKey", "") == "updated", "Settings transactional insert and update");
            var rooms = new RoomRepository(factory);
            int roomId = rooms.Add(new RoomRecord { Name = "R101", Building = "Main", Capacity = 40, RoomType = "General", IsActive = true });
            rooms.EnsureRoom("R101");
            Check(rooms.GetAll().Count == 1, "Room identity and duplicate-safe ensure");
            var limits = new FacultyLoadRepository(factory);
            limits.SetMaxUnits(faculty.UserId, 24);
            limits.SetMaxUnits(faculty.UserId, 27);
            limits.SetOverloadStatus(faculty.UserId, "Approved");
            Check(limits.GetMaxUnits(faculty.UserId, 0) == 27 && limits.IsOverloadApproved(faculty.UserId), "Load limits and overload upserts");
            limits.SetOverloadApproval(faculty.UserId, false);
            Check(limits.GetOverloadStatus(faculty.UserId) == "Pending", "Overload approval reset");
            var schedules = new ScheduleRepository(factory);
            var schedule = new Schedule { SubjectId = subject.SubjectId, FacultyId = faculty.UserId, Section = "IT-1A", Days = "Monday", StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(9, 0, 0), Room = "R101", ExpectedEnrollment = 30 };
            schedule.ScheduleId = schedules.Add(schedule);
            Check(schedule.ScheduleId > 0 && schedules.GetAll().Single().StartTime == schedule.StartTime, "Schedule identity and MySQL TIME mapping");
            schedules.SetStatus(schedule.ScheduleId, "Published");
            Check(schedules.GetAll().Single().Status == "Published", "Schedule publication");
            bool roomProtected = false;
            try { rooms.Delete(roomId); }
            catch (MySqlException ex) { roomProtected = ex.Number == 1451; }
            Check(roomProtected, "Scheduled room cannot be deleted");
            var room = rooms.GetAll().Single(); room.Name = "R102";
            Check(rooms.Update(room) && schedules.GetAll().Single().Room == "R102", "Room rename cascades to schedules");
            schedules.UpdateAssignment(schedule.ScheduleId, "Tuesday", new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0), "R102");
            var changes = new ScheduleChangeRequestRepository(factory);
            int changeId = changes.Create(new ScheduleChangeRequest { ScheduleId = schedule.ScheduleId, FacultyId = faculty.UserId, ChangeType = "Time/day change", ProposedDays = "Wednesday", ProposedStartTime = new TimeSpan(9, 0, 0), ProposedEndTime = new TimeSpan(10, 0, 0), ProposedRoom = "R102", Reason = "Integration test" });
            Check(changes.GetForFaculty(faculty.UserId).Count == 1, "Schedule change creation and joined retrieval");
            changes.SetStatus(changeId, "Approved");
            Check(changes.GetReviewedTodayCount() == 1, "MySQL review date filtering");
            var overloads = new FacultyOverloadRequestRepository(factory);
            int overloadId = overloads.Create(new FacultyOverloadRequest { FacultyId = faculty.UserId, SubjectId = subject.SubjectId, RequestedUnits = 3, CurrentUnits = 24, MaximumUnits = 24, Reason = "Test" });
            overloads.SetStatus(overloadId, "Rejected");
            Check(overloads.GetForFaculty(faculty.UserId).Single().Status == "Rejected", "Overload request creation, review and retrieval");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("INSERT INTO FacultyProfilePreferences (FacultyId, ContactNumber, ConsultationHours) VALUES (@id, '123', 'Monday') ON DUPLICATE KEY UPDATE ContactNumber='456'; SELECT ContactNumber FROM FacultyProfilePreferences WHERE FacultyId=@id", connection))
            {
                command.Parameters.AddWithValue("@id", faculty.UserId); connection.Open();
                Check(Convert.ToString(command.ExecuteScalar()) == "123", "Faculty profile preferences");
            }
            Check(new AuditLogRepository(factory).GetAll().Count > 0, "Audit log persistence");
            string backupPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "integration-backup.sql");
            DatabaseBackup.Create(factory, backupPath);
            Check(File.ReadAllText(backupPath).Contains("CREATE TABLE"), "mysqldump exports a SQL backup");
            new DbConnectionFactory(factory.ConnectionString + ";Application Name=SchemaRerun;").EnsureSchema();
            Check(users.GetAll().Count == 2, "Schema rerun preserves existing data");
            Console.WriteLine("All MySQL integration checks passed.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
