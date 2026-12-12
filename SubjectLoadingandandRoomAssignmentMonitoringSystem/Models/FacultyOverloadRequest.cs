using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class FacultyOverloadRequest
    {
        public int RequestId { get; set; }
        public int FacultyId { get; set; }
        public int SubjectId { get; set; }
        public string FacultyName { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public int RequestedUnits { get; set; }
        public int CurrentUnits { get; set; }
        public int MaximumUnits { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
