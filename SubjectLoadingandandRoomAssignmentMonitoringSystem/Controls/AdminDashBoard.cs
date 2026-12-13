using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>Admin landing page with live system metrics and shortcuts to admin modules.</summary>
    public partial class DashBoard : UserControl
    {
        private readonly UserRepository userRepository = new UserRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly Action<string> navigate;
        private bool loading;
        public DashBoard() : this(null)
        {
        }

        public DashBoard(Action<string> navigate)
        {
            this.navigate = navigate;
            InitializeDashboardAppearance();
            Load += (sender, args) => LoadDashboardData();
            Resize += (sender, args) => AdjustLayout();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                AdjustLayout();
        }

        private void LoadDashboardData()
        {
            if (loading || IsDisposed)
                return;
            loading = true;
            try
            {
                List<User> users = userRepository.GetAll();
                List<Subject> subjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "");
                List<Schedule> schedules = scheduleRepository.GetAll();
                List<Department> departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
                List<RoomRecord> rooms = new RoomRepository(DbConnectionFactory.Default).GetAll();
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                int facultyCount = users.Count(user => user.GetRole() == UserRole.Faculty);
                int unassignedFaculty = users.Count(user => user.GetRole() == UserRole.Faculty && !user.DepartmentId.HasValue);
                int inactiveUsers = users.Count(user => user.Status != UserStatus.Active);
                int conflicts = schedules.Count(schedule => string.Equals(schedule.StatusText, "Conflict", StringComparison.OrdinalIgnoreCase));
                bool termActive = string.Equals(settings.Get("TermStatus", "Active"), "Active", StringComparison.OrdinalIgnoreCase);
                SetMetric(0, users.Count.ToString(), inactiveUsers + " inactive");
                SetMetric(1, facultyCount.ToString(), "faculty accounts");
                SetMetric(2, departments.Count.ToString(), "academic units");
                SetMetric(3, termActive ? "1" : "0", termActive ? "Open" : "Closed");
                summaries[0].Text = subjects.Count + " subjects";
                summaries[1].Text = rooms.Count + " rooms · " + rooms.Count(room => room.IsActive) + " active";
                summaries[2].Text = schedules.Count + " classes";
                activityGrid.Rows.Clear();
                foreach (User account in users.Where(user => user.LastLogin.HasValue).OrderByDescending(user => user.LastLogin.Value).Take(5))
                {
                    DateTime signedIn = account.LastLogin.Value;
                    string when = signedIn.Date == DateTime.Today ? signedIn.ToString("h:mm tt") : signedIn.ToString("MMM d");
                    activityGrid.Rows.Add(account.FullName + " signed in\n" + account.RoleName + " · Authentication", when);
                }

                if (activityGrid.Rows.Count == 0)
                    activityGrid.Rows.Add("No recent sign-ins\nAuthentication activity", "—");
                activityGrid.ClearSelection();
                var messages = new List<string>();
                if (unassignedFaculty > 0)
                    messages.Add(unassignedFaculty + " faculty account(s) have no department assigned.");
                if (conflicts > 0)
                    messages.Add(conflicts + " schedule conflict(s) need review.");
                if (!termActive)
                    messages.Add("There is no open academic term.");
                if (messages.Count == 0)
                {
                    notice.Text = "✓  No outstanding setup issues. Admin data is ready.";
                    notice.BackColor = Color.FromArgb(220, 252, 231);
                    notice.ForeColor = Color.FromArgb(22, 101, 52);
                }
                else
                {
                    notice.Text = "⚠  " + string.Join("\n", messages);
                    notice.BackColor = Color.FromArgb(255, 243, 199);
                    notice.ForeColor = Color.FromArgb(120, 68, 0);
                }
            }
            catch (Exception ex)
            {
                foreach (Label value in metricValues)
                    value.Text = "—";
                notice.Text = "Dashboard data could not be loaded.\n" + ex.Message;
                notice.BackColor = Color.FromArgb(254, 226, 226);
                notice.ForeColor = Color.FromArgb(153, 27, 27);
            }
            finally
            {
                loading = false;
            }
        }

        private void SetMetric(int index, string value, string detail)
        {
            metricValues[index].Text = value;
            metricDetails[index].Text = detail;
        }

        private void Go(string route)
        {
            if (navigate != null)
                navigate(route);
        }

        // Retained for compatibility with the existing WinForms designer resource.
        private void page_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblSchedulesSummary_Click(object sender, EventArgs e)
        {
        }

        private void lower_Paint(object sender, PaintEventArgs e)
        {
        }

        private void summary_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
