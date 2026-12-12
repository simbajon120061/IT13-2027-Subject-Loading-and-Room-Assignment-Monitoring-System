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

        public void Save(Department department)
        {
            if (department == null) throw new ArgumentNullException("department");
            if (string.IsNullOrWhiteSpace(department.Code) || string.IsNullOrWhiteSpace(department.Name))
                throw new ArgumentException("Department code and name are required.");
            const string insert = "INSERT INTO Departments (Code, Name) VALUES (@code, @name)";
            const string update = "UPDATE Departments SET Code = @code, Name = @name WHERE DepartmentId = @id";
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(department.DepartmentId > 0 ? update : insert, connection))
            {
                command.Parameters.AddWithValue("@code", department.Code.Trim());
                command.Parameters.AddWithValue("@name", department.Name.Trim());
                if (department.DepartmentId > 0) command.Parameters.AddWithValue("@id", department.DepartmentId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0 && department.DepartmentId > 0)
                    throw new InvalidOperationException("The department could not be found.");
            }
        }
    }
}
