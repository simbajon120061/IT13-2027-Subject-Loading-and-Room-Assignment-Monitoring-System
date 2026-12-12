using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the Room Assignments interface.</summary>
    public partial class FacultyRoomAssignmentsPageControl : FacultyPortalControl
    {
        public FacultyRoomAssignmentsPageControl() : this(null) { }

        public FacultyRoomAssignmentsPageControl(Action<string> navigateTo) : base("Room Assignments", navigateTo)
        {
            InitializeComponent();
        }
    }
}
