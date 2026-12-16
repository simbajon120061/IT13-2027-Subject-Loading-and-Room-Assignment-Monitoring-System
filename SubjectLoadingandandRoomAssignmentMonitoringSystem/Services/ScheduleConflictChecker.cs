using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public interface IScheduleConflictChecker
    {
        IList<Schedule> FindConflicts(Schedule candidate, IEnumerable<Schedule> existing, int excludedScheduleId = 0);
        void ValidateRoomCapacity(Schedule schedule, IEnumerable<RoomRecord> rooms);
        void ValidateFacultyLoad(FacultyLoad load);
    }

    public sealed class ScheduleConflictChecker : IScheduleConflictChecker
    {
        public IList<Schedule> FindConflicts(Schedule candidate, IEnumerable<Schedule> existing, int excludedScheduleId = 0)
        {
            if (candidate == null) throw new ArgumentNullException("candidate");
            if (existing == null) throw new ArgumentNullException("existing");
            if (string.Equals(candidate.StatusText, "Cancelled", StringComparison.OrdinalIgnoreCase)) return new List<Schedule>();

            return existing.Where(schedule => schedule != null && schedule.ScheduleId != excludedScheduleId &&
                !string.Equals(schedule.StatusText, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
                candidate.Overlaps(schedule) &&
                (SameRoom(candidate, schedule) || SameFaculty(candidate, schedule) || SameSection(candidate, schedule)))
                .ToList();
        }

        public void ValidateRoomCapacity(Schedule schedule, IEnumerable<RoomRecord> rooms)
        {
            if (schedule == null) throw new ArgumentNullException("schedule");
            if (rooms == null) throw new ArgumentNullException("rooms");
            if (schedule.ExpectedEnrollment <= 0) return;

            RoomRecord room = rooms.FirstOrDefault(item =>
                string.Equals(item.Name, schedule.Room, StringComparison.OrdinalIgnoreCase));
            if (room == null) throw new InvalidOperationException("The selected room does not exist in the room inventory.");
            if (!room.IsActive) throw new InvalidOperationException("The selected room is inactive.");
            if (room.Capacity > 0 && schedule.ExpectedEnrollment > room.Capacity)
                throw new InvalidOperationException("Expected enrollment (" + schedule.ExpectedEnrollment +
                    ") exceeds room capacity (" + room.Capacity + ").");
        }

        public void ValidateFacultyLoad(FacultyLoad load)
        {
            if (load == null) throw new ArgumentNullException("load");
            if (!load.IsWithinApprovedLimit)
                throw new InvalidOperationException("Faculty load exceeds the maximum and has not been approved for overload.");
        }

        private static bool SameRoom(Schedule left, Schedule right)
        {
            return !string.IsNullOrWhiteSpace(left.Room) &&
                string.Equals(left.Room, right.Room, StringComparison.OrdinalIgnoreCase);
        }

        private static bool SameFaculty(Schedule left, Schedule right)
        {
            return left.FacultyId > 0 && left.FacultyId == right.FacultyId;
        }

        private static bool SameSection(Schedule left, Schedule right)
        {
            return !string.IsNullOrWhiteSpace(left.Section) &&
                string.Equals(left.Section, right.Section, StringComparison.OrdinalIgnoreCase);
        }
    }
}
