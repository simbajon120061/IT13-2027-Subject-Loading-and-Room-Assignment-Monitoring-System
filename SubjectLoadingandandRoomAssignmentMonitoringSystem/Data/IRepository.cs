using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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

    public sealed class SystemSettingsStore
    {
        private readonly DbConnectionFactory factory;

        public SystemSettingsStore(DbConnectionFactory factory)
        {
            this.factory = factory;
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF OBJECT_ID('dbo.ApplicationSettings', 'U') IS NULL
                CREATE TABLE dbo.ApplicationSettings
                (
                    SettingKey NVARCHAR(100) NOT NULL PRIMARY KEY,
                    SettingValue NVARCHAR(4000) NOT NULL
                )", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public Dictionary<string, string> GetAll()
        {
            var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT SettingKey, SettingValue FROM dbo.ApplicationSettings", connection))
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
            using (var command = new SqlCommand("SELECT SettingValue FROM dbo.ApplicationSettings WHERE SettingKey = @key", connection))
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
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (KeyValuePair<string, string> setting in settings)
                        {
                            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.ApplicationSettings WHERE SettingKey = @key)
                                UPDATE dbo.ApplicationSettings SET SettingValue = @value WHERE SettingKey = @key
                                ELSE INSERT INTO dbo.ApplicationSettings (SettingKey, SettingValue) VALUES (@key, @value)",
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
            using (var command = new SqlCommand("DELETE FROM dbo.ApplicationSettings WHERE SettingKey <> 'LastBackup'", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
