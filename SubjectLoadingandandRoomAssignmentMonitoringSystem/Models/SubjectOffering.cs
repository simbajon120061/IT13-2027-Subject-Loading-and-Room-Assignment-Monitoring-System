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
        public string Status { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public int Units { get; set; }
        public string TermName { get; set; }
        public string ProgramCode { get; set; }
        public string ProgramName { get; set; }

        public string DisplayId
        {
            get
            {
                return "OFF-" + SubjectOfferingId.ToString("0000");
            }
        }

        public string SubjectText
        {
            get
            {
                return SubjectCode + " — " + SubjectTitle + "\n" + Units + " unit(s)";
            }
        }

        public string ProgramYearText
        {
            get
            {
                return ProgramCode + " • " + YearLevel;
            }
        }

        public string StatusText
        {
            get
            {
                return string.IsNullOrWhiteSpace(Status) ? "Active" : Status;
            }
        }

        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string ScheduleSummary { get; set; }
    }
}
