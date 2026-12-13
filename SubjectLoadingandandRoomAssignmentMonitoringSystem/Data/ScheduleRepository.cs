using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Data
{
    public class ScheduleRepository
    {
        private readonly DbConnectionFactory factory;

        public ScheduleRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            new SubjectRepository(factory);
            EnsureTable();
            // Searches join the room inventory to expose its building details.
            new RoomRepository(factory);
        }

        public bool IsOverloadApproved(int facultyId)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT OverloadApproved FROM dbo.FacultyLoadLimits WHERE FacultyId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                connection.Open();
                object value = command.ExecuteScalar();
                return value != null && value != DBNull.Value && Convert.ToBoolean(value);
            }
        }

        public void SetOverloadApproval(int facultyId, bool approved)
        {
            if (facultyId <= 0) throw new ArgumentOutOfRangeException("facultyId");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.FacultyLoadLimits WHERE FacultyId = @id)
                UPDATE dbo.FacultyLoadLimits SET OverloadApproved = @approved WHERE FacultyId = @id
                ELSE INSERT INTO dbo.FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved)
                VALUES (@id, 24, @approved)", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                command.Parameters.AddWithValue("@approved", approved);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Schedule> Search(string keyword, int? facultyId, string selection, string room, string status)
        {
            const string sql = @"
                SELECT s.ScheduleId, s.SubjectId, sub.Code AS SubjectCode, sub.Title AS SubjectTitle,
                       s.FacultyId, u.FullName AS FacultyName, s.Section, s.Days,
                       s.StartTime, s.EndTime, s.Room, ISNULL(r.Building, '') AS Building, s.ExpectedEnrollment, s.Status
                FROM Schedules s
                INNER JOIN Subjects sub ON sub.SubjectId = s.SubjectId
                INNER JOIN Users u ON u.UserId = s.FacultyId
                LEFT JOIN Rooms r ON r.Name = s.Room
                WHERE (@keyword = '' OR sub.Code LIKE @likeKeyword OR sub.Title LIKE @likeKeyword
                       OR s.Section LIKE @likeKeyword OR u.FullName LIKE @likeKeyword)
                  AND (@facultyId = 0 OR s.FacultyId = @facultyId)
                  AND (@selection = '' OR s.Section = @selection)
                  AND (@room = '' OR s.Room = @room)
                  AND (@status = '' OR s.Status = @status)
                ORDER BY sub.Code, s.Section, s.StartTime";

            var list = new List<Schedule>();
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@keyword", keyword ?? "");
                cmd.Parameters.AddWithValue("@likeKeyword", "%" + (keyword ?? "") + "%");
                cmd.Parameters.AddWithValue("@facultyId", facultyId ?? 0);
                cmd.Parameters.AddWithValue("@selection", selection ?? "");
                cmd.Parameters.AddWithValue("@room", room ?? "");
                cmd.Parameters.AddWithValue("@status", status ?? "");
                con.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read()) list.Add(Map(reader));
            }
            return list;
        }

        public List<Schedule> GetAll()
        {
            return Search("", null, "", "", "");
        }

        public List<Schedule> FindConflicts(Schedule candidate, int excludedId = 0)
        {
            Dictionary<string, string> savedSettings = new SystemSettingsStore(factory).GetAll();
            bool blockRoom = ReadBooleanSetting(savedSettings, "BlockRoomConflicts", true);
            bool blockFaculty = ReadBooleanSetting(savedSettings, "BlockFacultyConflicts", true);
            bool blockSection = ReadBooleanSetting(savedSettings, "BlockSectionConflicts", true);
            var checker = new ScheduleConflictChecker();
            return checker.FindConflicts(candidate, GetAll(), excludedId).Where(existing =>
                candidate.Overlaps(existing) &&
                ((blockRoom && string.Equals(candidate.Room, existing.Room, StringComparison.OrdinalIgnoreCase)) ||
                 (blockFaculty && candidate.FacultyId == existing.FacultyId) ||
                 (blockSection && string.Equals(candidate.Section, existing.Section, StringComparison.OrdinalIgnoreCase))))
                .ToList();
        }

        private static bool ReadBooleanSetting(Dictionary<string, string> settings, string key, bool defaultValue)
        {
            string value;
            bool result;
            return settings.TryGetValue(key, out value) && bool.TryParse(value, out result) ? result : defaultValue;
        }

        public int Add(Schedule schedule)
        {
            if (schedule == null) throw new ArgumentNullException("schedule");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"SELECT COUNT(1) FROM dbo.Subjects
                WHERE SubjectId = @subjectId AND Status = 'Active' AND ActiveThisTerm = 1", connection))
            {
                command.Parameters.AddWithValue("@subjectId", schedule.SubjectId);
                connection.Open();
                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                    throw new InvalidOperationException("The selected subject is no longer active for this term. Refresh Subjects and try again.");
            }
            RoomRepository rooms = new RoomRepository(factory);
            rooms.EnsureRoom(schedule.Room);
            new ScheduleConflictChecker().ValidateRoomCapacity(schedule, rooms.GetAll());
            ValidateFacultyLoad(schedule);
            List<Schedule> conflicts = FindConflicts(schedule);
            schedule.Status = conflicts.Count == 0 ? "Draft" : "Conflict";
            const string sql = @"INSERT INTO Schedules
                (SubjectId, FacultyId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
                OUTPUT INSERTED.ScheduleId
                VALUES (@subject, @faculty, @section, @days, @start, @end, @room, @enrollment, @status)";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, schedule);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void SetStatus(int scheduleId, string status)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE Schedules SET Status = @status WHERE ScheduleId = @id", con))
            {
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", scheduleId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateAssignment(int scheduleId, string days, TimeSpan startTime, TimeSpan endTime, string room)
        {
            Schedule candidate = GetAll().FirstOrDefault(schedule => schedule.ScheduleId == scheduleId);
            if (candidate == null) throw new InvalidOperationException("The class no longer exists.");
            if (string.IsNullOrWhiteSpace(days) || startTime < TimeSpan.Zero || endTime <= startTime ||
                string.IsNullOrWhiteSpace(room))
                throw new ArgumentException("A valid day, time range, and room are required.");
            candidate.Days = days;
            candidate.StartTime = startTime;
            candidate.EndTime = endTime;
            candidate.Room = room;
            List<Schedule> conflicts = FindConflicts(candidate, scheduleId);
            if (conflicts.Count > 0)
                throw new InvalidOperationException("This assignment conflicts with another class under the current Admin conflict settings.");
            new RoomRepository(factory).EnsureRoom(room);
            const string status = "Draft";
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"UPDATE dbo.Schedules SET Days = @days, StartTime = @start,
                EndTime = @end, Room = @room, Status = @status WHERE ScheduleId = @id", connection))
            {
                command.Parameters.AddWithValue("@days", days);
                command.Parameters.AddWithValue("@start", startTime);
                command.Parameters.AddWithValue("@end", endTime);
                command.Parameters.AddWithValue("@room", room);
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", scheduleId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("The class was removed before the change could be saved.");
            }
        }

        public int RecheckConflicts()
        {
            List<Schedule> schedules = GetAll();
            int conflicts = 0;
            foreach (Schedule schedule in schedules)
            {
                bool hasConflict = FindConflicts(schedule, schedule.ScheduleId).Count > 0;
                string status = hasConflict ? "Conflict" :
                    (schedule.StatusText == "Published" ? "Published" : "Draft");
                if (hasConflict) conflicts++;
                SetStatus(schedule.ScheduleId, status);
            }
            return conflicts;
        }

        public void Delete(int scheduleId)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Schedules WHERE ScheduleId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", scheduleId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            const string sql = @"IF OBJECT_ID('dbo.Schedules', 'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Schedules
                    (
                        ScheduleId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        SubjectId INT NOT NULL,
                        FacultyId INT NOT NULL,
                        Section NVARCHAR(50) NOT NULL,
                        Days NVARCHAR(100) NOT NULL,
                        StartTime TIME NOT NULL,
                        EndTime TIME NOT NULL,
                        Room NVARCHAR(50) NOT NULL,
                        ExpectedEnrollment INT NOT NULL DEFAULT 0,
                        Status NVARCHAR(20) NOT NULL DEFAULT 'Draft'
                    )
                END
                IF COL_LENGTH('dbo.Schedules', 'ExpectedEnrollment') IS NULL
                    ALTER TABLE dbo.Schedules ADD ExpectedEnrollment INT NOT NULL CONSTRAINT DF_Schedules_ExpectedEnrollment DEFAULT 0;
                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Schedules_Subjects')
                    ALTER TABLE dbo.Schedules ADD CONSTRAINT FK_Schedules_Subjects FOREIGN KEY (SubjectId) REFERENCES dbo.Subjects(SubjectId);
                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Schedules_Faculty')
                    ALTER TABLE dbo.Schedules ADD CONSTRAINT FK_Schedules_Faculty FOREIGN KEY (FacultyId) REFERENCES dbo.Users(UserId);";
            using (var con = factory.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static void AddParameters(SqlCommand cmd, Schedule schedule)
        {
            cmd.Parameters.AddWithValue("@subject", schedule.SubjectId);
            cmd.Parameters.AddWithValue("@faculty", schedule.FacultyId);
            cmd.Parameters.AddWithValue("@section", schedule.Section);
            cmd.Parameters.AddWithValue("@days", schedule.Days);
            cmd.Parameters.AddWithValue("@start", schedule.StartTime);
            cmd.Parameters.AddWithValue("@end", schedule.EndTime);
            cmd.Parameters.AddWithValue("@room", schedule.Room);
            cmd.Parameters.AddWithValue("@enrollment", schedule.ExpectedEnrollment);
            cmd.Parameters.AddWithValue("@status", schedule.Status);
        }

        private static Schedule Map(SqlDataReader reader)
        {
            return new Schedule
            {
                ScheduleId = (int)reader["ScheduleId"],
                SubjectId = (int)reader["SubjectId"],
                SubjectCode = Convert.ToString(reader["SubjectCode"]),
                SubjectTitle = Convert.ToString(reader["SubjectTitle"]),
                FacultyId = (int)reader["FacultyId"],
                FacultyName = Convert.ToString(reader["FacultyName"]),
                Section = Convert.ToString(reader["Section"]),
                Days = Convert.ToString(reader["Days"]),
                StartTime = (TimeSpan)reader["StartTime"],
                EndTime = (TimeSpan)reader["EndTime"],
                Room = Convert.ToString(reader["Room"]),
                Building = Convert.ToString(reader["Building"]),
                ExpectedEnrollment = Convert.ToInt32(reader["ExpectedEnrollment"]),
                Status = Convert.ToString(reader["Status"])
            };
        }

        private void ValidateFacultyLoad(Schedule schedule)
        {
            List<Subject> subjects = new SubjectRepository(factory).Search("", "", "", "");
            Dictionary<int, int> units = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            int currentUnits = GetAll().Where(item => item.FacultyId == schedule.FacultyId)
                .Sum(item => units.ContainsKey(item.SubjectId) ? units[item.SubjectId] : 0);
            int addedUnits = units.ContainsKey(schedule.SubjectId) ? units[schedule.SubjectId] : 0;
            int defaultMax;
            if (!int.TryParse(new SystemSettingsStore(factory).Get("FullTimeMaxUnits", "24"), out defaultMax)) defaultMax = 24;
            FacultyLoadRepository repository = new FacultyLoadRepository(factory);
            FacultyLoad load = new FacultyLoad
            {
                FacultyId = schedule.FacultyId,
                AssignedUnits = currentUnits + addedUnits,
                MaximumUnits = repository.GetMaxUnits(schedule.FacultyId, defaultMax),
                OverloadApproved = repository.IsOverloadApproved(schedule.FacultyId)
            };
            new ScheduleConflictChecker().ValidateFacultyLoad(load);
        }
    }

    public sealed class RoomRepository
    {
        private readonly DbConnectionFactory factory;

        public RoomRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            EnsureTable();
        }

        public List<RoomRecord> GetAll()
        {
            var rooms = new List<RoomRecord>();
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT RoomId, Name, Building, Capacity, RoomType, IsActive FROM dbo.Rooms ORDER BY Building, Name", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(new RoomRecord
                        {
                            RoomId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Building = reader.GetString(2),
                            Capacity = reader.GetInt32(3),
                            RoomType = reader.GetString(4),
                            IsActive = reader.GetBoolean(5)
                        });
                    }
                }
            }
            return rooms;
        }

        public int Add(RoomRecord room)
        {
            Validate(room);
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"INSERT INTO dbo.Rooms (Name, Building, Capacity, RoomType, IsActive)
                OUTPUT INSERTED.RoomId VALUES (@name, @building, @capacity, @type, @active)", connection))
            {
                AddParameters(command, room);
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public bool Update(RoomRecord room)
        {
            Validate(room);
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string oldName;
                        using (var find = new SqlCommand("SELECT Name FROM dbo.Rooms WHERE RoomId = @id", connection, transaction))
                        {
                            find.Parameters.AddWithValue("@id", room.RoomId);
                            oldName = Convert.ToString(find.ExecuteScalar());
                        }
                        if (string.IsNullOrEmpty(oldName))
                        {
                            transaction.Commit();
                            return false;
                        }
                        using (var update = new SqlCommand(@"UPDATE dbo.Rooms SET Name = @name, Building = @building, Capacity = @capacity,
                            RoomType = @type, IsActive = @active WHERE RoomId = @id", connection, transaction))
                        {
                            AddParameters(update, room);
                            update.Parameters.AddWithValue("@id", room.RoomId);
                            update.ExecuteNonQuery();
                        }
                        if (!string.Equals(oldName, room.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            using (var updateSchedules = new SqlCommand("UPDATE dbo.Schedules SET Room = @name WHERE Room = @oldName", connection, transaction))
                            {
                                updateSchedules.Parameters.AddWithValue("@name", room.Name);
                                updateSchedules.Parameters.AddWithValue("@oldName", oldName);
                                updateSchedules.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Delete(int roomId)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.Schedules s INNER JOIN dbo.Rooms r ON r.Name = s.Room WHERE r.RoomId = @id)
                THROW 51000, 'This room is assigned to a scheduled class. Mark it inactive instead.', 1;
                DELETE FROM dbo.Rooms WHERE RoomId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", roomId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void EnsureRoom(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF NOT EXISTS (SELECT 1 FROM dbo.Rooms WHERE Name = @name)
                INSERT INTO dbo.Rooms (Name, Building, Capacity, RoomType, IsActive) VALUES (@name, '', 0, 'General', 1)", connection))
            {
                command.Parameters.AddWithValue("@name", name.Trim());
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            using (var connection = factory.CreateConnection())
            {
                connection.Open();

                // Create table if it doesn't exist
                const string createTableSql = @"IF OBJECT_ID('dbo.Rooms', 'U') IS NULL
                    CREATE TABLE dbo.Rooms
                    (
                        RoomId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        Name NVARCHAR(50) NOT NULL UNIQUE,
                        Building NVARCHAR(100) NOT NULL DEFAULT '',
                        Capacity INT NOT NULL DEFAULT 0,
                        RoomType NVARCHAR(50) NOT NULL DEFAULT 'General',
                        IsActive BIT NOT NULL DEFAULT 1
                    );";

                using (var command = new SqlCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Add Building column if it doesn't exist
                const string addColumnSql = @"IF COL_LENGTH('dbo.Rooms', 'Building') IS NULL
                    ALTER TABLE dbo.Rooms ADD Building NVARCHAR(100) NOT NULL DEFAULT '';";

                using (var command = new SqlCommand(addColumnSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Insert from Schedules table if it exists and Building column now exists
                const string insertDataSql = @"IF OBJECT_ID('dbo.Schedules', 'U') IS NOT NULL
                    AND COL_LENGTH('dbo.Rooms', 'Building') IS NOT NULL
                    INSERT INTO dbo.Rooms (Name, Building, Capacity, RoomType, IsActive)
                    SELECT DISTINCT LTRIM(RTRIM(s.Room)), '', 0, 'General', 1
                    FROM dbo.Schedules s
                    WHERE NULLIF(LTRIM(RTRIM(s.Room)), '') IS NOT NULL
                      AND NOT EXISTS (SELECT 1 FROM dbo.Rooms r WHERE r.Name = LTRIM(RTRIM(s.Room)));";

                using (var command = new SqlCommand(insertDataSql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void Validate(RoomRecord room)
        {
            if (room == null) throw new ArgumentNullException("room");
            if (string.IsNullOrWhiteSpace(room.Name)) throw new ArgumentException("Room name is required.");
            if (room.Name.Trim().Length > 50) throw new ArgumentException("Room name must be 50 characters or fewer.");
            if ((room.Building ?? "").Trim().Length > 100) throw new ArgumentException("Building must be 100 characters or fewer.");
            if (room.Capacity < 0) throw new ArgumentException("Room capacity cannot be negative.");
            if (string.IsNullOrWhiteSpace(room.RoomType)) throw new ArgumentException("Room type is required.");
        }

        private static void AddParameters(SqlCommand command, RoomRecord room)
        {
            command.Parameters.AddWithValue("@name", room.Name.Trim());
            command.Parameters.AddWithValue("@building", (room.Building ?? "").Trim());
            command.Parameters.AddWithValue("@capacity", room.Capacity);
            command.Parameters.AddWithValue("@type", room.RoomType.Trim());
            command.Parameters.AddWithValue("@active", room.IsActive);
        }
    }

    public sealed class ScheduleChangeRequestRepository
    {
        private readonly DbConnectionFactory factory;

        public ScheduleChangeRequestRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF OBJECT_ID('dbo.ScheduleChangeRequests', 'U') IS NULL
                CREATE TABLE dbo.ScheduleChangeRequests
                (
                    RequestId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    ScheduleId INT NOT NULL,
                    FacultyId INT NOT NULL,
                    ChangeType NVARCHAR(40) NOT NULL,
                    ProposedDays NVARCHAR(100) NOT NULL,
                    ProposedStartTime TIME NOT NULL,
                    ProposedEndTime TIME NOT NULL,
                    ProposedRoom NVARCHAR(50) NOT NULL,
                    Reason NVARCHAR(1000) NOT NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
                    SubmittedAt DATETIME NOT NULL DEFAULT GETDATE(),
                    ReviewedAt DATETIME NULL
                )", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public int Create(ScheduleChangeRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");
            if (request.ScheduleId <= 0 || request.FacultyId <= 0) throw new ArgumentException("A valid class and faculty are required.");
            if (string.IsNullOrWhiteSpace(request.ChangeType) || string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException("Request type and reason are required.");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"INSERT INTO dbo.ScheduleChangeRequests
                (ScheduleId, FacultyId, ChangeType, ProposedDays, ProposedStartTime, ProposedEndTime, ProposedRoom, Reason)
                OUTPUT INSERTED.RequestId VALUES (@schedule, @faculty, @type, @days, @start, @end, @room, @reason)", connection))
            {
                command.Parameters.AddWithValue("@schedule", request.ScheduleId);
                command.Parameters.AddWithValue("@faculty", request.FacultyId);
                command.Parameters.AddWithValue("@type", request.ChangeType);
                command.Parameters.AddWithValue("@days", request.ProposedDays);
                command.Parameters.AddWithValue("@start", request.ProposedStartTime);
                command.Parameters.AddWithValue("@end", request.ProposedEndTime);
                command.Parameters.AddWithValue("@room", request.ProposedRoom ?? "");
                command.Parameters.AddWithValue("@reason", request.Reason.Trim());
                connection.Open();
                return (int)command.ExecuteScalar();
            }
        }

        public List<ScheduleChangeRequest> GetForFaculty(int facultyId)
        {
            return Query("WHERE r.FacultyId = @faculty", facultyId);
        }

        public List<ScheduleChangeRequest> GetAll()
        {
            return Query("", null);
        }

        public int GetReviewedTodayCount()
        {
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"SELECT COUNT(1) FROM dbo.ScheduleChangeRequests
                WHERE ReviewedAt >= CONVERT(date, GETDATE())
                  AND ReviewedAt < DATEADD(day, 1, CONVERT(date, GETDATE()))
                  AND Status IN ('Approved', 'Rejected')", connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void SetStatus(int requestId, string status)
        {
            if (status != "Approved" && status != "Rejected") throw new ArgumentException("Invalid request status.");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("UPDATE dbo.ScheduleChangeRequests SET Status = @status, ReviewedAt = GETDATE() WHERE RequestId = @id AND Status = 'Pending'", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", requestId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("This request has already been reviewed.");
            }
        }

        private List<ScheduleChangeRequest> Query(string filter, int? facultyId)
        {
            string select = @"SELECT r.RequestId, r.ScheduleId, r.FacultyId, u.FullName AS FacultyName,
                sub.Code AS SubjectCode, s.Section, r.ChangeType, s.Days AS CurrentDays,
                s.StartTime AS CurrentStart, s.EndTime AS CurrentEnd, s.Room AS CurrentRoom,
                r.ProposedDays, r.ProposedStartTime, r.ProposedEndTime, r.ProposedRoom, r.Reason,
                r.Status, r.SubmittedAt
                FROM dbo.ScheduleChangeRequests r
                INNER JOIN dbo.Users u ON u.UserId = r.FacultyId
                INNER JOIN dbo.Schedules s ON s.ScheduleId = r.ScheduleId
                INNER JOIN dbo.Subjects sub ON sub.SubjectId = s.SubjectId " + filter + " ORDER BY r.SubmittedAt DESC";
            var requests = new List<ScheduleChangeRequest>();
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(select, connection))
            {
                if (facultyId.HasValue) command.Parameters.AddWithValue("@faculty", facultyId.Value);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string current = Convert.ToString(reader["CurrentDays"]) + " " +
                            ((TimeSpan)reader["CurrentStart"]).ToString(@"hh\:mm") + "-" +
                            ((TimeSpan)reader["CurrentEnd"]).ToString(@"hh\:mm") + " / " + Convert.ToString(reader["CurrentRoom"]);
                        string proposed = Convert.ToString(reader["ProposedDays"]) + " " +
                            ((TimeSpan)reader["ProposedStartTime"]).ToString(@"hh\:mm") + "-" +
                            ((TimeSpan)reader["ProposedEndTime"]).ToString(@"hh\:mm") + " / " + Convert.ToString(reader["ProposedRoom"]);
                        requests.Add(new ScheduleChangeRequest
                        {
                            RequestId = reader.GetInt32(0), ScheduleId = reader.GetInt32(1), FacultyId = reader.GetInt32(2),
                            FacultyName = reader.GetString(3), SubjectCode = reader.GetString(4), Section = reader.GetString(5),
                            ChangeType = reader.GetString(6), CurrentAssignment = current, ProposedAssignment = proposed,
                            ProposedDays = reader.GetString(11), ProposedStartTime = (TimeSpan)reader["ProposedStartTime"],
                            ProposedEndTime = (TimeSpan)reader["ProposedEndTime"], ProposedRoom = reader.GetString(14),
                            Reason = reader.GetString(15), Status = reader.GetString(16), SubmittedAt = reader.GetDateTime(17)
                        });
                    }
                }
            }
            return requests;
        }
    }

    public sealed class FacultyLoadRepository
    {
        private readonly DbConnectionFactory factory;

        public FacultyLoadRepository(DbConnectionFactory factory)
        {
            this.factory = factory;
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF OBJECT_ID('dbo.FacultyLoadLimits', 'U') IS NULL
                CREATE TABLE dbo.FacultyLoadLimits
                (
                    FacultyId INT NOT NULL PRIMARY KEY,
                    MaxUnits INT NOT NULL,
                    OverloadApproved BIT NOT NULL DEFAULT 0,
                    OverloadStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_FacultyLoadLimits_OverloadStatus DEFAULT 'Pending',
                    CONSTRAINT FK_FacultyLoadLimits_Users FOREIGN KEY (FacultyId) REFERENCES dbo.Users(UserId)
                )
                IF COL_LENGTH('dbo.FacultyLoadLimits', 'OverloadApproved') IS NULL
                    ALTER TABLE dbo.FacultyLoadLimits ADD OverloadApproved BIT NOT NULL CONSTRAINT DF_FacultyLoadLimits_OverloadApproved DEFAULT 0;
                IF COL_LENGTH('dbo.FacultyLoadLimits', 'OverloadStatus') IS NULL
                    ALTER TABLE dbo.FacultyLoadLimits ADD OverloadStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_FacultyLoadLimits_OverloadStatus DEFAULT 'Pending';
                -- Execute separately so SQL Server compiles this after the migration has added the column.
                EXEC sys.sp_executesql N'UPDATE dbo.FacultyLoadLimits
                    SET OverloadStatus = ''Approved''
                    WHERE OverloadApproved = 1 AND OverloadStatus <> ''Approved''';", connection))
            {
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public bool IsOverloadApproved(int facultyId)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT OverloadApproved FROM dbo.FacultyLoadLimits WHERE FacultyId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                connection.Open();
                object value = command.ExecuteScalar();
                return value != null && value != DBNull.Value && Convert.ToBoolean(value);
            }
        }

        public string GetOverloadStatus(int facultyId)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT OverloadStatus, OverloadApproved FROM dbo.FacultyLoadLimits WHERE FacultyId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return "Pending";
                    if (!reader.IsDBNull(1) && reader.GetBoolean(1)) return "Approved";
                    return reader.IsDBNull(0) ? "Pending" : reader.GetString(0);
                }
            }
        }

        public void SetOverloadStatus(int facultyId, string status)
        {
            if (facultyId <= 0) throw new ArgumentOutOfRangeException("facultyId");
            if (status != "Approved" && status != "Rejected") throw new ArgumentException("Invalid overload status.");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.FacultyLoadLimits WHERE FacultyId = @id)
                UPDATE dbo.FacultyLoadLimits SET OverloadApproved = @approved, OverloadStatus = @status WHERE FacultyId = @id
                ELSE INSERT INTO dbo.FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
                VALUES (@id, 24, @approved, @status)", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                command.Parameters.AddWithValue("@approved", status == "Approved");
                command.Parameters.AddWithValue("@status", status);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void SetOverloadApproval(int facultyId, bool approved)
        {
            if (facultyId <= 0) throw new ArgumentOutOfRangeException("facultyId");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.FacultyLoadLimits WHERE FacultyId = @id)
                UPDATE dbo.FacultyLoadLimits SET OverloadApproved = @approved,
                    OverloadStatus = CASE WHEN @approved = 1 THEN 'Approved' ELSE 'Pending' END WHERE FacultyId = @id
                ELSE INSERT INTO dbo.FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
                VALUES (@id, 24, @approved, CASE WHEN @approved = 1 THEN 'Approved' ELSE 'Pending' END)", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                command.Parameters.AddWithValue("@approved", approved);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public int GetMaxUnits(int facultyId, int defaultValue)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT MaxUnits FROM dbo.FacultyLoadLimits WHERE FacultyId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                connection.Open();
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? defaultValue : Convert.ToInt32(value);
            }
        }

        public Dictionary<int, int> GetAllMaxUnits()
        {
            var limits = new Dictionary<int, int>();
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand("SELECT FacultyId, MaxUnits FROM dbo.FacultyLoadLimits", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) limits[reader.GetInt32(0)] = reader.GetInt32(1);
            }
            return limits;
        }

        public void SetMaxUnits(int facultyId, int maxUnits)
        {
            if (facultyId <= 0) throw new ArgumentOutOfRangeException("facultyId");
            if (maxUnits <= 0) throw new ArgumentOutOfRangeException("maxUnits");
            using (var connection = factory.CreateConnection())
            using (var command = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.FacultyLoadLimits WHERE FacultyId = @id)
                UPDATE dbo.FacultyLoadLimits SET MaxUnits = @units WHERE FacultyId = @id
                ELSE INSERT INTO dbo.FacultyLoadLimits (FacultyId, MaxUnits) VALUES (@id, @units)", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                command.Parameters.AddWithValue("@units", maxUnits);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
