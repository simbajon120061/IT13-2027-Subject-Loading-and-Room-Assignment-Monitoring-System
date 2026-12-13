using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class UserRepository : IUserRepository
    {
        private const string SelectSql =
            "SELECT u.UserId, u.Username, u.PasswordHash, u.FullName, u.Email, u.RoleId, " +
            "u.DepartmentId, d.Name AS DepartmentName, u.Status, u.FailedAttempts, u.LastLogin " +
            "FROM Users u LEFT JOIN Departments d ON d.DepartmentId = u.DepartmentId";

        private readonly DbConnectionFactory factory;

        public UserRepository(DbConnectionFactory factory) { this.factory = factory; }

        public User GetById(int id)
        {
            var list = Query(SelectSql + " WHERE u.UserId = @id", c => c.Parameters.AddWithValue("@id", id));
            return list.Count > 0 ? list[0] : null;
        }

        public User GetByUsername(string username)
        {
            const string sql = @"
                SELECT u.UserId, u.Username, u.PasswordHash, u.FullName, u.Email, u.RoleId,
                       u.DepartmentId, d.Name AS DepartmentName, u.Status, u.FailedAttempts, u.LastLogin
                FROM Users u LEFT JOIN Departments d ON d.DepartmentId = u.DepartmentId
                WHERE LOWER(u.Username) = @un OR LOWER(u.Email) = @un
                ORDER BY CASE WHEN LOWER(u.Username) = @un THEN 0 ELSE 1 END, u.UserId LIMIT 1";
            var list = Query(sql, c => c.Parameters.AddWithValue("@un", (username ?? "").Trim().ToLowerInvariant()));
            return list.Count > 0 ? list[0] : null;
        }

        public List<User> GetAll()
        {
            return Query(SelectSql + " ORDER BY u.UserId", null);
        }

        public List<User> Search(string keyword, UserRole? role, UserStatus? status)
        {
            string sql = SelectSql + " WHERE (u.FullName LIKE @k OR u.Username LIKE @k OR u.Email LIKE @k)";
            if (role.HasValue) sql += " AND u.RoleId = @role";
            if (status.HasValue) sql += " AND u.Status = @status";
            sql += " ORDER BY u.UserId";

            return Query(sql, c =>
            {
                c.Parameters.AddWithValue("@k", "%" + keyword + "%");
                if (role.HasValue) c.Parameters.AddWithValue("@role", (int)role.Value);
                if (status.HasValue) c.Parameters.AddWithValue("@status", status.Value.ToString());
            });
        }

        public int Add(User u)
        {
            const string sql =
                "INSERT INTO Users (Username, PasswordHash, FullName, Email, RoleId, DepartmentId, Status) " +
                "VALUES (@un, @pw, @fn, @em, @role, @dept, @st)";
            try
            {
                using (var con = factory.CreateConnection())
                using (var cmd = new MySqlCommand(sql, con))
                {
                    FillParameters(cmd, u);
                    cmd.Parameters.AddWithValue("@pw", u.PasswordHash);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return checked((int)cmd.LastInsertedId);
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) { throw new DuplicateUserException(ex); }
        }

        public bool Update(User u)
        {
            const string sql =
                "UPDATE Users SET Username = @un, FullName = @fn, Email = @em, RoleId = @role, " +
                "DepartmentId = @dept, Status = @st, " +
                "FailedAttempts = CASE WHEN @st = 'Active' THEN 0 ELSE FailedAttempts END " +
                "WHERE UserId = @id";
            try { return Execute(sql, c => { FillParameters(c, u); c.Parameters.AddWithValue("@id", u.UserId); }) > 0; }
            catch (MySqlException ex) when (ex.Number == 1062) { throw new DuplicateUserException(ex); }
        }

        public bool Delete(int id)
        {
            return Execute("DELETE FROM Users WHERE UserId = @id", c => c.Parameters.AddWithValue("@id", id)) > 0;
        }

        public void UpdatePassword(int userId, string passwordHash)
        {
            Execute("UPDATE Users SET PasswordHash = @pw WHERE UserId = @id", c =>
            {
                c.Parameters.AddWithValue("@pw", passwordHash);
                c.Parameters.AddWithValue("@id", userId);
            });
        }

        public void SetStatus(int userId, UserStatus status)
        {
            Execute("UPDATE Users SET Status = @st WHERE UserId = @id", c =>
            {
                c.Parameters.AddWithValue("@st", status.ToString());
                c.Parameters.AddWithValue("@id", userId);
            });
        }

        public void RecordLoginSuccess(int userId)
        {
            Execute("UPDATE Users SET LastLogin = CURRENT_TIMESTAMP, FailedAttempts = 0 WHERE UserId = @id",
                    c => c.Parameters.AddWithValue("@id", userId));
        }

        public int RecordFailedAttempt(int userId)
        {
            const string sql = "UPDATE Users SET FailedAttempts = FailedAttempts + 1 " +
                               "WHERE UserId = @id; SELECT FailedAttempts FROM Users WHERE UserId = @id";
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ---------- helpers ----------

        private static void FillParameters(MySqlCommand cmd, User u)
        {
            cmd.Parameters.AddWithValue("@un", u.Username);
            cmd.Parameters.AddWithValue("@fn", u.FullName);
            cmd.Parameters.AddWithValue("@em", u.Email);
            cmd.Parameters.AddWithValue("@role", (int)u.GetRole());
            cmd.Parameters.AddWithValue("@dept", (object)u.DepartmentId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@st", u.Status.ToString());
        }

        private List<User> Query(string sql, Action<MySqlCommand> addParameters)
        {
            var list = new List<User>();
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                if (addParameters != null) addParameters(cmd);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(Map(r));
                }
            }
            return list;
        }

        private int Execute(string sql, Action<MySqlCommand> addParameters)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                addParameters(cmd);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static User Map(MySqlDataReader r)
        {
            User u = UserFactory.Create((UserRole)(int)r["RoleId"]);
            u.UserId = (int)r["UserId"];
            u.Username = (string)r["Username"];
            u.PasswordHash = (string)r["PasswordHash"];
            u.FullName = (string)r["FullName"];
            u.Email = (string)r["Email"];
            u.DepartmentId = r["DepartmentId"] as int?;
            u.DepartmentName = r["DepartmentName"] as string;
            u.Status = (UserStatus)Enum.Parse(typeof(UserStatus), (string)r["Status"]);
            u.FailedAttempts = (int)r["FailedAttempts"];
            u.LastLogin = r["LastLogin"] as DateTime?;
            return u;
        }
    }
}
