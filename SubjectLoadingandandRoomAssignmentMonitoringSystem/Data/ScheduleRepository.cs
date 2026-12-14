using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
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
            using (var command = new MySqlCommand("SELECT OverloadApproved FROM FacultyLoadLimits WHERE FacultyId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                connection.Open();
                object value = command.ExecuteScalar();
                return value != null && value != DBNull.Value && Convert.ToBoolean(value);
            }
        }

        public void SetOverloadApproval(int facultyId, bool approved)
        {
            if (facultyId <= 0)
                throw new ArgumentOutOfRangeException("facultyId");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
                VALUES (@id, 24, @approved, CASE WHEN @approved = 1 THEN 'Approved' ELSE 'Pending' END)
                ON DUPLICATE KEY UPDATE OverloadApproved = @approved,
                    OverloadStatus = CASE WHEN @approved = 1 THEN 'Approved' ELSE 'Pending' END", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                command.Parameters.AddWithValue("@approved", approved);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Schedule> Search(string keyword, int? facultyId, string selection, string room, string status, int? academicTermId = null, bool includeCancelled = false)
        {
            const string sql = @"
                SELECT s.ScheduleId, s.SubjectId, sub.Code AS SubjectCode, sub.Title AS SubjectTitle,
                       s.FacultyId, TRIM(CONCAT_WS(' ', u.first_name, NULLIF(u.middle_name, ''), u.last_name)) AS FacultyName, s.Section, s.Days,
                       s.StartTime, s.EndTime, s.Room, IFNULL(r.Building, '') AS Building, s.ExpectedEnrollment, s.Status, s.AcademicTermId, s.SubjectOfferingId
                FROM Schedules s
                INNER JOIN Subjects sub ON sub.SubjectId = s.SubjectId
                LEFT JOIN Users u ON u.UserId = s.FacultyId
                LEFT JOIN Rooms r ON r.Name = s.Room
                WHERE (@keyword = '' OR sub.Code LIKE @likeKeyword OR sub.Title LIKE @likeKeyword
                       OR s.Section LIKE @likeKeyword OR u.first_name LIKE @likeKeyword OR u.middle_name LIKE @likeKeyword OR u.last_name LIKE @likeKeyword)
                  AND (@facultyId = 0 OR s.FacultyId = @facultyId)
                  AND (@selection = '' OR s.Section = @selection)
                  AND (@room = '' OR s.Room = @room)
                  AND (@status = '' OR s.Status = @status)
                  AND (@includeCancelled = 1 OR s.Status <> 'Cancelled')
                  AND (@term = 0 OR s.AcademicTermId IS NULL OR s.AcademicTermId = @term)
                ORDER BY sub.Code, s.Section, s.StartTime";
            var list = new List<Schedule>();
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@keyword", keyword ?? "");
                cmd.Parameters.AddWithValue("@likeKeyword", "%" + (keyword ?? "") + "%");
                cmd.Parameters.AddWithValue("@facultyId", facultyId ?? 0);
                cmd.Parameters.AddWithValue("@selection", selection ?? "");
                cmd.Parameters.AddWithValue("@room", room ?? "");
                cmd.Parameters.AddWithValue("@status", status ?? "");
                cmd.Parameters.AddWithValue("@term", academicTermId ?? CurrentTermId());
                cmd.Parameters.AddWithValue("@includeCancelled", includeCancelled);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        list.Add(Map(reader));
            }

            return list;
        }

        public List<Schedule> GetAll(int? academicTermId = null, bool includeCancelled = false)
        {
            return Search("", null, "", "", "", academicTermId, includeCancelled);
        }

        public List<Schedule> FindConflicts(Schedule candidate, int excludedId = 0)
        {
            return new ScheduleConflictChecker().FindConflicts(candidate, GetAll(candidate.AcademicTermId), excludedId).ToList();
        }

        private static bool ReadBooleanSetting(Dictionary<string, string> settings, string key, bool defaultValue)
        {
            string value;
            bool result;
            return settings.TryGetValue(key, out value) && bool.TryParse(value, out result) ? result : defaultValue;
        }

        public int Add(Schedule schedule)
        {
            if (schedule == null)
                throw new ArgumentNullException("schedule");
            using (var write = new SchedulingWriteLock(factory))
            {
                if (!schedule.AcademicTermId.HasValue)
                    schedule.AcademicTermId = CurrentTermId();
                ValidateForSave(schedule);
                using (var connection = factory.CreateConnection())
                using (var command = new MySqlCommand(@"SELECT COUNT(1) FROM Subjects
                WHERE SubjectId = @subjectId AND Status = 'Active' AND ActiveThisTerm = 1", connection))
                {
                    command.Parameters.AddWithValue("@subjectId", schedule.SubjectId);
                    connection.Open();
                    if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                        throw new InvalidOperationException("The selected subject is no longer active for this term. Refresh Subjects and try again.");
                }

                schedule.Status = "Draft";
                const string sql = @"INSERT INTO Schedules
                (SubjectId, FacultyId, AcademicTermId, SubjectOfferingId, Section, Days, StartTime, EndTime, Room, ExpectedEnrollment, Status)
                VALUES (@subject, @faculty, @term, @offering, @section, @days, @start, @end, @room, @enrollment, @status)";
                using (var con = factory.CreateConnection())
                using (var cmd = new MySqlCommand(sql, con))
                {
                    AddParameters(cmd, schedule);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return checked((int)cmd.LastInsertedId);
                }
            }
        }

        public void SetStatus(int scheduleId, string status)
        {
            using (var write = new SchedulingWriteLock(factory))
            {
                if (status == "Published")
                {
                    Schedule candidate = GetAll().FirstOrDefault(item => item.ScheduleId == scheduleId);
                    if (candidate == null || candidate.FacultyId <= 0 || string.IsNullOrWhiteSpace(candidate.Room))
                        throw new InvalidOperationException("Assign a faculty member and room before publishing this class.");
                    ValidateForSave(candidate, scheduleId);
                }

                using (var con = factory.CreateConnection())
                using (var cmd = new MySqlCommand("UPDATE Schedules SET Status = @status WHERE ScheduleId = @id", con))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", scheduleId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateAssignment(int scheduleId, string days, TimeSpan startTime, TimeSpan endTime, string room)
        {
            using (var write = new SchedulingWriteLock(factory))
            {
                Schedule candidate = GetAll().FirstOrDefault(schedule => schedule.ScheduleId == scheduleId);
                if (candidate == null)
                    throw new InvalidOperationException("The class no longer exists.");
                if (string.IsNullOrWhiteSpace(days) || startTime < TimeSpan.Zero || endTime <= startTime || string.IsNullOrWhiteSpace(room))
                    throw new ArgumentException("A valid day, time range, and room are required.");
                candidate.Days = days;
                candidate.StartTime = startTime;
                candidate.EndTime = endTime;
                candidate.Room = room;
                ValidateForSave(candidate, scheduleId);
                const string status = "Draft";
                using (var connection = factory.CreateConnection())
                using (var command = new MySqlCommand(@"UPDATE Schedules SET Days = @days, StartTime = @start,
                EndTime = @end, Room = @room, Status = @status WHERE ScheduleId = @id", connection))
                {
                    command.Parameters.AddWithValue("@days", days);
                    command.Parameters.AddWithValue("@start", startTime);
                    command.Parameters.AddWithValue("@end", endTime);
                    command.Parameters.AddWithValue("@room", room);
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@id", scheduleId);
                    connection.Open();
                    if (command.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("The class was removed before the change could be saved.");
                }
            }
        }

        private string FindRoomTimeOverlap(int scheduleId, string days, TimeSpan startTime, TimeSpan endTime, string room)
        {
            const string sql = @"
                SELECT sub.Code, s.Section, s.Days, s.StartTime, s.EndTime
                FROM Schedules s
                INNER JOIN Subjects sub ON sub.SubjectId = s.SubjectId
                WHERE s.ScheduleId <> @id AND s.Room = @room
                  AND s.StartTime < @end AND s.EndTime > @start
                  AND (
                    ((FIND_IN_SET('MONDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('MON', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('MONDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('MON', REPLACE(UPPER(@days), ' ', '')) > 0)) OR
                    ((FIND_IN_SET('TUESDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('TUE', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('TUESDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('TUE', REPLACE(UPPER(@days), ' ', '')) > 0)) OR
                    ((FIND_IN_SET('WEDNESDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('WED', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('WEDNESDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('WED', REPLACE(UPPER(@days), ' ', '')) > 0)) OR
                    ((FIND_IN_SET('THURSDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('THU', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('THURSDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('THU', REPLACE(UPPER(@days), ' ', '')) > 0)) OR
                    ((FIND_IN_SET('FRIDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('FRI', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('FRIDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('FRI', REPLACE(UPPER(@days), ' ', '')) > 0)) OR
                    ((FIND_IN_SET('SATURDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('SAT', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('SATURDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('SAT', REPLACE(UPPER(@days), ' ', '')) > 0)) OR
                    ((FIND_IN_SET('SUNDAY', REPLACE(UPPER(s.Days), ' ', '')) > 0 OR FIND_IN_SET('SUN', REPLACE(UPPER(s.Days), ' ', '')) > 0)
                     AND (FIND_IN_SET('SUNDAY', REPLACE(UPPER(@days), ' ', '')) > 0 OR FIND_IN_SET('SUN', REPLACE(UPPER(@days), ' ', '')) > 0))
                  )
                ORDER BY s.StartTime LIMIT 1";
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", scheduleId);
                command.Parameters.AddWithValue("@room", room);
                command.Parameters.AddWithValue("@start", startTime);
                command.Parameters.AddWithValue("@end", endTime);
                command.Parameters.AddWithValue("@days", days ?? "");
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    TimeSpan occupiedStart = (TimeSpan)reader["StartTime"];
                    TimeSpan occupiedEnd = (TimeSpan)reader["EndTime"];
                    return Convert.ToString(reader["Code"]) + " " + Convert.ToString(reader["Section"]) + " " + Convert.ToString(reader["Days"]) + " " + occupiedStart.ToString(@"hh\:mm") + "–" + occupiedEnd.ToString(@"hh\:mm");
                }
            }
        }

        public int RecheckConflicts()
        {
            List<Schedule> schedules = GetAll();
            int conflicts = 0;
            foreach (Schedule schedule in schedules)
            {
                bool hasConflict = FindConflicts(schedule, schedule.ScheduleId).Count > 0;
                string status = hasConflict ? "Conflict" : (schedule.StatusText == "Published" ? "Published" : "Draft");
                if (hasConflict)
                    conflicts++;
                SetStatus(schedule.ScheduleId, status);
            }

            return conflicts;
        }

        public void Delete(int scheduleId)
        {
            using (var con = factory.CreateConnection())
            using (var cmd = new MySqlCommand("DELETE FROM Schedules WHERE ScheduleId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", scheduleId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }

        private static void AddParameters(MySqlCommand cmd, Schedule schedule)
        {
            cmd.Parameters.AddWithValue("@subject", schedule.SubjectId);
            cmd.Parameters.AddWithValue("@faculty", schedule.FacultyId > 0 ? (object)schedule.FacultyId : DBNull.Value);
            cmd.Parameters.AddWithValue("@term", (object)schedule.AcademicTermId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@offering", (object)schedule.SubjectOfferingId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@section", schedule.Section);
            cmd.Parameters.AddWithValue("@days", schedule.Days);
            cmd.Parameters.AddWithValue("@start", schedule.StartTime);
            cmd.Parameters.AddWithValue("@end", schedule.EndTime);
            cmd.Parameters.AddWithValue("@room", string.IsNullOrWhiteSpace(schedule.Room) ? (object)DBNull.Value : schedule.Room);
            cmd.Parameters.AddWithValue("@enrollment", schedule.ExpectedEnrollment);
            cmd.Parameters.AddWithValue("@status", schedule.Status);
        }

        private static Schedule Map(MySqlDataReader reader)
        {
            return new Schedule
            {
                ScheduleId = (int)reader["ScheduleId"],
                SubjectId = (int)reader["SubjectId"],
                SubjectCode = Convert.ToString(reader["SubjectCode"]),
                SubjectTitle = Convert.ToString(reader["SubjectTitle"]),
                FacultyId = reader["FacultyId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FacultyId"]),
                AcademicTermId = reader["AcademicTermId"] == DBNull.Value ? (int? )null : Convert.ToInt32(reader["AcademicTermId"]),
                SubjectOfferingId = reader["SubjectOfferingId"] == DBNull.Value ? (int? )null : Convert.ToInt32(reader["SubjectOfferingId"]),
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

        private void ValidateFacultyLoad(Schedule schedule, int excludedId = 0)
        {
            List<Subject> subjects = new SubjectRepository(factory).Search("", "", "", "");
            Dictionary<int, int> units = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            var assigned = GetAll(schedule.AcademicTermId).Where(item => item.FacultyId == schedule.FacultyId && item.ScheduleId != excludedId).ToList();
            int currentUnits = assigned.GroupBy(item => item.LoadKey).Sum(group => units.ContainsKey(group.First().SubjectId) ? units[group.First().SubjectId] : 0);
            int addedUnits = !assigned.Any(item => item.LoadKey == schedule.LoadKey) && units.ContainsKey(schedule.SubjectId) ? units[schedule.SubjectId] : 0;
            int defaultMax;
            if (!int.TryParse(new SystemSettingsStore(factory).Get("FullTimeMaxUnits", "24"), out defaultMax))
                defaultMax = 24;
            FacultyLoadRepository repository = new FacultyLoadRepository(factory);
            FacultyLoad load = new FacultyLoad
            {
                FacultyId = schedule.FacultyId,
                AssignedUnits = currentUnits + addedUnits,
                MaximumUnits = repository.GetMaxUnits(schedule.FacultyId, defaultMax),
                OverloadApproved = repository.IsOverloadApproved(schedule.FacultyId)
            };
            new ScheduleConflictChecker().ValidateFacultyLoad(load);
            int overloadCap;
            if (!int.TryParse(new SystemSettingsStore(factory).Get("OverloadCapUnits", "6"), out overloadCap))
                overloadCap = 6;
            if (load.AssignedUnits > load.MaximumUnits + Math.Max(0, overloadCap))
                throw new InvalidOperationException("This assignment exceeds the maximum faculty load plus the overload cap.");
        }

        private int CurrentTermId()
        {
            AcademicTerm term = new AcademicTermRepository(factory).GetAll().FirstOrDefault(item => item.IsCurrent);
            return term == null ? -1 : term.AcademicTermId;
        }

        public void AssignFaculty(int scheduleId, int facultyId)
        {
            if (facultyId <= 0)
                throw new ArgumentException("Select an active faculty member.");
            using (var write = new SchedulingWriteLock(factory))
            {
                Schedule candidate = GetAll().FirstOrDefault(item => item.ScheduleId == scheduleId);
                if (candidate == null || !candidate.SubjectOfferingId.HasValue)
                    throw new InvalidOperationException("Choose an existing scheduled subject offering.");
                if (candidate.FacultyId > 0)
                    throw new InvalidOperationException("This offering already has a faculty member. Refresh the list.");
                var blocks = GetAll(candidate.AcademicTermId).Where(item => item.SubjectOfferingId == candidate.SubjectOfferingId && string.Equals(item.Section, candidate.Section, StringComparison.OrdinalIgnoreCase)).ToList();
                if (blocks.Any(item => item.FacultyId > 0))
                    throw new InvalidOperationException("A block of this offering already has a faculty assignment. Refresh the list.");
                foreach (Schedule block in blocks)
                {
                    block.FacultyId = facultyId;
                    ValidateForSave(block, block.ScheduleId);
                }

                using (var transaction = write.Connection.BeginTransaction())
                {
                    foreach (Schedule block in blocks)
                        using (var command = new MySqlCommand("UPDATE Schedules SET FacultyId=@faculty, Status='Draft' WHERE ScheduleId=@id AND FacultyId IS NULL", write.Connection, transaction))
                        {
                            command.Parameters.AddWithValue("@faculty", facultyId);
                            command.Parameters.AddWithValue("@id", block.ScheduleId);
                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The offering changed before it could be assigned. Refresh and try again.");
                        }

                    transaction.Commit();
                }
            }
        }

        internal void ValidateForSave(Schedule schedule, int excludedId = 0, IEnumerable<Schedule> existing = null)
        {
            if (schedule.SubjectId <= 0 || string.IsNullOrWhiteSpace(schedule.Section) || schedule.Section.Length > 50 || !schedule.GetTimeSlot().IsValid || schedule.ExpectedEnrollment < 0)
                throw new ArgumentException("Choose a subject, section, valid class days, and an end time after the start time.");
            if (schedule.AcademicTermId.HasValue && !new AcademicTermRepository(factory).GetAll().Any(term => term.AcademicTermId == schedule.AcademicTermId && term.IsCurrent))
                throw new InvalidOperationException("Select the active academic term before scheduling an offering.");
            var rules = new SystemSettingsStore(factory).GetAll();
            string setting;
            TimeSpan dayStart, dayEnd;
            if (!rules.TryGetValue("DayStart", out setting) || !TimeSpan.TryParse(setting, out dayStart))
                dayStart = TimeSpan.FromHours(8);
            if (!rules.TryGetValue("DayEnd", out setting) || !TimeSpan.TryParse(setting, out dayEnd))
                dayEnd = TimeSpan.FromHours(17);
            if (schedule.StartTime < dayStart || schedule.EndTime > dayEnd)
                throw new InvalidOperationException("Class times must be within the configured campus operating hours.");
            if (!rules.TryGetValue("ClassDays", out setting))
                setting = "Mon-Fri";
            int allowedDays = setting == "Mon-Sun" ? 7 : setting == "Mon-Sat" ? 6 : 5;
            string[] days =
            {
                "MON",
                "TUE",
                "WED",
                "THU",
                "FRI",
                "SAT",
                "SUN"
            };
            if (schedule.DayTokens().Any(day => !days.Take(allowedDays).Contains(day)))
                throw new InvalidOperationException("Class days must be within the configured " + setting + " week.");
            new ScheduleConflictChecker().ValidateRoomCapacity(schedule, new RoomRepository(factory).GetAll());
            Subject subject = new SubjectRepository(factory).Search("", "", "", "Active").FirstOrDefault(item => item.SubjectId == schedule.SubjectId);
            if (subject == null)
                throw new InvalidOperationException("Select an active subject.");
            if (subject.RequiresLab && !string.IsNullOrWhiteSpace(schedule.Room))
            {
                RoomRecord selectedRoom = new RoomRepository(factory).GetAll().First(item => string.Equals(item.Name, schedule.Room, StringComparison.OrdinalIgnoreCase));
                if ((selectedRoom.RoomType ?? "").IndexOf("lab", StringComparison.OrdinalIgnoreCase) < 0)
                    throw new InvalidOperationException("This subject requires a laboratory room.");
            }

            if (schedule.FacultyId > 0)
            {
                User faculty = new UserRepository(factory).GetById(schedule.FacultyId);
                if (faculty == null || faculty.GetRole() != UserRole.Faculty || faculty.Status != UserStatus.Active)
                    throw new InvalidOperationException("Select an active faculty member.");
                ValidateFacultyLoad(schedule, excludedId);
            }

            var conflicts = new ScheduleConflictChecker().FindConflicts(schedule, existing ?? GetAll(schedule.AcademicTermId), excludedId);
            if (conflicts.Count > 0)
                throw new InvalidOperationException("The selected room, faculty, or section overlaps another class. Choose another room or time slot.");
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
            using (var command = new MySqlCommand("SELECT RoomId, Name, Building, Capacity, RoomType, IsActive FROM Rooms ORDER BY Building, Name", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(new RoomRecord { RoomId = reader.GetInt32(0), Name = reader.GetString(1), Building = reader.GetString(2), Capacity = reader.GetInt32(3), RoomType = reader.GetString(4), IsActive = reader.GetBoolean(5) });
                    }
                }
            }

            return rooms;
        }

        public int Add(RoomRecord room)
        {
            Validate(room);
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive)
                VALUES (@name, @building, @capacity, @type, @active)", connection))
            {
                AddParameters(command, room);
                connection.Open();
                command.ExecuteNonQuery();
                return checked((int)command.LastInsertedId);
            }
        }

        public bool Update(RoomRecord room)
        {
            Validate(room);
            using (var connection = factory.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string oldName;
                        using (var find = new MySqlCommand("SELECT Name FROM Rooms WHERE RoomId = @id", connection, transaction))
                        {
                            find.Parameters.AddWithValue("@id", room.RoomId);
                            oldName = Convert.ToString(find.ExecuteScalar());
                        }

                        if (string.IsNullOrEmpty(oldName))
                        {
                            transaction.Commit();
                            return false;
                        }

                        using (var update = new MySqlCommand(@"UPDATE Rooms SET Name = @name, Building = @building, Capacity = @capacity,
                            RoomType = @type, IsActive = @active WHERE RoomId = @id", connection, transaction))
                        {
                            AddParameters(update, room);
                            update.Parameters.AddWithValue("@id", room.RoomId);
                            update.ExecuteNonQuery();
                        }

                        if (!string.Equals(oldName, room.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            using (var updateSchedules = new MySqlCommand("UPDATE Schedules SET Room = @name WHERE Room = @oldName", connection, transaction))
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
            using (var command = new MySqlCommand(@"DELETE FROM Rooms WHERE RoomId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", roomId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void EnsureRoom(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO Rooms (Name, Building, Capacity, RoomType, IsActive) VALUES (@name, '', 0, 'General', 1)
                ON DUPLICATE KEY UPDATE Name = Name", connection))
            {
                command.Parameters.AddWithValue("@name", name.Trim());
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void EnsureTable()
        {
            factory.EnsureSchema();
        }

        private static void Validate(RoomRecord room)
        {
            if (room == null)
                throw new ArgumentNullException("room");
            if (string.IsNullOrWhiteSpace(room.Name))
                throw new ArgumentException("Room name is required.");
            if (room.Name.Trim().Length > 50)
                throw new ArgumentException("Room name must be 50 characters or fewer.");
            if ((room.Building ?? "").Trim().Length > 100)
                throw new ArgumentException("Building must be 100 characters or fewer.");
            if (room.Capacity < 0)
                throw new ArgumentException("Room capacity cannot be negative.");
            if (string.IsNullOrWhiteSpace(room.RoomType))
                throw new ArgumentException("Room type is required.");
        }

        private static void AddParameters(MySqlCommand command, RoomRecord room)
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
            this.factory.EnsureSchema();
        }

        public int Create(ScheduleChangeRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");
            if (request.ScheduleId <= 0 || request.FacultyId <= 0)
                throw new ArgumentException("A valid class and faculty are required.");
            if (string.IsNullOrWhiteSpace(request.ChangeType) || string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException("Request type and reason are required.");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO ScheduleChangeRequests
                (ScheduleId, FacultyId, ChangeType, ProposedDays, ProposedStartTime, ProposedEndTime, ProposedRoom, Reason)
                VALUES (@schedule, @faculty, @type, @days, @start, @end, @room, @reason)", connection))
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
                command.ExecuteNonQuery();
                return checked((int)command.LastInsertedId);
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
            using (var command = new MySqlCommand(@"SELECT COUNT(1) FROM ScheduleChangeRequests
                WHERE ReviewedAt >= CURRENT_DATE()
                  AND ReviewedAt < DATE_ADD(CURRENT_DATE(), INTERVAL 1 DAY)
                  AND Status IN ('Approved', 'Rejected')", connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void SetStatus(int requestId, string status)
        {
            if (status != "Approved" && status != "Rejected")
                throw new ArgumentException("Invalid request status.");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("UPDATE ScheduleChangeRequests SET Status = @status, ReviewedAt = CURRENT_TIMESTAMP WHERE RequestId = @id AND Status = 'Pending'", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", requestId);
                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("This request has already been reviewed.");
            }
        }

        private List<ScheduleChangeRequest> Query(string filter, int? facultyId)
        {
            string select = @"SELECT r.RequestId, r.ScheduleId, r.FacultyId,
                TRIM(CONCAT_WS(' ', u.first_name, NULLIF(u.middle_name, ''), u.last_name)) AS FacultyName,
                sub.Code AS SubjectCode, s.Section, r.ChangeType, s.Days AS CurrentDays,
                s.StartTime AS CurrentStart, s.EndTime AS CurrentEnd, s.Room AS CurrentRoom,
                r.ProposedDays, r.ProposedStartTime, r.ProposedEndTime, r.ProposedRoom, r.Reason,
                r.Status, r.SubmittedAt
                FROM ScheduleChangeRequests r
                INNER JOIN Users u ON u.UserId = r.FacultyId
                INNER JOIN Schedules s ON s.ScheduleId = r.ScheduleId
                INNER JOIN Subjects sub ON sub.SubjectId = s.SubjectId " + filter + " ORDER BY r.SubmittedAt DESC";
            var requests = new List<ScheduleChangeRequest>();
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(select, connection))
            {
                if (facultyId.HasValue)
                    command.Parameters.AddWithValue("@faculty", facultyId.Value);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string current = Convert.ToString(reader["CurrentDays"]) + " " + ((TimeSpan)reader["CurrentStart"]).ToString(@"hh\:mm") + "-" + ((TimeSpan)reader["CurrentEnd"]).ToString(@"hh\:mm") + " / " + Convert.ToString(reader["CurrentRoom"]);
                        string proposed = Convert.ToString(reader["ProposedDays"]) + " " + ((TimeSpan)reader["ProposedStartTime"]).ToString(@"hh\:mm") + "-" + ((TimeSpan)reader["ProposedEndTime"]).ToString(@"hh\:mm") + " / " + Convert.ToString(reader["ProposedRoom"]);
                        requests.Add(new ScheduleChangeRequest { RequestId = reader.GetInt32(0), ScheduleId = reader.GetInt32(1), FacultyId = reader.GetInt32(2), FacultyName = reader.GetString(3), SubjectCode = reader.GetString(4), Section = reader.GetString(5), ChangeType = reader.GetString(6), CurrentAssignment = current, ProposedAssignment = proposed, ProposedDays = reader.GetString(11), ProposedStartTime = (TimeSpan)reader["ProposedStartTime"], ProposedEndTime = (TimeSpan)reader["ProposedEndTime"], ProposedRoom = reader.GetString(14), Reason = reader.GetString(15), Status = reader.GetString(16), SubmittedAt = reader.GetDateTime(17) });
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
            this.factory.EnsureSchema();
        }

        public bool IsOverloadApproved(int facultyId)
        {
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand("SELECT OverloadApproved FROM FacultyLoadLimits WHERE FacultyId = @id", connection))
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
            using (var command = new MySqlCommand("SELECT OverloadStatus, OverloadApproved FROM FacultyLoadLimits WHERE FacultyId = @id", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return "Pending";
                    if (!reader.IsDBNull(1) && reader.GetBoolean(1))
                        return "Approved";
                    return reader.IsDBNull(0) ? "Pending" : reader.GetString(0);
                }
            }
        }

        public void SetOverloadStatus(int facultyId, string status)
        {
            if (facultyId <= 0)
                throw new ArgumentOutOfRangeException("facultyId");
            if (status != "Approved" && status != "Rejected")
                throw new ArgumentException("Invalid overload status.");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
                VALUES (@id, 24, @approved, @status)
                ON DUPLICATE KEY UPDATE OverloadApproved = @approved, OverloadStatus = @status", connection))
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
            if (facultyId <= 0)
                throw new ArgumentOutOfRangeException("facultyId");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits, OverloadApproved, OverloadStatus)
                VALUES (@id, 24, @approved, CASE WHEN @approved = 1 THEN 'Approved' ELSE 'Pending' END)
                ON DUPLICATE KEY UPDATE OverloadApproved = @approved,
                    OverloadStatus = CASE WHEN @approved = 1 THEN 'Approved' ELSE 'Pending' END", connection))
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
            using (var command = new MySqlCommand("SELECT MaxUnits FROM FacultyLoadLimits WHERE FacultyId = @id", connection))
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
            using (var command = new MySqlCommand("SELECT FacultyId, MaxUnits FROM FacultyLoadLimits", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        limits[reader.GetInt32(0)] = reader.GetInt32(1);
            }

            return limits;
        }

        public void SetMaxUnits(int facultyId, int maxUnits)
        {
            if (facultyId <= 0)
                throw new ArgumentOutOfRangeException("facultyId");
            if (maxUnits <= 0)
                throw new ArgumentOutOfRangeException("maxUnits");
            using (var connection = factory.CreateConnection())
            using (var command = new MySqlCommand(@"INSERT INTO FacultyLoadLimits (FacultyId, MaxUnits) VALUES (@id, @units)
                ON DUPLICATE KEY UPDATE MaxUnits = @units", connection))
            {
                command.Parameters.AddWithValue("@id", facultyId);
                command.Parameters.AddWithValue("@units", maxUnits);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
