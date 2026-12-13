using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public sealed class DatabaseSecurityPolicy : ISecurityPolicy
    {
        private readonly DbConnectionFactory factory;

        public DatabaseSecurityPolicy(DbConnectionFactory factory)
        {
            this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
        }

        public int FailedLoginLimit { get { return ReadPositive("FailedLoginLimit", 5); } }
        public int MinimumPasswordLength { get { return ReadPositive("MinimumPasswordLength", 8); } }

        private int ReadPositive(string key, int fallback)
        {
            string value = new SystemSettingsStore(factory).Get(key, fallback.ToString());
            int result;
            return int.TryParse(value, out result) && result > 0 ? result : fallback;
        }
    }
}
