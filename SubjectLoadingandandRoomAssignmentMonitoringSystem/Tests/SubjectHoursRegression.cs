using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;

internal static class SubjectHoursRegression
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
    private static SubjectForm OpenEditor(Subject existing = null)
    {
        var form = new SubjectForm(existing) { Opacity = 0, ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-20000, -20000) };
        form.Show();
        Application.DoEvents();
        return form;
    }
    private static void Save(SubjectForm form)
    {
        form.GetType().GetMethod("Save_Click", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(form, new object[] { form, EventArgs.Empty });
    }
    private static decimal Stored(DbConnectionFactory factory, int id, string column)
    {
        using (var connection = factory.CreateConnection())
        using (var command = new MySqlCommand("SELECT " + column + " FROM Subjects WHERE SubjectId=@id", connection))
        {
            command.Parameters.AddWithValue("@id", id);
            connection.Open();
            return Convert.ToDecimal(command.ExecuteScalar());
        }
    }
    [STAThread]
    public static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            var factory = DbConnectionFactory.Default;
            if (!new MySqlConnectionStringBuilder(factory.ConnectionString).Database.StartsWith("slrams_test_", StringComparison.Ordinal))
                throw new InvalidOperationException("Use a fresh disposable database named slrams_test_... .");
            factory.EnsureSchema();
            var departments = new DepartmentRepository(factory);
            Check(departments.GetAll().Count == 0, "Test database starts empty");
            var department = new Department { Code = "HRS", Name = "Hours Test Department" };
            departments.Save(department);
            var subjects = new SubjectRepository(factory);
            var existing = new Subject { Code = "HRS-EXIST", Title = "Existing subject", DepartmentId = department.DepartmentId,
                Units = 999, LectureHours = 2, LabHours = 1, YearLevel = "1st Year", ActiveThisTerm = true, Status = "Active" };
            existing.SubjectId = subjects.Add(existing);
            Check(existing.Units == 3 && Stored(factory, existing.SubjectId, "Units") == 3, "Repository calculates total units instead of trusting a supplied total");
            existing = subjects.Search("HRS-EXIST", "", "", "").Single();
            Check(existing.LectureHours == 2 && existing.LabHours == 1 && existing.TotalUnits == 3, "Existing unit-based data maps to actual lecture and laboratory hours");
            Check(existing.UnitsDisplay == "3.0", "Catalog displays only the total units");
            Check(Subject.HasWholeHours(1.00m, 2.00m) && Subject.HasWholeHours(2, 3), "Whole lecture and lab hours are accepted");
            Check(!Subject.HasWholeHours(1.12m, 0) && !Subject.HasWholeHours(0, 2.49m) && !Subject.HasWholeHours(3.90m, 0) && !Subject.HasWholeHours(0, 0), "Fractional hours and an empty schedule are rejected");

            using (var form = OpenEditor(existing))
            {
                Check(Field<Label>(form, "lblLectureHours").Text == "Lec Hrs" && Field<Label>(form, "lblLabHours").Text == "Lab Hrs", "Editor uses Lec Hrs and Lab Hrs labels");
                Check(form.Controls.Find("lblTotalUnits", true).Length == 0, "Total Units field is removed from the editor");
                Check(Field<NumericUpDown>(form, "nudLectureHours").Value == 2 && Field<NumericUpDown>(form, "nudLabHours").Value == 1,
                    "Editing retains the saved lecture and lab values");
                using (var image = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
                    image.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "subject-hours-preview.png"));
                }
                Save(form);
                Check(form.AffectedSubjectId == existing.SubjectId, "Existing subject saves successfully");
            }
            Check(Stored(factory, existing.SubjectId, "LabHours") == 1 && Stored(factory, existing.SubjectId, "Units") == 3, "Editing unchanged subject preserves stored lab hours and total");

            using (var form = OpenEditor())
            {
                Field<TextBox>(form, "txtCode").Text = "HRS-NEW";
                Field<TextBox>(form, "txtTitle").Text = "New subject from hours";
                Field<ComboBox>(form, "cboDepartment").SelectedValue = department.DepartmentId;
                Check(Field<ComboBox>(form, "cboDepartment").SelectedItem is Department, "New subject has a selected department");
                Field<NumericUpDown>(form, "nudLectureHours").Value = 2;
                Field<NumericUpDown>(form, "nudLabHours").Value = 3;
                Save(form);
                Check(form.AffectedSubjectId > 0, "New subject saves from hours alone");
            }
            var added = subjects.Search("New subject from hours", "", "", "").Single();
            Check(added.LectureHours == 2 && added.LabHours == 3 && added.Units == 5 && added.RequiresLab,
                "Two lecture hours plus three laboratory hours computes five units and a lab requirement");
            using (var form = OpenEditor(added))
            {
                Field<NumericUpDown>(form, "nudLabHours").Value = 6;
                Save(form);
            }
            added = subjects.Search("New subject from hours", "", "", "").Single();
            Check(added.LabHours == 6 && added.TotalUnits == 8 && Stored(factory, added.SubjectId, "Units") == 8, "Changing lab hours recalculates and stores total units");
            using (var form = OpenEditor(added))
            {
                Field<NumericUpDown>(form, "nudLectureHours").Value = 3;
                Field<NumericUpDown>(form, "nudLabHours").Value = 0;
                Save(form);
            }
            added = subjects.Search("New subject from hours", "", "", "").Single();
            Check(added.TotalUnits == 3 && !added.RequiresLab, "Lecture-only subject computes units without a lab requirement");
            var fractionalHours = new Subject { Code = "HRS-FRACTION", Title = "Fractional hours", DepartmentId = department.DepartmentId,
                LectureHours = 2m, LabHours = 3m, ActiveThisTerm = true, Status = "Active" };
            fractionalHours.SubjectId = subjects.Add(fractionalHours);
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("UPDATE Subjects SET LectureHours=2.5, LabHours=1.5 WHERE SubjectId=@id", connection))
            {
                command.Parameters.AddWithValue("@id", fractionalHours.SubjectId);
                connection.Open();
                command.ExecuteNonQuery();
            }
            var fraction = subjects.Search("HRS-FRACTION", "", "", "").Single();
            Check(fraction.LectureHours == 2.5m && fraction.LabHours == 1.5m && fraction.TotalUnits == 4, "Decimal hours round-trip without conversion drift");
            using (var form = OpenEditor(fraction))
            {
                Check(Field<NumericUpDown>(form, "nudLectureHours").Value == 2.5m && Field<NumericUpDown>(form, "nudLabHours").Value == 1.5m,
                    "Editor preserves decimal hour values");
            }
            using (var admin = new AdminSubjectsControl())
            {
                admin.GetType().GetMethod("ShowSubject", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(admin, new object[] { existing });
                Check(Field<NumericUpDown>(admin, "nudLecHours").Value == 2 && Field<NumericUpDown>(admin, "nudLabHours").Value == 1,
                    "Admin subject editor also uses actual hours");
                Check(admin.Controls.Find("lblTotalUnits", true).Length == 0, "Admin editor has no Total Units field");
            }
            Console.WriteLine(checks + " subject hours checks passed.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().Name + ": " + ex.Message);
            return 1;
        }
    }
}
