using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the My Profile interface.</summary>
    public partial class FacultyProfilePageControl : FacultyPortalControl
    {
        public FacultyProfilePageControl() : this(null) { }

        public FacultyProfilePageControl(Action<string> navigateTo) : base("My Profile", navigateTo)
        {
            InitializeComponent();
        }
    }
}
