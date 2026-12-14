using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;

internal static class RequirementsRegression
{
    private static int checks;
    private static void Check(bool result, string message)
    {
        if (!result)
            throw new Exception(message);
        checks++;
        Console.WriteLine("PASS: " + message);
    }

    private static void Reject(Action action, string message)
    {
        bool rejected = false;
        try
        {
            action();
        }
        catch (InvalidOperationException)
        {
            rejected = true;
        }
        catch (ArgumentException)
        {
            rejected = true;
        }

        Check(rejected, message);
    }

    private static Schedule Block(string section, string days, int start, int end, string room, int count = 30)
    {
        return new Schedule
        {
            Section = section,
            Days = days,
            StartTime = TimeSpan.FromHours(start),
            EndTime = TimeSpan.FromHours(end),
            Room = room,
            ExpectedEnrollment = count
        };
    }

    private static T Field<T>(object target, string name)
        where T : class
    {
        return target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target) as T;
    }

    private static void Capture(Control control, string name)
    {
        string folder = Path.Combine(Path.GetTempPath(), "SlramsPdfReview-20261215");
        Directory.CreateDirectory(folder);
        Form dialog = control as Form;
        if (dialog != null)
        {
            dialog.ShowInTaskbar = false;
            dialog.StartPosition = FormStartPosition.Manual;
            dialog.Location = new System.Drawing.Point(-30000, -30000);
            dialog.Opacity = 0;
            dialog.Show();
            CreateHandles(control);
            Application.DoEvents();
            using (var bitmap = new System.Drawing.Bitmap(control.Width, control.Height))
            {
                control.DrawToBitmap(bitmap, control.ClientRectangle);
                bitmap.Save(Path.Combine(folder, name + ".png"));
            }

            dialog.Hide();
        }
        else
            using (var host = new Form
            {
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Location = new System.Drawing.Point(-30000, -30000),
                Opacity = 0,
                ClientSize = control.Size
            }

            )
            {
                host.Controls.Add(control);
                host.Show();
                CreateHandles(control);
                Application.DoEvents();
                using (var bitmap = new System.Drawing.Bitmap(control.Width, control.Height))
                {
                    control.DrawToBitmap(bitmap, control.ClientRectangle);
                    bitmap.Save(Path.Combine(folder, name + ".png"));
                }

                host.Controls.Remove(control);
            }
    }

    private static void CreateHandles(Control control)
    {
        var handle = control.Handle;
        foreach (Control child in control.Controls)
            CreateHandles(child);
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var factory = DbConnectionFactory.Default;
            Check(new MySqlConnectionStringBuilder(factory.ConnectionString).Database.StartsWith("slrams_test_"), "Regression checks use a disposable test database");
            var schedules = new ScheduleRepository(factory);
            var offerings = new SubjectOfferingRepository(factory);
            var terms = new AcademicTermRepository(factory);
            var term = terms.GetAll().Single(item => item.IsCurrent);
            var department = new DepartmentRepository(factory).GetAll().Single();
            var program = new AcademicProgramRepository(factory).GetByDepartment(department.DepartmentId).Single();
            var subjects = new SubjectRepository(factory);
            var originalSubject = subjects.Search("IT101", "", "", "").Single();
            var subject = new Subject
            {
                Code = "IT202",
                Title = "Two plus one",
                DepartmentId = department.DepartmentId,
                ProgramId = program.ProgramId,
                Units = 3,
                LectureUnits = 2,
                LabUnits = 1,
                Status = "Active",
                ActiveThisTerm = true,
                YearLevel = "2nd Year"
            };
            subject.SubjectId = subjects.Add(subject);
            var reloaded = subjects.Search("IT202", "", "", "").Single();
            Check(reloaded.ProgramId == program.ProgramId && reloaded.LectureUnits == 2 && reloaded.LabUnits == 1 && reloaded.LabHours == 3 && reloaded.Units == 3, "Program and 2+1 subject units preserve the existing lab-hour conversion");
            var rooms = new RoomRepository(factory);
            rooms.Add(new RoomRecord { Name = "SMALL", Capacity = 20, RoomType = "Lecture", IsActive = true });
            rooms.Add(new RoomRecord { Name = "OFFLINE", Capacity = 40, RoomType = "Lecture", IsActive = false });
            Func<string, SubjectOffering> offering = section => new SubjectOffering
            {
                SubjectId = subject.SubjectId,
                AcademicTermId = term.AcademicTermId,
                ProgramId = program.ProgramId,
                YearLevel = "2nd Year",
                Sections = section,
                Status = "Active"
            };
            var first = offering("IT-2A");
            offerings.SaveWithSchedules(first, new[] { Block("IT-2A", "MWF", 13, 15, "R102"), Block("IT-2A", "Tuesday", 15, 16, "R102") });
            var firstBlocks = schedules.GetAll().Where(item => item.SubjectOfferingId == first.SubjectOfferingId).ToList();
            Check(firstBlocks.Count == 2 && firstBlocks.All(item => item.FacultyId == 0), "Scheduled offering exists without faculty and supports separate 2+1 blocks");
            Check(firstBlocks.All(item => item.AcademicTermId == term.AcademicTermId), "Offering blocks persist the chosen academic term");
            var second = offering("IT-2B");
            offerings.SaveWithSchedules(second, new[] { Block("IT-2B", "TTh", 13, 15, "R102") });
            Check(schedules.GetAll().Any(item => item.SubjectOfferingId == second.SubjectOfferingId), "PDF example: TTh may reuse a room occupied on MWF");
            int originalCount = offerings.GetAll().Count;
            var conflicting = offering("IT-2C");
            Reject(() => offerings.SaveWithSchedules(conflicting, new[] { Block("IT-2C", "Monday,Wednesday", 14, 16, "R102") }), "PDF example: overlapping MWF room assignment is rejected");
            Check(offerings.GetAll().Count == originalCount, "Rejected offering does not leave partial records");
            new SystemSettingsStore(factory).Save(new Dictionary<string, string> { { "BlockRoomConflicts", "False" }, { "BlockFacultyConflicts", "False" }, { "BlockSectionConflicts", "False" } });
            var directConflict = Block("DIRECT", "Monday", 14, 16, "R102");
            directConflict.SubjectId = subject.SubjectId;
            Reject(() => schedules.Add(directConflict), "Direct class creation blocks overlaps even if legacy conflict switches are off");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Thu", 10, 12, "SMALL") }), "Capacity is validated before saving an offering");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Thu", 10, 12, "OFFLINE") }), "Inactive room is rejected");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Thu", 10, 12, "UNKNOWN", 0) }), "Unknown room is rejected even with zero enrollment");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Funday", 10, 12, null) }), "Invalid day is rejected");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Thu", 12, 10, null) }), "Reversed time range is rejected");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Thu", 6, 8, null) }), "Campus operating hours are enforced at save time");
            Reject(() => offerings.SaveWithSchedules(offering("IT-2C"), new[] { Block("IT-2C", "Thu", 10, 12, null), Block("IT-2C", "Thursday", 11, 13, null) }), "Overlapping unsaved blocks are validated against each other");
            var teacher = new UserRepository(factory).Search("", UserRole.Faculty, UserStatus.Active).Single();
            schedules.AssignFaculty(firstBlocks[0].ScheduleId, teacher.UserId);
            firstBlocks = schedules.GetAll().Where(item => item.SubjectOfferingId == first.SubjectOfferingId).ToList();
            Check(firstBlocks.All(item => item.FacultyId == teacher.UserId), "Faculty loading assigns all blocks of the existing offering and section");
            Check(schedules.GetAll().Count == 4, "Faculty loading updates existing schedules without creating duplicates");
            Reject(() => schedules.AssignFaculty(firstBlocks[0].ScheduleId, teacher.UserId), "Already assigned offering cannot be assigned twice");
            var noRoom = offering("IT-3A");
            offerings.SaveWithSchedules(noRoom, new[] { Block("IT-3A", "Monday", 14, 15, null) });
            var noRoomBlock = schedules.GetAll().Single(item => item.SubjectOfferingId == noRoom.SubjectOfferingId);
            Check(noRoomBlock.FacultyId == 0 && string.IsNullOrWhiteSpace(noRoomBlock.Room), "Offering may defer both faculty and room assignment");
            Check(!new FacultyLoadingService().AvailableOfferings(teacher.UserId, schedules.GetAll(), offerings.GetAll()).Any(item => item.SubjectOfferingId == noRoom.SubjectOfferingId), "Preventive filtering hides faculty schedule conflicts");
            Reject(() => schedules.AssignFaculty(noRoomBlock.ScheduleId, teacher.UserId), "Final validation rejects faculty conflicts when filtering is bypassed");
            Reject(() => schedules.SetStatus(noRoomBlock.ScheduleId, "Published"), "Incomplete offering cannot be published");
            Reject(() => schedules.UpdateAssignment(firstBlocks[0].ScheduleId, "Monday", TimeSpan.FromHours(13), TimeSpan.FromHours(15), "SMALL"), "Room reassignment rechecks enrollment capacity");
            var aliases = new ScheduleConflictChecker().FindConflicts(Block("S1", "Monday", 8, 10, "X"), new[] { Block("S2", "Mon", 9, 11, "X") });
            Check(aliases.Count == 1, "Full weekday names and abbreviations share the same conflict key");
            Check(!Block("S1", "Mon", 8, 10, "X").Overlaps(Block("S2", "Monday", 10, 12, "X")), "Adjacent time slots are allowed");
            var differentTerm = Block("S2", "Monday", 8, 10, "X");
            differentTerm.AcademicTermId = term.AcademicTermId + 100;
            var thisTerm = Block("S1", "Mon", 8, 10, "X");
            thisTerm.AcademicTermId = term.AcademicTermId;
            Check(!thisTerm.Overlaps(differentTerm), "Different academic terms do not conflict");
            var secondBlock = schedules.GetAll().Single(item => item.SubjectOfferingId == second.SubjectOfferingId);
            schedules.AssignFaculty(secondBlock.ScheduleId, teacher.UserId);
            var load = schedules.GetAll().Where(item => item.FacultyId == teacher.UserId).GroupBy(item => item.LoadKey).Count();
            Check(load == 3, "Multiple blocks count once per subject and section in faculty load");
            var beforeCancellation = schedules.GetAll().Count;
            offerings.Delete(second.SubjectOfferingId);
            Check(schedules.GetAll().Count == beforeCancellation - 1 && offerings.GetAll().Single(item => item.SubjectOfferingId == second.SubjectOfferingId).StatusText == "Cancelled", "Cancellation releases schedule slots and retains the offering record");
            Check(schedules.GetAll(0, true).Any(item => item.SubjectOfferingId == second.SubjectOfferingId && item.StatusText == "Cancelled"), "Cancelled schedule history is retained");
            var concurrentA = offering("RACE-A");
            var concurrentB = offering("RACE-B");
            Func<SubjectOffering, bool> concurrentSave = item =>
            {
                try
                {
                    offerings.SaveWithSchedules(item, new[] { Block(item.Sections, "Friday", 10, 11, "R102") });
                    return true;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            };
            var writeA = Task.Run(() => concurrentSave(concurrentA));
            var writeB = Task.Run(() => concurrentSave(concurrentB));
            Task.WaitAll(writeA, writeB);
            Check(new[] { writeA.Result, writeB.Result }.Count(success => success) == 1, "Concurrent confirmations cannot double-book the same room");
            offerings.Delete(writeA.Result ? concurrentA.SubjectOfferingId : concurrentB.SubjectOfferingId);
            var newTerm = new AcademicTerm
            {
                Name = "Future Test",
                StartDate = new DateTime(2027, 1, 1),
                EndDate = new DateTime(2027, 5, 1)
            };
            terms.Save(newTerm);
            Reject(() => offerings.SaveWithSchedules(offering("OLD"), new[] { Block("OLD", "Fri", 8, 10, null) }), "Noncurrent term cannot receive new active offerings");
            terms.Save(term);
            using (var catalog = new RegistrarSubjectManagementControl())
            {
                catalog.Size = new System.Drawing.Size(1280, 760);
                catalog.CreateControl();
                catalog.PerformLayout();
                catalog.GetType().GetMethod("RegistrarSubjectManagementControl_Load", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(catalog, new object[] { null, EventArgs.Empty });
                Check(Field<ComboBox>(catalog, "cboProgramFilter").Width > 50, "Subject catalog constructs with program filtering");
                Check(Field<DataGridView>(catalog, "dgvSubjects").Height > 400, "Subject catalog gives the table the available page height");
                Check(Field<DataGridView>(catalog, "dgvSubjects").Rows.Count == 2, "Subject catalog loads current department subjects");
                foreach (var size in new[]
                {
                    new System.Drawing.Size(1000, 600),
                    new System.Drawing.Size(1280, 760),
                    new System.Drawing.Size(1536, 850)
                }

                )
                {
                    catalog.Size = size;
                    catalog.PerformLayout();
                    Button add = Field<Button>(catalog, "btnAdd");
                    Check(add.Right <= add.Parent.ClientSize.Width, "Subject catalog actions fit at " + size.Width + "px");
                }

                catalog.Size = new System.Drawing.Size(1280, 760);
                catalog.PerformLayout();
                Capture(catalog, "subject-catalog");
            }

            using (var subjectEditor = new SubjectForm(reloaded))
            {
                Check(Field<ComboBox>(subjectEditor, "cboProgram").SelectedValue != null && Convert.ToInt32(Field<ComboBox>(subjectEditor, "cboProgram").SelectedValue) == program.ProgramId, "Existing subject popup preserves its program selection");
                Capture(subjectEditor, "subject-editor");
            }

            using (var page = new RegistrarSubjectOfferingsControl())
            {
                page.Size = new System.Drawing.Size(1280, 760);
                page.CreateControl();
                page.PerformLayout();
                page.GetType().GetMethod("LoadData", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(page, null);
                Check(Field<ComboBox>(page, "termFilter").SelectedItem is AcademicTerm, "Offerings page selects the active academic term");
                Check(Field<DataGridView>(page, "grid").Rows.Count > 0, "Offerings table binds term-scoped records");
                Capture(page, "subject-offerings");
            }

            using (var page = new RegistrarSubjectLoadingControl())
            {
                page.Size = new System.Drawing.Size(1280, 760);
                page.CreateControl();
                page.PerformLayout();
                page.GetType().GetMethod("LoadData", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(page, null);
                Check(Field<DataGridView>(page, "dgvFacultyLoad").Rows.Count == 1, "Faculty loading binds active faculty");
                Check(Field<ComboBox>(page, "cboSubject").Items.Count == 0, "Faculty offering picker hides a conflicting remaining offering");
                foreach (var size in new[]
                {
                    new System.Drawing.Size(1000, 600),
                    new System.Drawing.Size(1280, 760),
                    new System.Drawing.Size(1536, 850)
                }

                )
                {
                    page.Size = size;
                    page.PerformLayout();
                    Button assign = Field<Button>(page, "btnAssignSubject");
                    Check(assign.Bottom <= assign.Parent.ClientSize.Height, "Faculty assignment action fits at " + size.Width + "px");
                }

                page.Size = new System.Drawing.Size(1280, 760);
                page.PerformLayout();
                Capture(page, "faculty-loading");
            }

            using (var page = new RegistrarScheduleManagementControl())
            {
                page.Size = new System.Drawing.Size(1280, 760);
                page.CreateControl();
                page.PerformLayout();
                page.GetType().GetMethod("RegistrarScheduleManagementControl_Load", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(page, new object[] { null, EventArgs.Empty });
                ComboBox selection = Field<ComboBox>(page, "sectionPicker");
                selection.SelectedItem = selection.Items.Cast<object>().First(item => item.ToString().Contains("IT-2A"));
                ComboBox view = Field<ComboBox>(page, "scheduleViewFilter");
                view.SelectedItem = "Monday";
                TableLayoutPanel calendar = Field<TableLayoutPanel>(page, "weeklyGrid");
                Check(calendar.ColumnCount == 7, "Calendar retains Monday through Saturday headings");
                Check(calendar.RowCount >= 10, "Calendar shows time intervals including vacant slots");
                Check(calendar.Controls.OfType<FlowLayoutPanel>().Any(cell => cell.Controls.Cast<Control>().Any(tile => tile.Tag is Schedule)), "Monday view displays its assigned classes");
                Check(calendar.Controls.OfType<FlowLayoutPanel>().Where(cell => calendar.GetColumn(cell) != 1).All(cell => !cell.Controls.Cast<Control>().Any(tile => tile.Tag is Schedule)), "Monday view fills Monday only");
                Check(calendar.Controls.OfType<FlowLayoutPanel>().All(cell => !cell.AutoScroll), "Timetable cells remain without scrollbars");
                ComboBox scope = Field<ComboBox>(page, "viewByFilter");
                foreach (string kind in new[]
                {
                    "By Faculty",
                    "By Room",
                    "By Subject"
                }

                )
                {
                    scope.SelectedItem = kind;
                    Check(Field<ComboBox>(page, "sectionPicker").Items.Count > 0, "Calendar supports " + kind);
                }

                scope.SelectedIndex = 0;
                Capture(page, "schedule-calendar");
            }

            using(var reports = new RegistrarReportsPageControl())
            {
                var flags=BindingFlags.Instance|BindingFlags.NonPublic;
                reports.GetType().GetField("faculty",flags).SetValue(reports,new List<User>{teacher});
                reports.GetType().GetField("schedules",flags).SetValue(reports,schedules.GetAll());
                reports.GetType().GetField("subjectsById",flags).SetValue(reports,subjects.Search("","","","").ToDictionary(item=>item.SubjectId));
                reports.GetType().GetField("facultyLoadRepository",flags).SetValue(reports,new FacultyLoadRepository(factory));
                var method=reports.GetType().GetMethod("BuildCardReport",flags);
                object report=method.Invoke(reports,new object[]{"Faculty Loading Report"});
                var rows=(List<string[]>)report.GetType().GetProperty("Rows").GetValue(report,null);
                Check(rows.Single()[3]=="6","Faculty report counts multi-block subject units once");
                reports.GetType().GetField("schedules",flags).SetValue(reports,new List<Schedule>{Block("UNASSIGNED-A","Mon",8,10,null),Block("UNASSIGNED-B","Monday",8,10,null)});
                report=method.Invoke(reports,new object[]{"Conflict Audit Report"});
                rows=(List<string[]>)report.GetType().GetProperty("Rows").GetValue(report,null);
                Check(rows.Count==1 && rows[0][0]=="No overlaps found","Unassigned faculty and rooms do not create false report conflicts");
            }
            var editorType = typeof(RegistrarSubjectOfferingsControl).Assembly.GetType("SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.SubjectOfferingEditorDialog");
            using (var editor = (Form)Activator.CreateInstance(editorType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new object[] { first, subjects.Search("", "", "", "Active"), new List<AcademicProgram> { program }, new List<Department> { department }, terms.GetAll(), term }, null))
            {
                editor.CreateControl();
                editor.PerformLayout();
                Check(editor.Controls.Count > 0, "Offering editor constructs with existing unassigned and assigned blocks");
                Capture(editor, "offering-editor");
            }

            // Simulate the previous schema on this disposable database, then exercise the additive upgrade.
            int retainedSchedules = schedules.GetAll(0, true).Count;
            var retainedNames = new UserRepository(factory).GetAll().ToDictionary(item => item.UserId, item => item.FullName);
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var command = new MySqlCommand("UPDATE Schedules SET FacultyId=" + teacher.UserId + " WHERE FacultyId IS NULL; UPDATE Schedules SET Room='R102' WHERE Room IS NULL; ALTER TABLE Schedules DROP FOREIGN KEY FK_Schedules_Faculty, MODIFY COLUMN FacultyId INT NOT NULL, ADD CONSTRAINT FK_Schedules_Faculty_Legacy FOREIGN KEY(FacultyId) REFERENCES Users(UserId); ALTER TABLE Schedules DROP FOREIGN KEY FK_Schedules_Rooms, MODIFY COLUMN Room VARCHAR(50) NOT NULL, ADD CONSTRAINT FK_Schedules_Rooms_Legacy FOREIGN KEY(Room) REFERENCES Rooms(Name) ON UPDATE CASCADE; ALTER TABLE Schedules DROP FOREIGN KEY FK_Schedules_Offerings; ALTER TABLE Schedules DROP COLUMN SubjectOfferingId; ALTER TABLE Subjects DROP FOREIGN KEY FK_Subjects_Programs; ALTER TABLE Subjects DROP COLUMN ProgramId", connection))
                    command.ExecuteNonQuery();
                using (var command = new MySqlCommand(@"ALTER TABLE Users ADD COLUMN FullName VARCHAR(150) NULL;
                    UPDATE Users SET FullName=TRIM(CONCAT_WS(' ',first_name,NULLIF(middle_name,''),last_name));
                    ALTER TABLE Users DROP COLUMN first_name,DROP COLUMN middle_name,DROP COLUMN last_name,MODIFY COLUMN FullName VARCHAR(150) NOT NULL", connection))
                    command.ExecuteNonQuery();
            }

            var migrated = new DbConnectionFactory(factory.ConnectionString + ";Application Name=PdfLegacyUpgrade;");
            migrated.EnsureSchema();
            Check(new ScheduleRepository(migrated).GetAll(0, true).Count == retainedSchedules, "Schema upgrade preserves existing schedule records");
            Check(new ScheduleRepository(migrated).GetAll(0, true).Where(item => item.Section == "IT-2A").All(item => item.SubjectOfferingId == first.SubjectOfferingId), "Legacy schedules link to an offering only when the match is unambiguous");
            Check(new UserRepository(migrated).GetAll().All(item => retainedNames[item.UserId] == item.FullName), "Existing account names survive the legacy FullName upgrade");
            var migratedUsers = new UserRepository(migrated);
            int migratedUserId = new UserManager(migratedUsers).CreateUser(new Faculty { Username = "migration.teacher", FullName = "Migration Teacher", Email = "migration@school.edu", DepartmentId = department.DepartmentId }, "Teacher@123");
            Check(migratedUsers.GetById(migratedUserId).FullName == "Migration Teacher", "New accounts can be created after the legacy name upgrade");
            Console.WriteLine("All " + checks + " PDF requirement regression checks passed.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}
