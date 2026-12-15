using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public static class SchedulingHours
    {
        public const int LastMinute = 21 * 60 + 30;
        public const string DefaultDayEnd = "21:30";
        public static TimeSpan End { get { return TimeSpan.FromMinutes(LastMinute); } }
    }
}
