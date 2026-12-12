namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class AcademicSection
    {
        public int SectionId { get; set; }
        public string SectionCode { get; set; }
        public string ProgramCode { get; set; }
        public string ProgramName { get; set; }
        public string YearLevel { get; set; }
        public int MaxCapacity { get; set; }
        public bool IsActive { get; set; }
    }
}
