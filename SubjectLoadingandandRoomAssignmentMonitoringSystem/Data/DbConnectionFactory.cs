using MySqlConnector;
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
                initializedConnections.Add(connectionString);
            }
        }
    }
}
