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
        private readonly ComboBox scheduleViewFilter = new ComboBox();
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
            grid.CellDoubleClick += (sender, e) => { if (e.RowIndex >= 0) EditRoom(grid.Rows[e.RowIndex].DataBoundItem as RoomMatrixRow); };
            Load += (sender, e) => LoadData();
            ApplyFilters();
        }

        private void ConfigureScheduleViewFilter()
        {
            scheduleViewFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            scheduleViewFilter.Name = "scheduleViewFilter";
            scheduleViewFilter.TabIndex = 2;
            scheduleViewFilter.Font = new Font("Segoe UI", 9F);
            scheduleViewFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            scheduleViewFilter.Margin = new Padding(0, 0, 12, 0);
            scheduleViewFilter.Items.AddRange(new object[] { "Weekly overview", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            scheduleViewFilter.SelectedIndex = 0;
            scheduleViewFilter.SelectedIndexChanged += (sender, e) => ApplyFilters();
            toolbarLayout.ColumnCount = 5;
            toolbarLayout.ColumnStyles.Clear();
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 202F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 162F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            search.Dock = DockStyle.None;
            search.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            filter.Dock = DockStyle.None;
            filter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            filter.Margin = new Padding(0, 0, 12, 0);
            btnAddRoom.TabIndex = 3;
            toolbarLayout.SetCellPosition(btnAddRoom, new TableLayoutPanelCellPosition(4, 0));
            toolbarLayout.Controls.Add(scheduleViewFilter, 2, 0);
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

                rooms = roomRepository.GetAll().Where(room => room.IsActive)
                    .OrderBy(RoomOrder).ThenBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList();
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
                MessageBox.Show("Unable to load room availability.\n\n" + ex.Message,
                    "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateRoomTypes()
        {
            string selected = Convert.ToString(filter.SelectedItem);
            var types = new[] { "All Room Types" }
                .Concat(rooms.Select(room => room.RoomType)
                    .Where(type => !string.IsNullOrWhiteSpace(type))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(type => type, StringComparer.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

            filter.BeginUpdate();
            filter.Items.Clear();
            foreach (string type in types) filter.Items.Add(type);
            int index = filter.Items.IndexOf(selected);
            filter.SelectedIndex = index >= 0 ? index : 0;
            filter.EndUpdate();
        }

        private void ApplyFilters()
        {
            if (loading || grid == null) return;

            string view = Convert.ToString(scheduleViewFilter.SelectedItem);
            matrixTitle.Text = string.IsNullOrEmpty(view) || view == "Weekly overview"
                ? "Weekly Room Availability Matrix"
                : "Daily Room Availability Matrix (" + view + ")";

            string keyword = search.Text == SearchHint ? "" : (search.Text ?? "").Trim();
            string roomType = Convert.ToString(filter.SelectedItem);
            IEnumerable<RoomRecord> filteredRooms = rooms.Where(room =>
                (string.IsNullOrEmpty(keyword) ||
                    (room.Name ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (room.RoomType ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    BuildingFor(room).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) &&
                (string.IsNullOrEmpty(roomType) || roomType == "All Room Types" ||
                    NormalizeType(room.RoomType) == NormalizeType(roomType)));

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
                SlotFour = OccupancyFor(room, new TimeSpan(15, 0, 0), new TimeSpan(16, 30, 0))
            };
        }

        private string OccupancyFor(RoomRecord room, TimeSpan start, TimeSpan end)
        {
            Schedule assigned = schedules.FirstOrDefault(schedule =>
                string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase) &&
                MatchesScheduleView(schedule) && schedule.StartTime < end && schedule.EndTime > start);
            return assigned == null ? "" : (assigned.SubjectCode ?? "Class");
        }

        private bool MatchesScheduleView(Schedule schedule)
        {
            string selected = Convert.ToString(scheduleViewFilter.SelectedItem);
            return string.IsNullOrEmpty(selected) || selected == "Weekly overview" || schedule.DayTokens().Any(day =>
                day.StartsWith(selected.Substring(0, 3), StringComparison.OrdinalIgnoreCase));
        }

        private static int RoomOrder(RoomRecord room)
        {
            string type = NormalizeType(room.RoomType);
            if (type == "lecture") return 0;
            if (type == "computer lab") return 1;
            if (type == "hardware lab") return 2;
            return 3;
        }

        private static string NormalizeType(string value)
        {
            string type = (value ?? "").Trim();
            if (type.Equals("Comp Lab", StringComparison.OrdinalIgnoreCase)) return "computer lab";
            return type.ToLowerInvariant();
        }

        private static string SubtitleFor(RoomRecord room)
        {
            string type = (room.RoomType ?? "Room").Trim();
            if (type.Equals("Computer Lab", StringComparison.OrdinalIgnoreCase)) type = "Comp Lab";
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
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    if (roomRepository == null) roomRepository = new RoomRepository(DbConnectionFactory.Default);
                    if (dialog.DeleteRequested)
                        roomRepository.Delete(existing.RoomId);
                    else if (existing == null) roomRepository.Add(new RoomRecord
                    {
                        Name = dialog.RoomName,
                        Building = dialog.Building,
                        RoomType = dialog.RoomType,
                        Capacity = dialog.Capacity,
                        IsActive = true
                    });
                    else roomRepository.Update(new RoomRecord
                    {
                        RoomId = existing.RoomId, Name = dialog.RoomName, Building = dialog.Building,
                        RoomType = dialog.RoomType, Capacity = dialog.Capacity, IsActive = dialog.IsActive
                    });
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save this room.\n\n" + ex.Message,
                        "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void PaintMatrixCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= grid.Rows.Count) return;
            var row = grid.Rows[e.RowIndex].DataBoundItem as RoomMatrixRow;
            if (row == null) return;

            if (e.ColumnIndex == 0)
            {
                e.PaintBackground(e.CellBounds, true);
                Color codeColor = Color.FromArgb(0, 75, 69);
                using (var codeFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (var subtitleFont = new Font("Segoe UI", 7.5F, FontStyle.Regular))
                using (var subtitleBrush = new SolidBrush(Color.FromArgb(77, 91, 89)))
                using (var codeBrush = new SolidBrush(codeColor))
                {
                    float x = e.CellBounds.Left + 12;
                    float y = e.CellBounds.Top + 9;
                    e.Graphics.DrawString(row.RoomName, codeFont, codeBrush, x, y);
                    e.Graphics.DrawString(row.RoomSubtitle, subtitleFont, subtitleBrush, x, y + 19);
                }
                PaintRowDivider(e);
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex >= 2)
            {
                e.PaintBackground(e.CellBounds, true);
                string text = Convert.ToString(e.FormattedValue);
                bool available = string.IsNullOrEmpty(text);
                if (available) text = "Available";
                Color fill = available ? Color.FromArgb(218, 250, 231) : Color.FromArgb(235, 238, 237);
                Color fore = available ? Color.FromArgb(21, 91, 55) : Color.FromArgb(68, 78, 76);
                using (var font = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                using (var brush = new SolidBrush(fill))
                using (var textBrush = new SolidBrush(fore))
                {
                    SizeF measured = e.Graphics.MeasureString(text, font);
                    int width = Math.Min(e.CellBounds.Width - 18, Math.Max(58, (int)Math.Ceiling(measured.Width) + 18));
                    int height = 22;
                    var badge = new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - width) / 2,
                        e.CellBounds.Top + (e.CellBounds.Height - height) / 2, width, height);
                    DrawBadge(e.Graphics, badge, fill);
                    StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                    e.Graphics.DrawString(text, font, textBrush, badge, format);
                    format.Dispose();
                }
                PaintRowDivider(e);
                e.Handled = true;
            }
        }

        private static void PaintRowDivider(DataGridViewCellPaintingEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(210, 220, 218)))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                    e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        private static void DrawBadge(Graphics graphics, Rectangle bounds, Color color)
        {
            int radius = bounds.Height / 2;
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                path.AddArc(bounds.Left, bounds.Top, radius * 2, bounds.Height, 90, 180);
                path.AddArc(bounds.Right - radius * 2, bounds.Top, radius * 2, bounds.Height, 270, 180);
                path.CloseFigure();
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.SmoothingMode = SmoothingMode.Default;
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
        }

        private sealed class AddRoomDialog : Form
        {
            private readonly TextBox roomNameInput = new TextBox();
            private readonly TextBox buildingInput = new TextBox();
            private readonly ComboBox roomTypeInput = new ComboBox();
            private readonly NumericUpDown capacityInput = new NumericUpDown();

            public string RoomName { get { return roomNameInput.Text.Trim(); } }
            public string Building { get { return buildingInput.Text.Trim(); } }
            public string RoomType { get { return Convert.ToString(roomTypeInput.SelectedItem); } }
            public int Capacity { get { return (int)capacityInput.Value; } }
            public bool IsActive { get { return activeInput.Checked; } }
            public bool DeleteRequested { get; private set; }
            private readonly CheckBox activeInput = new CheckBox { Text = "Active and available for scheduling" };
            private readonly RoomRecord editing;

            public AddRoomDialog(RoomRecord existing)
            {
                editing = existing;
                Text = existing == null ? "Add Room" : "Edit Room";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowInTaskbar = false;
                ClientSize = new Size(380, 370);
                BackColor = Color.FromArgb(247, 249, 247);
                Font = new Font("Segoe UI", 9F);

                var heading = new Label
                {
                    Text = "Add Classroom or Laboratory",
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 40, 39),
                    Location = new Point(22, 20),
                    AutoSize = true
                };
                var codeLabel = MakeLabel("Room Code", 24, 68);
                roomNameInput.SetBounds(22, 89, 336, 34);
                roomNameInput.Font = Font;
                roomNameInput.BorderStyle = BorderStyle.FixedSingle;

                var buildingLabel = MakeLabel("Building", 24, 136);
                buildingInput.SetBounds(22, 157, 336, 34);
                buildingInput.MaxLength = 100;

                var typeLabel = MakeLabel("Room Type", 24, 204);
                roomTypeInput.SetBounds(22, 225, 336, 34);
                roomTypeInput.DropDownStyle = ComboBoxStyle.DropDownList;
                roomTypeInput.Font = Font;
                roomTypeInput.Items.AddRange(new object[] { "Lecture", "Computer Lab", "Hardware Lab", "Science Lab", "Seminar", "General" });
                roomTypeInput.SelectedIndex = 0;

                var capacityLabel = MakeLabel("Capacity", 24, 272);
                capacityInput.SetBounds(22, 293, 130, 30);
                capacityInput.Minimum = 1;
                capacityInput.Maximum = 300;
                capacityInput.Value = 40;
                activeInput.SetBounds(166, 293, 192, 24);
                activeInput.Checked = existing == null || existing.IsActive;
                if (existing != null)
                {
                    roomNameInput.Text = existing.Name;
                    buildingInput.Text = existing.Building;
                    roomTypeInput.SelectedItem = roomTypeInput.Items.Cast<object>().FirstOrDefault(item => string.Equals(Convert.ToString(item), existing.RoomType, StringComparison.OrdinalIgnoreCase));
                    if (roomTypeInput.SelectedIndex < 0) roomTypeInput.SelectedIndex = 0;
                    capacityInput.Value = Math.Max(capacityInput.Minimum, Math.Min(capacityInput.Maximum, existing.Capacity));
                }

                var cancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Location = new Point(166, 312),
                    Size = new Size(88, 34)
                };
                var save = new Button
                {
                    Text = existing == null ? "Add Room" : "Save Room",
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(0, 69, 65),
                    ForeColor = Color.White,
                    Location = new Point(270, 312),
                    Size = new Size(88, 34)
                };
                save.FlatAppearance.BorderSize = 0;
                save.Click += (sender, e) =>
                {
                    if (string.IsNullOrWhiteSpace(RoomName))
                    {
                        MessageBox.Show(this, "Enter a room code before saving.", "Add Room",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        roomNameInput.Focus();
                        return;
                    }
                    DialogResult = DialogResult.OK;
                    Close();
                };
                AcceptButton = save;
                CancelButton = cancel;
                if (existing != null)
                {
                    var delete = new Button { Text = "Delete", FlatStyle = FlatStyle.Flat, ForeColor = Color.Firebrick, Location = new Point(22, 312), Size = new Size(88, 34) };
                    delete.Click += (sender, e) =>
                    {
                        if (MessageBox.Show(this, "Delete " + existing.Name + "? Rooms used by a schedule cannot be deleted.", "Delete Room", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                        DeleteRequested = true; DialogResult = DialogResult.OK; Close();
                    };
                    Controls.Add(delete);
                }
                Controls.AddRange(new Control[] { heading, codeLabel, roomNameInput, buildingLabel, buildingInput, typeLabel,
                    roomTypeInput, capacityLabel, capacityInput, activeInput, cancel, save });
            }

            private static Label MakeLabel(string text, int x, int y)
            {
                return new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 40, 39),
                    Location = new Point(x, y),
                    AutoSize = true
                };
            }
        }
    }
}
