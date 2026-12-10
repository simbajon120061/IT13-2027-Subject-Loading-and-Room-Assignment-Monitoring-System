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
    public partial class FacultyRoomsControl : UserControl
    {
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly RoomRepository roomRepository = new RoomRepository(DbConnectionFactory.Default);
        private List<RoomAssignmentRow> assignments = new List<RoomAssignmentRow>();
        private bool loading;

        public FacultyRoomsControl()
        {
            InitializeComponent();
            ConfigureControls();
            txtSearch.TextChanged += (sender, e) => BindAssignments();
            cboDayFilter.SelectedIndexChanged += (sender, e) => BindAssignments();
            cboTypeFilter.SelectedIndexChanged += (sender, e) => BindAssignments();
            btnClear.Click += (sender, e) => ClearFilters();
            dgvMyRooms.SelectionChanged += (sender, e) => ShowSelected();
            btnRequestChange.Click += (sender, e) => RequestChange();
            Load += (sender, e) => LoadAssignments();
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
        }

        private void ConfigureControls()
        {
            cboDayFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDayFilter.Items.AddRange(new object[] { "All days", "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" });
            cboDayFilter.SelectedIndex = 0;
            cboTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvMyRooms.AutoGenerateColumns = false;
            dgvMyRooms.AllowUserToAddRows = false;
            dgvMyRooms.ReadOnly = true;
            dgvMyRooms.RowHeadersVisible = false;
            dgvMyRooms.MultiSelect = false;
            dgvMyRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Subject", "Subject", 1.4F);
            AddColumn("Section", "Section", 0.8F);
            AddColumn("Room", "Room", 0.8F);
            AddColumn("Days", "Days", 0.8F);
            AddColumn("Time", "Time", 1.0F);
            AddColumn("RoomType", "Room Type", 0.8F);
            AddColumn("Status", "Status", 0.8F);
            btnRequestChange.Enabled = false;
            StyleControls();
            SetHint(txtSearch, "Search subject, room or section...");
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvMyRooms.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            });
        }

        private void LoadAssignments()
        {
            try
            {
                User faculty = Session.CurrentUser;
                if (faculty == null || faculty.GetRole() != UserRole.Faculty)
                    throw new InvalidOperationException("A signed-in faculty account is required to view room assignments.");
                List<RoomRecord> rooms = roomRepository.GetAll();
                Dictionary<string, string> types = rooms.ToDictionary(room => room.Name,
                    room => room.RoomType, StringComparer.OrdinalIgnoreCase);
                assignments = scheduleRepository.GetAll()
                    .Where(schedule => schedule.FacultyId == faculty.UserId && !string.IsNullOrWhiteSpace(schedule.Room))
                    .Select(schedule => new RoomAssignmentRow(schedule,
                        types.ContainsKey(schedule.Room) ? types[schedule.Room] : "General"))
                    .OrderBy(row => row.Days).ThenBy(row => row.Schedule.StartTime).ToList();
                var roomTypes = assignments.Select(row => row.RoomType).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToList();
                cboTypeFilter.Items.Clear();
                cboTypeFilter.Items.Add("All room types");
                foreach (string type in roomTypes) cboTypeFilter.Items.Add(type);
                cboTypeFilter.SelectedIndex = 0;
                BindAssignments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load your room assignments.\n\n" + ex.Message,
                    "Room Assignments", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindAssignments()
        {
            if (loading) return;
            string search = txtSearch.Text.Trim();
            string day = Convert.ToString(cboDayFilter.SelectedItem);
            string type = Convert.ToString(cboTypeFilter.SelectedItem);
            var filtered = assignments.Where(row =>
                (day == "All days" || row.Schedule.DayTokens().Contains(day)) &&
                (type == "All room types" || row.RoomType == type) &&
                (row.Subject.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 row.Room.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 row.Section.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            loading = true;
            dgvMyRooms.DataSource = null;
            dgvMyRooms.DataSource = filtered;
            loading = false;
            lblUsage.Text = filtered.Count + (filtered.Count == 1 ? " assigned class" : " assigned classes");
            ShowSelected();
        }

        private void ShowSelected()
        {
            var row = dgvMyRooms.CurrentRow == null ? null : dgvMyRooms.CurrentRow.DataBoundItem as RoomAssignmentRow;
            btnRequestChange.Enabled = row != null;
            if (row == null)
            {
                lblRoomName.Text = "Select a class";
                lblRoomType.Text = "Room type: -";
                lblCapacity.Text = "Capacity: -";
                return;
            }
            RoomRecord room = roomRepository.GetAll().FirstOrDefault(candidate =>
                string.Equals(candidate.Name, row.Room, StringComparison.OrdinalIgnoreCase));
            lblRoomName.Text = row.Room;
            lblRoomType.Text = "Room type: " + row.RoomType;
            lblCapacity.Text = "Capacity: " + (room == null || room.Capacity == 0 ? "Not set" : room.Capacity.ToString());
        }

        private void ClearFilters()
        {
            loading = true;
            txtSearch.Clear();
            cboDayFilter.SelectedIndex = 0;
            cboTypeFilter.SelectedIndex = 0;
            loading = false;
            BindAssignments();
        }

        private void RequestChange()
        {
            var row = dgvMyRooms.CurrentRow == null ? null : dgvMyRooms.CurrentRow.DataBoundItem as RoomAssignmentRow;
            if (row == null) return;
            using (var form = new Form { Text = "Request Schedule Change", StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized, MinimizeBox = false, MaximizeBox = true })
            {
                var requestControl = new FacultyRequestChangeControl();
                requestControl.Dock = DockStyle.Fill;
                form.Controls.Add(requestControl);
                requestControl.SelectSchedule(row.Schedule.ScheduleId);
                form.ShowDialog(FindForm());
            }
            LoadAssignments();
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated) SendMessage(box.Handle, 0x1501, 1, text);
            else box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private void StyleControls()
        {
            DataGridView g = dgvMyRooms;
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

            // Status colors: green = Published, red = Conflict, gray = Draft
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status") return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Published" ? Color.FromArgb(22, 163, 74)
                        : status == "Conflict" ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };

            foreach (Control c in new Control[] { txtSearch, cboDayFilter, cboTypeFilter })
                c.Font = new Font("Segoe UI", 9.5F);

            btnClear.AutoSize = false;
            btnClear.Size = new Size(100, 32);
            btnClear.Font = new Font("Segoe UI", 9F);
            btnClear.Cursor = Cursors.Hand;

            btnRequestChange.AutoSize = false;
            btnRequestChange.Height = 34;
            btnRequestChange.Font = new Font("Segoe UI", 9.5F);
            btnRequestChange.FlatStyle = FlatStyle.Flat;
            btnRequestChange.BackColor = Color.FromArgb(47, 111, 220);
            btnRequestChange.ForeColor = Color.White;
            btnRequestChange.FlatAppearance.BorderSize = 0;
            btnRequestChange.Cursor = Cursors.Hand;

            lblRoomName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblRoomName.ForeColor = Color.FromArgb(24, 39, 61);
            foreach (Label l in new[] { lblRoomType, lblCapacity })
            {
                l.Font = new Font("Segoe UI", 10F);
                l.ForeColor = Color.FromArgb(75, 85, 99);
            }
            lblUsage.Font = new Font("Segoe UI Semibold", 10F);
            lblUsage.ForeColor = Color.FromArgb(24, 39, 61);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;
            int rightEdge = ClientSize.Width - rightMargin;

            // ---- Toolbar: search + filters on the left, Clear on the right ----
            Control bar = btnClear.Parent;
            if (bar != null)
            {
                if (bar.Parent == this) bar.Width = rightEdge - bar.Left;

                txtSearch.Width = 260;
                cboDayFilter.Width = 120;
                cboTypeFilter.Width = 150;
                int x = 16;
                foreach (Control c in new Control[] { txtSearch, cboDayFilter, cboTypeFilter })
                {
                    c.Location = new Point(x, (bar.ClientSize.Height - c.Height) / 2);
                    x = c.Right + 10;
                }

                btnClear.Location = new Point(bar.ClientSize.Width - 14 - btnClear.Width,
                    (bar.ClientSize.Height - btnClear.Height) / 2);
                btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // ---- Details panel on the right ----
            Control panel = lblRoomName.Parent;
            if (panel == null) return;
            if (panel.Parent == this && dgvMyRooms.Parent == this)
            {
                const int panelWidth = 300;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(rightEdge - panelWidth, panel.Top, panelWidth, height);
                dgvMyRooms.SetBounds(dgvMyRooms.Left, dgvMyRooms.Top,
                    panel.Left - 16 - dgvMyRooms.Left, height);
            }

            const int px = 20;
            int width = Math.Max(150, panel.ClientSize.Width - px * 2);
            int y = 16;

            lblRoomName.AutoSize = false;
            lblRoomName.SetBounds(px, y, width, 34);
            y = lblRoomName.Bottom + 8;

            foreach (Label l in new[] { lblRoomType, lblCapacity, lblUsage })
            {
                l.AutoSize = false;
                l.SetBounds(px, y, width, 24);
                y = l.Bottom + 8;
            }

            btnRequestChange.SetBounds(px, y + 8, width, 34);
        }

        private sealed class RoomAssignmentRow
        {
            public Schedule Schedule { get; private set; }
            public string Subject { get { return Schedule.SubjectCode + " - " + Schedule.SubjectTitle; } }
            public string Section { get { return Schedule.Section; } }
            public string Room { get { return Schedule.Room; } }
            public string Days { get { return Schedule.Days; } }
            public string Time { get { return Schedule.TimeText; } }
            public string RoomType { get; private set; }
            public string Status { get { return Schedule.StatusText; } }

            public RoomAssignmentRow(Schedule schedule, string roomType)
            {
                Schedule = schedule;
                RoomType = roomType;
            }
        }
    }
}
