using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Services
{
    public interface IAuthenticationService
    {
        // Invalid credentials return null and a displayable error; infrastructure failures may throw.
        User Authenticate(string username, string password, out string error);
    }
}
