using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public sealed class FacultyLoadingService
    {
        public IList<Schedule> AvailableOfferings(int facultyId, IEnumerable<Schedule> schedules, IEnumerable<SubjectOffering> offerings)
        {
            var all = schedules.ToList();
            var activeIds = new HashSet<int>(offerings.Where(item => item.StatusText == "Active").Select(item => item.SubjectOfferingId));
            var assigned = all.Where(item => item.FacultyId == facultyId).ToList();
            return all.Where(item => item.FacultyId == 0 && item.SubjectOfferingId.HasValue && activeIds.Contains(item.SubjectOfferingId.Value)).GroupBy(item => item.SubjectOfferingId + ":" + (item.Section ?? "").ToUpperInvariant()).Where(group => group.All(block => !assigned.Any(existing => block.Overlaps(existing)))).Where(group => !all.Any(item => item.SubjectOfferingId == group.First().SubjectOfferingId && string.Equals(item.Section, group.First().Section, StringComparison.OrdinalIgnoreCase) && item.FacultyId > 0)).Select(group => group.OrderBy(item => item.StartTime).First()).ToList();
        }
    }
}
