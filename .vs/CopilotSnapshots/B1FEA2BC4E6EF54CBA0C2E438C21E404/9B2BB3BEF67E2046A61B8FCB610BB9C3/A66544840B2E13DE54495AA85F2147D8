using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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
