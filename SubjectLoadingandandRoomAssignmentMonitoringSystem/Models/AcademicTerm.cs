using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class AcademicTerm
    {
        public int AcademicTermId { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsCurrent { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
