namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class AcademicMajor
    {
        public int MajorId { get; set; }
        public int ProgramId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string StatusText { get { return IsActive ? "Active" : "Inactive"; } }
    }
}
