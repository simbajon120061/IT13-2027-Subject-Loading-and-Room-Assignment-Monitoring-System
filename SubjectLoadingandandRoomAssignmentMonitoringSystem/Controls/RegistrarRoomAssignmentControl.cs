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
    public partial class RegistrarRoomAssignmentControl : UserControl
    {
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly RoomRepository roomRepository = new RoomRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
        private List<Schedule> schedules = new List<Schedule>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private Dictionary<int, Subject> subjects = new Dictionary<int, Subject>();
        private RoomRecord selectedRoom;
        private bool loading;
        private readonly ComboBox scheduleViewFilter = new ComboBox();
        private readonly Button availabilityCalendarButton = new Button();
        private const string SearchHint = "Search subject, section, or room...";

        public RegistrarRoomAssignmentControl()
        {
            InitializeComponent();
            ConfigureControls();
            txtSearch.MouseDown += SearchMouseDown;
            txtSearch.KeyPress += SearchKeyPress;
            txtSearch.Leave += SearchLeave;
            txtSearch.TextChanged += (sender, e) => BindSchedules();
            cboClassFilter.SelectedIndexChanged += (sender, e) => BindSchedules();
            ConfigureScheduleViewFilter();
            pnlAssignRoom.SizeChanged += (sender, e) => LayoutAssignmentPanel();
            roomChoices.SizeChanged += (sender, e) => ResizeRoomCards();
            LayoutAssignmentPanel();
            dgvSchedules.SelectionChanged += (sender, e) =>
            {
                if (!loading) ShowSelectedSchedule();
            };
            dgvSchedules.CellPainting += PaintScheduleCell;
            btnAssignRoom.Click += (sender, e) => AssignRoom();
            Load += (sender, e) => LoadData();
        }

        private void ConfigureScheduleViewFilter()
        {
            scheduleViewFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            scheduleViewFilter.Name = "scheduleViewFilter";
            scheduleViewFilter.TabIndex = 2;
            scheduleViewFilter.Font = new Font("Segoe UI", 8.5F);
            scheduleViewFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            scheduleViewFilter.Margin = new Padding(0, 0, 12, 0);
            scheduleViewFilter.Items.AddRange(new object[] { "Weekly view", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            scheduleViewFilter.SelectedIndex = 0;
            scheduleViewFilter.SelectedIndexChanged += (sender, e) => BindSchedules();
            availabilityCalendarButton.Text = "Room Calendar";
            availabilityCalendarButton.Name = "availabilityCalendarButton";
            availabilityCalendarButton.TabIndex = 3;
            availabilityCalendarButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            availabilityCalendarButton.Margin = Padding.Empty;
            availabilityCalendarButton.Height = 30;
            availabilityCalendarButton.FlatStyle = FlatStyle.Flat;
            availabilityCalendarButton.FlatAppearance.BorderSize = 1;
            availabilityCalendarButton.FlatAppearance.BorderColor = Color.FromArgb(193, 207, 204);
            availabilityCalendarButton.BackColor = Color.White;
            availabilityCalendarButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            availabilityCalendarButton.Click += (sender, e) => ShowAvailabilityCalendar();
            toolbarLayout.SuspendLayout();
            toolbarLayout.ColumnCount = 4;
            toolbarLayout.RowCount = 2;
            toolbarLayout.Padding = new Padding(16, 10, 16, 10);
            toolbarLayout.ColumnStyles.Clear();
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            toolbarLayout.RowStyles.Clear();
            toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            toolbarLayout.SetCellPosition(txtSearch, new TableLayoutPanelCellPosition(0, 0));
            toolbarLayout.SetColumnSpan(txtSearch, 2);
            toolbarLayout.SetCellPosition(lblRoomCount, new TableLayoutPanelCellPosition(2, 0));
            toolbarLayout.SetColumnSpan(lblRoomCount, 2);
            toolbarLayout.SetCellPosition(cboClassFilter, new TableLayoutPanelCellPosition(0, 1));
            toolbarLayout.Controls.Add(scheduleViewFilter, 1, 1);
            toolbarLayout.Controls.Add(availabilityCalendarButton, 2, 1);
            toolbarLayout.SetColumnSpan(availabilityCalendarButton, 2);
            txtSearch.Dock = DockStyle.None;
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboClassFilter.Dock = DockStyle.None;
            cboClassFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboClassFilter.Margin = new Padding(0, 0, 12, 0);
            lblRoomCount.AutoEllipsis = true;
            toolbarLayout.ResumeLayout(true);
        }

        private void LayoutAssignmentPanel()
        {
            const int inset = 20;
            int width = Math.Max(1, pnlAssignRoom.ClientSize.Width - inset * 2);
            lblSelectedClass.SetBounds(inset, 22, width, 18);
            lblAssignmentTitle.SetBounds(inset, 44, width, 23);
            lblSelectedSlot.SetBounds(inset, 69, width, 37);
            assignmentDivider.SetBounds(inset, 112, width, 1);
            int buttonTop = Math.Max(200, pnlAssignRoom.ClientSize.Height - inset - 36);
            btnAssignRoom.SetBounds(inset, buttonTop, width, 36);
            roomChoices.SetBounds(inset, 128, width, Math.Max(1, buttonTop - 144));
            ResizeRoomCards();
        }

        private int RoomCardWidth()
        {
            return Math.Max(1, roomChoices.Width - roomChoices.Padding.Horizontal -
                SystemInformation.VerticalScrollBarWidth - 2);
        }

        private void ResizeRoomCards()
        {
            roomChoices.SuspendLayout();
            int width = RoomCardWidth();
            foreach (Control card in roomChoices.Controls) card.Width = width;
            roomChoices.ResumeLayout(true);
        }

        private void ShowAvailabilityCalendar()
        {
            using (var dialog = new RoomAvailabilityCalendarDialog(rooms, schedules)) dialog.ShowDialog(FindForm());
        }

        private void ConfigureControls()
        {
            cboClassFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboClassFilter.SelectedIndex = 0;

            dgvSchedules.AutoGenerateColumns = false;
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.AllowUserToDeleteRows = false;
            dgvSchedules.AllowUserToResizeRows = false;
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.MultiSelect = false;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.RowTemplate.Height = 58;
            dgvSchedules.ColumnHeadersHeight = 58;
            dgvSchedules.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvSchedules.ColumnHeadersDefaultCellStyle.BackColor;
            dgvSchedules.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvSchedules.ColumnHeadersDefaultCellStyle.ForeColor;
            dgvSchedules.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvSchedules.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 246, 244);
            dgvSchedules.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 40, 39);
            btnAssignRoom.Enabled = false;
        }

        private void LoadData(int? preferredScheduleId = null)
        {
            try
            {
                loading = true;
                schedules = scheduleRepository.GetAll();
                rooms = roomRepository.GetAll().Where(room => room.IsActive)
                    .OrderBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList();
                subjects = subjectRepository.Search("", "", "", "")
                    .GroupBy(subject => subject.SubjectId)
                    .ToDictionary(group => group.Key, group => group.First());
                lblRoomCount.Text = rooms.Count + " rooms available";
                loading = false;
                BindSchedules(preferredScheduleId);
            }
            catch (Exception ex)
            {
                loading = false;
                schedules = new List<Schedule>();
                rooms = new List<RoomRecord>();
                subjects = new Dictionary<int, Subject>();
                lblRoomCount.Text = "0 rooms available";
                dgvSchedules.DataSource = null;
                ShowSelectedSchedule();
                MessageBox.Show("Unable to load room assignments.\n\n" + ex.Message,
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindSchedules(int? preferredScheduleId = null)
        {
            if (loading || dgvSchedules == null) return;
            string keyword = txtSearch.Text == SearchHint ? "" : (txtSearch.Text ?? "").Trim();
            bool prioritizeUnassigned = Convert.ToString(cboClassFilter.SelectedItem) == "Needs Room First";

            IEnumerable<Schedule> filtered = schedules.Where(schedule =>
                MatchesScheduleView(schedule) && (string.IsNullOrEmpty(keyword) ||
                (schedule.SubjectCode ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (schedule.SubjectTitle ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (schedule.Section ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (schedule.FacultyName ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (schedule.Room ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));

            List<ScheduleGridRow> rows = (prioritizeUnassigned
                ? filtered.OrderBy(schedule => string.IsNullOrWhiteSpace(schedule.Room) ? 0 : 1)
                    .ThenBy(schedule => schedule.SubjectCode).ThenBy(schedule => schedule.Section)
                : filtered.OrderBy(schedule => schedule.SubjectCode).ThenBy(schedule => schedule.Section))
                .Select(schedule => new ScheduleGridRow(schedule, RequiredRoomType(schedule))).ToList();

            loading = true;
            dgvSchedules.DataSource = null;
            dgvSchedules.DataSource = rows;
            if (preferredScheduleId.HasValue)
            {
                foreach (DataGridViewRow row in dgvSchedules.Rows)
                {
                    var item = row.DataBoundItem as ScheduleGridRow;
                    if (item != null && item.Schedule.ScheduleId == preferredScheduleId.Value)
                    {
                        dgvSchedules.CurrentCell = row.Cells[0];
                        row.Selected = true;
                        break;
                    }
                }
            }
            loading = false;
            ShowSelectedSchedule();
        }

        private bool MatchesScheduleView(Schedule schedule)
        {
            string selected = Convert.ToString(scheduleViewFilter.SelectedItem);
            return string.IsNullOrEmpty(selected) || selected == "Weekly view" || schedule.DayTokens().Any(day =>
                day.StartsWith(selected.Substring(0, 3), StringComparison.OrdinalIgnoreCase));
        }

        private Schedule SelectedSchedule()
        {
            var row = dgvSchedules.CurrentRow == null ? null : dgvSchedules.CurrentRow.DataBoundItem as ScheduleGridRow;
            return row == null ? null : row.Schedule;
        }

        private void ShowSelectedSchedule()
        {
            Schedule schedule = SelectedSchedule();
            if (schedule == null)
            {
                lblSelectedClass.Text = "Select a class";
                lblSelectedSlot.Text = "Choose a class to view room options.";
                selectedRoom = null;
                RenderRoomChoices(null);
                btnAssignRoom.Enabled = false;
                return;
            }

            lblSelectedClass.Text = (schedule.SubjectCode ?? "") + "  •  " + (schedule.Section ?? "");
            string requirement = RequiredRoomType(schedule);
            string minimum = schedule.ExpectedEnrollment > 0
                ? "Min " + schedule.ExpectedEnrollment + " seats · " : "";
            lblSelectedSlot.Text = "Needs " + requirement + " · " + minimum + FormatScheduleSlot(schedule);
            RenderRoomChoices(schedule);
        }

        private string RequiredRoomType(Schedule schedule)
        {
            Subject subject;
            bool requiresLab = subjects.TryGetValue(schedule.SubjectId, out subject) &&
                (subject.RequiresLab || subject.LabHours > 0);
            string code = schedule.SubjectCode ?? "";
            string title = schedule.SubjectTitle ?? "";
            if (code.StartsWith("CPE", StringComparison.OrdinalIgnoreCase) ||
                title.IndexOf("embedded", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("hardware", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Hardware Lab";
            return requiresLab ? "Computer Lab" : "Lecture";
        }

        private void RenderRoomChoices(Schedule schedule)
        {
            var choices = rooms.Select(room => BuildRoomChoice(room, schedule))
                .OrderBy(choice => choice.IsEligible && !choice.HasConflict ? 0 : choice.IsEligible ? 1 : 2)
                .ThenBy(choice => choice.Room.Name, StringComparer.OrdinalIgnoreCase).ToList();

            RoomChoice selected = null;
            if (schedule != null && selectedRoom != null)
                selected = choices.FirstOrDefault(choice => choice.Room.RoomId == selectedRoom.RoomId && choice.IsEligible && !choice.HasConflict);
            if (selected == null && schedule != null && !string.IsNullOrWhiteSpace(schedule.Room))
                selected = choices.FirstOrDefault(choice => choice.Room.Name.Equals(schedule.Room, StringComparison.OrdinalIgnoreCase)
                    && choice.IsEligible && !choice.HasConflict);
            if (selected == null && schedule != null)
                selected = choices.FirstOrDefault(choice => choice.IsEligible && !choice.HasConflict);
            selectedRoom = selected == null ? null : selected.Room;

            roomChoices.SuspendLayout();
            while (roomChoices.Controls.Count > 0)
            {
                Control old = roomChoices.Controls[0];
                roomChoices.Controls.RemoveAt(0);
                old.Dispose();
            }

            foreach (RoomChoice choice in choices)
                roomChoices.Controls.Add(CreateRoomCard(choice, selected != null && selected.Room.RoomId == choice.Room.RoomId));
            roomChoices.ResumeLayout(true);
            ResizeRoomCards();
            btnAssignRoom.Enabled = schedule != null && selected != null;
        }

        private RoomChoice BuildRoomChoice(RoomRecord room, Schedule schedule)
        {
            var result = new RoomChoice { Room = room, IsEligible = schedule == null };
            if (schedule == null)
            {
                result.Status = "Open";
                result.Detail = BuildingFor(room) + CapacityText(room) + "Available room";
                return result;
            }

            string required = RequiredRoomType(schedule);
            bool typeMatches = RoomTypeMatches(room.RoomType, required);
            bool capacityMatches = schedule.ExpectedEnrollment <= 0 ||
                (room.Capacity > 0 && room.Capacity >= schedule.ExpectedEnrollment);
            result.HasConflict = schedules.Any(existing => existing.ScheduleId != schedule.ScheduleId &&
                string.Equals(existing.Room, room.Name, StringComparison.OrdinalIgnoreCase) && schedule.Overlaps(existing));
            result.IsEligible = typeMatches && capacityMatches;

            if (!result.IsEligible)
            {
                result.Status = "Ineligible";
                if (!typeMatches)
                    result.Detail = "Type Mismatch (" + ShortRoomType(room.RoomType) + " only)";
                else
                    result.Detail = "Capacity below " + schedule.ExpectedEnrollment + " seats";
            }
            else if (result.HasConflict)
            {
                result.Status = "Occupied";
                result.Detail = BuildingFor(room) + CapacityText(room) + "Time conflict";
            }
            else
            {
                result.Status = "Open";
                result.Detail = BuildingFor(room) + CapacityText(room) + "Type & Capacity Match";
            }
            return result;
        }

        private RoundedPanel CreateRoomCard(RoomChoice choice, bool selected)
        {
            int cardWidth = RoomCardWidth();
            int badgeWidth = choice.Status == "Ineligible" ? 74 : choice.Status == "Occupied" ? 66 : 48;
            Color cardBack = choice.IsEligible && !choice.HasConflict
                ? Color.White : Color.FromArgb(241, 244, 243);
            var card = new RoundedPanel
            {
                BackColor = cardBack,
                BorderColor = selected ? Color.FromArgb(0, 75, 69) : Color.FromArgb(193, 207, 204),
                CornerRadius = 8,
                Margin = new Padding(0, 0, 0, 8),
                Padding = Padding.Empty,
                Size = new Size(cardWidth, 68),
                Tag = choice.Room,
                Cursor = choice.IsEligible && !choice.HasConflict ? Cursors.Hand : Cursors.Default
            };

            var radio = new RadioButton
            {
                Checked = selected,
                Enabled = choice.IsEligible && !choice.HasConflict,
                Location = new Point(10, 23),
                Size = new Size(20, 20),
                TabStop = choice.IsEligible && !choice.HasConflict,
                Cursor = Cursors.Hand
            };
            var name = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                Font = new Font("Consolas", 8F, FontStyle.Bold),
                ForeColor = choice.IsEligible ? Color.FromArgb(31, 40, 39) : Color.FromArgb(86, 96, 94),
                Location = new Point(40, 10),
                Size = new Size(cardWidth - badgeWidth - 54, 18),
                Text = (choice.Room.Name ?? "") + "  •  " + (choice.Room.RoomType ?? "Room") +
                    (string.IsNullOrWhiteSpace(choice.Room.Building) ? "" : " · " + choice.Room.Building)
            };
            var detail = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Location = new Point(40, 31),
                Size = new Size(cardWidth - badgeWidth - 54, 30),
                Text = choice.Detail
            };
            Color badgeBack;
            Color badgeFore;
            if (choice.Status == "Open")
            {
                badgeBack = Color.FromArgb(218, 250, 231);
                badgeFore = Color.FromArgb(21, 91, 55);
            }
            else if (choice.Status == "Occupied")
            {
                badgeBack = Color.FromArgb(255, 241, 204);
                badgeFore = Color.FromArgb(128, 78, 9);
            }
            else
            {
                badgeBack = Color.FromArgb(231, 235, 234);
                badgeFore = Color.FromArgb(68, 78, 76);
            }
            var statusBadge = new RoundedPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = badgeBack,
                BorderColor = badgeBack,
                CornerRadius = 10,
                Location = new Point(cardWidth - badgeWidth - 10, 23),
                Padding = Padding.Empty,
                Size = new Size(badgeWidth, 20)
            };
            var status = new Label
            {
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                ForeColor = badgeFore,
                Text = choice.Status,
                TextAlign = ContentAlignment.MiddleCenter
            };
            statusBadge.Controls.Add(status);

            card.Controls.Add(radio);
            card.Controls.Add(name);
            card.Controls.Add(detail);
            card.Controls.Add(statusBadge);
            if (choice.IsEligible && !choice.HasConflict)
            {
                card.Click += (sender, e) => SelectRoom(choice.Room);
                radio.Click += (sender, e) => SelectRoom(choice.Room);
                name.Click += (sender, e) => SelectRoom(choice.Room);
                detail.Click += (sender, e) => SelectRoom(choice.Room);
                statusBadge.Click += (sender, e) => SelectRoom(choice.Room);
                status.Click += (sender, e) => SelectRoom(choice.Room);
            }
            return card;
        }

        private void SelectRoom(RoomRecord room)
        {
            selectedRoom = room;
            RenderRoomChoices(SelectedSchedule());
        }

        private static bool RoomTypeMatches(string actualType, string requiredType)
        {
            string actual = (actualType ?? "").Trim().ToLowerInvariant();
            if (requiredType == "Hardware Lab")
                return actual.Contains("hardware") || actual.Contains("engineering");
            if (requiredType == "Computer Lab")
                return (actual.Contains("computer") || actual.Contains("data") || actual.Contains("ai") ||
                    (actual.Contains("lab") && !actual.Contains("hardware"))) && !actual.Contains("lecture");
            return actual.Contains("lecture") || actual == "general";
        }

        private static string FormatScheduleSlot(Schedule schedule)
        {
            string period = schedule.EndTime.TotalHours >= 12 ? "PM" : "AM";
            return (schedule.Days ?? "") + " " + FormatClock(schedule.StartTime) + "–" +
                FormatClock(schedule.EndTime) + " " + period;
        }

        private static string FormatClock(TimeSpan time)
        {
            int hour = time.Hours % 12;
            if (hour == 0) hour = 12;
            return hour.ToString("00") + ":" + time.Minutes.ToString("00");
        }

        private static string BuildingFor(RoomRecord room)
        {
            string building = (room.Building ?? "").Trim();
            return string.IsNullOrEmpty(building) ? "" : building + " · ";
        }

        private static string CapacityText(RoomRecord room)
        {
            return room.Capacity > 0 ? room.Capacity + " seats · " : "Capacity not set · ";
        }

        private static string ShortRoomType(string roomType)
        {
            if (string.IsNullOrWhiteSpace(roomType)) return "Room type";
            if (roomType.IndexOf("lecture", StringComparison.OrdinalIgnoreCase) >= 0) return "Lecture";
            if (roomType.IndexOf("hardware", StringComparison.OrdinalIgnoreCase) >= 0) return "Hardware Lab";
            return roomType;
        }

        private void ClearSearchHint()
        {
            if (txtSearch.Text == SearchHint)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.FromArgb(31, 40, 39);
            }
        }

        private void SearchMouseDown(object sender, MouseEventArgs e)
        {
            ClearSearchHint();
        }

        private void SearchKeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) || e.KeyChar == '\b')
                ClearSearchHint();
        }

        private void SearchLeave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = SearchHint;
                txtSearch.ForeColor = Color.FromArgb(108, 119, 117);
            }
        }

        private void AssignRoom()
        {
            Schedule selected = SelectedSchedule();
            if (selected == null || selectedRoom == null) return;

            RoomChoice state = BuildRoomChoice(selectedRoom, selected);
            if (!state.IsEligible || state.HasConflict)
            {
                MessageBox.Show("Choose an open room that meets the required room type and capacity.",
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RenderRoomChoices(selected);
                return;
            }

            try
            {
                scheduleRepository.UpdateAssignment(selected.ScheduleId, selected.Days,
                    selected.StartTime, selected.EndTime, selectedRoom.Name);
                int assignedScheduleId = selected.ScheduleId;
                LoadData(assignedScheduleId);
                MessageBox.Show("Room assigned successfully. The schedule now shows the updated room.",
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign this room.\n\n" + ex.Message,
                    "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PaintScheduleCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvSchedules.Rows.Count) return;
            var item = dgvSchedules.Rows[e.RowIndex].DataBoundItem as ScheduleGridRow;
            if (item == null) return;
            if (e.ColumnIndex != 0 && e.ColumnIndex != 3) return;

            bool selected = dgvSchedules.Rows[e.RowIndex].Selected;
            Color back = selected ? Color.FromArgb(238, 246, 244) : Color.White;
            using (var backBrush = new SolidBrush(back))
                e.Graphics.FillRectangle(backBrush, e.CellBounds);
            if (e.ColumnIndex == 0)
            {
                using (var primaryFont = new Font("Consolas", 7.5F, FontStyle.Bold))
                using (var detailFont = new Font("Segoe UI", 7F))
                using (var primaryBrush = new SolidBrush(Color.FromArgb(0, 75, 69)))
                using (var detailBrush = new SolidBrush(Color.FromArgb(77, 91, 89)))
                {
                    float x = e.CellBounds.Left + 9;
                    float y = e.CellBounds.Top + 10;
                    e.Graphics.DrawString(item.ClassText, primaryFont, primaryBrush, x, y);
                    e.Graphics.DrawString(item.ClassDetail, detailFont, detailBrush, x, y + 20);
                }
            }
            else
            {
                string text = string.IsNullOrWhiteSpace(item.Schedule.Room) ? "Unassigned" : item.Schedule.Room;
                bool unassigned = string.IsNullOrWhiteSpace(item.Schedule.Room);
                Color fill = unassigned ? Color.FromArgb(255, 241, 204) : Color.FromArgb(218, 250, 231);
                Color fore = unassigned ? Color.FromArgb(128, 78, 9) : Color.FromArgb(21, 91, 55);
                using (var font = new Font("Segoe UI", 7F, FontStyle.Bold))
                using (var brush = new SolidBrush(fill))
                using (var textBrush = new SolidBrush(fore))
                {
                    SizeF measured = e.Graphics.MeasureString(text, font);
                    int width = Math.Min(e.CellBounds.Width - 10, Math.Max(52, (int)Math.Ceiling(measured.Width) + 14));
                    var badge = new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - width) / 2,
                        e.CellBounds.Top + (e.CellBounds.Height - 21) / 2, width, 21);
                    DrawBadge(e.Graphics, badge, fill);
                    using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
                        e.Graphics.DrawString(text, font, textBrush, badge, format);
                }
            }
            using (var pen = new Pen(Color.FromArgb(210, 220, 218)))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                    e.CellBounds.Right, e.CellBounds.Bottom - 1);
            e.Handled = true;
        }

        private static void DrawBadge(Graphics graphics, Rectangle bounds, Color color)
        {
            int diameter = bounds.Height;
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 90, 180);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 180);
                path.CloseFigure();
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.SmoothingMode = SmoothingMode.Default;
            }
        }

        private sealed class RoomAvailabilityCalendarDialog : Form
        {
            private readonly List<RoomRecord> rooms;
            private readonly List<Schedule> schedules;
            private readonly ComboBox roomSelector = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly DataGridView calendar = new DataGridView();
            private readonly TimeSpan[] slots = { new TimeSpan(7, 0, 0), new TimeSpan(8, 30, 0), new TimeSpan(10, 0, 0), new TimeSpan(13, 0, 0), new TimeSpan(14, 30, 0), new TimeSpan(16, 0, 0) };
            private readonly string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };

            public RoomAvailabilityCalendarDialog(List<RoomRecord> rooms, List<Schedule> schedules)
            {
                this.rooms = rooms ?? new List<RoomRecord>(); this.schedules = schedules ?? new List<Schedule>();
                Text = "Room Availability Calendar"; StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(920, 510); MinimumSize = new Size(720, 400);
                var title = new Label { Text = "Room Availability Calendar", Dock = DockStyle.Top, Height = 38, Padding = new Padding(16, 12, 0, 0), Font = new Font("Segoe UI", 12F, FontStyle.Bold) };
                var toolbar = new Panel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(16, 6, 16, 6) };
                toolbar.Controls.Add(new Label { Text = "Room:", AutoSize = true, Location = new Point(0, 11) }); roomSelector.SetBounds(50, 5, 280, 28); toolbar.Controls.Add(roomSelector);
                roomSelector.DataSource = this.rooms; roomSelector.DisplayMember = "DisplayName"; roomSelector.ValueMember = "RoomId"; roomSelector.SelectedIndexChanged += (s, e) => BindCalendar();
                calendar.Dock = DockStyle.Fill; calendar.AllowUserToAddRows = false; calendar.AllowUserToDeleteRows = false; calendar.AllowUserToResizeRows = false; calendar.ReadOnly = true; calendar.RowHeadersVisible = false; calendar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; calendar.BackgroundColor = Color.White;
                calendar.Columns.Add("Time", "Time"); foreach (string day in days) calendar.Columns.Add(day, day); calendar.Columns[0].FillWeight = 62F;
                calendar.CellPainting += PaintCalendarCell;
                Controls.Add(calendar); Controls.Add(toolbar); Controls.Add(title); BindCalendar();
            }

            private void BindCalendar()
            {
                if (calendar.Columns.Count == 0) return;
                calendar.Rows.Clear(); RoomRecord room = roomSelector.SelectedItem as RoomRecord; if (room == null) return;
                for (int index = 0; index < slots.Length; index++)
                {
                    TimeSpan start = slots[index]; TimeSpan end = index == slots.Length - 1 ? new TimeSpan(17, 30, 0) : slots[index + 1];
                    object[] cells = new object[days.Length + 1]; cells[0] = FormatTime(start) + "–" + FormatTime(end);
                    for (int day = 0; day < days.Length; day++)
                    {
                        Schedule occupied = schedules.FirstOrDefault(schedule => string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase) && schedule.DayTokens().Any(token => token.StartsWith(days[day].Substring(0, 3), StringComparison.OrdinalIgnoreCase)) && schedule.StartTime < end && schedule.EndTime > start);
                        cells[day + 1] = occupied == null ? "Available" : occupied.SubjectCode + "\n" + occupied.Section;
                    }
                    calendar.Rows.Add(cells);
                }
            }

            private void PaintCalendarCell(object sender, DataGridViewCellPaintingEventArgs e)
            {
                if (e.RowIndex < 0 || e.ColumnIndex == 0) return; string text = Convert.ToString(e.FormattedValue); bool available = text == "Available";
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                using (var brush = new SolidBrush(available ? Color.FromArgb(220, 250, 231) : Color.FromArgb(255, 241, 204))) e.Graphics.FillRectangle(brush, new Rectangle(e.CellBounds.X + 3, e.CellBounds.Y + 4, e.CellBounds.Width - 6, e.CellBounds.Height - 8));
                TextRenderer.DrawText(e.Graphics, text, new Font("Segoe UI", 7.5F, available ? FontStyle.Bold : FontStyle.Regular), new Rectangle(e.CellBounds.X + 7, e.CellBounds.Y + 7, e.CellBounds.Width - 14, e.CellBounds.Height - 14), available ? Color.FromArgb(21, 91, 55) : Color.FromArgb(128, 78, 9), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                e.Handled = true;
            }

            private static string FormatTime(TimeSpan value) { int hour = value.Hours % 12; if (hour == 0) hour = 12; return hour + ":" + value.Minutes.ToString("00") + (value.Hours < 12 ? " AM" : " PM"); }
        }

        private sealed class ScheduleGridRow
        {
            public Schedule Schedule { get; private set; }
            public string ClassText { get { return (Schedule.SubjectCode ?? "") + "  •  " + (Schedule.Section ?? ""); } }
            public string ClassDetail
            {
                get
                {
                    string count = Schedule.ExpectedEnrollment > 0 ? Schedule.ExpectedEnrollment + " students" : "Enrollment not set";
                    string faculty = string.IsNullOrWhiteSpace(Schedule.FacultyName) ? "Faculty not assigned" : Schedule.FacultyName;
                    return count + " • " + faculty;
                }
            }
            public string TimeText { get { return FormatScheduleSlot(Schedule); } }
            public string RequiredType { get; private set; }
            public string AssignedRoom { get { return Schedule.RoomText; } }

            public ScheduleGridRow(Schedule schedule, string requiredType)
            {
                Schedule = schedule;
                RequiredType = requiredType;
            }
        }

        private sealed class RoomChoice
        {
            public RoomRecord Room { get; set; }
            public bool IsEligible { get; set; }
            public bool HasConflict { get; set; }
            public string Status { get; set; }
            public string Detail { get; set; }
        }
    }
}
