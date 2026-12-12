using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the My Teaching Load interface.</summary>
    public partial class FacultyTeachingLoadPageControl : FacultyPortalControl
    {
        public FacultyTeachingLoadPageControl() : this(null) { }

        public FacultyTeachingLoadPageControl(Action<string> navigateTo) : base("My Teaching Load", navigateTo)
        {
            InitializeComponent();
        }
    }
}
