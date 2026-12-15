using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class SubjectOffering
    {
        public int SubjectOfferingId { get; set; }
        public int SubjectId { get; set; }
        public int AcademicTermId { get; set; }
        public int ProgramId { get; set; }
        public string YearLevel { get; set; }
        public string Sections { get; set; }
        public string ClassCode { get; set; }
        public string Days { get; set; }
        public string Room { get; set; }
        public int Units { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string Status { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public string TermName { get; set; }
        public string ProgramCode { get; set; }
        public string ProgramName { get; set; }
        public string DisplayId { get { return string.IsNullOrWhiteSpace(ClassCode) ? "OFF-" + SubjectOfferingId.ToString("0000") : ClassCode; } }
        public string SubjectText { get { return SubjectCode + " — " + SubjectTitle + "\n" + Units + " unit(s)"; } }
        public string ProgramYearText { get { return ProgramCode + " • " + YearLevel; } }
        public bool IsPublished { get { return string.Equals(Status, "Published", StringComparison.OrdinalIgnoreCase) || string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase); } }
        public string StatusText { get { return IsPublished ? "Published" : "Draft"; } }
        public string ScheduleText
        {
            get
            {
                if (!StartTime.HasValue || !EndTime.HasValue)
                    return "Schedule not set";
                return (Days ?? "TBA") + " · " + FormatTime(StartTime.Value) + "–" + FormatTime(EndTime.Value);
            }
        }

        public string TimeText
        {
            get { return !StartTime.HasValue || !EndTime.HasValue ? "TBA" : FormatTime(StartTime.Value) + "–" + FormatTime(EndTime.Value); }
        }

        private static string FormatTime(TimeSpan time)
        {
            int hour = time.Hours % 12;
            if (hour == 0) hour = 12;
            return hour + ":" + time.Minutes.ToString("00") + (time.Hours < 12 ? " AM" : " PM");
        }
    }
}
