using System;
using System.Collections.Generic;
using MySqlConnector;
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
            using (var cmd = new MySqlCommand("SELECT DepartmentId, Code, Name FROM Departments ORDER BY Name", con))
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
            Save(department, false);
        }

        public void SaveWithDefaultProgram(Department department)
        {
            Save(department, true);
        }

        private void Save(Department department, bool createDefaultProgram)
        {
            if (department == null) throw new ArgumentNullException("department");
            if (string.IsNullOrWhiteSpace(department.Code) || string.IsNullOrWhiteSpace(department.Name))
                throw new ArgumentException("Department code and name are required.");
            if (department.Code.Trim().Length > 20 || department.Name.Trim().Length > 120)
                throw new ArgumentException("Department code must be at most 20 characters and name at most 120 characters.");
            if (createDefaultProgram) factory.EnsureSchema();
            const string insert = "INSERT INTO Departments (Code, Name) VALUES (@code, @name)";
            const string update = "UPDATE Departments SET Code = @code, Name = @name WHERE DepartmentId = @id";
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                using (var command = new MySqlCommand(department.DepartmentId > 0 ? update : insert, connection, transaction))
                {
                    command.Parameters.AddWithValue("@code", department.Code.Trim());
                    command.Parameters.AddWithValue("@name", department.Name.Trim());
                    if (department.DepartmentId > 0) command.Parameters.AddWithValue("@id", department.DepartmentId);
                    if (command.ExecuteNonQuery() == 0 && department.DepartmentId > 0)
                        throw new InvalidOperationException("The department could not be found.");
                    int savedId = department.DepartmentId > 0 ? department.DepartmentId : checked((int)command.LastInsertedId);
                    if (createDefaultProgram) EnsureDefaultProgram(savedId, connection, transaction);
                    transaction.Commit();
                    department.DepartmentId = savedId;
                }
            }
        }

        // Also repairs departments created before automatic program creation was introduced.
        public void EnsureDefaultProgram(int departmentId)
        {
            factory.EnsureSchema();
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    EnsureDefaultProgram(departmentId, connection, transaction);
                    transaction.Commit();
                }
            }
        }

        private static void EnsureDefaultProgram(int departmentId, MySqlConnection connection, MySqlTransaction transaction)
        {
            string code, name;
            // Serializes program creation for this department when two pages refresh together.
            using (var command = new MySqlCommand("SELECT Code, Name FROM Departments WHERE DepartmentId=@id FOR UPDATE", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", departmentId);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) throw new InvalidOperationException("The department could not be found.");
                    code = reader.GetString(0);
                    name = reader.GetString(1);
                }
            }
            using (var command = new MySqlCommand("SELECT ProgramId FROM Programs WHERE DepartmentId=@id LIMIT 1 FOR UPDATE", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", departmentId);
                if (command.ExecuteScalar() != null) return;
            }
            using (var command = new MySqlCommand("INSERT INTO Programs (DepartmentId,Code,Name,IsActive) VALUES (@id,@code,@name,1)", connection, transaction))
            {
                command.Parameters.AddWithValue("@id", departmentId);
                command.Parameters.AddWithValue("@code", code.Trim().ToUpperInvariant());
                command.Parameters.AddWithValue("@name", name.Trim());
                try { command.ExecuteNonQuery(); }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException("Program code '" + code + "' is already used by another department. Use a different department code or add a program with a unique code.", ex);
                }
            }
        }
    }
}
