using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarRoomManagementControl : UserControl
    {
        private RoomRepository roomRepository;
        private ScheduleRepository scheduleRepository;
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private List<Schedule> schedules = new List<Schedule>();
        private bool loading;
        private const string SearchHint = "Search room code or building...";
        public RegistrarRoomManagementControl()
        {
            InitializeComponent();
            search.Enter += SearchEnter;
            search.Leave += SearchLeave;
            search.TextChanged += (sender, e) => ApplyFilters();
            filter.SelectedIndexChanged += (sender, e) => ApplyFilters();
            ConfigureScheduleViewFilter();
            btnAddRoom.Click += (sender, e) => AddRoom();
            grid.CellPainting += PaintMatrixCell;
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                    EditRoom(grid.Rows[e.RowIndex].DataBoundItem as RoomMatrixRow);
            };
            Load += (sender, e) => LoadData();
            ApplyFilters();
        }

        private void LoadData()
        {
            try
            {
                loading = true;
                if (roomRepository == null)
                    roomRepository = new RoomRepository(DbConnectionFactory.Default);
                if (scheduleRepository == null)
                    scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
                rooms = roomRepository.GetAll().Where(room => room.IsActive).OrderBy(RoomOrder).ThenBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList();
                schedules = scheduleRepository.GetAll();
                PopulateRoomTypes();
                loading = false;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                loading = false;
                rooms = new List<RoomRecord>();
                schedules = new List<Schedule>();
                grid.DataSource = null;
                MessageBox.Show("Unable to load room availability.\n\n" + ex.Message, "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateRoomTypes()
        {
            string selected = Convert.ToString(filter.SelectedItem);
            var types = new[]
            {
                "All Room Types"
            }.Concat(rooms.Select(room => room.RoomType).Where(type => !string.IsNullOrWhiteSpace(type)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(type => type, StringComparer.OrdinalIgnoreCase)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            filter.BeginUpdate();
            filter.Items.Clear();
            foreach (string type in types)
                filter.Items.Add(type);
            int index = filter.Items.IndexOf(selected);
            filter.SelectedIndex = index >= 0 ? index : 0;
            filter.EndUpdate();
        }

        private void ApplyFilters()
        {
            if (loading || grid == null)
                return;
            string view = Convert.ToString(scheduleViewFilter.SelectedItem);
            matrixTitle.Text = string.IsNullOrEmpty(view) || view == "Weekly overview" ? "Weekly Room Availability Matrix" : "Daily Room Availability Matrix (" + view + ")";
            string keyword = search.Text == SearchHint ? "" : (search.Text ?? "").Trim();
            string roomType = Convert.ToString(filter.SelectedItem);
            IEnumerable<RoomRecord> filteredRooms = rooms.Where(room => (string.IsNullOrEmpty(keyword) || (room.Name ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || (room.RoomType ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || BuildingFor(room).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) && (string.IsNullOrEmpty(roomType) || roomType == "All Room Types" || NormalizeType(room.RoomType) == NormalizeType(roomType)));
            grid.DataSource = filteredRooms.Select(ToMatrixRow).ToList();
            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        private RoomMatrixRow ToMatrixRow(RoomRecord room)
        {
            return new RoomMatrixRow
            {
                Room = room,
                RoomName = room.Name ?? "",
                RoomSubtitle = SubtitleFor(room),
                CapacityText = room.Capacity + " seats",
                SlotOne = OccupancyFor(room, new TimeSpan(8, 0, 0), new TimeSpan(9, 30, 0)),
                SlotTwo = OccupancyFor(room, new TimeSpan(10, 0, 0), new TimeSpan(11, 30, 0)),
                SlotThree = OccupancyFor(room, new TimeSpan(13, 0, 0), new TimeSpan(14, 30, 0)),
                SlotFour = OccupancyFor(room, new TimeSpan(15, 0, 0), new TimeSpan(16, 30, 0)),
                SlotFive = OccupancyFor(room, new TimeSpan(16, 30, 0), new TimeSpan(18, 0, 0)),
                SlotSix = OccupancyFor(room, new TimeSpan(18, 0, 0), new TimeSpan(19, 30, 0)),
                SlotSeven = OccupancyFor(room, new TimeSpan(19, 30, 0), SchedulingHours.End)
            };
        }

        private string OccupancyFor(RoomRecord room, TimeSpan start, TimeSpan end)
        {
            Schedule assigned = schedules.FirstOrDefault(schedule => string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase) && MatchesScheduleView(schedule) && schedule.StartTime < end && schedule.EndTime > start);
            return assigned == null ? "" : (assigned.SubjectCode ?? "Class");
        }

        private bool MatchesScheduleView(Schedule schedule)
        {
            string selected = Convert.ToString(scheduleViewFilter.SelectedItem);
            return string.IsNullOrEmpty(selected) || selected == "Weekly overview" || schedule.DayTokens().Any(day => day.StartsWith(selected.Substring(0, 3), StringComparison.OrdinalIgnoreCase));
        }

        private static int RoomOrder(RoomRecord room)
        {
            string type = NormalizeType(room.RoomType);
            if (type == "lecture")
                return 0;
            if (type == "computer lab")
                return 1;
            if (type == "hardware lab")
                return 2;
            return 3;
        }

        private static string NormalizeType(string value)
        {
            string type = (value ?? "").Trim();
            if (type.Equals("Comp Lab", StringComparison.OrdinalIgnoreCase))
                return "computer lab";
            return type.ToLowerInvariant();
        }

        private static string SubtitleFor(RoomRecord room)
        {
            string type = (room.RoomType ?? "Room").Trim();
            if (type.Equals("Computer Lab", StringComparison.OrdinalIgnoreCase))
                type = "Comp Lab";
            string building = BuildingFor(room);
            return string.IsNullOrWhiteSpace(building) ? type : type + " · " + building;
        }

        private static string BuildingFor(RoomRecord room)
        {
            return (room.Building ?? "").Trim();
        }

        private void SearchEnter(object sender, EventArgs e)
        {
            if (search.Text == SearchHint)
            {
                search.Text = "";
                search.ForeColor = Color.FromArgb(31, 40, 39);
            }
        }

        private void SearchLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(search.Text))
            {
                search.Text = SearchHint;
                search.ForeColor = Color.FromArgb(108, 119, 117);
            }
        }

        private void AddRoom()
        {
            EditRoom(null);
        }

        private void EditRoom(RoomMatrixRow row)
        {
            RoomRecord existing = row == null ? null : row.Room;
            using (var dialog = new AddRoomDialog(existing))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (roomRepository == null)
                        roomRepository = new RoomRepository(DbConnectionFactory.Default);
                    if (dialog.DeleteRequested)
                        roomRepository.Delete(existing.RoomId);
                    else if (existing == null)
                        roomRepository.Add(new RoomRecord { Name = dialog.RoomName, Building = dialog.Building, RoomType = dialog.RoomType, Capacity = dialog.Capacity, IsActive = true });
                    else
                        roomRepository.Update(new RoomRecord { RoomId = existing.RoomId, Name = dialog.RoomName, Building = dialog.Building, RoomType = dialog.RoomType, Capacity = dialog.Capacity, IsActive = dialog.IsActive });
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save this room.\n\n" + ex.Message, "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private sealed class RoomMatrixRow
        {
            public RoomRecord Room { get; set; }
            public string RoomName { get; set; }
            public string RoomSubtitle { get; set; }
            public string CapacityText { get; set; }
            public string SlotOne { get; set; }
            public string SlotTwo { get; set; }
            public string SlotThree { get; set; }
            public string SlotFour { get; set; }
            public string SlotFive { get; set; }
            public string SlotSix { get; set; }
            public string SlotSeven { get; set; }
        }

        private sealed partial class AddRoomDialog : Form
        {
            public string RoomName
            {
                get
                {
                    return roomNameInput.Text.Trim();
                }
            }

            public string Building
            {
                get
                {
                    return buildingInput.Text.Trim();
                }
            }

            public string RoomType
            {
                get
                {
                    return Convert.ToString(roomTypeInput.SelectedItem);
                }
            }

            public int Capacity
            {
                get
                {
                    return (int)capacityInput.Value;
                }
            }

            public bool IsActive
            {
                get
                {
                    return activeInput.Checked;
                }
            }

            public bool DeleteRequested { get; private set; }

            private readonly RoomRecord editing;
            public AddRoomDialog(RoomRecord existing)
            {
                editing = existing;
                InitializeRoomEditorAppearance(existing);
            }

            private void SaveRoom_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(RoomName))
                {
                    MessageBox.Show(this, "Enter a room code before saving.", "Add Room", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    roomNameInput.Focus();
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }

            private void DeleteRoom_Click(object sender, EventArgs e)
            {
                if (MessageBox.Show(this, "Delete " + editing.Name + "? Rooms used by a schedule cannot be deleted.", "Delete Room", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
                DeleteRequested = true;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
