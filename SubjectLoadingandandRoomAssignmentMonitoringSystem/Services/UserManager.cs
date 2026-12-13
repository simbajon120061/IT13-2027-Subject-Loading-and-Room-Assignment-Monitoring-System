using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>A mistake the user can fix (shown as a warning, not a crash).</summary>
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    /// <summary>Business rules for accounts. Depends on IUserRepository, not on SQL (DIP).</summary>
    public class UserManager
    {
        private readonly IUserRepository repository;

        public UserManager(IUserRepository repository) { this.repository = repository; }

        /// <summary>Returns the user when the login is valid, otherwise null and an error message.</summary>
        public User Authenticate(string username, string password, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                error = "Enter your username and password.";
                return null;
            }

            User user = repository.GetByUsername(username);
            if (user == null) { Audit(null, username, "Authentication", "Failed sign-in for unknown username", "Blocked"); error = "Invalid username or password."; return null; }
            if (user.Status == UserStatus.Locked) { Audit(user.UserId, user.FullName, "Authentication", "Sign-in denied because the account is locked", "Blocked"); error = "This account is locked. Ask an administrator to unlock it."; return null; }
            if (user.Status == UserStatus.Inactive) { Audit(user.UserId, user.FullName, "Authentication", "Sign-in denied because the account is inactive", "Blocked"); error = "This account is inactive."; return null; }

            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                int attempts = repository.RecordFailedAttempt(user.UserId);
                if (attempts >= ReadSecuritySetting("FailedLoginLimit", 5))
                {
                    repository.SetStatus(user.UserId, UserStatus.Locked);
                    Audit(user.UserId, user.FullName, "Authentication", "Account locked after failed sign-in attempts", "Blocked");
                    error = "Too many failed attempts. The account is now locked.";
                }
                else
                {
                    Audit(user.UserId, user.FullName, "Authentication", "Invalid password", "Failed");
                    error = "Invalid username or password.";
                }
                return null;
            }

            repository.RecordLoginSuccess(user.UserId);
            user.LastLogin = DateTime.Now;
            Audit(user.UserId, user.FullName + " (" + user.RoleName + ")", "Authentication", "Signed in as " + user.RoleName, "Success");
            return user;
        }

        public List<User> Search(string keyword, UserRole? role, UserStatus? status)
        {
            return repository.Search(keyword ?? "", role, status);
        }

        public int CountAll() { return repository.GetAll().Count; }

        public int CreateUser(User user, string password)
        {
            Validate(user);
            ValidatePassword(password);
            user.PasswordHash = PasswordHasher.Hash(password);
            int id = Save(() => repository.Add(user));
            Audit(id, user.FullName, "User Management", "Created " + user.GetRole() + " account", "Success");
            return id;
        }

        /// <summary>Updates an account. Leave newPassword empty to keep the current password.</summary>
        public void UpdateUser(User user, string newPassword, int currentUserId)
        {
            Validate(user);
            if (user.UserId == currentUserId && (user.Status != UserStatus.Active || user.GetRole() != UserRole.Admin))
                throw new ValidationException("You cannot deactivate, lock or demote your own account.");

            Save(() => repository.Update(user) ? 1 : 0);
            Audit(user.UserId, user.FullName, "User Management", "Updated account details", "Success");

            if (!string.IsNullOrEmpty(newPassword))
            {
                ValidatePassword(newPassword);
                repository.UpdatePassword(user.UserId, PasswordHasher.Hash(newPassword));
            }
        }

        /// <summary>Sets a temporary password and returns it so the admin can hand it over.</summary>
        public string ResetPassword(int userId)
        {
            string temporary = "Temp@" + Guid.NewGuid().ToString("N").Substring(0, 6);
            repository.UpdatePassword(userId, PasswordHasher.Hash(temporary));
            Audit(userId, "User " + userId, "User Management", "Password reset", "Success");
            return temporary;
        }

        public void SetStatus(int userId, UserStatus status)
        {
            repository.SetStatus(userId, status);
            Audit(userId, "User " + userId, "User Management", "Account status changed to " + status, "Success");
        }

        public void DeleteUser(int userId, int currentUserId)
        {
            if (userId == currentUserId)
                throw new ValidationException("You cannot delete the account you are signed in with.");
            repository.Delete(userId);
            Audit(userId, "User " + userId, "User Management", "Deleted account", "Success");
        }

        /// <summary>Creates the first admin account when the Users table is empty.</summary>
        public void EnsureDefaultAdmin()
        {
            if (repository.GetAll().Count > 0) return;
            var admin = new Admin { Username = "admin", FullName = "System Administrator", Email = "admin@school.edu" };
            CreateUser(admin, "admin@123");
        }

        // ---------- helpers ----------

        private static void Validate(User user)
        {
            if (string.IsNullOrWhiteSpace(user.FullName)) throw new ValidationException("Full name is required.");
            if (string.IsNullOrWhiteSpace(user.Username)) throw new ValidationException("Username is required.");
            if (user.Username.Length < 3 || user.Username.Contains(" "))
                throw new ValidationException("Username must be at least 3 characters with no spaces.");
            if (string.IsNullOrWhiteSpace(user.Email) || !Regex.IsMatch(user.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ValidationException("Enter a valid email address.");
        }

        private static void ValidatePassword(string password)
        {
            int minimumLength = ReadSecuritySetting("MinimumPasswordLength", 8);
            if (string.IsNullOrEmpty(password) || password.Length < minimumLength)
                throw new ValidationException("Password must be at least " + minimumLength + " characters.");
        }

        private static int ReadSecuritySetting(string key, int defaultValue)
        {
            string value = new SystemSettingsStore(DbConnectionFactory.Default).Get(key, defaultValue.ToString());
            int result;
            return int.TryParse(value, out result) && result > 0 ? result : defaultValue;
        }

        private static int Save(Func<int> action)
        {
            try { return action(); }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new ValidationException("That username or email is already used by another account.");
            }
        }

        private static void Audit(int? actorId, string actor, string module, string details, string outcome)
        {
            try { new AuditLogRepository(DbConnectionFactory.Default).Write(actorId, actor, module, details, outcome); }
            catch { /* auditing must not make authentication or account recovery unavailable */ }
        }
    }
}
