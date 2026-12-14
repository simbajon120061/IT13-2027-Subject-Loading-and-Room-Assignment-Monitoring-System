using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class DbConnectionFactory
    {
        private static readonly object schemaLock = new object ();
        private static readonly HashSet<string> initializedConnections = new HashSet<string>();
        private readonly string connectionString;
        public DbConnectionFactory(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("A MySQL connection string is required.", "connectionString");
            var options = new MySqlConnectionStringBuilder(connectionString);
            // Framework 4.8 cannot pass TLS 1.3 flags to SslStream on all supported Windows runtimes.
            // Keep TLS enabled and honor an explicitly configured protocol.
            if (string.IsNullOrWhiteSpace(options.TlsVersion))
                options.TlsVersion = "TLS 1.2";
            this.connectionString = options.ConnectionString;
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

        public string ConnectionString
        {
            get
            {
                return connectionString;
            }
        }

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // One shared schema replaces the SQL Server-specific migrations in individual repositories.
        public void EnsureSchema()
        {
            lock (schemaLock)
            {
                if (initializedConnections.Contains(connectionString))
                    return;
                var builder = new MySqlConnectionStringBuilder(connectionString);
                string database = builder.Database;
                if (string.IsNullOrWhiteSpace(database))
                    throw new ConfigurationErrorsException("Specify Database in the SubjectLoadingDB connection string.");
                using (var connection = CreateConnection())
                {
                    // Existing databases do not require server-wide CREATE DATABASE privileges.
                    try
                    {
                        connection.Open();
                    }
                    catch (MySqlException ex)when (ex.Number == 1049)
                    {
                        builder.Database = "";
                        using (var server = new MySqlConnection(builder.ConnectionString))
                        using (var command = new MySqlCommand("CREATE DATABASE IF NOT EXISTS `" + database.Replace("`", "``") + "` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci", server))
                        {
                            server.Open();
                            command.ExecuteNonQuery();
                        }

                        connection.Open();
                    }

                    using (var stream = typeof(DbConnectionFactory).Assembly.GetManifestResourceStream("Database.MySqlSchema.sql"))
                    {
                        if (stream == null)
                            throw new InvalidOperationException("The embedded MySQL schema is missing.");
                        using (var reader = new StreamReader(stream))
                        {
                            string sql = reader.ReadToEnd();
                            const string marker = "-- schema-tables";
                            int start = sql.IndexOf(marker, StringComparison.Ordinal);
                            if (start < 0)
                                throw new InvalidOperationException("The MySQL schema marker is missing.");
                            // Exclude the Workbench CREATE DATABASE/USE header; use the configured database.
                            using (var command = new MySqlCommand(sql.Substring(start + marker.Length), connection))
                                command.ExecuteNonQuery();
                        }
                    }

                    UpgradeUserNameSchema(connection);
                    UpgradeSchedulingSchema(connection);
                }

                initializedConnections.Add(connectionString);
            }
        }

        private static void UpgradeUserNameSchema(MySqlConnection connection)
        {
            using (var check = new MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Users' AND COLUMN_NAME='FullName'", connection))
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    return;
            EnsureColumn(connection, "Users", "first_name", "VARCHAR(75) NOT NULL DEFAULT ''");
            EnsureColumn(connection, "Users", "middle_name", "VARCHAR(75) NOT NULL DEFAULT ''");
            EnsureColumn(connection, "Users", "last_name", "VARCHAR(75) NOT NULL DEFAULT ''");
            // Retain the complete legacy name; do not overwrite names already maintained in the new fields.
            using (var update = new MySqlCommand(@"UPDATE Users SET first_name=SUBSTRING_INDEX(TRIM(FullName),' ',1),
                last_name=CASE WHEN INSTR(TRIM(FullName),' ')=0 THEN '' ELSE SUBSTRING_INDEX(TRIM(FullName),' ',-1) END
                WHERE first_name='' AND last_name='' AND FullName IS NOT NULL AND TRIM(FullName)<>''", connection))
                update.ExecuteNonQuery();
            using (var check = new MySqlCommand("SELECT IS_NULLABLE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Users' AND COLUMN_NAME='FullName'", connection))
                if (Convert.ToString(check.ExecuteScalar()) == "NO")
                    using (var alter = new MySqlCommand("ALTER TABLE Users MODIFY COLUMN FullName VARCHAR(150) NULL", connection))
                        alter.ExecuteNonQuery();
        }

        private static void UpgradeSchedulingSchema(MySqlConnection connection)
        {
            // Additive upgrades preserve existing academic records. Legacy schedules remain visible.
            EnsureColumn(connection, "Subjects", "ProgramId", "INT NULL");
            EnsureColumn(connection, "Schedules", "SubjectOfferingId", "INT NULL");
            foreach (string column in new[]
            {
                "FacultyId",
                "Room"
            }

            )
            {
                using (var check = new MySqlCommand("SELECT IS_NULLABLE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Schedules' AND COLUMN_NAME=@column", connection))
                {
                    check.Parameters.AddWithValue("@column", column);
                    if (Convert.ToString(check.ExecuteScalar()) == "NO")
                    {
                        string foreignKey;
                        using (var key = new MySqlCommand("SELECT CONSTRAINT_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Schedules' AND COLUMN_NAME=@column AND REFERENCED_TABLE_NAME IS NOT NULL LIMIT 1", connection))
                        {
                            key.Parameters.AddWithValue("@column", column);
                            foreignKey = Convert.ToString(key.ExecuteScalar());
                        }

                        string keyName = string.IsNullOrEmpty(foreignKey) ? (column == "Room" ? "FK_Schedules_Rooms" : "FK_Schedules_Faculty") : foreignKey;
                        string escaped = "`" + keyName.Replace("`", "``") + "`";
                        string replacement = "`" + (keyName + "_Optional").Replace("`", "``") + "`";
                        string alterSql = "ALTER TABLE Schedules " + (string.IsNullOrEmpty(foreignKey) ? "" : "DROP FOREIGN KEY " + escaped + ", ") + "MODIFY COLUMN " + column + (column == "Room" ? " VARCHAR(50) NULL" : " INT NULL") + ", ADD CONSTRAINT " + replacement + " FOREIGN KEY (" + column + ") REFERENCES " + (column == "Room" ? "Rooms(Name) ON UPDATE CASCADE" : "Users(UserId)");
                        // One atomic ALTER keeps the existing foreign-key protection in place.
                        using (var alter = new MySqlCommand(alterSql, connection))
                            alter.ExecuteNonQuery();
                    }
                }
            }

            EnsureForeignKey(connection, "Subjects", "FK_Subjects_Programs", "ProgramId", "Programs", "ProgramId");
            EnsureForeignKey(connection, "Schedules", "FK_Schedules_Offerings", "SubjectOfferingId", "SubjectOfferings", "SubjectOfferingId");
            // Link a legacy class only when its subject/section/term identify exactly one offering.
            // Ambiguous historical records are retained without guessing their academic term.
            using (var link = new MySqlCommand(@"UPDATE Schedules s JOIN (
                SELECT legacy.ScheduleId, MIN(o.SubjectOfferingId) AS OfferingId, MIN(o.AcademicTermId) AS TermId
                FROM Schedules legacy JOIN SubjectOfferings o ON o.SubjectId=legacy.SubjectId
                  AND (legacy.AcademicTermId IS NULL OR legacy.AcademicTermId=o.AcademicTermId)
                  AND FIND_IN_SET(UPPER(TRIM(legacy.Section)),UPPER(REPLACE(o.Sections, ', ', ',')))>0
                WHERE legacy.SubjectOfferingId IS NULL GROUP BY legacy.ScheduleId HAVING COUNT(*)=1
                ) matchOffering ON matchOffering.ScheduleId=s.ScheduleId
                SET s.SubjectOfferingId=matchOffering.OfferingId, s.AcademicTermId=COALESCE(s.AcademicTermId,matchOffering.TermId)
                WHERE s.SubjectOfferingId IS NULL", connection))
                link.ExecuteNonQuery();
        }

        private static void EnsureColumn(MySqlConnection connection, string table, string column, string definition)
        {
            using (var check = new MySqlCommand("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@table AND COLUMN_NAME=@column", connection))
            {
                check.Parameters.AddWithValue("@table", table);
                check.Parameters.AddWithValue("@column", column);
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    using (var alter = new MySqlCommand("ALTER TABLE " + table + " ADD COLUMN " + column + " " + definition, connection))
                        alter.ExecuteNonQuery();
            }
        }

        private static void EnsureForeignKey(MySqlConnection connection, string table, string name, string column, string target, string targetColumn)
        {
            using (var check = new MySqlCommand("SELECT COUNT(*) FROM information_schema.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA=DATABASE() AND TABLE_NAME=@table AND CONSTRAINT_NAME=@name", connection))
            {
                check.Parameters.AddWithValue("@table", table);
                check.Parameters.AddWithValue("@name", name);
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    using (var alter = new MySqlCommand("ALTER TABLE " + table + " ADD CONSTRAINT " + name + " FOREIGN KEY (" + column + ") REFERENCES " + target + "(" + targetColumn + ")", connection))
                        alter.ExecuteNonQuery();
            }
        }
    }
}
