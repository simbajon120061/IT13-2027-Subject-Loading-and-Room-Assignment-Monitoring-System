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

internal static class DepartmentProgramsRegression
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

    private static void Reload(DepartmentsProgramsControl page, int departmentId)
    {
        page.GetType().GetMethod("LoadData", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(page, new object[] { (int?)departmentId });
        page.PerformLayout();
    }

    private static void AddSubject(SubjectRepository subjects, string code, int? departmentId)
    {
        subjects.Add(new Subject { Code = code, Title = code + " subject", DepartmentId = departmentId,
            Units = 3, LectureUnits = 3, YearLevel = "1st Year", Status = "Active", ActiveThisTerm = true });
    }

    private static Form ProgramDetails(AcademicProgram program)
    {
        var type = typeof(DepartmentsProgramsControl).GetNestedType("MajorManagementDialog", BindingFlags.NonPublic);
        var dialog = (Form)Activator.CreateInstance(type, new object[] { program });
        dialog.Opacity = 0;
        dialog.ShowInTaskbar = false;
        dialog.StartPosition = FormStartPosition.Manual;
        dialog.Location = new Point(-20000, -20000);
        dialog.Show();
        Application.DoEvents();
        CreateHandles(dialog);
        dialog.PerformLayout();
        return dialog;
    }

    private static void CreateHandles(Control control)
    {
        // Exercise real WinForms layout without displaying a window.
        var handle = control.Handle;
        control.PerformLayout();
        foreach (Control child in control.Controls) CreateHandles(child);
        control.PerformLayout();
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            var factory = DbConnectionFactory.Default;
            var options = new MySqlConnectionStringBuilder(factory.ConnectionString);
            if (!options.Database.StartsWith("slrams_test_", StringComparison.Ordinal))
                throw new InvalidOperationException("Use a fresh disposable database named slrams_test_... .");
            factory.EnsureSchema();
            var departments = new DepartmentRepository(factory);
            var programs = new AcademicProgramRepository(factory);
            Check(departments.GetAll().Count == 0, "Test database starts empty");

            var cs = new Department { Code = "BSCS", Name = "Computer Science" };
            departments.SaveWithDefaultProgram(cs);
            Check(cs.DepartmentId > 0, "New department identity returned after saving");
            var program = programs.GetByDepartment(cs.DepartmentId).Single();
            Check(program.Code == "BSCS" && program.Name == cs.Name && program.IsActive,
                "Department creates a matching active academic program");
            departments.SaveWithDefaultProgram(cs);
            departments.EnsureDefaultProgram(cs.DepartmentId);
            Check(programs.GetByDepartment(cs.DepartmentId).Single().ProgramId == program.ProgramId,
                "Repeated save and refresh preserve the existing program");

            var legacy = new Department { Code = "BSIT", Name = "Information Technology" };
            departments.Save(legacy);
            departments.EnsureDefaultProgram(legacy.DepartmentId);
            Check(programs.GetByDepartment(legacy.DepartmentId).Single().Code == "BSIT",
                "Existing department without programs gets its matching program");
            Task.WaitAll(Enumerable.Range(0, 4).Select(i => Task.Run(() =>
                new DepartmentRepository(factory).EnsureDefaultProgram(legacy.DepartmentId))).ToArray());
            Check(programs.GetByDepartment(legacy.DepartmentId).Count == 1,
                "Concurrent refreshes do not duplicate academic programs");

            var college = new Department { Code = "CCS", Name = "College of Computer Studies" };
            departments.Save(college);
            programs.Save(new AcademicProgram { DepartmentId = college.DepartmentId, Code = "CUSTOM1", Name = "Existing degree", IsActive = false });
            programs.Save(new AcademicProgram { DepartmentId = college.DepartmentId, Code = "CUSTOM2", Name = "Second degree", IsActive = true });
            departments.SaveWithDefaultProgram(college);
            var collegePrograms = programs.GetByDepartment(college.DepartmentId);
            Check(collegePrograms.Count == 2 && collegePrograms.All(p => p.Code != "CCS") && !collegePrograms.Single(p => p.Code == "CUSTOM1").IsActive,
                "Existing multiple programs and inactive status are preserved");

            var collision = new Department { Code = "CUSTOM1", Name = "Conflicting code department" };
            bool collisionRejected = false;
            try { departments.SaveWithDefaultProgram(collision); }
            catch (InvalidOperationException) { collisionRejected = true; }
            Check(collisionRejected && collision.DepartmentId == 0 && !departments.GetAll().Any(d => d.Code == "CUSTOM1"),
                "Conflicting program code rolls back the department insert");
            Check(programs.GetByDepartment(college.DepartmentId).Count == 2,
                "Code collision never moves or changes another department's programs");

            var subjects = new SubjectRepository(factory);
            AddSubject(subjects, "CS101", cs.DepartmentId);
            AddSubject(subjects, "IT101", legacy.DepartmentId);
            AddSubject(subjects, "UNASSIGNED", null);
            using (var page = new DepartmentsProgramsControl())
            {
                page.Size = new Size(1550, 820);
                page.CreateControl();
                Reload(page, cs.DepartmentId);
                var programGrid = Field<DataGridView>(page, "programGrid");
                Check(page.Controls.Find("departmentSubjectsGrid", true).Length == 0,
                    "Department subject table is removed from the main page");
                Check(programGrid.Rows.Count == 1 && Convert.ToString(programGrid.Rows[0].Cells[0].Value) == "BSCS",
                    "New department is selected and its program appears immediately");
                using (var preview = new Bitmap(page.Width, page.Height))
                {
                    page.DrawToBitmap(preview, page.ClientRectangle);
                    preview.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "department-programs-preview.png"));
                }
                using (var details = ProgramDetails(program))
                {
                    var subjectGrid = Field<DataGridView>(details, "departmentSubjectsGrid");
                    Check(subjectGrid.Rows.Count == 1 && Convert.ToString(subjectGrid.Rows[0].Cells[0].Value) == "CS101",
                        "Program dialog displays only its department's subjects");
                    Check(Field<TabControl>(details, "detailsTabs").SelectedIndex == 0,
                        "Program dialog opens directly on the department subjects tab");
                    Check(subjectGrid.Top >= Field<Label>(details, "subjectsHeading").Bottom && subjectGrid.Height > 100,
                        "Subject table fits inside the program dialog below its heading");
                    using (var preview = new Bitmap(details.Width, details.Height))
                    {
                        details.DrawToBitmap(preview, new Rectangle(Point.Empty, details.Size));
                        preview.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "program-subjects-dialog-preview.png"));
                    }
                }
                Reload(page, legacy.DepartmentId);
                using (var details = ProgramDetails(programs.GetByDepartment(legacy.DepartmentId).Single()))
                {
                    var subjectGrid = Field<DataGridView>(details, "departmentSubjectsGrid");
                    Check(subjectGrid.Rows.Count == 1 && Convert.ToString(subjectGrid.Rows[0].Cells[0].Value) == "IT101",
                        "Opening a different program shows that department's subjects");
                }
                AddSubject(subjects, "IT102", legacy.DepartmentId);
                Reload(page, legacy.DepartmentId);
                using (var details = ProgramDetails(programs.GetByDepartment(legacy.DepartmentId).Single()))
                    Check(Field<DataGridView>(details, "departmentSubjectsGrid").Rows.Count == 2,
                        "Reopening the dialog includes newly assigned subjects");
                Reload(page, college.DepartmentId);
                using (var details = ProgramDetails(collegePrograms[0]))
                {
                    Check(Field<DataGridView>(details, "departmentSubjectsGrid").Rows.Count == 0 && programGrid.Rows.Count == 2,
                        "Programs with no department subjects show an empty subject list");
                    Check(Field<Label>(details, "subjectsHeading").Text.Contains("No subjects assigned"),
                        "Empty subject list has a visible explanation");
                    Field<TabControl>(details, "detailsTabs").SelectedIndex = 1;
                    Check(Field<DataGridView>(details, "grid").Parent.Text == "Majors / Specializations",
                        "Major management remains available in its own tab");
                }
                Reload(page, cs.DepartmentId);
                foreach (var size in new[] { new Size(1550, 820), new Size(1100, 650) })
                {
                    page.Size = size;
                    page.PerformLayout();
                    var card = Field<RoundedPanel>(page, "programsCard");
                    var header = Field<Panel>(page, "programsHeader");
                    Check(programGrid.Top >= header.Bottom && programGrid.Bottom <= card.ClientSize.Height && programGrid.Height > 80,
                        "Program table fits without an outside subject section at " + size.Width + "x" + size.Height);
                }
                Check(!Field<Label>(page, "statusMessage").Visible, "Page loads without a database error");
                var oldDepartment = new Department { Code = "BSED", Name = "Education" };
                departments.Save(oldDepartment);
                Reload(page, oldDepartment.DepartmentId);
                Check(programs.GetByDepartment(oldDepartment.DepartmentId).Single().Code == "BSED" && programGrid.Rows.Count == 1,
                    "Selecting an older empty department automatically fills its program table");
            }
            Check(subjects.Search("", "", "", "").Count == 4, "Displaying subjects never duplicates catalog records");
            Console.WriteLine(checks + " department/program checks passed.");
            return 0;
        }
        catch (Exception ex)
        {
            // Avoid logging connection strings or server credentials.
            Console.Error.WriteLine(ex.GetType().Name + ": " + ex.Message);
            return 1;
        }
    }
}
