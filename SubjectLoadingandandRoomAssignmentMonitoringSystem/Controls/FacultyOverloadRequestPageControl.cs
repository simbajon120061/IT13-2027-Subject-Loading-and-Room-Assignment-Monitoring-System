using System;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>A dedicated Faculty page control for the Overload Request interface.</summary>
    public partial class FacultyOverloadRequestPageControl : FacultyPortalControl
    {
        public FacultyOverloadRequestPageControl() : this(null) { }

        public FacultyOverloadRequestPageControl(Action<string> navigateTo) : base("Overload Request", navigateTo)
        {
            InitializeComponent();
        }
    }
}
