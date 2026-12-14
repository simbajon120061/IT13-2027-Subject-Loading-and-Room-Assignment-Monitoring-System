using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class AdminSubjectsControl : UserControl
    {
        private readonly SubjectRepository repository;
        private readonly BindingSource subjectBindingSource = new BindingSource();
        private List<Subject> subjects = new List<Subject>();
        private List<Department> departments = new List<Department>();
        private Subject selectedSubject;
        private bool loading;
        private const int EM_SETCUEBANNER = 0x1501;
        public AdminSubjectsControl()
        {
            InitializeComponent();
            repository = new SubjectRepository(DbConnectionFactory.Default);
            ConfigureControls();
            WireEvents();
            SizeChanged += (s, e) => LayoutTerm();
            Load += AdminSubjectsControl_Load;
            Resize += AdminSubjectsControl_Resize;
        }

        private void WireEvents()
        {
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += btnClear_Click;
            btnDeactivate.Click += btnDeactivate_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            nudLecHours.ValueChanged += SubjectUnits_ValueChanged;
            nudLabHours.ValueChanged += SubjectUnits_ValueChanged;
            txtSearch.TextChanged += FilterChanged;
            cboDepartmentFilter.SelectedIndexChanged += FilterChanged;
            cboYearFilter.SelectedIndexChanged += FilterChanged;
            cboStatusFilter.SelectedIndexChanged += FilterChanged;
            dgvSubjects.SelectionChanged += dgvSubjects_SelectionChanged;
            txtSearch.HandleCreated += (s, e) => SetSearchHint();
            if (txtSearch.IsHandleCreated)
                SetSearchHint();
        }

        private void AdminSubjectsControl_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDepartments();
                string currentTerm = new SystemSettingsStore(DbConnectionFactory.Default).Get("CurrentTerm", "1st Sem 2026-2027");
                int termIndex = cboTerm.Items.IndexOf(currentTerm);
                cboTerm.SelectedIndex = termIndex >= 0 ? termIndex : 0;
                LoadSubjects();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load subjects.\n\n" + ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDepartments()
        {
            departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "DepartmentId";
            cboDepartment.DataSource = new List<Department>(departments);
            cboDepartmentFilter.Items.Clear();
            cboDepartmentFilter.Items.Add("All departments");
            foreach (Department department in departments)
                cboDepartmentFilter.Items.Add(department.Name);
            cboDepartmentFilter.SelectedIndex = 0;
        }

        private void LoadSubjects(int? focusSubjectId = null)
        {
            subjects = repository.Search(txtSearch.Text.Trim(), SelectedFilter(cboDepartmentFilter, "All departments"), SelectedFilter(cboYearFilter, "All year levels"), SelectedFilter(cboStatusFilter, "All statuses"));
            subjectBindingSource.DataSource = null;
            subjectBindingSource.DataSource = subjects;
            subjectBindingSource.ResetBindings(false);
            LoadPrerequisites();
            if (focusSubjectId.HasValue)
            {
                foreach (DataGridViewRow row in dgvSubjects.Rows)
                {
                    Subject subject = row.DataBoundItem as Subject;
                    if (subject == null || subject.SubjectId != focusSubjectId.Value)
                        continue;
                    dgvSubjects.ClearSelection();
                    row.Selected = true;
                    if (row.Cells.Count > 0)
                        dgvSubjects.CurrentCell = row.Cells[0];
                    dgvSubjects.FirstDisplayedScrollingRowIndex = row.Index;
                    return;
                }

                throw new InvalidOperationException("The subject was saved but could not be reloaded into the subject list.");
            }
        }

        private void LoadPrerequisites()
        {
            cboPrerequisite.DataSource = null;
            cboPrerequisite.DisplayMember = "Code";
            cboPrerequisite.ValueMember = "SubjectId";
            cboPrerequisite.DataSource = subjects.Where(s => selectedSubject == null || s.SubjectId != selectedSubject.SubjectId).ToList();
            cboPrerequisite.SelectedIndex = -1;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (loading || !IsHandleCreated)
                return;
            try
            {
                LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSubjects_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSubjects.SelectedRows.Count == 0)
                return;
            Subject subject = dgvSubjects.SelectedRows[0].DataBoundItem as Subject;
            if (subject != null)
                ShowSubject(subject);
        }

        private void ShowSubject(Subject subject)
        {
            selectedSubject = subject;
            lblFormTitle.Text = "Edit Subject";
            lblFormSubtitle.Text = subject.DisplayId;
            txtCode.Text = subject.Code;
            txtTitle.Text = subject.Title;
            nudLecHours.Value = subject.LectureUnits;
            nudLabHours.Value = subject.LabUnits;
            UpdateTotalUnits();
            cboDepartment.SelectedValue = subject.DepartmentId ?? 0;
            cboYear.SelectedItem = subject.YearLevel;
            chkRequiresLab.Checked = subject.RequiresLab;
            chkActiveThisTerm.Checked = subject.ActiveThisTerm;
            cboPrerequisite.SelectedValue = subject.PrerequisiteId ?? -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtCode.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetSubjectFilters();
            LoadSubjects();
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (selectedSubject == null)
                return;
            try
            {
                repository.SetStatus(selectedSubject.SubjectId, "Inactive");
                LoadSubjects();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSubject == null)
                return;
            DialogResult result = MessageBox.Show("Delete " + selectedSubject.Code + " permanently?", "Delete Subject", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes)
                return;
            try
            {
                repository.Delete(selectedSubject.SubjectId);
                LoadSubjects();
                ClearForm();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Subject code and descriptive title are required.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboDepartment.SelectedItem == null || cboYear.SelectedItem == null)
            {
                MessageBox.Show("Select a department and year level.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Department department = cboDepartment.SelectedItem as Department;
            Subject subject = selectedSubject ?? new Subject();
            subject.Code = txtCode.Text.Trim().ToUpperInvariant();
            subject.Title = txtTitle.Text.Trim();
            subject.LectureUnits = nudLecHours.Value;
            subject.LabUnits = nudLabHours.Value;
            subject.Units = (int)(nudLecHours.Value + nudLabHours.Value);
            subject.DepartmentId = department == null ? (int? )null : department.DepartmentId;
            subject.YearLevel = Convert.ToString(cboYear.SelectedItem);
            Subject prerequisite = cboPrerequisite.SelectedItem as Subject;
            subject.PrerequisiteId = prerequisite == null ? (int? )null : prerequisite.SubjectId;
            subject.RequiresLab = chkRequiresLab.Checked;
            subject.ActiveThisTerm = chkActiveThisTerm.Checked;
            subject.Status = selectedSubject == null ? "Active" : selectedSubject.StatusText;
            try
            {
                bool isNewSubject = selectedSubject == null;
                if (isNewSubject)
                    subject.SubjectId = repository.Add(subject);
                else
                    repository.Update(subject);
                ResetSubjectFilters();
                LoadSubjects(subject.SubjectId);
                MessageBox.Show(isNewSubject ? "Subject added and displayed in the subject list." : "Subject updated successfully.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow != null && dgvSubjects.CurrentRow.DataBoundItem is Subject subject)
                ShowSubject(subject);
            else
                ClearForm();
        }

        private void ClearForm()
        {
            selectedSubject = null;
            lblFormTitle.Text = "Add Subject";
            lblFormSubtitle.Text = "Create a subject record";
            txtCode.Clear();
            txtTitle.Clear();
            nudLecHours.Value = 0;
            nudLabHours.Value = 0;
            UpdateTotalUnits();
            if (cboDepartment.Items.Count > 0)
                cboDepartment.SelectedIndex = 0;
            cboYear.SelectedIndex = -1;
            cboPrerequisite.SelectedIndex = -1;
            chkRequiresLab.Checked = false;
            chkActiveThisTerm.Checked = true;
            dgvSubjects.CurrentCell = null;
            dgvSubjects.ClearSelection();
        }

        private void ResetSubjectFilters()
        {
            loading = true;
            try
            {
                txtSearch.Clear();
                cboDepartmentFilter.SelectedIndex = 0;
                cboYearFilter.SelectedIndex = 0;
                cboStatusFilter.SelectedIndex = 0;
            }
            finally
            {
                loading = false;
            }
        }

        private static string SelectedFilter(ComboBox combo, string allText)
        {
            return combo.SelectedItem == null || Convert.ToString(combo.SelectedItem) == allText ? "" : Convert.ToString(combo.SelectedItem);
        }

        private void SubjectUnits_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalUnits();
        }

        private void UpdateTotalUnits()
        {
            if (lblTotalUnits != null && nudLecHours != null && nudLabHours != null)
                lblTotalUnits.Text = (nudLecHours.Value + nudLabHours.Value).ToString("0.0");
        }
    }
}
