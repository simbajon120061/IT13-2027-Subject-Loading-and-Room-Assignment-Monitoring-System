using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>A mistake the user can fix (shown as a warning, not a crash).</summary>
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}
