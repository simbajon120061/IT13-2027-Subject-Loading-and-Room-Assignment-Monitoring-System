using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;

internal static class ScheduleWorkflowRegression
{
    private static int checks;
    private static readonly BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
    private sealed class RecordingConflictChecker : IScheduleConflictChecker
    {
        private readonly ScheduleConflictChecker inner = new ScheduleConflictChecker();
        public int ConflictChecks { get; private set; }
        public int RoomChecks { get; private set; }
        public int LoadChecks { get; private set; }
        public IList<Schedule> FindConflicts(Schedule candidate, IEnumerable<Schedule> existing, int excludedScheduleId = 0)
        {
            ConflictChecks++;
            return inner.FindConflicts(candidate, existing, excludedScheduleId);
        }
        public void ValidateRoomCapacity(Schedule schedule, IEnumerable<RoomRecord> rooms)
        {
            RoomChecks++;
            inner.ValidateRoomCapacity(schedule, rooms);
        }
        public void ValidateFacultyLoad(FacultyLoad load)
        {
            LoadChecks++;
            inner.ValidateFacultyLoad(load);
        }
    }
    private sealed class PreviewContext : LicenseContext { public override LicenseUsageMode UsageMode { get { return LicenseUsageMode.Designtime; } } }
    private static void Check(bool result, string message) { if (!result) throw new Exception(message); checks++; Console.WriteLine("PASS: " + message); }
    private static T Field<T>(object target, string name) { return (T)target.GetType().GetField(name, Flags).GetValue(target); }
    private static void Call(object target, string method, params object[] args) { target.GetType().GetMethod(method, Flags).Invoke(target, args); }
    private static Subject Subject(SubjectRepository repository, int department, string code)
    {
        var subject = new Subject { Code = code, Title = code + " subject", DepartmentId = department, LectureHours = 3, ActiveThisTerm = true, Status = "Active" };
        subject.SubjectId = repository.Add(subject);
        return subject;
    }
    private static Schedule Class(ScheduleRepository repository, Subject subject, int faculty, string section, string days, int hour, string room)
    {
        var schedule = new Schedule { SubjectId = subject.SubjectId, FacultyId = faculty, Section = section, Days = days, StartTime = TimeSpan.FromHours(hour), EndTime = TimeSpan.FromHours(hour + 1), Room = room, ExpectedEnrollment = 25 };
        schedule.ScheduleId = repository.Add(schedule);
        return schedule;
    }
    private static Schedule Read(ScheduleRepository repository, Schedule schedule) { return repository.GetAll().Single(s => s.ScheduleId == schedule.ScheduleId); }
    private static bool Rejects(Action action) { try { action(); return false; } catch (InvalidOperationException) { return true; } }
    private static void CheckConflictPage(bool hasConflict)
    {
        var previous = LicenseManager.CurrentContext;
        LicenseManager.CurrentContext = new LicenseContext();
        try
        {
            using (var monitor = new RegistrarConflictMonitoringControl())
            using (var host = new Form { ClientSize = new Size(1550, 820), Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) })
            {
                monitor.Dock = DockStyle.Fill;
                host.Controls.Add(monitor);
                host.Show();
                Application.DoEvents();
                Check((Field<IList>(monitor, "activeIssues").Count > 0) == hasConflict,
                    hasConflict ? "Saved conflict draft is also visible on the Conflict page" : "Resolved schedules are removed from the Conflict page");
                Check(Field<IEnumerable>(monitor, "schedules").Cast<Schedule>().All(s => s.StatusText != "Cancelled"), "Conflict page excludes cancelled schedules");
            }
        }
        finally { LicenseManager.CurrentContext = previous; }
    }
    [STAThread]
    public static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            var factory = DbConnectionFactory.Default;
            if (!new MySqlConnectionStringBuilder(factory.ConnectionString).Database.StartsWith("slrams_test_", StringComparison.Ordinal)) throw new InvalidOperationException("Use a fresh disposable slrams_test_... database.");
            factory.EnsureSchema();
            var departments = new DepartmentRepository(factory);
            Check(departments.GetAll().Count == 0, "Test database starts empty");
            var department = new Department { Code = "FLOW", Name = "Workflow Department" };
            departments.Save(department);
            var users = new UserRepository(factory);
            var manager = new UserManager(users);
            manager.EnsureDefaultAdmin();
            var first = new Faculty { Username = "firstfaculty", FullName = "First Teacher", Email = "first@school.edu", DepartmentId = department.DepartmentId };
            first.UserId = manager.CreateUser(first, "Teacher@123");
            var second = new Faculty { Username = "secondfaculty", FullName = "Second Teacher", Email = "second@school.edu", DepartmentId = department.DepartmentId };
            second.UserId = manager.CreateUser(second, "Teacher@123");
            new AcademicTermRepository(factory).Save(new AcademicTerm { Name = "Workflow Term", StartDate = new DateTime(2027, 8, 1), EndDate = new DateTime(2027, 12, 20), IsCurrent = true });
            var subjects = new SubjectRepository(factory);
            var baseSubject = Subject(subjects, department.DepartmentId, "A-BASE");
            var targetSubject = Subject(subjects, department.DepartmentId, "Z-TARGET");
            var clearSubject = Subject(subjects, department.DepartmentId, "C-CLEAR");
            var mondaySubject = Subject(subjects, department.DepartmentId, "B-MONDAY");
            var checker = new RecordingConflictChecker();
            var schedules = new ScheduleRepository(factory, checker);
            var baseline = Class(schedules, baseSubject, first.UserId, "BASE", "Tuesday,Thursday", 8, "R101");
            Check(checker.ConflictChecks > 0 && checker.RoomChecks > 0 && checker.LoadChecks > 0,
                "Schedule creation uses the supplied conflict, room, and load validator");
            var target = Class(schedules, targetSubject, 0, "TARGET", "Tue/Thu", 8, "R102");
            Check(Rejects(() => schedules.AssignFaculty(target.ScheduleId, first.UserId)), "Normal Faculty Loading still rejects faculty time collisions");
            Check(Read(schedules, target).FacultyId == 0, "Rejected assignment leaves the class unassigned");
            schedules.AssignFaculty(target.ScheduleId, first.UserId, true);
            Check(Read(schedules, target).StatusText == "Conflict" && Read(schedules, target).FacultyId == first.UserId, "Schedule creation retains a conflicting selection as a conflict draft");
            Check(schedules.GetAll().Count == 2, "Selecting an existing class does not create another schedule record");
            Check(schedules.RecheckConflicts() == 2 && Read(schedules, baseline).StatusText == "Conflict", "Run Conflict Check flags both sides of the collision");
            Check(Rejects(() => schedules.SetStatus(target.ScheduleId, "Published")), "Individual publication cannot bypass a live conflict");
            var clear = Class(schedules, clearSubject, 0, "CLEAR", "Friday", 13, "R101");
            schedules.AssignFaculty(clear.ScheduleId, second.UserId, true);
            Check(Read(schedules, clear).StatusText == "Draft" && schedules.FindConflicts(Read(schedules, clear), clear.ScheduleId).Count == 0, "A clear selection becomes a ready draft in the schedule");
            var monday = Class(schedules, mondaySubject, second.UserId, "TARGET", "Monday", 13, "R102");
            Check(Rejects(() => schedules.PublishSection("TARGET")), "Publishing checks the entire section for conflicts");
            Check(Read(schedules, monday).StatusText == "Draft" && Read(schedules, target).StatusText == "Conflict", "Failed section publication does not partially publish its clear classes");
            var unassigned = Class(schedules, mondaySubject, 0, "UNASSIGNED", "Saturday", 10, "R103");
            Check(Rejects(() => schedules.PublishSection("UNASSIGNED")), "Publication requires faculty assignments");
            var cancelled = Class(schedules, mondaySubject, first.UserId, "CANCELLED", "Tuesday", 8, "R101");
            schedules.SetStatus(cancelled.ScheduleId, "Cancelled");
            Check(schedules.RecheckConflicts() == 2 && Read(schedules, cancelled).StatusText == "Cancelled", "Conflict check ignores cancelled classes and never reactivates them");
            var alias = new Schedule { Days = "TTh", StartTime = TimeSpan.FromHours(8), EndTime = TimeSpan.FromHours(9) };
            Check(alias.Overlaps(baseline), "TTh and full weekday names are treated as the same days");
            Check(new TimeSlot { Days = "MWF" }.DayTokens().SequenceEqual(new[] { "MONDAY", "WEDNESDAY", "FRIDAY" }), "Compact weekday patterns normalize consistently");

            LicenseManager.CurrentContext = new PreviewContext();
            using (var page = new RegistrarScheduleManagementControl())
            using (var host = new Form { ClientSize = new Size(1550, 820), Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) })
            {
                host.Controls.Add(page);
                page.Dock = DockStyle.Fill;
                host.Show();
                Application.DoEvents();
                page.GetType().GetField("repository", Flags).SetValue(page, schedules);
                Field<ComboBox>(page, "scheduleViewFilter").SelectedItem = "Monday";
                Call(page, "ShowScheduleResult", target);
                Check(Convert.ToString(Field<ComboBox>(page, "sectionPicker").SelectedItem).Contains("TARGET"), "After selection the page opens the chosen class's section");
                Check(Field<Schedule>(page, "selectedSchedule").ScheduleId == target.ScheduleId, "Selected class is highlighted after automatic refresh");
                Check(Field<FlowLayoutPanel>(page, "conflictList").Visible && Field<Label>(page, "timetableStatus").Text.Contains("Conflict detected"), "Conflict draft appears immediately in the Detected Conflicts panel");
                Field<ComboBox>(page, "scheduleViewFilter").SelectedItem = "Monday";
                Check(!Field<Button>(page, "btnPublish").Enabled && Field<FlowLayoutPanel>(page, "conflictList").Visible, "Monday filter cannot hide Tuesday conflicts or enable publication");
                CheckConflictPage(true);
                Call(page, "ShowScheduleResult", clear);
                Check(Convert.ToString(Field<ComboBox>(page, "sectionPicker").SelectedItem).Contains("CLEAR") && Field<Schedule>(page, "selectedSchedule").ScheduleId == clear.ScheduleId, "Conflict-free class automatically opens in its timetable");
                Check(!Field<FlowLayoutPanel>(page, "conflictList").Visible && Field<Label>(page, "conflictEmpty").Text.Contains("ready"), "Clear class receives a ready message instead of the generic draft popup");
                Check(Field<Button>(page, "btnPublish").Enabled, "Clear, fully assigned section enables Publish Schedule");
                Call(page, "BtnCheckConflicts_Click", page, EventArgs.Empty);
                Check(Convert.ToString(Field<ComboBox>(page, "sectionPicker").SelectedItem).Contains("CLEAR") && Field<Label>(page, "timetableStatus").Text.Contains("Check complete"), "Run Conflict Check executes and preserves the current section");
                schedules.UpdateAssignment(target.ScheduleId, "Friday", TimeSpan.FromHours(9), TimeSpan.FromHours(10), "R102");
                Call(page, "ShowScheduleResult", target);
                Check(Read(schedules, baseline).StatusText == "Draft" && Read(schedules, target).StatusText == "Draft", "Resolving a collision automatically clears stale conflict statuses");
                Check(!Field<FlowLayoutPanel>(page, "conflictList").Visible, "Resolved class no longer appears in the conflict panel");
                CheckConflictPage(false);
            }
            Check(schedules.PublishSection("TARGET") == 2 && schedules.GetAll().Where(s => s.Section == "TARGET").All(s => s.StatusText == "Published"), "Publish Schedule publishes all validated classes in the selected section");
            Check(schedules.Search("", first.UserId, "TARGET", "", "Published").Count == 1, "Published class is available to faculty schedule queries");
            schedules.RecheckConflicts();
            Check(schedules.GetAll().Where(s => s.Section == "TARGET").All(s => s.StatusText == "Published"), "Rechecking a clear published section preserves publication");
            Console.WriteLine(checks + " schedule workflow checks passed.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex.GetType().Name + ": " + ex.Message); return 1; }
    }
}
