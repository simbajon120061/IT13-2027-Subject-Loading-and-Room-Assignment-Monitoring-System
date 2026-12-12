using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the Schedule Change Request interface.</summary>
    public partial class FacultyScheduleChangePageControl : FacultyPortalControl
    {
        public FacultyScheduleChangePageControl() : this(null) { }

        public FacultyScheduleChangePageControl(Action<string> navigateTo) : base("Schedule Change Request", navigateTo)
        {
            InitializeComponent();
        }
    }
}
