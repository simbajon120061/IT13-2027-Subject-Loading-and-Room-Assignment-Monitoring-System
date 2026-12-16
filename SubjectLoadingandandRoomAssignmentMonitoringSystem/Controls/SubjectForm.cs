using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using MySqlConnector;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class SubjectForm : Form
    {
        private readonly SubjectRepository repository;
        private readonly Subject subjectBeingEdited;

        public int AffectedSubjectId { get; private set; }
        public bool WasDeleted { get; private set; }

        public SubjectForm(Subject existingSubject = null)
        {
            InitializeComponent();
            repository = new SubjectRepository(DbConnectionFactory.Default);
            subjectBeingEdited = existingSubject;
            LoadDepartments();
            ConfigureMode();
            nudLectureHours.ValueChanged += (sender, args) => UpdateUnitsHint();
            nudLabHours.ValueChanged += (sender, args) => UpdateUnitsHint();
            UpdateUnitsHint();
            btnSave.Click += Save_Click;
            btnDelete.Click += Delete_Click;
        }

        private void LoadDepartments()
        {
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "DepartmentId";
            cboDepartment.DataSource = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
            cboDepartment.SelectedIndex = -1;
        }

        private void ConfigureMode()
        {
            bool editing = subjectBeingEdited != null;
            Text = editing ? "Edit Subject" : "Add New Subject";
            lblHeader.Text = Text;
            lblSubtitle.Text = editing ? subjectBeingEdited.DisplayId : "Add a subject to the master curriculum catalog.";
            btnDelete.Visible = editing;
            txtCode.ReadOnly = !editing;

            nudLectureHours.Value = 0;
            nudLabHours.Value = 0;
            if (!editing)
            {
                txtCode.Text = repository.GetNextGeneratedSubjectCode();
                return;
            }

            txtCode.Text = subjectBeingEdited.Code;
            txtTitle.Text = subjectBeingEdited.Title;
            nudLectureHours.Value = Clamp(subjectBeingEdited.LectureHours, nudLectureHours.Minimum, nudLectureHours.Maximum);
            nudLabHours.Value = Clamp(subjectBeingEdited.LabHours, nudLabHours.Minimum, nudLabHours.Maximum);
            if (subjectBeingEdited.DepartmentId.HasValue)
                cboDepartment.SelectedValue = subjectBeingEdited.DepartmentId.Value;
        }

        private static decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            return Math.Min(maximum, Math.Max(minimum, value));
        }

        private void UpdateUnitsHint()
        {
            decimal total = nudLectureHours.Value + nudLabHours.Value;
            hoursHint.Text = "Total units: " + total.ToString("0.0##") +
                "  (Lec Hrs + Lab Hrs). Enter whole lecture and lab hours.";
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string code = subjectBeingEdited == null
                ? repository.GetNextGeneratedSubjectCode()
                : (txtCode.Text ?? "").Trim().ToUpperInvariant();
            string title = (txtTitle.Text ?? "").Trim();
            Department department = cboDepartment.SelectedItem as Department;
            if (code.Length == 0 || title.Length == 0)
            {
                MessageBox.Show("Subject code and descriptive title are required.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (department == null)
            {
                MessageBox.Show("Select a department.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool hoursChanged = subjectBeingEdited == null || subjectBeingEdited.LectureHours != nudLectureHours.Value || subjectBeingEdited.LabHours != nudLabHours.Value;
            if (hoursChanged && !Subject.HasWholeHours(nudLectureHours.Value, nudLabHours.Value))
            {
                MessageBox.Show("Enter whole lecture and lab hours, such as 1.00 or 2.00. At least one must be greater than zero.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool codeInUse = subjectBeingEdited != null && repository.Search(code, "", "", "").Any(existingSubject =>
                    existingSubject.SubjectId != subjectBeingEdited.SubjectId &&
                    string.Equals((existingSubject.Code ?? "").Trim(), code, StringComparison.OrdinalIgnoreCase));
                if (codeInUse)
                {
                    MessageBox.Show("That subject code is already used.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Subject subject = subjectBeingEdited == null
                    ? new Subject { YearLevel = "1st Year", RequiresLab = false, ActiveThisTerm = true, Status = "Active" }
                    : new Subject
                    {
                        SubjectId = subjectBeingEdited.SubjectId,
                        YearLevel = subjectBeingEdited.YearLevel,
                        PrerequisiteId = subjectBeingEdited.PrerequisiteId,
                        RequiresLab = subjectBeingEdited.RequiresLab,
                        ActiveThisTerm = subjectBeingEdited.ActiveThisTerm,
                        Status = subjectBeingEdited.Status
                    };
                subject.Code = code;
                subject.Title = title;
                subject.DepartmentId = department.DepartmentId;
                subject.DepartmentName = department.Name;
                subject.LectureHours = nudLectureHours.Value;
                subject.LabHours = nudLabHours.Value;
                subject.Units = Convert.ToInt32(subject.TotalUnits);
                subject.RequiresLab = subject.LabHours > 0;

                if (subjectBeingEdited == null)
                    subject.SubjectId = repository.AddWithGeneratedCode(subject);
                else
                    repository.Update(subject);

                AffectedSubjectId = subject.SubjectId;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("That subject code is already used.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (subjectBeingEdited == null)
                return;
            if (MessageBox.Show("Delete " + subjectBeingEdited.Code + " permanently?", "Delete Subject", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                repository.Delete(subjectBeingEdited.SubjectId);
                AffectedSubjectId = subjectBeingEdited.SubjectId;
                WasDeleted = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("This subject is referenced by another record and cannot be deleted. Deactivate it instead.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
