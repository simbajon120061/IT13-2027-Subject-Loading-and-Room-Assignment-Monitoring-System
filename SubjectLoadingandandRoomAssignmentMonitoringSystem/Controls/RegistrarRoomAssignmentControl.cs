using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarRoomAssignmentControl : UserControl
    {
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly RoomRepository roomRepository = new RoomRepository(DbConnectionFactory.Default);
        private readonly ScheduleChangeRequestRepository requestRepository =
            new ScheduleChangeRequestRepository(DbConnectionFactory.Default);
        private List<Schedule> schedules = new List<Schedule>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private bool loading;
        private bool updatingAvailableRooms;

        public RegistrarRoomAssignmentControl()
        {
            InitializeComponent();
            ConfigureControls();
            cboSectionFilter.SelectedIndexChanged += FilterChanged;
            cboFacultyFilter.SelectedIndexChanged += FilterChanged;
            cboDayFilter.SelectedIndexChanged += FilterChanged;
            chkUnassignedOnly.CheckedChanged += FilterChanged;
            btnClear.Click += (sender, e) => ClearFilters();
            btnCheckConflicts.Click += (sender, e) => CheckConflicts();
            dgvSchedules.SelectionChanged += (sender, e) => ShowSelectedSchedule();
            dgvAvailableRooms.SelectionChanged += (sender, e) => SelectAvailableRoom();
            cboRoom.SelectedIndexChanged += (sender, e) => ShowAvailableRooms();
            btnAssignRoom.Click += (sender, e) => AssignRoom();
            btnViewRequests.Click += btnViewRequests_Click;
            Load += (sender, e) => LoadData();
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
        }

        private void ConfigureControls()
        {
            foreach (ComboBox combo in new[] { cboSectionFilter, cboFacultyFilter, cboDayFilter, cboRoom })
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
            chkUnassignedOnly.Text = "Unassigned only";
            dgvSchedules.AutoGenerateColumns = false;
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.MultiSelect = false;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn(dgvSchedules, "SubjectText", "Subject", 1.4F);
            AddColumn(dgvSchedules, "Section", "Section", 0.7F);
            AddColumn(dgvSchedules, "FacultyName", "Faculty", 1.0F);
            AddColumn(dgvSchedules, "Days", "Days", 0.7F);
            AddColumn(dgvSchedules, "TimeText", "Time", 0.8F);
            AddColumn(dgvSchedules, "Room", "Room", 0.7F);
            AddColumn(dgvSchedules, "StatusText", "Status", 0.7F);
            dgvAvailableRooms.AutoGenerateColumns = false;
            dgvAvailableRooms.AllowUserToAddRows = false;
            dgvAvailableRooms.ReadOnly = true;
            dgvAvailableRooms.RowHeadersVisible = false;
            dgvAvailableRooms.MultiSelect = false;
            dgvAvailableRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvailableRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn(dgvAvailableRooms, "Name", "Room", 1.0F);
            AddColumn(dgvAvailableRooms, "RoomType", "Type", 0.8F);
            AddColumn(dgvAvailableRooms, "CapacityText", "Capacity", 0.8F);
            cboRoom.DisplayMember = "Name";
            btnAssignRoom.Enabled = false;
            lblPendingRequests.Text = "Pending requests: 0";
            StyleControls();
        }

        private static void AddColumn(DataGridView grid, string property, string header, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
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
                schedules = scheduleRepository.GetAll();
                rooms = roomRepository.GetAll().Where(room => room.IsActive).ToList();
                FillFilter(cboSectionFilter, "All sections", schedules.Select(schedule => schedule.Section));
                FillFilter(cboFacultyFilter, "All faculty", schedules.Select(schedule => schedule.FacultyId + "|" + schedule.FacultyName));
                FillFilter(cboDayFilter, "All days", schedules.SelectMany(schedule => schedule.DayTokens()).Distinct());
                cboRoom.DataSource = rooms;
                cboRoom.SelectedIndex = rooms.Count == 0 ? -1 : 0;
                loading = false;
                lblPendingRequests.Text = "Pending requests: " + requestRepository.GetAll().Count(request => request.Status == "Pending");
                BindSchedules();
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Unable to load room assignments.\n\n" + ex.Message,
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void FillFilter(ComboBox combo, string allText, IEnumerable<string> values)
        {
            combo.Items.Clear();
            combo.Items.Add(allText);
            foreach (string value in values.Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value)) combo.Items.Add(value);
            combo.SelectedIndex = 0;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (!loading) BindSchedules();
        }

        private void BindSchedules()
        {
            if (loading) return;
            string section = Convert.ToString(cboSectionFilter.SelectedItem);
            string faculty = Convert.ToString(cboFacultyFilter.SelectedItem);
            string day = Convert.ToString(cboDayFilter.SelectedItem);
            int facultyId = 0;
            if (!string.IsNullOrEmpty(faculty) && faculty != "All faculty")
                int.TryParse(faculty.Split('|')[0], out facultyId);
            var filtered = schedules.Where(schedule =>
                (section == "All sections" || schedule.Section == section) &&
                (facultyId == 0 || schedule.FacultyId == facultyId) &&
                (day == "All days" || schedule.DayTokens().Contains(day)) &&
                (!chkUnassignedOnly.Checked || string.IsNullOrWhiteSpace(schedule.Room)))
                .OrderBy(schedule => schedule.Days).ThenBy(schedule => schedule.StartTime).ToList();
            dgvSchedules.DataSource = null;
            dgvSchedules.DataSource = filtered;
            ShowSelectedSchedule();
        }

        private Schedule SelectedSchedule()
        {
            return dgvSchedules.CurrentRow == null ? null : dgvSchedules.CurrentRow.DataBoundItem as Schedule;
        }

        private void ShowSelectedSchedule()
        {
            Schedule selected = SelectedSchedule();
            if (selected == null)
            {
                lblSelectedClass.Text = "Select a class";
                lblSelectedSlot.Text = "";
                btnAssignRoom.Enabled = false;
                dgvAvailableRooms.DataSource = null;
                return;
            }
            lblSelectedClass.Text = selected.SubjectCode + " / " + selected.Section;
            lblSelectedSlot.Text = selected.Days + " | " + selected.TimeText + " | Current room: " +
                (string.IsNullOrWhiteSpace(selected.Room) ? "Unassigned" : selected.Room);
            ShowAvailableRooms();
        }

        private void ShowAvailableRooms()
        {
            Schedule selected = SelectedSchedule();
            RoomRecord chosen = cboRoom.SelectedItem as RoomRecord;
            List<Schedule> all = schedules;
            var available = rooms.Where(room => !all.Any(existing => existing.ScheduleId != (selected == null ? 0 : selected.ScheduleId) &&
                string.Equals(existing.Room, room.Name, StringComparison.OrdinalIgnoreCase) && selected != null && selected.Overlaps(existing)))
                .Select(room => new AvailableRoomRow(room)).ToList();
            updatingAvailableRooms = true;
            dgvAvailableRooms.DataSource = null;
            dgvAvailableRooms.DataSource = available;
            if (chosen != null)
            {
                foreach (DataGridViewRow row in dgvAvailableRooms.Rows)
                {
                    var room = row.DataBoundItem as AvailableRoomRow;
                    if (room != null && room.Room.RoomId == chosen.RoomId)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
            updatingAvailableRooms = false;
            btnAssignRoom.Enabled = selected != null && chosen != null && available.Any(row => row.Room.RoomId == chosen.RoomId);
        }

        private void SelectAvailableRoom()
        {
            if (updatingAvailableRooms) return;
            var row = dgvAvailableRooms.CurrentRow == null ? null : dgvAvailableRooms.CurrentRow.DataBoundItem as AvailableRoomRow;
            if (row == null) return;
            cboRoom.SelectedItem = rooms.FirstOrDefault(room => room.RoomId == row.Room.RoomId);
        }

        private void AssignRoom()
        {
            Schedule selected = SelectedSchedule();
            RoomRecord room = cboRoom.SelectedItem as RoomRecord;
            if (selected == null || room == null) return;
            try
            {
                scheduleRepository.UpdateAssignment(selected.ScheduleId, selected.Days,
                    selected.StartTime, selected.EndTime, room.Name);
                LoadData();
                MessageBox.Show("Room assigned successfully. The Admin schedule now shows the updated room.",
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign this room.\n\n" + ex.Message,
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CheckConflicts()
        {
            try
            {
                int count = scheduleRepository.RecheckConflicts();
                LoadData();
                MessageBox.Show(count + " conflicting class(es) found. See the Admin Schedules page for details.",
                    "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to check conflicts.\n\n" + ex.Message,
                    "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFilters()
        {
            loading = true;
            cboSectionFilter.SelectedIndex = 0;
            cboFacultyFilter.SelectedIndex = 0;
            cboDayFilter.SelectedIndex = 0;
            chkUnassignedOnly.Checked = false;
            loading = false;
            BindSchedules();
        }

        private void btnViewRequests_Click(object sender, EventArgs e)
        {
            using (var dialog = new RequestReviewDialog(requestRepository, scheduleRepository))
                dialog.ShowDialog(FindForm());
            LoadData();
        }

        private static void StyleGrid(DataGridView g, int rowHeight)
        {
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Color.FromArgb(229, 231, 235);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = rowHeight - 2;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            g.RowTemplate.Height = rowHeight;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }

        private void StyleControls()
        {
            StyleGrid(dgvSchedules, 44);
            StyleGrid(dgvAvailableRooms, 36);

            // Status colors: green = Published, red = Conflict, gray = Draft
            dgvSchedules.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                if (dgvSchedules.Columns[e.ColumnIndex].HeaderText != "Status") return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Published" ? Color.FromArgb(22, 163, 74)
                        : status == "Conflict" ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };

            foreach (ComboBox c in new[] { cboSectionFilter, cboFacultyFilter, cboDayFilter, cboRoom })
                c.Font = new Font("Segoe UI", 9.5F);
            chkUnassignedOnly.Font = new Font("Segoe UI", 9.5F);

            foreach (Button b in new[] { btnClear, btnCheckConflicts, btnAssignRoom, btnViewRequests })
            {
                b.AutoSize = false;
                b.Size = new Size(b == btnCheckConflicts || b == btnViewRequests ? 120 : 100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }

            lblSelectedClass.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSelectedClass.ForeColor = Color.FromArgb(24, 39, 61);
            lblSelectedSlot.Font = new Font("Segoe UI", 9F);
            lblSelectedSlot.ForeColor = Color.FromArgb(107, 114, 128);
            lblPendingRequests.Font = new Font("Segoe UI Semibold", 9.5F);
            lblPendingRequests.ForeColor = Color.FromArgb(24, 39, 61);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;

            // ---- Toolbar: filters on the left, buttons on the right ----
            Control bar = btnClear.Parent;
            if (bar != null)
            {
                if (bar.Parent == this) bar.Width = ClientSize.Width - bar.Left - rightMargin;

                cboSectionFilter.Width = 150;
                cboFacultyFilter.Width = 170;
                cboDayFilter.Width = 120;
                int x = 16;
                foreach (Control c in new Control[] { cboSectionFilter, cboFacultyFilter, cboDayFilter, chkUnassignedOnly })
                {
                    c.Location = new Point(x, (bar.ClientSize.Height - c.Height) / 2);
                    x = c.Right + 10;
                }

                int top = (bar.ClientSize.Height - btnCheckConflicts.Height) / 2;
                btnCheckConflicts.Location = new Point(bar.ClientSize.Width - 14 - btnCheckConflicts.Width, top);
                btnClear.Location = new Point(btnCheckConflicts.Left - 8 - btnClear.Width, top);
                btnCheckConflicts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // ---- Right panel: leave a gap to the window edge ----
            Control panel = lblSelectedClass.Parent;
            if (panel == null) return;
            if (panel.Parent == this && dgvSchedules.Parent == this)
            {
                const int panelWidth = 340;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(ClientSize.Width - rightMargin - panelWidth, panel.Top, panelWidth, height);
                dgvSchedules.SetBounds(dgvSchedules.Left, dgvSchedules.Top,
                    panel.Left - 16 - dgvSchedules.Left, height);
            }

            // ---- Panel content: 20px padding on both sides ----
            const int px = 20;
            int width = Math.Max(150, panel.ClientSize.Width - px * 2);
            int y = 16;

            lblSelectedClass.AutoSize = false;
            lblSelectedClass.SetBounds(px, y, width, 28);
            y = lblSelectedClass.Bottom + 2;

            lblSelectedSlot.AutoSize = false;
            lblSelectedSlot.SetBounds(px, y, width, 40);        // wraps to 2 lines
            y = lblSelectedSlot.Bottom + 12;

            Label roomsCaption = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith("Available rooms"));
            if (roomsCaption != null)
            {
                roomsCaption.AutoSize = true;
                roomsCaption.Font = new Font("Segoe UI Semibold", 9.5F);
                roomsCaption.ForeColor = Color.FromArgb(24, 39, 61);
                roomsCaption.Location = new Point(px, y);
                y = roomsCaption.Bottom + 6;
            }
            dgvAvailableRooms.SetBounds(px, y, width, 150);
            y = dgvAvailableRooms.Bottom + 16;

            Label assignCaption = panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "Assign Room");
            if (assignCaption != null)
            {
                assignCaption.AutoSize = true;
                assignCaption.Font = new Font("Segoe UI Semibold", 9.5F);
                assignCaption.ForeColor = Color.FromArgb(24, 39, 61);
                assignCaption.Location = new Point(px, y);
                y = assignCaption.Bottom + 6;
            }
            cboRoom.SetBounds(px, y, width, cboRoom.Height);
            y = cboRoom.Bottom + 16;

            btnAssignRoom.Location = new Point(px, y);
            btnViewRequests.Location = new Point(btnAssignRoom.Right + 8, y);
            y = btnAssignRoom.Bottom + 16;

            lblPendingRequests.AutoSize = true;
            lblPendingRequests.Location = new Point(px, y);
        }

        private sealed class AvailableRoomRow
        {
            public RoomRecord Room { get; private set; }
            public string Name { get { return Room.Name; } }
            public string RoomType { get { return Room.RoomType; } }
            public string CapacityText { get { return Room.Capacity == 0 ? "Not set" : Room.Capacity.ToString(); } }
            public AvailableRoomRow(RoomRecord room) { Room = room; }
        }

        private sealed class RequestReviewDialog : Form
        {
            private readonly ScheduleChangeRequestRepository requests;
            private readonly ScheduleRepository schedules;
            private readonly DataGridView grid = new DataGridView();

            public RequestReviewDialog(ScheduleChangeRequestRepository requests, ScheduleRepository schedules)
            {
                this.requests = requests;
                this.schedules = schedules;
                Text = "Schedule Change Requests";
                StartPosition = FormStartPosition.CenterParent;
                WindowState = FormWindowState.Maximized;
                var approve = new Button { Text = "Approve", Dock = DockStyle.Right, Width = 120 };
                var reject = new Button { Text = "Reject", Dock = DockStyle.Right, Width = 120 };
                var toolbar = new Panel { Dock = DockStyle.Bottom, Height = 48 };
                toolbar.Controls.Add(approve);
                toolbar.Controls.Add(reject);
                approve.Click += (sender, e) => Review(true);
                reject.Click += (sender, e) => Review(false);
                grid.Dock = DockStyle.Fill;
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.RowHeadersVisible = false;
                grid.MultiSelect = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                AddColumn("FacultyName", "Faculty", 1.0F);
                AddColumn("ClassText", "Class", 1.0F);
                AddColumn("ChangeType", "Change", 0.8F);
                AddColumn("CurrentAssignment", "Current", 1.2F);
                AddColumn("ProposedAssignment", "Proposed", 1.2F);
                AddColumn("Reason", "Reason", 1.3F);
                AddColumn("Status", "Status", 0.7F);
                Controls.Add(grid);
                Controls.Add(toolbar);
                Load += (sender, e) => LoadRequests();
            }

            private void AddColumn(string property, string header, float weight)
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = property,
                    HeaderText = header,
                    FillWeight = weight
                });
            }

            private void LoadRequests()
            {
                grid.DataSource = requests.GetAll().Select(request => new ReviewRow(request)).ToList();
            }

            private void Review(bool approve)
            {
                ReviewRow selected = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as ReviewRow;
                if (selected == null)
                {
                    MessageBox.Show("Select a request first.", "Requests");
                    return;
                }
                if (selected.Request.Status != "Pending")
                {
                    MessageBox.Show("This request has already been reviewed.", "Requests");
                    return;
                }
                try
                {
                    if (approve)
                        schedules.UpdateAssignment(selected.Request.ScheduleId, selected.Request.ProposedDays,
                            selected.Request.ProposedStartTime, selected.Request.ProposedEndTime,
                            selected.Request.ProposedRoom);
                    requests.SetStatus(selected.Request.RequestId, approve ? "Approved" : "Rejected");
                    LoadRequests();
                    MessageBox.Show(approve
                        ? "Request approved and applied to the shared schedule."
                        : "Request rejected.", "Requests", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to review this request.\n\n" + ex.Message,
                        "Requests", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private sealed class ReviewRow
            {
                public ScheduleChangeRequest Request { get; private set; }
                public string FacultyName { get { return Request.FacultyName; } }
                public string ClassText { get { return Request.SubjectCode + " / " + Request.Section; } }
                public string ChangeType { get { return Request.ChangeType; } }
                public string CurrentAssignment { get { return Request.CurrentAssignment; } }
                public string ProposedAssignment { get { return Request.ProposedAssignment; } }
                public string Reason { get { return Request.Reason; } }
                public string Status { get { return Request.Status; } }
                public ReviewRow(ScheduleChangeRequest request) { Request = request; }
            }
        }
    }
}
