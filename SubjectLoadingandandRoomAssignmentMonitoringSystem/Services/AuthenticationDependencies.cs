namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string storedHash);
    }

    public interface ISecurityPolicy
    {
        int FailedLoginLimit { get; }
        int MinimumPasswordLength { get; }
    }

    public interface IAuditWriter
    {
        void Write(int? actorId, string actor, string module, string details, string outcome);
    }
}
