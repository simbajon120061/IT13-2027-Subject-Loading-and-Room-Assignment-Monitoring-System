using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }
        public string Section { get; set; }
        public string Days { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; }
        public string Status { get; set; }

        public string DisplayId { get { return "CLS-" + ScheduleId.ToString("000"); } }
        public string TimeText { get { return StartTime.ToString(@"hh\:mm") + " - " + EndTime.ToString(@"hh\:mm"); } }
        public string StatusText { get { return string.IsNullOrEmpty(Status) ? "Draft" : Status; } }

        public IEnumerable<string> DayTokens()
        {
            return (Days ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(day => day.Trim().ToUpperInvariant());
        }

        public bool Overlaps(Schedule other)
        {
            if (other == null || EndTime <= other.StartTime || StartTime >= other.EndTime) return false;
            return DayTokens().Intersect(other.DayTokens(), StringComparer.OrdinalIgnoreCase).Any();
        }
    }
}
