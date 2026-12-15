using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Account administration rules, separate from sign-in and infrastructure.</summary>
    public sealed class UserAdministrationService : IUserAdministrationService
    {
        private readonly IUserAdministrationRepository repository;
        private readonly IPasswordHasher passwords;
        private readonly ISecurityPolicy policy;
        private readonly IAuditWriter audit;

        public UserAdministrationService(IUserAdministrationRepository repository, IPasswordHasher passwords,
            ISecurityPolicy policy, IAuditWriter audit)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.passwords = passwords ?? throw new ArgumentNullException(nameof(passwords));
            this.policy = policy ?? throw new ArgumentNullException(nameof(policy));
            this.audit = audit ?? throw new ArgumentNullException(nameof(audit));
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
            user.PasswordHash = passwords.Hash(password);
            int id = Save(() => repository.Add(user));
            audit.Write(id, user.FullName, "User Management", "Created " + user.GetRole() + " account", "Success");
            return id;
        }

        /// <summary>Updates an account. Leave newPassword empty to keep the current password.</summary>
        public void UpdateUser(User user, string newPassword, int currentUserId)
        {
            Validate(user);
            if (user.UserId == currentUserId && (user.Status != UserStatus.Active || user.GetRole() != UserRole.Admin))
                throw new ValidationException("You cannot deactivate, lock or demote your own account.");

            Save(() => repository.Update(user) ? 1 : 0);
            audit.Write(user.UserId, user.FullName, "User Management", "Updated account details", "Success");

            if (!string.IsNullOrEmpty(newPassword))
            {
                ValidatePassword(newPassword);
                repository.UpdatePassword(user.UserId, passwords.Hash(newPassword));
            }
        }

        /// <summary>Sets a temporary password and returns it so the admin can hand it over.</summary>
        public string ResetPassword(int userId)
        {
            string temporary = "Temp@" + Guid.NewGuid().ToString("N").Substring(0, 6);
            repository.UpdatePassword(userId, passwords.Hash(temporary));
            audit.Write(userId, "User " + userId, "User Management", "Password reset", "Success");
            return temporary;
        }

        public void SetStatus(int userId, UserStatus status)
        {
            repository.SetStatus(userId, status);
            audit.Write(userId, "User " + userId, "User Management", "Account status changed to " + status, "Success");
        }

        public void DeleteUser(int userId, int currentUserId)
        {
            if (userId == currentUserId)
                throw new ValidationException("You cannot delete the account you are signed in with.");
            repository.Delete(userId);
            audit.Write(userId, "User " + userId, "User Management", "Deleted account", "Success");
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

        private void ValidatePassword(string password)
        {
            int minimumLength = policy.MinimumPasswordLength;
            if (string.IsNullOrEmpty(password) || password.Length < minimumLength)
                throw new ValidationException("Password must be at least " + minimumLength + " characters.");
        }

        private static int Save(Func<int> action)
        {
            try { return action(); }
            catch (DuplicateUserException)
            {
                throw new ValidationException("That username or email is already used by another account.");
            }
        }
    }
}
