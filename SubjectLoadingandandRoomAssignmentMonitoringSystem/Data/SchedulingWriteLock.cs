using MySqlConnector;
using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    // All scheduling writes use one database-scoped lock, so simultaneous confirmations revalidate in order.
    internal sealed class SchedulingWriteLock : IDisposable
    {
        public MySqlConnection Connection { get; private set; }

        public SchedulingWriteLock(DbConnectionFactory factory)
        {
            Connection = factory.CreateConnection();
            try
            {
                Connection.Open();
                using (var command = new MySqlCommand("SELECT GET_LOCK(CONCAT('slrams:',LEFT(SHA2(DATABASE(),256),48)),10)", Connection))
                    if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                        throw new InvalidOperationException("Another scheduling change is being saved. Please try again.");
            }
            catch
            {
                Connection.Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            try
            {
                using (var command = new MySqlCommand("SELECT RELEASE_LOCK(CONCAT('slrams:',LEFT(SHA2(DATABASE(),256),48)))", Connection))
                    command.ExecuteScalar();
            }
            finally
            {
                Connection.Dispose();
            }
        }
    }
}
