using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectTitle { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }
        public string Section { get; set; }
        public string Days { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Room { get; set; }
        // Filled from the room inventory when schedules are read.
        public string Building { get; set; }
        public int ExpectedEnrollment { get; set; }
        public string Status { get; set; }

        public string DisplayId
        {
            get
            {
                return "CLS-" + ScheduleId.ToString("000");
            }
        }

        public string SubjectText
        {
            get
            {
                return SubjectCode + " - " + SubjectTitle;
            }
        }

        public string TimeText
        {
            get
            {
                return StartTime.ToString(@"hh\:mm") + " - " + EndTime.ToString(@"hh\:mm");
            }
        }

        public string RoomText
        {
            get
            {
                return string.IsNullOrWhiteSpace(Building) ? Room : Building + " · " + Room;
            }
        }

        public string StatusText
        {
            get
            {
                return string.IsNullOrEmpty(Status) ? "Draft" : Status;
            }
        }

        public IEnumerable<string> DayTokens()
        {
            return TimeSlot.NormalizeDays(Days);
        }

        public bool Overlaps(Schedule other)
        {
            if (other == null || EndTime <= other.StartTime || StartTime >= other.EndTime)
                return false;
            if (AcademicTermId.HasValue && other.AcademicTermId.HasValue && AcademicTermId != other.AcademicTermId)
                return false;
            return DayTokens().Intersect(other.DayTokens(), StringComparer.OrdinalIgnoreCase).Any();
        }

        public TimeSlot GetTimeSlot()
        {
            return new TimeSlot
            {
                Days = Days,
                StartTime = StartTime,
                EndTime = EndTime
            };
        }

        public int? AcademicTermId { get; set; }
        public int? SubjectOfferingId { get; set; }

        public string LoadKey
        {
            get
            {
                return SubjectId + ":" + (Section ?? "").Trim().ToUpperInvariant();
            }
        }
    }

    public sealed class RoomRecord
    {
        public int RoomId { get; set; }
        public string Name { get; set; }
        public string Building { get; set; }
        public int Capacity { get; set; }
        public string RoomType { get; set; }
        public bool IsActive { get; set; }

        public string DisplayName
        {
            get
            {
                return string.IsNullOrWhiteSpace(Building) ? Name : Building + " · " + Name;
            }
        }
    }

    public sealed class ScheduleChangeRequest
    {
        public int RequestId { get; set; }
        public int ScheduleId { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; }
        public string SubjectCode { get; set; }
        public string Section { get; set; }
        public string ChangeType { get; set; }
        public string CurrentAssignment { get; set; }
        public string ProposedAssignment { get; set; }
        public string ProposedDays { get; set; }
        public TimeSpan ProposedStartTime { get; set; }
        public TimeSpan ProposedEndTime { get; set; }
        public string ProposedRoom { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
