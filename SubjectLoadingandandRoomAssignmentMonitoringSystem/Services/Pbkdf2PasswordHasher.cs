namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Preserves the existing stored password format and PBKDF2 parameters.</summary>
    public sealed class Pbkdf2PasswordHasher : IPasswordHasher
    {
        public string Hash(string password) { return PasswordHasher.Hash(password); }
        public bool Verify(string password, string storedHash) { return PasswordHasher.Verify(password, storedHash); }
    }
}
