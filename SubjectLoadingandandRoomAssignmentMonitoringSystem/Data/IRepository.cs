using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public interface IRepository<T>
    {
        T GetById(int id);
        List<T> GetAll();
        int Add(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }

    public interface IUserRepository : IRepository<User>
    {
        User GetByUsername(string username);
        List<User> Search(string keyword, UserRole? role, UserStatus? status);
        void UpdatePassword(int userId, string passwordHash);
        void SetStatus(int userId, UserStatus status);
        void RecordLoginSuccess(int userId);
        int RecordFailedAttempt(int userId);
    }
}
