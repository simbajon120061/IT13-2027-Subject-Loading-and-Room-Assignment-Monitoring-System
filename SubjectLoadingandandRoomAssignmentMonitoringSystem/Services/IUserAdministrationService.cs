using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System.Collections.Generic;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public interface IUserAdministrationService
    {
        List<User> Search(string keyword, UserRole? role, UserStatus? status);
        int CountAll();
        int CreateUser(User user, string password);
        void UpdateUser(User user, string newPassword, int currentUserId);
        string ResetPassword(int userId);
        void SetStatus(int userId, UserStatus status);
        void DeleteUser(int userId, int currentUserId);
        void EnsureDefaultAdmin();
    }
}
