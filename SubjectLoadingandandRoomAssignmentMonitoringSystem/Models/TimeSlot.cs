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
            return (Days ?? "").Split(new[] { ',', ';', ' ', '/', '|', '+' }, StringSplitOptions.RemoveEmptyEntries)
                .SelectMany(day => NormalizeDay(day.Trim().ToUpperInvariant())).Distinct();
        }

        private static IEnumerable<string> NormalizeDay(string day)
        {
            switch (day)
            {
                case "M": case "MON": case "MONDAY": yield return "MONDAY"; break;
                case "T": case "TU": case "TUE": case "TUES": case "TUESDAY": yield return "TUESDAY"; break;
                case "W": case "WED": case "WEDNESDAY": yield return "WEDNESDAY"; break;
                case "R": case "TH": case "THU": case "THUR": case "THURS": case "THURSDAY": yield return "THURSDAY"; break;
                case "F": case "FRI": case "FRIDAY": yield return "FRIDAY"; break;
                case "S": case "SAT": case "SATURDAY": yield return "SATURDAY"; break;
                case "SU": case "SUN": case "SUNDAY": yield return "SUNDAY"; break;
                case "MW": yield return "MONDAY"; yield return "WEDNESDAY"; break;
                case "MWF": yield return "MONDAY"; yield return "WEDNESDAY"; yield return "FRIDAY"; break;
                case "TTH": case "TTHU": case "TUETHU": yield return "TUESDAY"; yield return "THURSDAY"; break;
                default: yield return day; break;
            }
        }

        public bool Overlaps(TimeSlot other)
        {
            if (other == null || EndTime <= other.StartTime || StartTime >= other.EndTime)
                return false;
            return DayTokens().Intersect(other.DayTokens(), StringComparer.OrdinalIgnoreCase).Any();
        }
    }
}
