using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed partial class DepartmentsProgramsControl : UserControl
    {
        private readonly Action<string> navigate;
        private List<Department> departmentData = new List<Department>();
        private List<Subject> subjectData = new List<Subject>();
        private List<AcademicProgram> programData = new List<AcademicProgram>();
        public DepartmentsProgramsControl() : this(null)
        {
        }

        public DepartmentsProgramsControl(Action<string> navigate)
        {
            this.navigate = navigate;
            InitializeComponent();
            InitializeDepartmentAppearance();
            addDepartment.Click += (s, e) => ShowDepartmentEditor(null);
            editDepartment.Click += (s, e) => ShowSelectedDepartmentEditor();
            refresh.Click += (s, e) => LoadData();
            manageCatalog.Click += (s, e) => ShowProgramEditor(null);
            departmentList.DrawItem += DrawDepartmentItem;
            departmentList.SelectedIndexChanged += (s, e) => BindSelectedDepartment();
            departmentList.DoubleClick += (s, e) => ShowSelectedDepartmentEditor();
            departmentList.MouseDown += DepartmentList_MouseDown;
            programGrid.CellContentClick += ProgramGrid_CellContentClick;
            programGrid.CellPainting += ProgramGrid_CellPainting;
            ConfigureProgramGridAppearance();
            Resize += (s, e) => LayoutDepartmentPage();
            departmentsHeader.Resize += (s, e) => LayoutHeaders();
            programsHeader.Resize += (s, e) => LayoutHeaders();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();
            LayoutDepartmentPage();
            Load += (s, e) => LoadData();
        }

        private void DepartmentList_MouseDown(object sender, MouseEventArgs e)
        {
            int index = departmentList.IndexFromPoint(e.Location);
            if (index < 0)
                return;
            departmentList.SelectedIndex = index;
            if (e.X >= departmentList.ClientSize.Width - 52)
                ShowSelectedDepartmentEditor();
        }

        private void ProgramGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && programGrid.Columns[e.ColumnIndex].Name == "colActions" && e.RowIndex < programData.Count)
                ShowProgramEditor(programData[e.RowIndex]);
        }

        private void PopulateDesignerPreview()
        {
            departmentData = new List<Department>
            {
                new Department
                {
                    DepartmentId = 1,
                    Code = "DCS",
                    Name = "Computer Science"
                },
                new Department
                {
                    DepartmentId = 2,
                    Code = "DIT",
                    Name = "Information Technology"
                },
                new Department
                {
                    DepartmentId = 3,
                    Code = "DCE",
                    Name = "Computer Engineering"
                },
                new Department
                {
                    DepartmentId = 4,
                    Code = "DBA",
                    Name = "Business Administration"
                },
                new Department
                {
                    DepartmentId = 5,
                    Code = "DGE",
                    Name = "General Education"
                }
            };
            departmentList.BeginUpdate();
            foreach (Department department in departmentData)
                departmentList.Items.Add(new DepartmentListItem(department, 4, 3));
            departmentList.EndUpdate();
        }

        private void ShowSelectedDepartmentEditor()
        {
            DepartmentListItem selected = departmentList.SelectedItem as DepartmentListItem;
            if (selected == null)
            {
                MessageBox.Show("Select a department first.", "Departments", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowDepartmentEditor(selected.Department);
        }

        private void ShowDepartmentEditor(Department existing)
        {
            TextBox code, name;
            using (var dialog = CreateDepartmentEditor(existing, out code, out name))
            {
                ((Button)dialog.AcceptButton).Click += (sender, e) =>
                {
                    if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(name.Text))
                    {
                        MessageBox.Show("Enter both a department code and name.", "Departments", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    var department = new Department { DepartmentId = existing == null ? 0 : existing.DepartmentId, Code = code.Text.Trim(), Name = name.Text.Trim() };
                    new DepartmentRepository(DbConnectionFactory.Default).SaveWithDefaultProgram(department);
                    LoadData(department.DepartmentId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save department." + Environment.NewLine + Environment.NewLine + ex.Message, "Departments", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadData(int? preferredDepartmentId = null)
        {
            try
            {
                var departments = new DepartmentRepository(DbConnectionFactory.Default);
                var users = new UserRepository(DbConnectionFactory.Default);
                var subjects = new SubjectRepository(DbConnectionFactory.Default);
                int selectedId = preferredDepartmentId ?? (departmentList.SelectedItem as DepartmentListItem)?.Department.DepartmentId ?? -1;
                departmentData = departments.GetAll();
                deptHeading.Text = "Departments (" + departmentData.Count + ")";
                subjectData = subjects.Search("", "", "", "");
                List<User> faculty = users.Search("", UserRole.Faculty, null);
                departmentList.BeginUpdate();
                departmentList.Items.Clear();
                foreach (Department department in departmentData)
                {
                    int facultyCount = faculty.Count(u => u.DepartmentId == department.DepartmentId);
                    int subjectCount = subjectData.Count(s => s.DepartmentId == department.DepartmentId);
                    departmentList.Items.Add(new DepartmentListItem(department, facultyCount, subjectCount));
                }

                departmentList.EndUpdate();
                int newIndex = departmentData.FindIndex(d => d.DepartmentId == selectedId);
                statusMessage.Visible = false;
                departmentList.SelectedIndex = departmentData.Count == 0 ? -1 : (newIndex < 0 ? 0 : newIndex);
                LayoutDepartmentPage();
                if (departmentList.SelectedIndex < 0)
                {
                    ClearDepartmentDetails();
                }
            }
            catch (Exception ex)
            {
                statusMessage.Text = "Unable to load departments: " + ex.Message;
                statusMessage.Visible = true;
            }
        }

        private void BindSelectedDepartment()
        {
            DepartmentListItem selected = departmentList.SelectedItem as DepartmentListItem;
            if (selected == null)
            {
                ClearDepartmentDetails();
                return;
            }
            Department department = selected.Department;
            rightTitle.Text = "Academic Programs — " + department.Name;
            programGrid.Rows.Clear();
            programGrid.RowTemplate.Height = 62;
            try
            {
                new DepartmentRepository(DbConnectionFactory.Default).EnsureDefaultProgram(department.DepartmentId);
                programData = new AcademicProgramRepository(DbConnectionFactory.Default).GetByDepartment(department.DepartmentId);
                statusMessage.Visible = false;
            }
            catch (Exception ex)
            {
                programData.Clear();
                statusMessage.Text = "Unable to load programs: " + ex.Message;
                statusMessage.Visible = true;
            }
            foreach (AcademicProgram program in programData)
                programGrid.Rows.Add(program.Code, program.Name, "—", program.StatusText, "Edit");
            LayoutDepartmentPage();
        }

        private void ClearDepartmentDetails()
        {
            rightTitle.Text = "Academic Programs";
            programData.Clear();
            programGrid.Rows.Clear();
        }

        private void ShowProgramEditor(AcademicProgram existing)
        {
            DepartmentListItem selected = departmentList.SelectedItem as DepartmentListItem;
            if (selected == null)
            {
                MessageBox.Show("Select a department first.", "Programs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TextBox code, name;
            CheckBox active;
            Button majors;
            using (var dialog = CreateProgramEditor(existing, out code, out name, out active, out majors))
            {
                ((Button)dialog.AcceptButton).Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(name.Text))
                    {
                        MessageBox.Show("Enter a program code and name.", "Programs");
                        return;
                    }

                    dialog.DialogResult = DialogResult.OK;
                };
                if (majors != null)
                    majors.Click += (s, e) =>
                    {
                        try
                        {
                            using (var majorDialog = new MajorManagementDialog(existing))
                                majorDialog.ShowDialog(dialog);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Unable to load subjects and majors.\n\n" + ex.Message, "Programs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    };
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    new AcademicProgramRepository(DbConnectionFactory.Default).Save(new AcademicProgram { ProgramId = existing == null ? 0 : existing.ProgramId, DepartmentId = selected.Department.DepartmentId, Code = code.Text, Name = name.Text, IsActive = active.Checked });
                    BindSelectedDepartment();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save the program.\n\n" + ex.Message, "Programs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private sealed partial class MajorManagementDialog : Form
        {
            private readonly AcademicProgram program;
            private readonly AcademicMajorRepository repository = new AcademicMajorRepository(DbConnectionFactory.Default);
            public MajorManagementDialog(AcademicProgram program)
            {
                this.program = program;
                InitializeMajorListAppearance(program);
                LoadMajors();
                LoadDepartmentSubjects();
            }

            private void LoadDepartmentSubjects()
            {
                List<Subject> subjects = new SubjectRepository(DbConnectionFactory.Default)
                    .Search("", "", "", "").Where(s => s.DepartmentId == program.DepartmentId).ToList();
                departmentSubjectsGrid.Rows.Clear();
                foreach (Subject subject in subjects)
                    departmentSubjectsGrid.Rows.Add(subject.Code, subject.Title, subject.TotalUnits.ToString("0.#"), subject.YearLevel, subject.StatusText);
                subjectsHeading.Text = subjects.Count == 0
                    ? "Department Subjects (0) - No subjects assigned"
                    : "Department Subjects (" + subjects.Count + ")";
                departmentSubjectsGrid.ClearSelection();
            }

            private void LoadMajors()
            {
                grid.Rows.Clear();
                foreach (AcademicMajor major in repository.GetByProgram(program.ProgramId))
                {
                    int row = grid.Rows.Add(major.Code, major.Name, major.StatusText);
                    grid.Rows[row].Tag = major;
                }
            }

            private void EditMajor(AcademicMajor existing)
            {
                TextBox code, name;
                ComboBox parent;
                CheckBox active;
                using (var dialog = CreateMajorEditor(existing, out code, out name, out parent, out active))
                {
                    List<AcademicProgram> allPrograms = new AcademicProgramRepository(DbConnectionFactory.Default).GetAll();
                    parent.DataSource = allPrograms;
                    parent.DisplayMember = "Name";
                    parent.ValueMember = "ProgramId";
                    parent.SelectedValue = existing == null ? program.ProgramId : existing.ProgramId;
                    ((Button)dialog.AcceptButton).Click += (s, e) =>
                    {
                        if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(name.Text))
                        {
                            MessageBox.Show("Enter both a major code and name.", "Majors");
                            return;
                        }

                        dialog.DialogResult = DialogResult.OK;
                    };
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;
                    try
                    {
                        repository.Save(new AcademicMajor { MajorId = existing == null ? 0 : existing.MajorId, ProgramId = Convert.ToInt32(parent.SelectedValue), Code = code.Text, Name = name.Text, IsActive = active.Checked });
                        LoadMajors();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Unable to save major.\n\n" + ex.Message, "Majors", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private sealed class DepartmentListItem
        {
            public Department Department { get; private set; }
            public int FacultyCount { get; private set; }
            public int SubjectCount { get; private set; }

            public DepartmentListItem(Department department, int faculty, int subjects)
            {
                Department = department;
                FacultyCount = faculty;
                SubjectCount = subjects;
            }

            public override string ToString()
            {
                return Department.Code + "    " + Department.Name;
            }
        }
    }
}
