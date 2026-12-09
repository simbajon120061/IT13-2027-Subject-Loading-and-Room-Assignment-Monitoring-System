using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Change the server name here if you use SQL Server Express (for example .\SQLEXPRESS).
        public static DbConnectionFactory Default
        {
            get
            {
                return new DbConnectionFactory(
                    @"Server=(localdb)\MSSQLLocalDB;Database=SubjectLoadingDB;Integrated Security=True;");
            }
        }

        public string ConnectionString
        {
            get { return connectionString; }
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
