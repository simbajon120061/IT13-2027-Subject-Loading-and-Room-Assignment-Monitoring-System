using MySqlConnector;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public static class DatabaseBackup
    {
        public static void Create(DbConnectionFactory factory, string path)
        {
            var options = new MySqlConnectionStringBuilder(factory.ConnectionString);
            string executable = ConfigurationManager.AppSettings["MySqlDumpPath"];
            if (string.IsNullOrWhiteSpace(executable)) executable = "mysqldump.exe";
            string destination = Path.GetFullPath(path);
            string temporary = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
            var start = new ProcessStartInfo
            {
                FileName = executable,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                Arguments = "--no-defaults --single-transaction --no-tablespaces --set-gtid-purged=OFF --hex-blob " +
                    "--default-character-set=utf8mb4 " + Quote("--host=" + options.Server) + " " +
                    Quote("--port=" + options.Port) + " " + Quote("--user=" + options.UserID) + " " +
                    Quote("--result-file=" + temporary) + " --databases " + Quote(options.Database)
            };
            // Keep the password out of command-line arguments and log output.
            start.EnvironmentVariables["MYSQL_PWD"] = options.Password;
            try
            {
                using (var process = Process.Start(start))
                {
                    var error = process.StandardError.ReadToEndAsync();
                    if (!process.WaitForExit(120000))
                    {
                        process.Kill();
                        process.WaitForExit();
                        throw new TimeoutException("MySQL backup timed out.");
                    }
                    string details = error.GetAwaiter().GetResult();
                    if (process.ExitCode != 0)
                        throw new InvalidOperationException("mysqldump failed: " + details);
                }
                if (File.Exists(destination)) File.Replace(temporary, destination, null);
                else File.Move(temporary, destination);
            }
            finally
            {
                if (File.Exists(temporary)) File.Delete(temporary);
            }
        }

        private static string Quote(string value)
        {
            if (value.IndexOfAny(new[] { '"', '\r', '\n' }) >= 0)
                throw new ArgumentException("Backup connection details cannot contain quotes or line breaks.");
            // All arguments end with a value or filename, rather than a directory separator.
            return "\"" + value + "\"";
        }
    }
}
