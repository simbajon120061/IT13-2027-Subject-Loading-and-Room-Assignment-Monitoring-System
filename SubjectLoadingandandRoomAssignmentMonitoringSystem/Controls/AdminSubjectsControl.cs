using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class AdminSubjectsControl : UserControl
    {
        private readonly SubjectRepository repository;
        private readonly BindingSource subjectBindingSource = new BindingSource();
        private List<Subject> subjects = new List<Subject>();
        private List<Department> departments = new List<Department>();
        private Subject selectedSubject;
        private Button btnDelete;
        private bool loading;

        public AdminSubjectsControl()
        {
            InitializeComponent();
            repository = new SubjectRepository(DbConnectionFactory.Default);
            ConfigureControls();
            WireEvents();
            Load += AdminSubjectsControl_Load;
            Resize += AdminSubjectsControl_Resize;
        }

        private void ConfigureControls()
        {
            cboTerm.Items.Add("1st Sem 2026-2027");
            cboTerm.Items.Add("2nd Sem 2026-2027");
            cboTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTerm.SelectedIndex = 0;

            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrerequisite.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYearFilter.Items.Add("All year levels");
            cboYearFilter.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            cboYearFilter.SelectedIndex = 0;

            cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Active", "Inactive" });
            cboStatusFilter.SelectedIndex = 0;

            dgvSubjects.AutoGenerateColumns = false;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.ReadOnly = true;
            dgvSubjects.DataSource = subjectBindingSource;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.MultiSelect = false;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("DisplayId", "ID", 0.7F);
            AddColumn("Code", "Code", 1.0F);
            AddColumn("Title", "Descriptive Title", 2.2F);
            AddColumn("DepartmentName", "Department", 1.3F);
            AddColumn("YearLevel", "Year Level", 1.0F);
            AddColumn("Units", "Units", 0.7F);
            AddColumn("LectureHours", "Lec Hrs", 0.8F);
            AddColumn("LabHours", "Lab Hrs", 0.8F);
            AddColumn("StatusText", "Status", 0.9F);
            AddColumn("ActiveThisTerm", "Active", 0.8F);

            btnDelete = new Button
            {
                Text = "Delete",
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Firebrick,
                Size = new Size(100, 37),
                UseVisualStyleBackColor = false
            };
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.Click += btnDelete_Click;
            pnlToolbar.Controls.Add(btnDelete);

            lblFormTitle.Text = "Add Subject";
            lblFormSubtitle.Text = "Create a subject record";
            chkActiveThisTerm.Checked = true;
            nudUnits.DecimalPlaces = 0;
            nudUnits.Increment = 1;
            nudUnits.Minimum = 1;
            nudUnits.Maximum = 10;
            nudLecHours.Maximum = 20;
            nudLabHours.Maximum = 20;
        }

        private void WireEvents()
        {
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += btnClear_Click;
            btnDeactivate.Click += btnDeactivate_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            txtSearch.TextChanged += FilterChanged;
            cboDepartmentFilter.SelectedIndexChanged += FilterChanged;
            cboYearFilter.SelectedIndexChanged += FilterChanged;
            cboStatusFilter.SelectedIndexChanged += FilterChanged;
            dgvSubjects.SelectionChanged += dgvSubjects_SelectionChanged;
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
            foreach (Department department in departments) cboDepartmentFilter.Items.Add(department.Name);
            cboDepartmentFilter.SelectedIndex = 0;
        }

        private void LoadSubjects(int? focusSubjectId = null)
        {
            subjects = repository.Search(txtSearch.Text.Trim(), SelectedFilter(cboDepartmentFilter, "All departments"),
                SelectedFilter(cboYearFilter, "All year levels"), SelectedFilter(cboStatusFilter, "All statuses"));
            subjectBindingSource.DataSource = null;
            subjectBindingSource.DataSource = subjects;
            subjectBindingSource.ResetBindings(false);
            LoadPrerequisites();

            if (focusSubjectId.HasValue)
            {
                foreach (DataGridViewRow row in dgvSubjects.Rows)
                {
                    Subject subject = row.DataBoundItem as Subject;
                    if (subject == null || subject.SubjectId != focusSubjectId.Value) continue;
                    dgvSubjects.ClearSelection();
                    row.Selected = true;
                    if (row.Cells.Count > 0) dgvSubjects.CurrentCell = row.Cells[0];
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
            if (loading || !IsHandleCreated) return;
            try { LoadSubjects(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void dgvSubjects_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow == null || dgvSubjects.CurrentRow.DataBoundItem == null) return;
            Subject subject = dgvSubjects.CurrentRow.DataBoundItem as Subject;
            if (subject != null) ShowSubject(subject);
        }

        private void ShowSubject(Subject subject)
        {
            selectedSubject = subject;
            lblFormTitle.Text = "Edit Subject";
            lblFormSubtitle.Text = subject.DisplayId;
            txtCode.Text = subject.Code;
            txtTitle.Text = subject.Title;
            nudUnits.Value = subject.Units;
            nudLecHours.Value = subject.LectureHours;
            nudLabHours.Value = subject.LabHours;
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
            if (selectedSubject == null) return;
            try
            {
                repository.SetStatus(selectedSubject.SubjectId, "Inactive");
                LoadSubjects();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSubject == null) return;
            DialogResult result = MessageBox.Show("Delete " + selectedSubject.Code + " permanently?", "Delete Subject", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;
            try
            {
                repository.Delete(selectedSubject.SubjectId);
                LoadSubjects();
                ClearForm();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This subject is referenced by another record and cannot be deleted. Deactivate it instead.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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
            subject.Units = (int)nudUnits.Value;
            subject.LectureHours = nudLecHours.Value;
            subject.LabHours = nudLabHours.Value;
            subject.DepartmentId = department == null ? (int?)null : department.DepartmentId;
            subject.YearLevel = Convert.ToString(cboYear.SelectedItem);
            Subject prerequisite = cboPrerequisite.SelectedItem as Subject;
            subject.PrerequisiteId = prerequisite == null ? (int?)null : prerequisite.SubjectId;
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
                MessageBox.Show(isNewSubject
                    ? "Subject added and displayed in the subject list."
                    : "Subject updated successfully.",
                    "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show("That subject code is already used.", "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvSubjects.CurrentRow != null && dgvSubjects.CurrentRow.DataBoundItem is Subject subject) ShowSubject(subject);
            else ClearForm();
        }

        private void ClearForm()
        {
            selectedSubject = null;
            lblFormTitle.Text = "Add Subject";
            lblFormSubtitle.Text = "Create a subject record";
            txtCode.Clear();
            txtTitle.Clear();
            nudUnits.Value = nudUnits.Minimum;
            nudLecHours.Value = 0;
            nudLabHours.Value = 0;
            if (cboDepartment.Items.Count > 0) cboDepartment.SelectedIndex = 0;
            cboYear.SelectedIndex = -1;
            cboPrerequisite.SelectedIndex = -1;
            chkRequiresLab.Checked = false;
            chkActiveThisTerm.Checked = true;
            dgvSubjects.ClearSelection();
        }

        private void AdminSubjectsControl_Resize(object sender, EventArgs e)
        {
            if (pnlToolbar == null || btnDelete == null) return;
            int right = pnlToolbar.ClientSize.Width - 14;
            const int gap = 8;
            const int top = 14;
            btnDeactivate.Location = new Point(right - btnDeactivate.Width, top);
            btnDelete.Location = new Point(btnDeactivate.Left - btnDelete.Width - gap, top);
            btnAdd.Location = new Point(btnDelete.Left - btnAdd.Width - gap, top);
            btnClear.Location = new Point(btnAdd.Left - btnClear.Width - gap, top);
        }

        private void AddColumn(string property, string header, float fillWeight)
        {
            dgvSubjects.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = fillWeight,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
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
    }
}
