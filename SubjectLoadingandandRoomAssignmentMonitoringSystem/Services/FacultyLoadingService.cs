using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public static class FacultyLoadingService
    {
        public static List<Schedule> AvailableClasses(int facultyId, IEnumerable<Schedule> currentTermSchedules, int? subjectId = null)
        {
            if (facultyId <= 0) throw new ArgumentOutOfRangeException("facultyId");
            var active = (currentTermSchedules ?? Enumerable.Empty<Schedule>())
                .Where(s => s != null && !string.Equals(s.StatusText, "Cancelled", StringComparison.OrdinalIgnoreCase)).ToList();
            var assigned = active.Where(s => s.FacultyId == facultyId).ToList();
            return active.GroupBy(s => new { s.SubjectId, s.Section })
                .Where(group => (!subjectId.HasValue || group.Key.SubjectId == subjectId.Value)
                    && group.All(s => s.FacultyId == 0)
                    && !group.Any(block => assigned.Any(existing => block.Overlaps(existing))))
                .SelectMany(group => group).ToList();
        }
    }
}
