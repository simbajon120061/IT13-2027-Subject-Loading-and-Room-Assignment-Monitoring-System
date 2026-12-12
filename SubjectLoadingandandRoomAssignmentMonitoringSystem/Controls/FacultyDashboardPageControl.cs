using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the Dashboard interface.</summary>
    public partial class FacultyDashboardPageControl : FacultyPortalControl
    {
        public FacultyDashboardPageControl() : this(null) { }

        public FacultyDashboardPageControl(Action<string> navigateTo) : base("Dashboard", navigateTo)
        {
            InitializeComponent();
        }
    }
}
