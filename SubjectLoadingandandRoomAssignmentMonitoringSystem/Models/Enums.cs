using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Models
{
    /// <summary>Values match the RoleId column in the Roles table.</summary>
    public enum UserRole { Admin = 1, Registrar = 2, Faculty = 3 }

    public enum UserStatus { Active, Inactive, Locked }
}
