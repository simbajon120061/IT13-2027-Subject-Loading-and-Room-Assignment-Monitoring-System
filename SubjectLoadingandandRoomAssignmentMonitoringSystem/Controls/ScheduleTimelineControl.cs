using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal sealed partial class ScheduleTimelineControl : UserControl
    {
        private const int FirstMinute = 7 * 60;
        private const int HeaderHeight = 36;
        private const int LeftGutter = 78;
        private readonly string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        private List<Schedule> schedules = new List<Schedule>();
        private HashSet<int> conflicts = new HashSet<int>();
        private string dayFilter;
        private int selectedId;
        public event Action<Schedule> ScheduleSelected;

        public ScheduleTimelineControl()
        {
            InitializeComponent();
            MouseDown += TimelineMouseDown;
            MouseMove += TimelineMouseMove;
            MouseLeave += (s, e) => meetingToolTip.SetToolTip(this, null);
        }

        public int SelectedScheduleId
        {
            get { return selectedId; }
            set { selectedId = value; Invalidate(); }
        }

        public void BindSchedules(IEnumerable<Schedule> source, IEnumerable<int> conflictingIds, string selectedDay, int selectedScheduleId)
        {
            schedules = (source ?? Enumerable.Empty<Schedule>()).Where(s => s.Status != "Cancelled").ToList();
            conflicts = new HashSet<int>(conflictingIds ?? Enumerable.Empty<int>());
            dayFilter = selectedDay;
            selectedId = selectedScheduleId;
            meetingToolTip.SetToolTip(this, null);
            Invalidate();
        }

        private int TimelineY(int minute)
        {
            int height = Math.Max(1, ClientSize.Height - HeaderHeight - 12);
            return HeaderHeight + (int)Math.Round((minute - FirstMinute) * height / (double)(SchedulingHours.LastMinute - FirstMinute));
        }

        private IEnumerable<TimelineMeeting> Meetings()
        {
            int dayWidth = Math.Max(1, (ClientSize.Width - LeftGutter - 1) / days.Length);
            for (int day = 0; day < days.Length; day++)
            {
                string prefix = days[day].Substring(0, 3);
                if (!string.IsNullOrEmpty(dayFilter) && dayFilter != "Weekly view" && !dayFilter.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                var daily = schedules.Where(s => s.DayTokens().Any(token => token.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    && s.StartTime.TotalMinutes < SchedulingHours.LastMinute && s.EndTime.TotalMinutes > FirstMinute)
                    .OrderBy(s => s.StartTime).ThenBy(s => s.EndTime).ToList();
                int first = 0;
                while (first < daily.Count)
                {
                    int last = first + 1;
                    TimeSpan end = daily[first].EndTime;
                    while (last < daily.Count && daily[last].StartTime < end)
                    {
                        if (daily[last].EndTime > end) end = daily[last].EndTime;
                        last++;
                    }
                    var laneEnds = new List<TimeSpan>();
                    var placements = new List<Tuple<Schedule, int>>();
                    for (int index = first; index < last; index++)
                    {
                        Schedule schedule = daily[index];
                        int lane = laneEnds.FindIndex(time => time <= schedule.StartTime);
                        if (lane < 0) { lane = laneEnds.Count; laneEnds.Add(schedule.EndTime); }
                        else laneEnds[lane] = schedule.EndTime;
                        placements.Add(Tuple.Create(schedule, lane));
                    }
                    int laneWidth = Math.Max(1, (dayWidth - 6) / laneEnds.Count);
                    foreach (var placement in placements)
                    {
                        int startMinute = Math.Max(FirstMinute, (int)placement.Item1.StartTime.TotalMinutes);
                        int endMinute = Math.Min(SchedulingHours.LastMinute, (int)placement.Item1.EndTime.TotalMinutes);
                        if (endMinute <= startMinute) continue;
                        yield return new TimelineMeeting
                        {
                            Schedule = placement.Item1,
                            Bounds = new Rectangle(LeftGutter + day * dayWidth + 3 + placement.Item2 * laneWidth,
                                TimelineY(startMinute), Math.Max(1, laneWidth - (laneEnds.Count > 1 ? 2 : 0)), Math.Max(1, TimelineY(endMinute) - TimelineY(startMinute)))
                        };
                    }
                    first = last;
                }
            }
        }

        private void TimelineMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            var meeting = Meetings().FirstOrDefault(item => item.Bounds.Contains(e.Location));
            if (meeting == null) return;
            SelectedScheduleId = meeting.Schedule.ScheduleId;
            ScheduleSelected?.Invoke(meeting.Schedule);
        }

        private void TimelineMouseMove(object sender, MouseEventArgs e)
        {
            var meeting = Meetings().FirstOrDefault(item => item.Bounds.Contains(e.Location));
            Cursor = meeting == null ? Cursors.Default : Cursors.Hand;
            string text = meeting == null ? "" : meeting.Schedule.SubjectCode + " · " + meeting.Schedule.SubjectTitle + "\n"
                + meeting.Schedule.Section + " · " + meeting.Schedule.Days + "\n"
                + FormatTimelineTime(meeting.Schedule.StartTime) + "–" + FormatTimelineTime(meeting.Schedule.EndTime) + "\n"
                + meeting.Schedule.Room + " · " + meeting.Schedule.FacultyName;
            if (meetingToolTip.GetToolTip(this) != text) meetingToolTip.SetToolTip(this, text);
        }

        private static string FormatTimelineTime(TimeSpan time)
        {
            return DateTime.Today.Add(time).ToString("h:mm tt");
        }

        private sealed class TimelineMeeting
        {
            public Schedule Schedule { get; set; }
            public Rectangle Bounds { get; set; }
        }
    }
}
