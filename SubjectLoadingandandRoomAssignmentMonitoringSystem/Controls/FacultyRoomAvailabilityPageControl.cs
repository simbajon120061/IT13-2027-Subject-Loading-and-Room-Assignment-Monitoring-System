using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the Room Availability interface.</summary>
    public partial class FacultyRoomAvailabilityPageControl : FacultyPortalControl
    {
        public FacultyRoomAvailabilityPageControl() : this(null) { }

        public FacultyRoomAvailabilityPageControl(Action<string> navigateTo) : base("Room Availability", navigateTo)
        {
            InitializeComponent();
        }
    }
}
