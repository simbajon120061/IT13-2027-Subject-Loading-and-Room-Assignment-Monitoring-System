using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    /// <summary>Holds the signed-in user for the whole application.</summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsLoggedIn { get { return CurrentUser != null; } }

        public static void Clear() { CurrentUser = null; }
    }
}
