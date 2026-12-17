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
        private int hoveredCalendarRow = -1;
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
            InitializeRoomAssignmentAppearance();
            dgvSchedules.SelectionChanged += (sender, e) =>
            {
                if (!loading)
                    ShowSelectedSchedule();
            };
            dgvSchedules.CellPainting += PaintScheduleCell;
            dgvSchedules.CellContentClick += ScheduleCellContentClick;
            dgvSchedules.CellMouseEnter += (sender, e) =>
            {
                if (e.ColumnIndex == dgvSchedules.Columns["calendarActionColumn"].Index)
                {
                    hoveredCalendarRow = e.RowIndex;
                    if (e.RowIndex >= 0)
                        dgvSchedules.InvalidateCell(e.ColumnIndex, e.RowIndex);
                }
            };
            dgvSchedules.CellMouseLeave += (sender, e) =>
            {
                if (e.ColumnIndex == dgvSchedules.Columns["calendarActionColumn"].Index)
                {
                    int previousRow = hoveredCalendarRow;
                    hoveredCalendarRow = -1;
                    if (e.RowIndex >= 0)
                        dgvSchedules.InvalidateCell(e.ColumnIndex, e.RowIndex);
                    else if (previousRow >= 0 && previousRow < dgvSchedules.Rows.Count)
                        dgvSchedules.InvalidateCell(e.ColumnIndex, previousRow);
                }
            };
            btnAssignRoom.Click += (sender, e) => AssignRoom();
            Load += (sender, e) => LoadData();
        }

        private void ShowAvailabilityCalendar()
        {
            using (var dialog = new RoomAvailabilityCalendarDialog(rooms, schedules))
                dialog.ShowDialog(FindForm());
        }

        private void ScheduleCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvSchedules.Columns[e.ColumnIndex].Name != "calendarActionColumn")
                return;
            ScheduleGridRow row = dgvSchedules.Rows[e.RowIndex].DataBoundItem as ScheduleGridRow;
            if (row == null)
                return;
            using (var dialog = new ClassCalendarForm(row.Schedule, schedules, GetCalendarRoomOptions, SaveCalendarRoomAssignment))
                dialog.ShowDialog(FindForm());
        }

        private List<CalendarRoomOption> GetCalendarRoomOptions(Schedule schedule)
        {
            return rooms.Select(room =>
            {
                RoomChoice choice = BuildRoomChoice(room, schedule);
                return new CalendarRoomOption
                {
                    Room = choice.Room,
                    IsOpen = choice.IsEligible && !choice.HasConflict,
                    Status = choice.IsEligible && !choice.HasConflict ? "Open" : "Ineligible",
                    Detail = choice.Detail
                };
            }).OrderByDescending(option => option.IsOpen).ThenBy(option => option.Room.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private bool SaveCalendarRoomAssignment(Schedule schedule, RoomRecord room)
        {
            if (schedule == null || room == null)
                return false;
            try
            {
                RoomChoice choice = BuildRoomChoice(room, schedule);
                if (!choice.IsEligible || choice.HasConflict)
                {
                    MessageBox.Show("This room is no longer open for the selected class. Choose another room.", "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                scheduleRepository.UpdateAssignment(schedule.ScheduleId, schedule.Days, schedule.StartTime, schedule.EndTime, room.Name);
                schedule.Room = room.Name;
                LoadData(schedule.ScheduleId);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign this room.\n\n" + ex.Message, "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void LoadData(int? preferredScheduleId = null)
        {
            try
            {
                loading = true;
                schedules = scheduleRepository.GetAll();
                rooms = roomRepository.GetAll().Where(room => room.IsActive).OrderBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList();
                subjects = subjectRepository.Search("", "", "", "").GroupBy(subject => subject.SubjectId).ToDictionary(group => group.Key, group => group.First());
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
                MessageBox.Show("Unable to load room assignments.\n\n" + ex.Message, "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindSchedules(int? preferredScheduleId = null)
        {
            if (loading || dgvSchedules == null)
                return;
            string keyword = txtSearch.Text == SearchHint ? "" : (txtSearch.Text ?? "").Trim();
            bool prioritizeUnassigned = Convert.ToString(cboClassFilter.SelectedItem) == "Needs Room First";
            IEnumerable<Schedule> filtered = schedules.Where(schedule => MatchesScheduleView(schedule) && (string.IsNullOrEmpty(keyword) || (schedule.SubjectCode ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || (schedule.SubjectTitle ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || (schedule.Section ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || (schedule.FacultyName ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || (schedule.Room ?? "").IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0));
            List<ScheduleGridRow> rows = (prioritizeUnassigned ? filtered.OrderBy(schedule => string.IsNullOrWhiteSpace(schedule.Room) ? 0 : 1).ThenBy(schedule => schedule.SubjectCode).ThenBy(schedule => schedule.Section) : filtered.OrderBy(schedule => schedule.SubjectCode).ThenBy(schedule => schedule.Section)).Select(schedule => new ScheduleGridRow(schedule, RequiredRoomType(schedule))).ToList();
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
            return string.IsNullOrEmpty(selected) || selected == "Weekly view" || schedule.DayTokens().Any(day => day.StartsWith(selected.Substring(0, 3), StringComparison.OrdinalIgnoreCase));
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
            string minimum = schedule.ExpectedEnrollment > 0 ? "Min " + schedule.ExpectedEnrollment + " seats · " : "";
            lblSelectedSlot.Text = "Needs " + requirement + " · " + minimum + FormatScheduleSlot(schedule);
            RenderRoomChoices(schedule);
        }

        private string RequiredRoomType(Schedule schedule)
        {
            Subject subject;
            bool requiresLab = subjects.TryGetValue(schedule.SubjectId, out subject) && (subject.RequiresLab || subject.LabUnits > 0);
            string code = schedule.SubjectCode ?? "";
            string title = schedule.SubjectTitle ?? "";
            if (code.StartsWith("CPE", StringComparison.OrdinalIgnoreCase) || title.IndexOf("embedded", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("hardware", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Hardware Lab";
            if (requiresLab && (title.IndexOf("chemistry", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("biology", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("science lab", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("microbiology", StringComparison.OrdinalIgnoreCase) >= 0))
                return "Science Lab";
            return requiresLab ? "Computer Lab" : "Lecture";
        }

        private void RenderRoomChoices(Schedule schedule)
        {
            var choices = rooms.Select(room => BuildRoomChoice(room, schedule)).OrderBy(choice => choice.IsEligible && !choice.HasConflict ? 0 : choice.IsEligible ? 1 : 2).ThenBy(choice => choice.Room.Name, StringComparer.OrdinalIgnoreCase).ToList();
            RoomChoice selected = null;
            if (schedule != null && selectedRoom != null)
                selected = choices.FirstOrDefault(choice => choice.Room.RoomId == selectedRoom.RoomId && choice.IsEligible && !choice.HasConflict);
            if (selected == null && schedule != null && !string.IsNullOrWhiteSpace(schedule.Room))
                selected = choices.FirstOrDefault(choice => choice.Room.Name.Equals(schedule.Room, StringComparison.OrdinalIgnoreCase) && choice.IsEligible && !choice.HasConflict);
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
            var result = new RoomChoice
            {
                Room = room,
                IsEligible = schedule == null
            };
            if (schedule == null)
            {
                result.Status = "Open";
                result.Detail = BuildingFor(room) + CapacityText(room) + "Available room";
                return result;
            }

            string required = RequiredRoomType(schedule);
            bool typeMatches = RoomTypeMatches(room.RoomType, required);
            bool capacityMatches = schedule.ExpectedEnrollment <= 0 || (room.Capacity > 0 && room.Capacity >= schedule.ExpectedEnrollment);
            Schedule occupied = schedules.FirstOrDefault(existing => existing.ScheduleId != schedule.ScheduleId && string.Equals(existing.Room, room.Name, StringComparison.OrdinalIgnoreCase) && schedule.Overlaps(existing));
            result.HasConflict = occupied != null;
            result.IsEligible = typeMatches && capacityMatches;
            var reasons = new List<string>();
            if (!typeMatches)
                reasons.Add("Type mismatch: " + ShortRoomType(room.RoomType) + "; requires " + required);
            if (!capacityMatches)
                reasons.Add("Capacity too small: " + room.Capacity + " seats; " + schedule.ExpectedEnrollment + " required");
            if (occupied != null)
                reasons.Add("Occupied: " + occupied.SubjectCode + " " + occupied.Section + " " + occupied.Days + " " + FormatClock(occupied.StartTime) + "–" + FormatClock(occupied.EndTime));
            if (reasons.Count == 0)
            {
                result.Status = "Open";
                result.Detail = BuildingFor(room) + CapacityText(room) + required + " room is available";
            }
            else
            {
                result.Status = "Ineligible";
                result.Detail = string.Join(" · ", reasons);
            }

            return result;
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
            if (requiredType == "Science Lab")
                return actual.Contains("science") || actual.Contains("chemistry") || actual.Contains("biology");
            if (requiredType == "Computer Lab")
                return (actual.Contains("computer") || actual.Contains("data") || actual.Contains("ai") || (actual.Contains("lab") && !actual.Contains("hardware"))) && !actual.Contains("lecture");
            return actual.Contains("lecture") || actual == "general";
        }

        private static string FormatScheduleSlot(Schedule schedule)
        {
            string period = schedule.EndTime.TotalHours >= 12 ? "PM" : "AM";
            return (schedule.Days ?? "") + " " + FormatClock(schedule.StartTime) + "–" + FormatClock(schedule.EndTime) + " " + period;
        }

        private static string FormatClock(TimeSpan time)
        {
            int hour = time.Hours % 12;
            if (hour == 0)
                hour = 12;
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
            if (string.IsNullOrWhiteSpace(roomType))
                return "Room type";
            if (roomType.IndexOf("lecture", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Lecture";
            if (roomType.IndexOf("hardware", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Hardware Lab";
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
            if (selected == null || selectedRoom == null)
                return;
            RoomChoice state = BuildRoomChoice(selectedRoom, selected);
            if (!state.IsEligible || state.HasConflict)
            {
                MessageBox.Show("Choose an open room that meets the required room type and capacity.", "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RenderRoomChoices(selected);
                return;
            }

            try
            {
                scheduleRepository.UpdateAssignment(selected.ScheduleId, selected.Days, selected.StartTime, selected.EndTime, selectedRoom.Name);
                int assignedScheduleId = selected.ScheduleId;
                LoadData(assignedScheduleId);
                MessageBox.Show("Room assigned successfully. The schedule now shows the updated room.", "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign this room.\n\n" + ex.Message, "Room Assignment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed partial class RoomAvailabilityCalendarDialog : Form
        {
            private readonly List<RoomRecord> rooms;
            private readonly List<Schedule> schedules;
            private const int CalendarLeftGutter = 94;
            private const int CalendarHeaderHeight = 38;
            private const int CalendarRowHeight = 22;
            private const int CalendarFirstMinute = 7 * 60;
            private const int CalendarLastMinute = SchedulingHours.LastMinute;
            private readonly string[] days =
            {
                "Monday",
                "Tuesday",
                "Wednesday",
                "Thursday",
                "Friday",
                "Saturday"
            };
            public RoomAvailabilityCalendarDialog(List<RoomRecord> rooms, List<Schedule> schedules)
            {
                this.rooms = rooms ?? new List<RoomRecord>();
                this.schedules = schedules ?? new List<Schedule>();
                InitializeCalendarAppearance();
                BindCalendar();
            }

            private void BindCalendar()
            {
                RoomRecord room = roomSelector.SelectedItem as RoomRecord;
                if (room == null)
                {
                    calendarRoomInfo.Text = "No rooms available.";
                    calendarCanvas.Invalidate();
                    return;
                }
                calendarRoomInfo.Text = room.RoomType + " · " + room.Capacity + " seats" + (string.IsNullOrWhiteSpace(room.Building) ? "" : " · " + room.Building);
                calendarCanvas.Invalidate();
            }

            private IEnumerable<CalendarMeeting> CalendarMeetings()
            {
                RoomRecord room = roomSelector.SelectedItem as RoomRecord;
                if (room == null) yield break;
                int dayWidth = Math.Max(1, (calendarCanvas.ClientSize.Width - CalendarLeftGutter - 1) / days.Length);
                for (int day = 0; day < days.Length; day++)
                {
                    string prefix = days[day].Substring(0, 3);
                    var daily = schedules.Where(s => s.Status != "Cancelled" && string.Equals(s.Room, room.Name, StringComparison.OrdinalIgnoreCase)
                        && s.DayTokens().Any(token => token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        && s.EndTime.TotalMinutes > CalendarFirstMinute && s.StartTime.TotalMinutes < CalendarLastMinute)
                        .OrderBy(s => s.StartTime).ThenBy(s => s.EndTime).ToList();
                    int first = 0;
                    while (first < daily.Count)
                    {
                        int last = first + 1;
                        TimeSpan clusterEnd = daily[first].EndTime;
                        while (last < daily.Count && daily[last].StartTime < clusterEnd)
                        {
                            if (daily[last].EndTime > clusterEnd) clusterEnd = daily[last].EndTime;
                            last++;
                        }
                        var lanes = new List<TimeSpan>();
                        var placements = new List<Tuple<Schedule, int>>();
                        for (int index = first; index < last; index++)
                        {
                            Schedule schedule = daily[index];
                            int lane = lanes.FindIndex(end => end <= schedule.StartTime);
                            if (lane < 0) { lane = lanes.Count; lanes.Add(schedule.EndTime); }
                            else lanes[lane] = schedule.EndTime;
                            placements.Add(Tuple.Create(schedule, lane));
                        }
                        int laneWidth = Math.Max(1, (dayWidth - 6) / lanes.Count);
                        foreach (var placement in placements)
                        {
                            int start = Math.Max(CalendarFirstMinute, (int)placement.Item1.StartTime.TotalMinutes);
                            int end = Math.Min(CalendarLastMinute, (int)placement.Item1.EndTime.TotalMinutes);
                            if (end <= start) continue;
                            yield return new CalendarMeeting
                            {
                                Schedule = placement.Item1,
                                Bounds = new Rectangle(CalendarLeftGutter + day * dayWidth + 3 + placement.Item2 * laneWidth,
                                    CalendarY(start), Math.Max(1, laneWidth - (lanes.Count > 1 ? 2 : 0)), Math.Max(1, CalendarY(end) - CalendarY(start)))
                            };
                        }
                        first = last;
                    }
                }
            }

            private static int CalendarY(int minute)
            {
                return CalendarHeaderHeight + (minute - CalendarFirstMinute) * CalendarRowHeight / 30;
            }

            private void CalendarMouseMove(object sender, MouseEventArgs e)
            {
                var meeting = CalendarMeetings().FirstOrDefault(item => item.Bounds.Contains(e.Location));
                string text = meeting == null ? "" : meeting.Schedule.SubjectCode + " · " + meeting.Schedule.Section + "\n"
                    + FormatTime(meeting.Schedule.StartTime) + "–" + FormatTime(meeting.Schedule.EndTime) + "\n"
                    + meeting.Schedule.Room + " · " + meeting.Schedule.FacultyName;
                if (calendarToolTip.GetToolTip(calendarCanvas) != text) calendarToolTip.SetToolTip(calendarCanvas, text);
            }

            private sealed class CalendarMeeting
            {
                public Schedule Schedule { get; set; }
                public Rectangle Bounds { get; set; }
            }

            private static string FormatTime(TimeSpan value)
            {
                int hour = value.Hours % 12;
                if (hour == 0)
                    hour = 12;
                return hour + ":" + value.Minutes.ToString("00") + (value.Hours < 12 ? " AM" : " PM");
            }
        }

        private sealed class ScheduleGridRow
        {
            public Schedule Schedule { get; private set; }

            public string ClassText
            {
                get
                {
                    return (Schedule.SubjectCode ?? "") + "  •  " + (Schedule.Section ?? "");
                }
            }

            public string ClassDetail
            {
                get
                {
                    string count = Schedule.ExpectedEnrollment > 0 ? Schedule.ExpectedEnrollment + " students" : "Enrollment not set";
                    string faculty = string.IsNullOrWhiteSpace(Schedule.FacultyName) ? "Faculty not assigned" : Schedule.FacultyName;
                    return count + " • " + faculty;
                }
            }

            public string TimeText
            {
                get
                {
                    return FormatScheduleSlot(Schedule);
                }
            }

            public string RequiredType { get; private set; }

            public string AssignedRoom
            {
                get
                {
                    return Schedule.RoomText;
                }
            }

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
