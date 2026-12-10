using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public sealed class TimeSlot
    {
        public int TimeSlotId { get; set; }
        public string Days { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public bool IsValid
        {
            get { return StartTime >= TimeSpan.Zero && EndTime > StartTime && DayTokens().Any(); }
        }

        public IEnumerable<string> DayTokens()
        {
            return (Days ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(day => day.Trim().ToUpperInvariant());
        }

        public bool Overlaps(TimeSlot other)
        {
            if (other == null || EndTime <= other.StartTime || StartTime >= other.EndTime)
                return false;
            return DayTokens().Intersect(other.DayTokens(), StringComparer.OrdinalIgnoreCase).Any();
        }
    }
}
