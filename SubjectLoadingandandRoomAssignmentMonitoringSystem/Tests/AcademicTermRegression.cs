using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;

internal static class AcademicTermRegression
{
    private static int checks;
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        checks++;
        Console.WriteLine("PASS: " + description);
    }
    private static T Field<T>(object target, string name)
    {
        return (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    }
    private static void Call(object target, string name, params object[] args)
    {
        target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, args);
    }
    private static void Sql(DbConnectionFactory factory, string sql)
    {
        using (var connection = factory.CreateConnection())
        using (var command = new MySqlCommand(sql, connection)) { connection.Open(); command.ExecuteNonQuery(); }
    }
    private static Schedule NewSchedule(int subject, int faculty, string days, string section, string room)
    {
        return new Schedule { SubjectId = subject, FacultyId = faculty, Days = days, Section = section, Room = room,
            StartTime = TimeSpan.FromHours(8), EndTime = TimeSpan.FromHours(9), ExpectedEnrollment = 20 };
    }
    [STAThread]
    public static int Main()
    {
        try
        {
            var factory = DbConnectionFactory.Default;
            if (!new MySqlConnectionStringBuilder(factory.ConnectionString).Database.StartsWith("slrams_test_", StringComparison.Ordinal))
                throw new InvalidOperationException("Use a fresh disposable database named slrams_test_... .");
            factory.EnsureSchema();
            var departments = new DepartmentRepository(factory);
            Check(departments.GetAll().Count == 0, "Test database starts empty");
            var department = new Department { Code = "CS", Name = "Computer Studies" };
            departments.Save(department);
            var programRepository = new AcademicProgramRepository(factory);
            programRepository.Save(new AcademicProgram { DepartmentId = department.DepartmentId, Code = department.Code, Name = department.Name, IsActive = true });
            var program = programRepository.GetByDepartment(department.DepartmentId).Single();
            var users = new UserRepository(factory);
            var manager = new UserManager(users);
            manager.EnsureDefaultAdmin();
            var faculty = new Faculty { Username = "termteacher", FullName = "Term Teacher", Email = "termteacher@school.edu", DepartmentId = department.DepartmentId };
            faculty.UserId = manager.CreateUser(faculty, "Teacher@123");
            var other = new Faculty { Username = "otherteacher", FullName = "Other Teacher", Email = "otherteacher@school.edu", DepartmentId = department.DepartmentId };
            other.UserId = manager.CreateUser(other, "Teacher@123");
            var subjects = new SubjectRepository(factory);
            var subject = new Subject { Code = "CS101", Title = "Computing", DepartmentId = department.DepartmentId,
                Units = 3, LectureUnits = 3, ActiveThisTerm = true, YearLevel = "1", Status = "Active" };
            subject.SubjectId = subjects.Add(subject);
            var terms = new AcademicTermRepository(factory);
            var first = new AcademicTerm { Name = "2nd Sem SY 2026-2027", StartDate = new DateTime(2027, 1, 11), EndDate = new DateTime(2027, 5, 21), IsCurrent = true };
            terms.Save(first);
            Check(first.AcademicTermId > 0 && terms.GetAll().Single().IsCurrent, "First term is created and activated");
            var offerings = new SubjectOfferingRepository(factory);
            offerings.Save(new SubjectOffering { SubjectId = subject.SubjectId, AcademicTermId = first.AcademicTermId, ProgramId = program.ProgramId, YearLevel = "1", Sections = "CS-1A", Status = "Active" });
            string oldOfferingCode = offerings.GetAll().Single().DisplayId;
            var schedules = new ScheduleRepository(factory);
            var monday = NewSchedule(subject.SubjectId, faculty.UserId, "Monday", "CS-1A", "R101");
            monday.ScheduleId = schedules.Add(monday);
            var tuesday = NewSchedule(subject.SubjectId, faculty.UserId, "Tuesday", "CS-1A", "R101");
            tuesday.ScheduleId = schedules.Add(tuesday);
            schedules.SetStatus(monday.ScheduleId, "Published");
            Check(schedules.GetAll().All(s => s.AcademicTermId == first.AcademicTermId), "New classes are linked to the active term");

            // Reproduce an existing database from before nullable faculty assignments and term preparation tracking.
            Sql(factory, "ALTER TABLE Schedules DROP FOREIGN KEY FK_Schedules_Faculty, MODIFY FacultyId INT NOT NULL, ADD CONSTRAINT FK_Schedules_Faculty_Legacy FOREIGN KEY (FacultyId) REFERENCES Users(UserId); ALTER TABLE AcademicTerms DROP COLUMN SchedulesInitialized; UPDATE Schedules SET AcademicTermId=NULL");
            new DbConnectionFactory(factory.ConnectionString + ";ConnectionTimeout=16;").EnsureSchema();
            Check(schedules.GetAll().Count == 2 && schedules.GetAll().All(s => s.FacultyId == faculty.UserId), "Existing schema upgrade retains schedule assignments");

            var second = new AcademicTerm { Name = "2nd Sem SY 2027-2028", StartDate = first.StartDate.AddYears(1), EndDate = first.EndDate.AddYears(1) };
            terms.Save(second);
            Check(terms.GetAll().Single(t => t.IsCurrent).AcademicTermId == first.AcademicTermId, "Saving an inactive term does not change the current term");
            terms.SwitchCurrent(second.AcademicTermId);
            var copied = schedules.GetAll();
            Check(terms.GetAll().Count(t => t.IsCurrent) == 1 && terms.GetAll().Single(t => t.IsCurrent).AcademicTermId == second.AcademicTermId, "Switch selects exactly one active term");
            Check(copied.Count == 2 && copied.All(s => s.FacultyId == 0 && s.Status == "Draft"), "New term retains all meeting blocks as unassigned drafts");
            Check(copied.All(s => s.ScheduleId != monday.ScheduleId && s.ScheduleId != tuesday.ScheduleId), "Copied schedules receive new class codes");
            Check(copied.All(s => s.SubjectId == subject.SubjectId && s.Room == "R101" && s.StartTime == monday.StartTime), "Copied blocks retain their subjects, rooms, and times");
            Check(subjects.Search("", "", "", "").Single().Code == "CS101", "Subject catalog and subject codes are retained");
            Check(offerings.GetAll().Count == 1 && offerings.GetAll().Single().DisplayId != oldOfferingCode, "New term receives a new offering code");
            Check(offerings.GetForTerm(first.AcademicTermId).Single().DisplayId == oldOfferingCode, "Previous term offering is preserved");
            Check(schedules.Search("", faculty.UserId, "", "", "").Count == 0, "Faculty current-term schedule starts empty");
            bool publicationRejected = false;
            try { schedules.SetStatus(copied[0].ScheduleId, "Published"); }
            catch (InvalidOperationException) { publicationRejected = true; }
            Check(publicationRejected, "Unassigned retained schedules cannot be published");
            var previous = schedules.GetForTerm(first.AcademicTermId);
            Check(previous.Count == 2 && previous.All(s => s.FacultyId == faculty.UserId) && previous.Any(s => s.Status == "Published"), "Previous term keeps its faculty assignments and publication status");
            Check(previous.All(s => s.AcademicTermId == first.AcademicTermId), "Legacy schedules are associated with their original term");
            terms.SwitchCurrent(second.AcademicTermId);
            Check(schedules.GetAll().Count == 2 && offerings.GetAll().Count == 1, "Switching to the same term does not duplicate data");
            var busy = NewSchedule(subject.SubjectId, other.UserId, "Monday", "CS-OTHER", "R102");
            busy.ScheduleId = schedules.Add(busy);
            bool rejected = false;
            try { schedules.AssignFaculty(copied[0].ScheduleId, other.UserId); }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected && schedules.GetAll().Where(s => s.Section == "CS-1A").All(s => s.FacultyId == 0), "Conflicting faculty assignment is rejected without partial changes");
            schedules.AssignFaculty(copied[0].ScheduleId, faculty.UserId);
            Check(Schedule.DistinctClasses(schedules.Search("", faculty.UserId, "", "", "")).Sum(s => subject.Units) == 3, "Multiple meeting blocks count once toward the faculty unit load");
            Check(schedules.Search("", faculty.UserId, "", "", "").Count == 2 && schedules.GetAll().Count == 3, "Registrar assigns existing meeting blocks without creating duplicate classes");
            rejected = false;
            try { schedules.AssignFaculty(copied[0].ScheduleId, other.UserId); }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "An already assigned class cannot be claimed twice");
            terms.SwitchCurrent(first.AcademicTermId);
            Check(schedules.GetAll().Count == 2 && schedules.Search("", faculty.UserId, "", "", "").Count == 2, "Switching back restores the original term's faculty schedules");
            terms.SwitchCurrent(second.AcademicTermId);
            Check(schedules.GetAll().Count == 3 && schedules.Search("", faculty.UserId, "", "", "").Count == 2, "Revisiting a term preserves its new assignments without copying again");
            int secondCount = schedules.GetAll().Count;
            rejected = false;
            try { terms.SwitchCurrent(int.MaxValue); }
            catch (InvalidOperationException) { rejected = true; }
            Check(rejected && terms.GetAll().Single(t => t.IsCurrent).AcademicTermId == second.AcademicTermId && schedules.GetAll().Count == secondCount, "Invalid term switch leaves the active term and schedules intact");
            Check(!previous[0].Overlaps(copied[0]), "Schedules from different terms do not conflict");
            Check(AcademicTermNaming.NextYear(first.Name, first.StartDate.Year) == "SY 2027-2028", "School year advances by one even when second semester starts in January");

            using (var page = new AcademicTermsAdminControl())
            using (var host = new Form { ClientSize = new Size(1550, 820), Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) })
            {
                page.Dock = DockStyle.Fill;
                host.Controls.Add(page);
                host.Show();
                Application.DoEvents();
                var year = Field<TextBox>(page, "academicYear");
                var start = Field<DateTimePicker>(page, "startDate");
                var end = Field<DateTimePicker>(page, "endDate");
                Check(year.Text == "SY 2028-2029" && start.Value.Date == second.StartDate.AddYears(1) && end.Value.Date == second.EndDate.AddYears(1), "New-term editor suggests the next academic year and dates");
                start.Value = new DateTime(2030, 8, 1);
                Check(year.Text == "SY 2030-2031", "Changing the new start year updates the automatic school year");
                year.Text = "SY 2040-2041";
                start.Value = new DateTime(2031, 8, 1);
                Check(year.Text == "SY 2040-2041", "Manually entered school year is not overwritten");
                Call(page, "PopulateEditor", second);
                Check(Field<Button>(page, "save").Text == "Save Term Changes" && start.Value.Date == second.StartDate, "Edit loads the existing term and dates");
                start.Value = second.StartDate.AddDays(1);
                Call(page, "SaveCurrentTerm", year.Text);
                Check(terms.GetAll().Single(t => t.AcademicTermId == second.AcademicTermId).StartDate == second.StartDate.AddDays(1) && schedules.GetAll().Count == secondCount, "Editing an active term date preserves its schedules");
                var grid = Field<DataGridView>(page, "grid");
                Check(((DataGridViewButtonColumn)grid.Columns["Action"]).Text == "Edit" && grid.Columns.Contains("SwitchTerm"), "Term table exposes separate Edit and Switch actions");
                using (var image = new Bitmap(host.Width, host.Height))
                {
                    host.DrawToBitmap(image, new Rectangle(Point.Empty, host.Size));
                    image.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "academic-terms-preview.png"));
                }
            }
            var third = new AcademicTerm { Name = "1st Sem SY 2029-2030", StartDate = new DateTime(2029, 8, 1), EndDate = new DateTime(2029, 12, 20) };
            terms.Save(third);
            third.StartDate = third.StartDate.AddDays(2);
            terms.Save(third);
            Check(terms.GetAll().Single(t => t.IsCurrent).AcademicTermId == second.AcademicTermId, "Editing an inactive term does not activate it");
            var concurrent = NewSchedule(subject.SubjectId, faculty.UserId, "Friday", "CS-CONCURRENT", "R103");
            Task.WaitAll(Task.Run(() => concurrent.ScheduleId = new ScheduleRepository(factory).Add(concurrent)),
                Task.Run(() => new AcademicTermRepository(factory).SwitchCurrent(third.AcademicTermId)));
            Check(schedules.GetForTerm(concurrent.AcademicTermId.Value).Any(s => s.ScheduleId == concurrent.ScheduleId), "Concurrent class save remains associated with its locked academic term");
            Check(terms.GetAll().Count(t => t.IsCurrent) == 1 && schedules.GetAll().Count == 4, "Concurrent term switch retains all subject schedules and one current term");
            var historical = new AcademicTerm { Name = "1st Sem SY 2025-2026", StartDate = new DateTime(2025, 8, 1), EndDate = new DateTime(2025, 12, 20) };
            terms.Save(historical);
            Sql(factory, "INSERT INTO Schedules (SubjectId,FacultyId,AcademicTermId,Section,Days,StartTime,EndTime,Room,ExpectedEnrollment,Status) SELECT SubjectId,FacultyId," + historical.AcademicTermId + ",Section,Days,StartTime,EndTime,Room,ExpectedEnrollment,Status FROM Schedules WHERE ScheduleId=" + monday.ScheduleId);
            terms.SwitchCurrent(historical.AcademicTermId);
            Check(schedules.GetAll().Count == 1 && offerings.GetAll().Count == 0 && schedules.GetAll()[0].FacultyId == faculty.UserId,
                "Previously scheduled historical term is reused without importing another term's offerings or classes");
            Console.WriteLine(checks + " academic term checks passed.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().Name + ": " + ex.Message);
            return 1;
        }
    }
}
