using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarSubjectManagementControl : UserControl
    {
        private readonly SubjectRepository repository;
        private readonly BindingSource subjectBindingSource = new BindingSource();
        private List<Subject> subjects = new List<Subject>();
        private List<Department> departments = new List<Department>();
        private Subject selectedSubject;
        private bool loading;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private void SetSearchHint()
        {
            SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 1, "Search code or title...");
        }

        public RegistrarSubjectManagementControl()
        {
            InitializeComponent();
            repository = new SubjectRepository(DbConnectionFactory.Default);
            ConfigureControls();
            WireEvents();
            Load += RegistrarSubjectManagementControl_Load;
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

            ConfigureSubjectGrid();

            dgvSubjects.AutoGenerateColumns = false;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.ReadOnly = true;
            dgvSubjects.Rows.Clear();
            dgvSubjects.DataSource = subjectBindingSource;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.MultiSelect = false;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.CellPainting += dgvSubjects_CellPainting;
            dgvSubjects.CellContentClick += dgvSubjects_CellContentClick;
            dgvSubjects.Columns["colCode"].DataPropertyName = "Code";
            dgvSubjects.Columns["colTitle"].DataPropertyName = "Title";
            dgvSubjects.Columns["colDepartment"].DataPropertyName = "DepartmentName";
            dgvSubjects.Columns["colUnits"].DataPropertyName = "UnitsDisplay";
            DataGridViewButtonColumn editColumn = dgvSubjects.Columns["colEdit"] as DataGridViewButtonColumn;
            if (editColumn != null) editColumn.FlatStyle = FlatStyle.Flat;

            lblFormTitle.Text = "Add New Subject";
            lblFormSubtitle.Text = "Register a subject into the master curriculum catalog.";
            btnDelete.Visible = true;
            btnDelete.Text = "Delete Subject";
            btnDelete.Parent = pnlDetails;
            btnDelete.SetBounds(282, 382, 118, 38);
            btnDelete.BringToFront();
            btnSave.Width = 250;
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
            btnDelete.Click += btnDelete_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            txtSearch.TextChanged += FilterChanged;
            cboDepartmentFilter.SelectedIndexChanged += FilterChanged;
            cboYearFilter.SelectedIndexChanged += FilterChanged;
            cboStatusFilter.SelectedIndexChanged += FilterChanged;
            dgvSubjects.SelectionChanged += dgvSubjects_SelectionChanged;
            txtSearch.HandleCreated += (s, e) => SetSearchHint();
            if (txtSearch.IsHandleCreated) SetSearchHint();
        }

        private void RegistrarSubjectManagementControl_Load(object sender, EventArgs e)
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
            cboDepartment.DataSource = null;
            cboDepartment.Items.Clear();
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
            lblCatalogCount.Text = subjects.Count.ToString("N0") + " subjects in catalog";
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
            if (loading || dgvSubjects.SelectedRows.Count == 0) return;
            Subject subject = dgvSubjects.SelectedRows[0].DataBoundItem as Subject;
            if (subject != null) ShowSubject(subject);
        }

        private void ShowSubject(Subject subject)
        {
            selectedSubject = subject;
            btnDelete.Enabled = true;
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
            catch (MySqlException ex) when (ex.Number == 1451)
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
            if (cboDepartment.SelectedItem == null)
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
            object yearLevel = cboYear.SelectedItem;
            subject.YearLevel = Convert.ToString(yearLevel ?? (selectedSubject == null || string.IsNullOrWhiteSpace(selectedSubject.YearLevel)
                ? "1st Year" : selectedSubject.YearLevel));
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
            catch (MySqlException ex) when (ex.Number == 1062)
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
            bool wasLoading = loading;
            loading = true;
            try
            {
                dgvSubjects.CurrentCell = null;
                dgvSubjects.ClearSelection();
                selectedSubject = null;
                lblFormTitle.Text = "Add New Subject";
                lblFormSubtitle.Text = "Register a subject into the master curriculum catalog.";
                txtCode.Clear();
                txtTitle.Clear();
                nudUnits.Value = nudUnits.Minimum;
                nudLecHours.Value = 0;
                nudLabHours.Value = 0;
                cboDepartment.SelectedIndex = -1;
                cboYear.SelectedIndex = -1;
                LoadPrerequisites();
                cboPrerequisite.SelectedIndex = -1;
                chkRequiresLab.Checked = false;
                chkActiveThisTerm.Checked = true;
                btnDelete.Enabled = false;
            }
            finally { loading = wasLoading; }
        }

        private void ConfigureSubjectGrid()
        {
            dgvSubjects.BackgroundColor = Color.White;
            dgvSubjects.BorderStyle = BorderStyle.None;
            dgvSubjects.GridColor = Color.FromArgb(193, 207, 204);
            dgvSubjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSubjects.EnableHeadersVisualStyles = false;
            dgvSubjects.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSubjects.ColumnHeadersHeight = 40;
            dgvSubjects.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvSubjects.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 243);
            dgvSubjects.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(61, 72, 70);
            dgvSubjects.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 244, 243);
            dgvSubjects.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(61, 72, 70);
            dgvSubjects.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvSubjects.RowTemplate.Height = 50;
            dgvSubjects.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvSubjects.DefaultCellStyle.BackColor = Color.White;
            dgvSubjects.DefaultCellStyle.ForeColor = Color.FromArgb(34, 43, 42);
            dgvSubjects.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            dgvSubjects.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 244, 242);
            dgvSubjects.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 43, 42);
            dgvSubjects.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvSubjects.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvSubjects.Columns[e.ColumnIndex].Name != "colEdit") return;
            Subject subject = dgvSubjects.Rows[e.RowIndex].DataBoundItem as Subject;
            if (subject != null) ShowSubject(subject);
        }

        private void dgvSubjects_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvSubjects.Columns[e.ColumnIndex].Name != "colEdit") return;

            e.PaintBackground(e.CellBounds, true);
            int buttonWidth = Math.Min(72, Math.Max(48, e.CellBounds.Width - 16));
            int buttonHeight = Math.Min(30, Math.Max(22, e.CellBounds.Height - 12));
            Rectangle buttonBounds = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - buttonWidth) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - buttonHeight) / 2,
                buttonWidth, buttonHeight);

            bool selected = dgvSubjects.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected;
            Color fill = selected ? Color.FromArgb(247, 251, 250) : Color.White;
            Color border = Color.FromArgb(193, 207, 204);
            GraphicsState state = e.Graphics.Save();
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundedRectangle(buttonBounds, 7))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
            e.Graphics.Restore(state);

            using (Font buttonFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, "Edit", buttonFont, buttonBounds,
                    Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void LayoutTerm()
        {
            Control host = cboTerm.Parent;
            if (host == null) return;
            const int margin = 24;

            cboTerm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTerm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboTerm.Left = host.ClientSize.Width - margin - cboTerm.Width;
            lblTerm.Left = cboTerm.Left - lblTerm.Width - 8;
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
