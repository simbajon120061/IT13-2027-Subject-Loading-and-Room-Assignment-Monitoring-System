using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
            cboSubject.SelectedIndexChanged += (sender, e) => UpdateLoadPreview();
            Load += (sender, e) => LoadData();
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
            dgvFacultyLoad.SelectionChanged += (sender, e) => SyncFaculty();
        }

        private void ConfigureControls()
        {
            cboDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Visible = false;
            dgvFacultyLoad.AutoGenerateColumns = false;
            dgvFacultyLoad.AllowUserToAddRows = false;
            dgvFacultyLoad.ReadOnly = true;
            dgvFacultyLoad.RowHeadersVisible = false;
            dgvFacultyLoad.MultiSelect = false;
            dgvFacultyLoad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacultyLoad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Faculty", "Faculty", 1.55F);
            AddColumn("AssignedSubjectCountText", "Subjects", 0.78F);
            AddColumn("UnitsText", "Units / Max", 0.92F);
            AddColumn("WeeklyHoursText", "Weekly Hrs", 0.85F);
            AddColumn("Status", "Status", 0.9F);
            cboFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFaculty.Visible = false;
            cboSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSubject.Visible = true;
            cboSection.Visible = false;
            txtUnits.Visible = false;
            lblFormTitle.Text = "Assign Subject Load";
            lblFormSubtitle.Text = "Select a faculty member";
            lblLoadResult.Text = "Select an offering to preview the faculty load and schedule check.";
            btnApproveOverload.Visible = false;
            btnClear.Visible = false;
            btnSetMaxLoad.Visible = false;
            btnCancel.Visible = false;
            label5.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            lblRemaining.Cursor = Cursors.Hand;
            lblRemaining.Click += (sender, e) => SetMaxLoad();

            StyleGrid();
            StyleControls();
            txtSearch.Text = string.Empty;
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
                cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Available", "Full Load", "Overload", "Conflict", "No classes" });
                cboStatusFilter.SelectedIndex = 0;
                List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
                cboFaculty.DisplayMember = "FullName";
                cboFaculty.DataSource = faculty.Where(user => user.Status == UserStatus.Active).ToList();
                cboSubject.DisplayMember = "ScheduleDisplay";
                cboSubject.DataSource = subjectRepository.Search("", "", "", "Active");
                cboSubject.Format += (sender, e) =>
                {
                    Subject subject = e.ListItem as Subject;
                    if (subject != null) e.Value = subject.Code + " · " + subject.Title + " (" + subject.Units + " units)";
                };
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
            facultyRows = faculty.Where(user => user.Status == UserStatus.Active).Select(user =>
            {
                List<Schedule> assigned = schedules.Where(schedule => schedule.FacultyId == user.UserId).ToList();
                int currentUnits = assigned.Sum(schedule => units.ContainsKey(schedule.SubjectId) ? units[schedule.SubjectId] : 0);
                int max = loadRepository.GetMaxUnits(user.UserId, defaultMax);
                return new FacultyLoadRow(user, assigned, currentUnits, max, units);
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
            lblFacultyCount.Text = facultyRows.Count(row => row.Units > 0) + " / " + facultyRows.Count + " loaded";
            lblFormTitle.Text = "Assign Subject Load";
            SyncFaculty();
        }

        private void AssignLoad()
        {
            User faculty = cboFaculty.SelectedItem as User;
            if (faculty == null) { MessageBox.Show("Select an active faculty member first.", "Subject Loading"); return; }
            try
            {
                Subject subject = cboSubject.SelectedItem as Subject;
                if (AdminScheduleManagementControl.AddClassForFaculty(faculty, FindForm(), subject)) RefreshRows();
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
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(193, 207, 204);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 46;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 243);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(62, 73, 71);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 244, 243);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(62, 73, 71);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            g.RowTemplate.Height = 68;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 8F);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(31, 40, 39);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 246, 243);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 40, 39);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 250);
            g.CellPainting += Grid_CellPainting;

            // Status colors: green = Within limit, red = Overload/Conflict, gray = No classes
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status") return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Available" ? Color.FromArgb(22, 100, 55)
                        : (status == "Overload" || status == "Conflict" || status == "Full Load") ? Color.FromArgb(133, 70, 0)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
        }

        private void StyleControls()
        {
            // Same font for the search box and both filters
            foreach (Control c in new Control[] { txtSearch, cboDepartmentFilter, cboStatusFilter, cboFaculty, cboSubject })
                c.Font = new Font("Segoe UI", 9.5F);

            // Same size for every button
            foreach (Button b in new[] { btnClear, btnSetMaxLoad, btnAssignSubject })
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }

            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(31, 40, 39);
            lblFormSubtitle.Font = new Font("Segoe UI", 7.5F);
            lblFormSubtitle.ForeColor = Color.FromArgb(77, 91, 89);
            lblLoadResult.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblLoadResult.ForeColor = Color.FromArgb(22, 100, 55);
        }

        private void LayoutPage()
        {
            if (ClientSize.Width < 100 || pnlListCard == null) return;
            const int margin = 24;
            const int gap = 24;
            const int top = 24;
            int availableWidth = ClientSize.Width - margin * 2;
            int detailWidth = Math.Min(392, Math.Max(320, (int)(availableWidth * 0.40)));
            int listWidth = Math.Max(420, availableWidth - detailWidth - gap);
            int listHeight = Math.Max(240, ClientSize.Height - top - margin);
            int detailHeight = 395;

            pnlListCard.SetBounds(margin, top, listWidth, listHeight);
            pnlToolbar.SetBounds(1, 1, listWidth - 2, 64);
            dgvFacultyLoad.SetBounds(1, 65, listWidth - 2, listHeight - 66);
            pnlAssign.SetBounds(margin + listWidth + gap, top, detailWidth, detailHeight);

            int barWidth = pnlToolbar.ClientSize.Width;
            txtSearch.SetBounds(16, 15, Math.Min(240, Math.Max(160, barWidth / 3)), 36);
            cboDepartmentFilter.SetBounds(txtSearch.Right + 12, 14, Math.Min(180, Math.Max(130, barWidth / 4)), 36);
            lblFacultyCount.Location = new Point(Math.Max(cboDepartmentFilter.Right + 16, barWidth - lblFacultyCount.Width - 16), 24);

            const int px = 20;
            int formWidth = Math.Max(150, detailWidth - px * 2);
            lblFormTitle.AutoSize = false;
            lblFormTitle.SetBounds(px, 18, formWidth, 24);
            lblFormSubtitle.AutoSize = false;
            lblFormSubtitle.SetBounds(px, 43, Math.Max(160, formWidth - 82), 20);
            lblRemaining.SetBounds(detailWidth - px - 70, 20, 70, 22);
            pnlDivider.SetBounds(px, 77, formWidth, 1);
            label4.Text = "Unassigned Subject Offering";
            label4.AutoSize = false;
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(31, 40, 39);
            label4.SetBounds(px, 92, formWidth, 18);
            cboSubject.SetBounds(px, 113, formWidth, 38);
            pnlAssigned.SetBounds(px, 165, formWidth, 88);
            lblAssignedTitle.SetBounds(12, 10, formWidth - 24, 18);
            lblAssignedCourses.SetBounds(12, 34, formWidth - 24, 46);
            lblLoadResult.SetBounds(px, 265, formWidth, 54);
            lblLoadResult.AutoSize = false;
            lblLoadResult.Padding = new Padding(10, 4, 10, 4);
            btnAssignSubject.Text = "Assign Subject to Faculty";
            btnAssignSubject.SetBounds(px, 333, formWidth, 38);
            btnAssignSubject.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        }

        private void SyncFaculty()
        {
            var row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            var list = cboFaculty.DataSource as List<User>;
            if (row == null || list == null) return;
            User match = list.FirstOrDefault(u => u.UserId == row.User.UserId);
            if (match != null && cboFaculty.SelectedItem != match) cboFaculty.SelectedItem = match;
            lblFormSubtitle.Text = row.Faculty + " · " + row.Units + " / " + row.MaxUnits + " units assigned";
            lblRemaining.Text = "+" + Math.Max(0, row.MaxUnits - row.Units) + "u Left";
            lblAssignedTitle.Text = "Current Assigned Subjects (" + row.Units + " units)";
            lblAssignedCourses.Text = string.IsNullOrWhiteSpace(row.AssignedCourseLines)
                ? "No subjects assigned yet."
                : row.AssignedCourseLines;
            UpdateLoadPreview();
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = dgvFacultyLoad.Columns[e.ColumnIndex].DataPropertyName;
            if (column == "Faculty")
            {
                var row = dgvFacultyLoad.Rows[e.RowIndex].DataBoundItem as FacultyLoadRow;
                if (row == null) return;
                e.PaintBackground(e.CellBounds, true);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                Rectangle textBounds = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 10,
                    e.CellBounds.Width - 18, 22);
                using (Font nameFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (Font deptFont = new Font("Segoe UI", 7F))
                {
                    TextRenderer.DrawText(e.Graphics, row.Faculty, nameFont, textBounds,
                        Color.FromArgb(31, 40, 39), TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                    textBounds.Y += 22;
                    TextRenderer.DrawText(e.Graphics, row.Department, deptFont, textBounds,
                        Color.FromArgb(77, 91, 89), TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                }
                e.Handled = true;
                return;
            }
            if (column != "Status") return;

            string status = Convert.ToString(e.Value);
            Color fill = status == "Available" ? Color.FromArgb(220, 250, 231) :
                status == "Full Load" ? Color.FromArgb(255, 242, 193) :
                status == "Overload" || status == "Conflict" ? Color.FromArgb(255, 218, 218) :
                Color.FromArgb(235, 238, 237);
            Color fore = status == "Available" ? Color.FromArgb(22, 100, 55) :
                status == "Full Load" ? Color.FromArgb(133, 70, 0) :
                status == "Overload" || status == "Conflict" ? Color.FromArgb(160, 25, 25) :
                Color.FromArgb(67, 78, 76);
            e.PaintBackground(e.CellBounds, true);
            using (Font badgeFont = new Font("Segoe UI", 7F, FontStyle.Bold))
            {
                int badgeWidth = Math.Min(e.CellBounds.Width - 10,
                    TextRenderer.MeasureText(status, badgeFont).Width + 18);
                Rectangle badge = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 20) / 2, badgeWidth, 20);
                using (GraphicsPath path = RoundedRectangle(badge, 10))
                using (SolidBrush brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, status, badgeFont, badge, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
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

        private void UpdateLoadPreview()
        {
            var row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            Subject subject = cboSubject.SelectedItem as Subject;
            if (row == null || subject == null) return;
            int next = row.Units + subject.Units;
            bool withinLimit = next <= row.MaxUnits;
            lblLoadResult.BackColor = withinLimit ? Color.FromArgb(220, 250, 231) : Color.FromArgb(255, 242, 193);
            lblLoadResult.ForeColor = withinLimit ? Color.FromArgb(22, 100, 55) : Color.FromArgb(133, 70, 0);
            lblLoadResult.Text = withinLimit
                ? "Within " + row.MaxUnits + "-unit limit (New total: " + next + " / " + row.MaxUnits + " units). Schedule conflicts checked before saving."
                : "New total: " + next + " units exceeds the " + row.MaxUnits + "-unit limit. Overload approval may be required.";
        }
        private sealed class FacultyLoadRow
        {
            public User User { get; private set; }
            public string Faculty { get { return User.FullName; } }
            public string Department { get { return string.IsNullOrWhiteSpace(User.DepartmentName) ? "Unassigned" : User.DepartmentName; } }
            public string ClassDetails { get; private set; }
            public string AssignedCourseLines { get; private set; }
            public int AssignedSubjectCount { get; private set; }
            public string AssignedSubjectCountText { get { return AssignedSubjectCount + (AssignedSubjectCount == 1 ? " subject" : " subjects"); } }
            public string WeeklyHoursText { get; private set; }
            public int Units { get; private set; }
            public int MaxUnits { get; private set; }
            public string UnitsText { get { return Units + " / " + MaxUnits + " u"; } }
            public string Status { get; private set; }

            public FacultyLoadRow(User user, List<Schedule> schedules, int units, int maxUnits, Dictionary<int, int> unitsBySubject)
            {
                User = user;
                Units = units;
                MaxUnits = maxUnits;
                ClassDetails = schedules.Count == 0 ? "No assigned classes" : string.Join("; ", schedules.Select(schedule =>
                    schedule.SubjectCode + "/" + schedule.Section + " " + schedule.Days + " " + schedule.TimeText + " " + schedule.Room));
                AssignedSubjectCount = schedules.Select(schedule => schedule.SubjectId).Distinct().Count();
                AssignedCourseLines = string.Join(Environment.NewLine, schedules.Take(2).Select(schedule =>
                    schedule.SubjectCode + "  •  " + schedule.Section + "                 " +
                    (unitsBySubject.ContainsKey(schedule.SubjectId) ? unitsBySubject[schedule.SubjectId].ToString("0.0") : "0.0") + " u"));
                double weeklyHours = schedules.Sum(schedule =>
                    (schedule.EndTime - schedule.StartTime).TotalHours * Math.Max(1, schedule.DayTokens().Count()));
                WeeklyHoursText = weeklyHours.ToString("0") + " hrs";
                Status = schedules.Any(schedule => schedule.StatusText == "Conflict") ? "Conflict" :
                    schedules.Count == 0 ? "No classes" : units > maxUnits ? "Overload" :
                    units == maxUnits ? "Full Load" : "Available";
            }
        }
    }
}
