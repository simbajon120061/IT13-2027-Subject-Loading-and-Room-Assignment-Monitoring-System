using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the My Class Schedule interface.</summary>
    public partial class FacultyClassSchedulePageControl : FacultyPortalControl
    {
        public FacultyClassSchedulePageControl() : this(null) { }

        public FacultyClassSchedulePageControl(Action<string> navigateTo) : base("My Class Schedule", navigateTo)
        {
            InitializeComponent();
        }
    }
}
