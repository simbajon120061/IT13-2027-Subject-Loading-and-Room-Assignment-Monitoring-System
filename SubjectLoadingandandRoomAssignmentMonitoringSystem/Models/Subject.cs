using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public int Units { get; set; }
        public decimal LectureUnits { get; set; }
        public decimal LabUnits { get; set; }

        public decimal LectureHours
        {
            get
            {
                return LectureUnits;
            }

            set
            {
                LectureUnits = value;
            }
        }

        public decimal LabHours
        {
            get
            {
                return LabUnits * 3m;
            }

            set
            {
                LabUnits = value / 3m;
            }
        }

        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string YearLevel { get; set; }
        public int? PrerequisiteId { get; set; }
        public string PrerequisiteCode { get; set; }
        public bool RequiresLab { get; set; }
        public bool ActiveThisTerm { get; set; }
        public string Status { get; set; }

        public string DisplayId
        {
            get
            {
                return "SUB-" + SubjectId.ToString("000");
            }
        }

        public string ScheduleDisplay
        {
            get
            {
                return Code + " - " + Title;
            }
        }

        public string StatusText
        {
            get
            {
                return string.IsNullOrEmpty(Status) ? "Active" : Status;
            }
        }

        public decimal TotalUnits
        {
            get
            {
                return LectureUnits + LabUnits;
            }
        }

        public string UnitsDisplay
        {
            get
            {
                return TotalUnits.ToString("0.0") + " (" + LectureUnits.ToString("0.#") + " / " + LabUnits.ToString("0.#") + ")";
            }
        }

        public int? ProgramId { get; set; }
    }
}
