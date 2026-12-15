using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class ClassCalendarForm : Form
    {
        private readonly Schedule selectedClass;
        private readonly List<Schedule> schedules;
        private readonly Func<Schedule, List<CalendarRoomOption>> roomOptionsProvider;
        private readonly Func<Schedule, RoomRecord, bool> saveAssignment;
        private readonly string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        private const int LeftGutter = 94;
        private const int HeaderHeight = 38;
        private const int RowHeight = 22;
        private const int FirstMinute = 7 * 60;
        private const int LastMinute = SchedulingHours.LastMinute;

        public ClassCalendarForm(Schedule schedule, IEnumerable<Schedule> allSchedules,
            Func<Schedule, List<CalendarRoomOption>> roomOptionsProvider,
            Func<Schedule, RoomRecord, bool> saveAssignment)
        {
            if (schedule == null)
                throw new ArgumentNullException("schedule");
            this.selectedClass = schedule;
            this.schedules = (allSchedules ?? Enumerable.Empty<Schedule>()).ToList();
            this.roomOptionsProvider = roomOptionsProvider;
            this.saveAssignment = saveAssignment;
            InitializeComponent();
            lblClass.Text = schedule.SubjectCode + "  •  " + schedule.Section;
            lblEnrollment.Text = schedule.ExpectedEnrollment + " students  ·  Click a colored class block to assign a room";
            calendarCanvas.Paint += CalendarCanvas_Paint;
            calendarCanvas.MouseClick += CalendarCanvas_MouseClick;
            calendarScrollPanel.Resize += (sender, args) => ResizeCalendarCanvas();
            ResizeCalendarCanvas();
        }

        private void ResizeCalendarCanvas()
        {
            int width = Math.Max(calendarScrollPanel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth, 900);
            calendarCanvas.Size = new Size(width, HeaderHeight + ((LastMinute - FirstMinute) / 30) * RowHeight + RowHeight / 2 + 8);
            calendarCanvas.Invalidate();
        }

        private void CalendarCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int totalRows = (LastMinute - FirstMinute) / 30;
            int dayWidth = Math.Max(1, (calendarCanvas.ClientSize.Width - LeftGutter - 1) / days.Length);
            using (var headerBrush = new SolidBrush(Color.FromArgb(241, 244, 243)))
            using (var gridPen = new Pen(Color.FromArgb(218, 226, 224)))
            using (var textBrush = new SolidBrush(Color.FromArgb(62, 73, 71)))
            using (var labelFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (var timeFont = new Font("Segoe UI", 7F))
            {
                graphics.FillRectangle(headerBrush, LeftGutter, 0, dayWidth * days.Length, HeaderHeight);
                for (int day = 0; day < days.Length; day++)
                {
                    int x = LeftGutter + day * dayWidth;
                    TextRenderer.DrawText(graphics, days[day], labelFont, new Rectangle(x + 3, 0, dayWidth - 6, HeaderHeight), Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                    graphics.DrawLine(gridPen, x, 0, x, HeaderHeight + totalRows * RowHeight);
                }
                graphics.DrawLine(gridPen, LeftGutter + dayWidth * days.Length, 0, LeftGutter + dayWidth * days.Length, HeaderHeight + totalRows * RowHeight);
                graphics.DrawLine(gridPen, LeftGutter, HeaderHeight, LeftGutter + dayWidth * days.Length, HeaderHeight);
                for (int row = 0; row <= totalRows; row++)
                {
                    int y = HeaderHeight + row * RowHeight;
                    int minute = FirstMinute + row * 30;
                    TextRenderer.DrawText(graphics, FormatTime(TimeSpan.FromMinutes(minute)), timeFont,
                        new Rectangle(0, y - RowHeight / 2, LeftGutter - 8, RowHeight), Color.FromArgb(77, 91, 89),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    graphics.DrawLine(gridPen, LeftGutter, y, LeftGutter + dayWidth * days.Length, y);
                }
            }

            foreach (RectangleMeeting meeting in Meetings(dayWidth))
                DrawMeeting(graphics, meeting);
        }

        private IEnumerable<RectangleMeeting> Meetings(int dayWidth)
        {
            int start = Math.Max(FirstMinute, (int)selectedClass.StartTime.TotalMinutes);
            int end = Math.Min(LastMinute, (int)selectedClass.EndTime.TotalMinutes);
            if (end <= start)
                yield break;
            // Keep the meeting's top and bottom on the corresponding time-grid
            // lines.  Insetting the block vertically made, for example, an
            // 8:00–9:00 class appear to end before the 9:00 line.
            int top = CalendarY(start);
            int bottom = CalendarY(end);
            for (int dayIndex = 0; dayIndex < days.Length; dayIndex++)
            {
                string prefix = days[dayIndex].Substring(0, 3);
                if (!selectedClass.DayTokens().Any(token => token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                    continue;
                int x = LeftGutter + dayIndex * dayWidth + 3;
                yield return new RectangleMeeting
                {
                    Bounds = new Rectangle(x, top, Math.Max(1, dayWidth - 6), Math.Max(1, bottom - top)),
                    Schedule = selectedClass
                };
            }
        }

        private static int CalendarY(int minute)
        {
            return HeaderHeight + (minute - FirstMinute) * RowHeight / 30;
        }

        private void DrawMeeting(Graphics graphics, RectangleMeeting meeting)
        {
            bool assigned = !string.IsNullOrWhiteSpace(meeting.Schedule.Room);
            Color fill = assigned ? Color.FromArgb(218, 250, 231) : Color.FromArgb(255, 241, 204);
            Color border = assigned ? Color.FromArgb(71, 166, 110) : Color.FromArgb(224, 157, 47);
            Color fore = assigned ? Color.FromArgb(21, 91, 55) : Color.FromArgb(128, 78, 9);
            using (var path = RoundedRectangle(meeting.Bounds, 7))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                graphics.FillPath(brush, path);
                graphics.DrawPath(pen, path);
                string room = assigned ? meeting.Schedule.Room : "Unassigned";
                string firstLine = meeting.Schedule.SubjectCode + " · " + meeting.Schedule.Section;
                string timeLine = FormatTime(meeting.Schedule.StartTime) + "–" + FormatTime(meeting.Schedule.EndTime) + " · " + room;
                bool compact = meeting.Bounds.Height < 34;
                string text = compact ? firstLine + " · " + timeLine : firstLine + "\n" + timeLine;
                using (var textFont = new Font("Segoe UI", compact ? 6.25F : 7F, FontStyle.Bold))
                    TextRenderer.DrawText(graphics, text, textFont,
                        new Rectangle(meeting.Bounds.X + 4, meeting.Bounds.Y + 1, meeting.Bounds.Width - 8, meeting.Bounds.Height - 2),
                        fore, TextFormatFlags.Left | (compact ? TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine : TextFormatFlags.Top | TextFormatFlags.WordBreak) | TextFormatFlags.EndEllipsis);
            }
        }

        private void CalendarCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            int dayWidth = Math.Max(1, (calendarCanvas.ClientSize.Width - LeftGutter - 1) / days.Length);
            RectangleMeeting meeting = Meetings(dayWidth).FirstOrDefault(item => item.Bounds.Contains(e.Location));
            if (meeting == null)
                return;
            using (var dialog = new RoomSelectionDialog(meeting.Schedule, roomOptionsProvider(meeting.Schedule), saveAssignment))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    meeting.Schedule.Room = dialog.SelectedRoom.Name;
                    lblEnrollment.Text = selectedClass.ExpectedEnrollment + " students" +
                        "  ·  Assigned " + dialog.SelectedRoom.Name + "  ·  Click a block to change room";
                    calendarCanvas.Invalidate();
                }
            }
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static string FormatTime(TimeSpan value)
        {
            int hour = value.Hours % 12;
            if (hour == 0)
                hour = 12;
            return hour + ":" + value.Minutes.ToString("00") + (value.Hours < 12 ? " AM" : " PM");
        }

        private sealed class RectangleMeeting
        {
            public Rectangle Bounds { get; set; }
            public Schedule Schedule { get; set; }
        }

        private sealed class RoomSelectionDialog : Form
        {
            private readonly Schedule schedule;
            private readonly List<CalendarRoomOption> options;
            private readonly Func<Schedule, RoomRecord, bool> save;
            private readonly DataGridView roomGrid = new DataGridView();
            private readonly Button confirmButton = new Button();
            public RoomRecord SelectedRoom { get; private set; }

            public RoomSelectionDialog(Schedule schedule, List<CalendarRoomOption> options, Func<Schedule, RoomRecord, bool> save)
            {
                this.schedule = schedule;
                this.options = options ?? new List<CalendarRoomOption>();
                this.save = save;
                InitializeRoomDialog();
            }

            private void InitializeRoomDialog()
            {
                Text = "Select Room — " + schedule.SubjectCode + " " + schedule.Section;
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                ClientSize = new Size(920, 520);
                BackColor = Color.White;
                Font = new Font("Segoe UI", 9F);
                var title = new Label
                {
                    Text = "Choose an open room",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 40, 39),
                    Location = new Point(18, 14),
                    Size = new Size(600, 30)
                };
                var subtitle = new Label
                {
                    Text = schedule.SubjectCode + " · " + schedule.Section + " · " + schedule.ExpectedEnrollment + " students · " + schedule.Days + " " + schedule.TimeText,
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = Color.FromArgb(77, 91, 89),
                    Location = new Point(20, 48),
                    Size = new Size(860, 24),
                    AutoEllipsis = true
                };
                roomGrid.Location = new Point(18, 82);
                roomGrid.Size = new Size(884, 370);
                roomGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                roomGrid.AllowUserToAddRows = false;
                roomGrid.AllowUserToDeleteRows = false;
                roomGrid.AllowUserToResizeRows = false;
                roomGrid.ReadOnly = true;
                roomGrid.MultiSelect = false;
                roomGrid.RowHeadersVisible = false;
                roomGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                roomGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                roomGrid.BackgroundColor = Color.White;
                roomGrid.BorderStyle = BorderStyle.None;
                roomGrid.EnableHeadersVisualStyles = false;
                roomGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 243);
                roomGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                roomGrid.DefaultCellStyle.Font = new Font("Segoe UI", 8F);
                roomGrid.RowTemplate.Height = 42;
                AddRoomColumn("Room", "Room", 15);
                AddRoomColumn("Building", "Building", 16);
                AddRoomColumn("Capacity", "Seats", 8);
                AddRoomColumn("Type", "Type", 15);
                AddRoomColumn("Status", "Status", 10);
                AddRoomColumn("Reason", "Availability / Reason", 36);
                foreach (CalendarRoomOption option in options)
                {
                    int index = roomGrid.Rows.Add(option.Room.Name, option.Room.Building, option.Room.Capacity, option.Room.RoomType, option.Status, option.Detail);
                    roomGrid.Rows[index].Tag = option;
                    roomGrid.Rows[index].DefaultCellStyle.ForeColor = option.IsOpen ? Color.FromArgb(31, 40, 39) : Color.FromArgb(110, 118, 116);
                    roomGrid.Rows[index].Cells[5].ToolTipText = option.Detail;
                    roomGrid.Rows[index].Cells[4].Style.BackColor = option.IsOpen ? Color.FromArgb(218, 250, 231) : Color.FromArgb(255, 241, 204);
                    roomGrid.Rows[index].Cells[4].Style.ForeColor = option.IsOpen ? Color.FromArgb(21, 91, 55) : Color.FromArgb(128, 78, 9);
                    roomGrid.Rows[index].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    roomGrid.Rows[index].Cells[4].Style.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
                    if (!option.IsOpen)
                        roomGrid.Rows[index].DefaultCellStyle.BackColor = Color.FromArgb(247, 249, 247);
                }
                roomGrid.CellClick += RoomGrid_CellClick;
                confirmButton.Text = "Confirm Room Assignment";
                confirmButton.Location = new Point(674, 466);
                confirmButton.Size = new Size(228, 36);
                confirmButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                confirmButton.BackColor = Color.FromArgb(0, 69, 65);
                confirmButton.ForeColor = Color.White;
                confirmButton.FlatStyle = FlatStyle.Flat;
                confirmButton.FlatAppearance.BorderSize = 0;
                confirmButton.Enabled = false;
                confirmButton.Click += ConfirmButton_Click;
                var cancelButton = new Button
                {
                    Text = "Cancel",
                    Location = new Point(580, 466),
                    Size = new Size(82, 36),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White
                };
                cancelButton.Click += (sender, args) => DialogResult = DialogResult.Cancel;
                Controls.Add(title);
                Controls.Add(subtitle);
                Controls.Add(roomGrid);
                Controls.Add(cancelButton);
                Controls.Add(confirmButton);
            }

            private void AddRoomColumn(string name, string header, float fillWeight)
            {
                roomGrid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = header,
                    FillWeight = fillWeight,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                });
            }

            private void RoomGrid_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                SelectedRoom = null;
                confirmButton.Enabled = false;
                if (e.RowIndex < 0)
                    return;
                CalendarRoomOption option = roomGrid.Rows[e.RowIndex].Tag as CalendarRoomOption;
                if (option == null || !option.IsOpen)
                {
                    roomGrid.ClearSelection();
                    return;
                }
                SelectedRoom = option.Room;
                confirmButton.Enabled = true;
            }

            private void ConfirmButton_Click(object sender, EventArgs e)
            {
                if (SelectedRoom == null)
                    return;
                CalendarRoomOption latest = options.FirstOrDefault(option => option.Room.RoomId == SelectedRoom.RoomId);
                if (latest == null || !latest.IsOpen)
                {
                    MessageBox.Show("Choose an open room.", "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (save(schedule, SelectedRoom))
                    DialogResult = DialogResult.OK;
            }
        }
    }

    public sealed class CalendarRoomOption
    {
        public RoomRecord Room { get; set; }
        public bool IsOpen { get; set; }
        public string Status { get; set; }
        public string Detail { get; set; }
    }
}
