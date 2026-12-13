using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Sign-in rules independent of WinForms and database implementations.</summary>
    public sealed class AuthenticationService : IAuthenticationService
    {
        private readonly IAuthenticationRepository repository;
        private readonly IPasswordHasher passwords;
        private readonly ISecurityPolicy policy;
        private readonly IAuditWriter audit;

        public AuthenticationService(IAuthenticationRepository repository, IPasswordHasher passwords,
            ISecurityPolicy policy, IAuditWriter audit)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.passwords = passwords ?? throw new ArgumentNullException(nameof(passwords));
            this.policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this.audit = audit ?? throw new ArgumentNullException(nameof(audit));
        }

        public User Authenticate(string username, string password, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                error = "Enter your username and password.";
                return null;
            }

            User user = repository.GetByUsername(username);
            if (user == null)
            {
                audit.Write(null, username, "Authentication", "Failed sign-in for unknown username", "Blocked");
                error = "Invalid username or password.";
                return null;
            }
            if (user.Status == UserStatus.Locked)
            {
                audit.Write(user.UserId, user.FullName, "Authentication", "Sign-in denied because the account is locked", "Blocked");
                error = "This account is locked. Ask an administrator to unlock it.";
                return null;
            }
            if (user.Status == UserStatus.Inactive)
            {
                audit.Write(user.UserId, user.FullName, "Authentication", "Sign-in denied because the account is inactive", "Blocked");
                error = "This account is inactive.";
                return null;
            }

            if (!passwords.Verify(password, user.PasswordHash))
            {
                int attempts = repository.RecordFailedAttempt(user.UserId);
                if (attempts >= policy.FailedLoginLimit)
                {
                    repository.SetStatus(user.UserId, UserStatus.Locked);
                    audit.Write(user.UserId, user.FullName, "Authentication", "Account locked after failed sign-in attempts", "Blocked");
                    error = "Too many failed attempts. The account is now locked.";
                }
                else
                {
                    audit.Write(user.UserId, user.FullName, "Authentication", "Invalid password", "Failed");
                    error = "Invalid username or password.";
                }
                return null;
            }

            repository.RecordLoginSuccess(user.UserId);
            user.LastLogin = DateTime.Now;
            audit.Write(user.UserId, user.FullName + " (" + user.RoleName + ")", "Authentication",
                "Signed in as " + user.RoleName, "Success");
            return user;
        }
    }
}
