using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarSubjectLoadingControl : UserControl
    {
        private readonly UserRepository userRepository = new UserRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
        private readonly FacultyLoadRepository loadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
        private List<FacultyLoadRow> facultyRows = new List<FacultyLoadRow>();
        private List<Department> departments = new List<Department>();
        private bool loading;

        public RegistrarSubjectLoadingControl()
        {
            InitializeComponent();
            ConfigureControls();
            txtSearch.TextChanged += (sender, e) => BindRows();
            cboDepartmentFilter.SelectedIndexChanged += (sender, e) => BindRows();
            cboStatusFilter.SelectedIndexChanged += (sender, e) => BindRows();
            btnClear.Click += (sender, e) => ClearFilters();
            btnAssignSubject.Click += (sender, e) => AssignLoad();
            btnSetMaxLoad.Click += (sender, e) => SetMaxLoad();
            Load += (sender, e) => LoadData();
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
            dgvFacultyLoad.SelectionChanged += (sender, e) => SyncFaculty();
        }

        private void ConfigureControls()
        {
            cboDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvFacultyLoad.AutoGenerateColumns = false;
            dgvFacultyLoad.AllowUserToAddRows = false;
            dgvFacultyLoad.ReadOnly = true;
            dgvFacultyLoad.RowHeadersVisible = false;
            dgvFacultyLoad.MultiSelect = false;
            dgvFacultyLoad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacultyLoad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Faculty", "Faculty", 1.4F);
            AddColumn("Department", "Department", 1.0F);
            AddColumn("ClassDetails", "Assigned classes", 2.0F);
            AddColumn("UnitsText", "Load / Max", 0.9F);
            AddColumn("Status", "Status", 0.8F);
            cboFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSubject.Visible = false;
            cboSection.Visible = false;
            txtUnits.Visible = false;
            lblFormSubtitle.Text = "Creates a class assignment using Admin subjects, rooms, rules, and load limits.";
            lblLoadResult.Text = "Only active subjects and faculty can be scheduled.";
            btnApproveOverload.Visible = false;

            StyleGrid();
            StyleControls();
            SetHint(txtSearch, "Search faculty or class...");
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvFacultyLoad.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            });
        }

        private void LoadData()
        {
            try
            {
                loading = true;
                departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
                cboDepartmentFilter.Items.Clear();
                cboDepartmentFilter.Items.Add("All departments");
                foreach (Department department in departments) cboDepartmentFilter.Items.Add(department.Name);
                cboDepartmentFilter.SelectedIndex = 0;
                cboStatusFilter.Items.Clear();
                cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Within limit", "Overload", "Conflict", "No classes" });
                cboStatusFilter.SelectedIndex = 0;
                List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
                cboFaculty.DisplayMember = "FullName";
                cboFaculty.DataSource = faculty.Where(user => user.Status == UserStatus.Active).ToList();
                loading = false;
                RefreshRows();
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Unable to load faculty loading data.\n\n" + ex.Message,
                    "Subject Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshRows()
        {
            List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
            List<Schedule> schedules = scheduleRepository.GetAll();
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            Dictionary<int, int> units = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            var settings = new SystemSettingsStore(DbConnectionFactory.Default);
            int defaultMax;
            if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMax)) defaultMax = 24;
            facultyRows = faculty.Select(user =>
            {
                List<Schedule> assigned = schedules.Where(schedule => schedule.FacultyId == user.UserId).ToList();
                int currentUnits = assigned.Sum(schedule => units.ContainsKey(schedule.SubjectId) ? units[schedule.SubjectId] : 0);
                int max = loadRepository.GetMaxUnits(user.UserId, defaultMax);
                return new FacultyLoadRow(user, assigned, currentUnits, max);
            }).OrderBy(row => row.Faculty).ToList();
            BindRows();
        }

        private void BindRows()
        {
            if (loading) return;
            string search = txtSearch.Text.Trim();
            string department = Convert.ToString(cboDepartmentFilter.SelectedItem);
            string status = Convert.ToString(cboStatusFilter.SelectedItem);
            var filtered = facultyRows.Where(row =>
                (string.IsNullOrEmpty(search) || row.Faculty.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 row.ClassDetails.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) &&
                (department == "All departments" || row.Department == department) &&
                (status == "All statuses" || row.Status == status)).ToList();
            dgvFacultyLoad.DataSource = null;
            dgvFacultyLoad.DataSource = filtered;
            lblFormTitle.Text = filtered.Count + " faculty member(s)";
        }

        private void AssignLoad()
        {
            User faculty = cboFaculty.SelectedItem as User;
            if (faculty == null) { MessageBox.Show("Select an active faculty member first.", "Subject Loading"); return; }
            try
            {
                if (AdminScheduleManagementControl.AddClassForFaculty(faculty, FindForm())) RefreshRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign the class.\n\n" + ex.Message,
                    "Subject Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetMaxLoad()
        {
            FacultyLoadRow row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            if (row == null) { MessageBox.Show("Select a faculty member first.", "Subject Loading"); return; }
            try
            {
                using (var dialog = new Form { Text = "Set Faculty Load Limit", StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(360, 140) })
                {
                    var units = new NumericUpDown { Location = new Point(190, 45), Minimum = 1, Maximum = 60, Value = Math.Max(1, Math.Min(60, row.MaxUnits)) };
                    dialog.Controls.Add(new Label { Text = row.Faculty, Location = new Point(16, 15), AutoSize = true });
                    dialog.Controls.Add(new Label { Text = "Maximum units per term", Location = new Point(16, 48), AutoSize = true });
                    dialog.Controls.Add(units);
                    var save = new Button { Text = "Save", Location = new Point(170, 90), Size = new Size(78, 30), DialogResult = DialogResult.OK };
                    var cancel = new Button { Text = "Cancel", Location = new Point(260, 90), Size = new Size(78, 30), DialogResult = DialogResult.Cancel };
                    dialog.Controls.Add(save);
                    dialog.Controls.Add(cancel);
                    dialog.AcceptButton = save;
                    dialog.CancelButton = cancel;
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    loadRepository.SetMaxUnits(row.User.UserId, (int)units.Value);
                }
                RefreshRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update the faculty load limit.\n\n" + ex.Message,
                    "Subject Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFilters()
        {
            loading = true;
            txtSearch.Clear();
            cboDepartmentFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndex = 0;
            loading = false;
            BindRows();
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated) SendMessage(box.Handle, 0x1501, 1, text);
            else box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private void StyleGrid()
        {
            DataGridView g = dgvFacultyLoad;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Color.FromArgb(229, 231, 235);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            g.RowTemplate.Height = 44;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);

            // Status colors: green = Within limit, red = Overload/Conflict, gray = No classes
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status") return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Within limit" ? Color.FromArgb(22, 163, 74)
                        : (status == "Overload" || status == "Conflict") ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
        }

        private void StyleControls()
        {
            // Same font for the search box and both filters
            foreach (Control c in new Control[] { txtSearch, cboDepartmentFilter, cboStatusFilter, cboFaculty })
                c.Font = new Font("Segoe UI", 9.5F);

            // Same size for every button
            foreach (Button b in new[] { btnClear, btnSetMaxLoad, btnAssignSubject })
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }

            lblFormTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblFormSubtitle.Font = new Font("Segoe UI", 9F);
            lblFormSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblLoadResult.Font = new Font("Segoe UI", 9F);
            lblLoadResult.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void LayoutPage()
        {
            // ---- Toolbar ----
            Control bar = btnClear.Parent;
            if (bar != null)
            {
                txtSearch.Width = 260;
                cboDepartmentFilter.Width = 150;
                cboStatusFilter.Width = 140;

                int x = 16;
                foreach (Control c in new Control[] { txtSearch, cboDepartmentFilter, cboStatusFilter })
                {
                    c.Location = new Point(x, (bar.ClientSize.Height - c.Height) / 2);
                    x = c.Right + 10;
                }

                int top = (bar.ClientSize.Height - btnSetMaxLoad.Height) / 2;
                btnSetMaxLoad.Location = new Point(bar.ClientSize.Width - 14 - btnSetMaxLoad.Width, top);
                btnClear.Location = new Point(btnSetMaxLoad.Left - 8 - btnClear.Width, top);
                btnSetMaxLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // ---- Assign panel ----
            Control host = lblFormTitle.Parent;
            if (host == null) return;
            const int px = 20;
            int width = Math.Max(150, host.ClientSize.Width - px * 2);

            // Captions of the hidden Subject / Section / Units controls
            foreach (Label l in host.Controls.OfType<Label>())
                if (l.Text == "Subject" || l.Text == "Section" || l.Text == "Units") l.Visible = false;

            int y = 16;
            lblFormTitle.AutoSize = false;
            lblFormTitle.SetBounds(px, y, width, 30);
            y = lblFormTitle.Bottom + 2;

            lblFormSubtitle.Text = "Assign a class using Admin subjects, rooms and load rules.";
            lblFormSubtitle.AutoSize = false;
            lblFormSubtitle.SetBounds(px, y, width, 40);       // wraps onto 2 lines if needed
            y = lblFormSubtitle.Bottom + 14;

            Label facultyCaption = host.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "Faculty");
            if (facultyCaption != null)
            {
                facultyCaption.AutoSize = true;
                facultyCaption.Font = new Font("Segoe UI", 9F);
                facultyCaption.ForeColor = Color.FromArgb(107, 114, 128);
                facultyCaption.Location = new Point(px, y);
                y = facultyCaption.Bottom + 4;
            }
            cboFaculty.SetBounds(px, y, width, cboFaculty.Height);
            y = cboFaculty.Bottom + 14;

            lblLoadResult.AutoSize = false;
            lblLoadResult.SetBounds(px, y, width, 36);
            y = lblLoadResult.Bottom + 12;

            btnAssignSubject.Location = new Point(px, y);
            Button cancel = host.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Cancel");
            if (cancel != null)
            {
                cancel.AutoSize = false;
                cancel.Size = new Size(100, 32);
                cancel.Font = new Font("Segoe UI", 9F);
                cancel.Location = new Point(btnAssignSubject.Right + 8, y);
            }
        }

        private void SyncFaculty()
        {
            var row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            var list = cboFaculty.DataSource as List<User>;
            if (row == null || list == null) return;
            User match = list.FirstOrDefault(u => u.UserId == row.User.UserId);
            if (match != null) cboFaculty.SelectedItem = match;
        }
        private sealed class FacultyLoadRow
        {
            public User User { get; private set; }
            public string Faculty { get { return User.FullName; } }
            public string Department { get { return string.IsNullOrWhiteSpace(User.DepartmentName) ? "Unassigned" : User.DepartmentName; } }
            public string ClassDetails { get; private set; }
            public int Units { get; private set; }
            public int MaxUnits { get; private set; }
            public string UnitsText { get { return Units + " / " + MaxUnits; } }
            public string Status { get; private set; }

            public FacultyLoadRow(User user, List<Schedule> schedules, int units, int maxUnits)
            {
                User = user;
                Units = units;
                MaxUnits = maxUnits;
                ClassDetails = schedules.Count == 0 ? "No assigned classes" : string.Join("; ", schedules.Select(schedule =>
                    schedule.SubjectCode + "/" + schedule.Section + " " + schedule.Days + " " + schedule.TimeText + " " + schedule.Room));
                Status = schedules.Any(schedule => schedule.StatusText == "Conflict") ? "Conflict" :
                    schedules.Count == 0 ? "No classes" : units > maxUnits ? "Overload" : "Within limit";
            }
        }
    }
}
