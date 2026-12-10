namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class FacultyLoad
    {
        public int FacultyId { get; set; }
        public int AcademicTermId { get; set; }
        public int AssignedUnits { get; set; }
        public int MaximumUnits { get; set; }
        public bool OverloadApproved { get; set; }

        public bool IsOverloaded
        {
            get { return AssignedUnits > MaximumUnits; }
        }

        public bool IsWithinApprovedLimit
        {
            get { return !IsOverloaded || OverloadApproved; }
        }
    }
}
