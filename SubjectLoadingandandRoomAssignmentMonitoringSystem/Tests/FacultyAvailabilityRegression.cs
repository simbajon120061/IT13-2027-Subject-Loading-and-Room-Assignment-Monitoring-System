using System;
using System.Collections.Generic;
using System.Linq;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;

internal static class FacultyAvailabilityRegression
{
    private static int checks;
    private static Schedule Meeting(int id, string days, double start, double end, int faculty = 0, int subject = 10, string section = "A")
    {
        return new Schedule { ScheduleId = id, AcademicTermId = 1, SubjectId = subject, Section = section,
            Days = days, StartTime = TimeSpan.FromHours(start), EndTime = TimeSpan.FromHours(end), FacultyId = faculty, Status = "Draft" };
    }
    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
        checks++;
        Console.WriteLine("PASS: " + message);
    }
    private static bool Offered(Schedule candidate, params Schedule[] existing)
    {
        return FacultyLoadingService.AvailableClasses(7, existing.Concat(new[] { candidate })).Any(s => s.ScheduleId == candidate.ScheduleId);
    }
    public static int Main()
    {
        try
        {
            var busy = Meeting(1, "Monday,Wednesday", 8, 9, 7, 1);
            Check(!Offered(Meeting(2, "Mon", 8, 9), busy), "Exact occupied time is hidden");
            Check(!Offered(Meeting(2, "Wed", 8.5, 9.5), busy), "Partially overlapping time is hidden");
            Check(!Offered(Meeting(2, "Monday", 7, 10), busy), "Class spanning the occupied time is hidden");
            Check(Offered(Meeting(2, "Mon", 9, 10), busy), "Class starting when another ends remains available");
            Check(Offered(Meeting(2, "Mon", 7, 8), busy), "Class ending when another starts remains available");
            Check(Offered(Meeting(2, "Tuesday", 8, 9), busy), "Same time on another weekday remains available");
            Check(!Offered(Meeting(2, "MWF", 8, 9), busy), "Compact weekday combinations are checked");
            Check(!Offered(Meeting(2, "TTh", 8, 9), Meeting(1, "Thursday", 8, 9, 7, 1)), "Tuesday and Thursday aliases match full names");
            Check(Offered(Meeting(2, "Mon", 8, 9), Meeting(1, "Mon", 8, 9, 8, 1)), "Another faculty member's occupied time does not block this faculty");
            var cancelled = Meeting(1, "Mon", 8, 9, 7, 1);
            cancelled.Status = "Cancelled";
            Check(Offered(Meeting(2, "Mon", 8, 9), cancelled), "Cancelled assignments do not occupy time");
            Check(!Offered(Meeting(2, "Mon", 10, 11, 8), busy), "Classes already assigned to another faculty are omitted");
            var first = Meeting(2, "Tue", 10, 11);
            var second = Meeting(3, "Wed", 8, 9);
            Check(FacultyLoadingService.AvailableClasses(7, new[] { busy, first, second }).Count == 0,
                "A collision in a later meeting hides the whole class");
            second.StartTime = TimeSpan.FromHours(10);
            second.EndTime = TimeSpan.FromHours(11);
            Check(FacultyLoadingService.AvailableClasses(7, new[] { busy, first, second }).Select(s => s.ScheduleId).SequenceEqual(new[] { 2, 3 }),
                "All meeting blocks are retained for a class that fits");
            second.FacultyId = 8;
            Check(FacultyLoadingService.AvailableClasses(7, new[] { busy, first, second }).Count == 0,
                "Partly assigned classes cannot be offered again");
            Check(Offered(Meeting(2, "Mon", 10, 11, 0, 1, "B"), busy), "Same subject in another section at a free time remains available");
            Check(FacultyLoadingService.AvailableClasses(7, new[] { first }, 99).Count == 0, "Subject filter is respected");
            var legacy = Meeting(1, "Mon", 8, 9, 7, 1);
            legacy.AcademicTermId = null;
            Check(!Offered(Meeting(2, "Mon", 8, 9), legacy), "Legacy assignments returned for the active term also occupy time");
            var historical = Meeting(1, "Mon", 8, 9, 7, 1);
            historical.AcademicTermId = 2;
            Check(Offered(Meeting(2, "Mon", 8, 9), historical), "Schedules in a different known term do not cause time collisions");
            var cancelledCandidate = Meeting(2, "Tue", 8, 9);
            cancelledCandidate.Status = "Cancelled";
            Check(!Offered(cancelledCandidate, busy), "Cancelled candidate classes are omitted");
            Check(FacultyLoadingService.AvailableClasses(7, new Schedule[] { busy, null }).Count == 0, "No available classes returns an empty list");
            Console.WriteLine(checks + " faculty availability checks passed.");
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
}
