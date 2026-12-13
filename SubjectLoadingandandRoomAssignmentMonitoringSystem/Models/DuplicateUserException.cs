using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    /// <summary>A repository-independent signal that a username or email is already registered.</summary>
    public sealed class DuplicateUserException : Exception
    {
        public DuplicateUserException(Exception innerException)
            : base("That username or email is already used by another account.", innerException) { }
    }
}
