using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class DepartmentRepository
    {
        private readonly DbConnectionFactory factory;

        public DepartmentRepository(DbConnectionFactory factory) { this.factory = factory; }

        public List<Department> GetAll()
        {
            var list = new List<Department>();
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("SELECT DepartmentId, Code, Name FROM Departments ORDER BY Name", con))
            {
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Department
                        {
                            DepartmentId = (int)r["DepartmentId"],
                            Code = (string)r["Code"],
                            Name = (string)r["Name"]
                        });
                    }
                }
            }
            return list;
        }
    }
}
