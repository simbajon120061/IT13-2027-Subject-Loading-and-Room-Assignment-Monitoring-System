using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    /// <summary>Creates the right User subclass for a role.</summary>
    public static class UserFactory
    {
        public static User Create(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin: return new Admin();
                case UserRole.Registrar: return new Registrar();
                case UserRole.Faculty: return new Faculty();
                default: throw new ArgumentException("Unknown role: " + role);
            }
        }
    }
}
