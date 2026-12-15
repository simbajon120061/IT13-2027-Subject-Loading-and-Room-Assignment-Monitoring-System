using System.Text.RegularExpressions;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public static class AcademicTermNaming
    {
        public static string YearFor(int startYear) { return "SY " + startYear + "-" + (startYear + 1); }

        public static string NextYear(string name, int fallbackYear)
        {
            var match = Regex.Match(ExtractYear(name, fallbackYear), @"\d{4}");
            return YearFor(int.Parse(match.Value) + 1);
        }

        public static string ExtractYear(string name, int fallbackYear)
        {
            var match = Regex.Match(name ?? "", @"(\d{4})\s*[-\u2013]\s*(\d{4})");
            return match.Success ? "SY " + match.Groups[1].Value + "-" + match.Groups[2].Value : YearFor(fallbackYear);
        }
    }
}
