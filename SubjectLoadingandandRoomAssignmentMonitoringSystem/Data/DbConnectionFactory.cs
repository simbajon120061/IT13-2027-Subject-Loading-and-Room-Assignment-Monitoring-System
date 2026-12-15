using MySqlConnector;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class DbConnectionFactory
    {
        private static readonly object schemaLock = new object();
        private static readonly HashSet<string> initializedConnections = new HashSet<string>();
        private readonly string connectionString;

        public DbConnectionFactory(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("A MySQL connection string is required.", "connectionString");
            this.connectionString = connectionString;
        }

        public static DbConnectionFactory Default
        {
            get
            {
                var settings = ConfigurationManager.ConnectionStrings["SubjectLoadingDB"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                    throw new ConfigurationErrorsException("Add the SubjectLoadingDB connection string to App.config.");
                return new DbConnectionFactory(settings.ConnectionString);
            }
        }

        public string ConnectionString { get { return connectionString; } }

        public MySqlConnection CreateConnection() { return new MySqlConnection(connectionString); }

        // One shared schema replaces the SQL Server-specific migrations in individual repositories.
        public void EnsureSchema()
        {
            lock (schemaLock)
            {
                if (initializedConnections.Contains(connectionString)) return;
                var builder = new MySqlConnectionStringBuilder(connectionString);
                string database = builder.Database;
                if (string.IsNullOrWhiteSpace(database))
                    throw new ConfigurationErrorsException("Specify Database in the SubjectLoadingDB connection string.");
                using (var connection = CreateConnection())
                {
                    // Existing databases do not require server-wide CREATE DATABASE privileges.
                    try { connection.Open(); }
                    catch (MySqlException ex) when (ex.Number == 1049)
                    {
                        builder.Database = "";
                        using (var server = new MySqlConnection(builder.ConnectionString))
                        using (var command = new MySqlCommand("CREATE DATABASE IF NOT EXISTS `" +
                            database.Replace("`", "``") + "` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci", server))
                        {
                            server.Open();
                            command.ExecuteNonQuery();
                        }
                        connection.Open();
                    }
                    using (var stream = typeof(DbConnectionFactory).Assembly.GetManifestResourceStream("Database.MySqlSchema.sql"))
                    {
                        if (stream == null) throw new InvalidOperationException("The embedded MySQL schema is missing.");
                        using (var reader = new StreamReader(stream))
                        {
                            string sql = reader.ReadToEnd();
                            const string marker = "-- schema-tables";
                            int start = sql.IndexOf(marker, StringComparison.Ordinal);
                            if (start < 0) throw new InvalidOperationException("The MySQL schema marker is missing.");
                            // Exclude the Workbench CREATE DATABASE/USE header; use the configured database.
                            using (var command = new MySqlCommand(sql.Substring(start + marker.Length), connection))
                                command.ExecuteNonQuery();
                        }
                    }
                }
                UpgradeTermScheduling();
                UpgradeSchedulingHours();
                initializedConnections.Add(connectionString);
            }
        }

        private void UpgradeTermScheduling()
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var column = new MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='AcademicTerms' AND COLUMN_NAME='SchedulesInitialized'", connection))
                {
                    if (Convert.ToInt32(column.ExecuteScalar()) == 0)
                        using (var alter = new MySqlCommand("ALTER TABLE AcademicTerms ADD SchedulesInitialized BOOLEAN NOT NULL DEFAULT 0", connection)) alter.ExecuteNonQuery();
                }
                using (var column = new MySqlCommand("SELECT IS_NULLABLE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Schedules' AND COLUMN_NAME='FacultyId'", connection))
                {
                    if (Convert.ToString(column.ExecuteScalar()) != "NO") return;
                }
                string foreignKey;
                using (var command = new MySqlCommand("SELECT CONSTRAINT_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Schedules' AND COLUMN_NAME='FacultyId' AND REFERENCED_TABLE_NAME='Users'", connection))
                    foreignKey = Convert.ToString(command.ExecuteScalar());
                string drop = string.IsNullOrEmpty(foreignKey) ? "" : "DROP FOREIGN KEY `" + foreignKey.Replace("`", "``") + "`, ";
                using (var command = new MySqlCommand("ALTER TABLE Schedules " + drop + "MODIFY FacultyId INT NULL, ADD CONSTRAINT FK_Schedules_Faculty_Optional FOREIGN KEY (FacultyId) REFERENCES Users(UserId)", connection))
                    command.ExecuteNonQuery();
            }
        }

        private void UpgradeSchedulingHours()
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    // Apply the requested new closing time once; later Admin edits remain editable.
                    using (var marker = new MySqlCommand("INSERT IGNORE INTO ApplicationSettings (SettingKey,SettingValue) VALUES ('DayEnd2130Applied','1')", connection, transaction))
                    {
                        if (marker.ExecuteNonQuery() == 1)
                        {
                            using (var command = new MySqlCommand("INSERT INTO ApplicationSettings (SettingKey,SettingValue) VALUES ('DayEnd',@end) ON DUPLICATE KEY UPDATE SettingValue=@end", connection, transaction))
                            {
                                command.Parameters.AddWithValue("@end", SchedulingHours.DefaultDayEnd);
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                    transaction.Commit();
                }
            }
        }
    }
}
