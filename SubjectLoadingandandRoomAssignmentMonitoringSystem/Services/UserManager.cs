using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Compatibility facade for existing callers. New screens use the smaller service interfaces.</summary>
    public class UserManager : IAuthenticationService, IUserAdministrationService
    {
        private readonly IAuthenticationService authentication;
        private readonly IUserAdministrationService administration;

        public UserManager(IUserRepository repository)
        {
            if (repository == null) throw new ArgumentNullException(nameof(repository));
            var services = ApplicationServices.CreateDefault();
            authentication = services.CreateAuthenticationService(repository);
            administration = services.CreateUserAdministrationService(repository);
        }

        public UserManager(IAuthenticationService authentication, IUserAdministrationService administration)
        {
            this.authentication = authentication ?? throw new ArgumentNullException(nameof(authentication));
            this.administration = administration ?? throw new ArgumentNullException(nameof(administration));
        }

        public User Authenticate(string username, string password, out string error)
        {
            return authentication.Authenticate(username, password, out error);
        }

        public List<User> Search(string keyword, UserRole? role, UserStatus? status)
        {
            return administration.Search(keyword, role, status);
        }

        public int CountAll() { return administration.CountAll(); }
        public int CreateUser(User user, string password) { return administration.CreateUser(user, password); }
        public void UpdateUser(User user, string newPassword, int currentUserId) { administration.UpdateUser(user, newPassword, currentUserId); }
        public string ResetPassword(int userId) { return administration.ResetPassword(userId); }
        public void SetStatus(int userId, UserStatus status) { administration.SetStatus(userId, status); }
        public void DeleteUser(int userId, int currentUserId) { administration.DeleteUser(userId, currentUserId); }
        public void EnsureDefaultAdmin() { administration.EnsureDefaultAdmin(); }
    }
}
