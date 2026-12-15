using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    /// <summary>Abstract base class of all accounts (Abstraction + Inheritance).</summary>
    public abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get { return string.Join(" ", new[] { FirstName, MiddleName, LastName }.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part.Trim())); }
            set
            {
                string[] parts = (value ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                FirstName = parts.Length == 0 ? "" : parts[0];
                MiddleName = parts.Length > 2 ? string.Join(" ", parts.Skip(1).Take(parts.Length - 2)) : "";
                LastName = parts.Length > 1 ? parts[parts.Length - 1] : "";
            }
        }
        public string GridName
        {
            get
            {
                string middleInitial = string.IsNullOrWhiteSpace(MiddleName) ? "" : MiddleName.Trim().Substring(0, 1).ToUpperInvariant() + ". ";
                return string.Join(" ", new[] { FirstName, middleInitial + (LastName ?? "") }.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part.Trim()));
            }
        }
        public string Email { get; set; }
        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public UserStatus Status { get; set; } = UserStatus.Active;
        public int FailedAttempts { get; set; }
        public DateTime? LastLogin { get; set; }

        // Read-only values used by the grid
        public string DisplayId { get { return "USR-" + UserId.ToString("000"); } }
        public string RoleName { get { return GetRole().ToString(); } }
        public string LastLoginText { get { return LastLogin.HasValue ? LastLogin.Value.ToString("MMM dd, HH:mm") : "Never"; } }
        public bool IsActive { get { return Status == UserStatus.Active; } }

        // Polymorphism: each role answers these differently
        public abstract UserRole GetRole();
        public abstract string[] GetMenuItems();
    }

    public class Admin : User
    {
        public override UserRole GetRole() { return UserRole.Admin; }
        public override string[] GetMenuItems()
        {
            return new[] { "Dashboard", "User Management", "Subjects", "Faculty Loading",
                           "Rooms", "Schedules", "Reports", "System Settings" };
        }
    }

    public class Registrar : User
    {
        public override UserRole GetRole() { return UserRole.Registrar; }
        public override string[] GetMenuItems()
        {
            return new[]
            {
                "Dashboard", "Subject Management", "Subject Offerings", "Section Management",
                "Faculty Management", "Faculty Loading", "Room Management", "Room Assignment",
                "Schedule Management", "Conflict Monitoring", "Requests & Approvals", "Reports"
            };
        }
    }

    public class Faculty : User
    {
        public override UserRole GetRole() { return UserRole.Faculty; }
        public override string[] GetMenuItems()
        {
            return new[] { "Dashboard", "My Teaching Load", "My Class Schedule", "Room Assignments",
                "Room Availability", "Schedule Change Request", "Overload Request", "Notifications", "My Profile" };
        }
    }
}
