using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public int Units { get; set; }
        public decimal LectureHours { get; set; }
        public decimal LabHours { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string YearLevel { get; set; }
        public int? PrerequisiteId { get; set; }
        public string PrerequisiteCode { get; set; }
        public bool RequiresLab { get; set; }
        public bool ActiveThisTerm { get; set; }
        public string Status { get; set; }

        public string DisplayId { get { return "SUB-" + SubjectId.ToString("000"); } }
        public string ScheduleDisplay { get { return Code + " - " + Title; } }
        public string StatusText { get { return string.IsNullOrEmpty(Status) ? "Active" : Status; } }
        public string UnitsDisplay { get { return Units.ToString("0.0") + " (" + LectureHours.ToString("0") + " / " + LabHours.ToString("0") + ")"; } }
    }
}
