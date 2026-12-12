using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the Notifications interface.</summary>
    public partial class FacultyNotificationsPageControl : FacultyPortalControl
    {
        public FacultyNotificationsPageControl() : this(null) { }

        public FacultyNotificationsPageControl(Action<string> navigateTo) : base("Notifications", navigateTo)
        {
            InitializeComponent();
        }
    }
}
