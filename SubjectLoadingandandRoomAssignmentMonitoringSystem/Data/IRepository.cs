using System;
using System.Collections.Generic;
using MySqlConnector;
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

    public interface IUserStatusRepository
    {
        void SetStatus(int userId, UserStatus status);
    }

    public interface IAuthenticationRepository : IUserStatusRepository
    {
        User GetByUsername(string username);
        void RecordLoginSuccess(int userId);
        int RecordFailedAttempt(int userId);
    }

    public interface IUserAdministrationRepository : IRepository<User>, IUserStatusRepository
    {
        List<User> Search(string keyword, UserRole? role, UserStatus? status);
        void UpdatePassword(int userId, string passwordHash);
    }

    // Existing repositories and callers retain the complete account contract.
    public interface IUserRepository : IAuthenticationRepository, IUserAdministrationRepository { }

    public sealed class SystemSettingsStore
    {
        private readonly DbConnectionFactory factory;

        public SystemSettingsStore(DbConnectionFactory factory)
        {
            this.factory = factory;
            this.factory.EnsureSchema();
        }

        public Dictionary<string, string> GetAll()
        {
            var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("SELECT SettingKey, SettingValue FROM ApplicationSettings", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) settings[reader.GetString(0)] = reader.GetString(1);
            }
            return settings;
        }

        public string Get(string key, string defaultValue)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("SELECT SettingValue FROM ApplicationSettings WHERE SettingKey = @key", connection))
            {
                command.Parameters.AddWithValue("@key", key);
                connection.Open();
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? defaultValue : Convert.ToString(value);
            }
        }

        public void Save(IDictionary<string, string> settings)
        {
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (KeyValuePair<string, string> setting in settings)
                        {
                            using (var command = new MySqlCommand(@"INSERT INTO ApplicationSettings (SettingKey, SettingValue) VALUES (@key, @value)
                                ON DUPLICATE KEY UPDATE SettingValue = @value",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@key", setting.Key);
                                command.Parameters.AddWithValue("@value", setting.Value ?? "");
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Reset()
        {
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("DELETE FROM ApplicationSettings WHERE SettingKey <> 'LastBackup'", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
