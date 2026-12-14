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
            get
            {
                return StartTime >= TimeSpan.Zero && EndTime > StartTime && EndTime <= TimeSpan.FromDays(1) && DayTokens().Any() && DayTokens().All(day => ValidDays.Contains(day));
            }
        }

        public IEnumerable<string> DayTokens()
        {
            return NormalizeDays(Days);
        }

        public bool Overlaps(TimeSlot other)
        {
            if (other == null || EndTime <= other.StartTime || StartTime >= other.EndTime)
                return false;
            return DayTokens().Intersect(other.DayTokens(), StringComparer.OrdinalIgnoreCase).Any();
        }

        private static readonly string[] ValidDays =
        {
            "MON",
            "TUE",
            "WED",
            "THU",
            "FRI",
            "SAT",
            "SUN"
        };
        public static IEnumerable<string> NormalizeDays(string days)
        {
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "M",
                    "MON"
                },
                {
                    "MON",
                    "MON"
                },
                {
                    "MONDAY",
                    "MON"
                },
                {
                    "T",
                    "TUE"
                },
                {
                    "TU",
                    "TUE"
                },
                {
                    "TUE",
                    "TUE"
                },
                {
                    "TUES",
                    "TUE"
                },
                {
                    "TUESDAY",
                    "TUE"
                },
                {
                    "W",
                    "WED"
                },
                {
                    "WED",
                    "WED"
                },
                {
                    "WEDNESDAY",
                    "WED"
                },
                {
                    "TH",
                    "THU"
                },
                {
                    "R",
                    "THU"
                },
                {
                    "THU",
                    "THU"
                },
                {
                    "THUR",
                    "THU"
                },
                {
                    "THURS",
                    "THU"
                },
                {
                    "THURSDAY",
                    "THU"
                },
                {
                    "F",
                    "FRI"
                },
                {
                    "FRI",
                    "FRI"
                },
                {
                    "FRIDAY",
                    "FRI"
                },
                {
                    "S",
                    "SAT"
                },
                {
                    "SA",
                    "SAT"
                },
                {
                    "SAT",
                    "SAT"
                },
                {
                    "SATURDAY",
                    "SAT"
                },
                {
                    "SU",
                    "SUN"
                },
                {
                    "SUN",
                    "SUN"
                },
                {
                    "SUNDAY",
                    "SUN"
                }
            };
            var result = new List<string>();
            foreach (string token in (days ?? "").ToUpperInvariant().Split(new[] { ',', ';', ' ', '/', '&' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string value;
                if (names.TryGetValue(token, out value))
                    result.Add(value);
                else if (token == "MWF")
                    result.AddRange(new[] { "MON", "WED", "FRI" });
                else if (token == "MW")
                    result.AddRange(new[] { "MON", "WED" });
                else if (token == "TTH" || token == "TUTH")
                    result.AddRange(new[] { "TUE", "THU" });
                else
                    result.Add(token); // Keep invalid input so IsValid can reject it.
            }

            return result.Distinct(StringComparer.OrdinalIgnoreCase);
        }
    }
}
