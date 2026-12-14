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
            InitializeProgramAppearance();
            cboDepartment.SelectedIndexChanged += (sender, args) => LoadPrograms();
            nudLectureUnits.ValueChanged += InputUnitsChanged;
            nudLabUnits.ValueChanged += InputUnitsChanged;
            ConfigureMode();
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
            nudLectureUnits.Value = 0;
            nudLabUnits.Value = 0;
            if (!editing)
            {
                UpdateTotalUnits();
                return;
            }

            txtCode.Text = subjectBeingEdited.Code;
            txtTitle.Text = subjectBeingEdited.Title;
            nudLectureUnits.Value = Clamp(subjectBeingEdited.LectureUnits, nudLectureUnits.Minimum, nudLectureUnits.Maximum);
            nudLabUnits.Value = Clamp(subjectBeingEdited.LabUnits, nudLabUnits.Minimum, nudLabUnits.Maximum);
            UpdateTotalUnits();
            if (subjectBeingEdited.DepartmentId.HasValue)
                cboDepartment.SelectedValue = subjectBeingEdited.DepartmentId.Value;
            LoadPrograms();
            cboProgram.SelectedValue = subjectBeingEdited.ProgramId ?? 0;
        }

        private static decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            return Math.Min(maximum, Math.Max(minimum, value));
        }

        private void InputUnitsChanged(object sender, EventArgs e)
        {
            UpdateTotalUnits();
        }

        private void UpdateTotalUnits()
        {
            lblTotalUnits.Text = (nudLectureUnits.Value + nudLabUnits.Value).ToString("0.0");
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string code = (txtCode.Text ?? "").Trim().ToUpperInvariant();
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

            try
            {
                bool codeInUse = repository.Search(code, "", "", "").Any(existingSubject => existingSubject.SubjectId != (subjectBeingEdited == null ? 0 : subjectBeingEdited.SubjectId) && string.Equals((existingSubject.Code ?? "").Trim(), code, StringComparison.OrdinalIgnoreCase));
                if (codeInUse)
                {
                    MessageBox.Show("That subject code is already used.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Subject subject = subjectBeingEdited == null ? new Subject
                {
                    YearLevel = "1st Year",
                    RequiresLab = false,
                    ActiveThisTerm = true,
                    Status = "Active"
                }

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
                AcademicProgram program = cboProgram.SelectedItem as AcademicProgram;
                subject.ProgramId = program == null || program.ProgramId == 0 ? (int? )null : program.ProgramId;
                subject.LectureUnits = nudLectureUnits.Value;
                subject.LabUnits = nudLabUnits.Value;
                subject.Units = (int)(nudLectureUnits.Value + nudLabUnits.Value);
                if (subjectBeingEdited == null)
                    subject.SubjectId = repository.Add(subject);
                else
                    repository.Update(subject);
                AffectedSubjectId = subject.SubjectId;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex)when (ex.Number == 1062)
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
            catch (MySqlException ex)when (ex.Number == 1451)
            {
                MessageBox.Show("This subject is referenced by another record and cannot be deleted. Deactivate it instead.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPrograms()
        {
            Department department = cboDepartment.SelectedItem as Department;
            var programs = department == null ? new System.Collections.Generic.List<AcademicProgram>() : new AcademicProgramRepository(DbConnectionFactory.Default).GetByDepartment(department.DepartmentId).Where(item => item.IsActive).ToList();
            cboProgram.DisplayMember = "Name";
            cboProgram.ValueMember = "ProgramId";
            cboProgram.DataSource = new[]
            {
                new AcademicProgram
                {
                    Name = "Shared within department"
                }
            }.Concat(programs).ToList();
        }
    }
}
