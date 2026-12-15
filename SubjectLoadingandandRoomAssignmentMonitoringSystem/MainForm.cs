using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    public partial class MainForm : Form
    {
        private readonly Timer policyTimer = new Timer();
        private ActivityMessageFilter activityFilter;
        private DateTime lastActivity;
        private DateTime lastBackupAttempt;
        private int sessionTimeoutMinutes = 30;
        private bool timeoutNotified;
        private bool registrarShell;
        private bool facultyShell;
        private bool facultyActionAvailable;
        private string activePageName;
        public MainForm()
        {
            InitializeComponent();
            InitializeHeaderAppearance();
            adminTermButton.Click += (s, e) => ShowPage("Academic Term");
            adminNotificationButton.Click += (s, e) => ShowPage(facultyShell ? "Notifications" : "Dashboard");
            facultyHeaderAction.Click += (s, e) => ShowPage(FacultyActionTarget(activePageName));
            InitializeHeaderDrawingAndTooltips();
            Load += MainForm_Load;
            btnLogout.Click += (s, e) =>
            {
                Session.Clear();
                Close();
            };
            foreach (Button navigationButton in AdminNavButtons())
            {
                Button captured = navigationButton;
                captured.Click += (s, e) => ShowPage(captured.AccessibleName);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            User user = Session.CurrentUser;
            lblUserName.Text = user.FullName;
            lblUserRole.Text = user.GetRole() == UserRole.Faculty ? (string.IsNullOrWhiteSpace(user.DepartmentName) ? "Faculty" : user.DepartmentName) : user.RoleName;
            if (user.GetRole() == UserRole.Admin || user.GetRole() == UserRole.Registrar)
            {
                registrarShell = user.GetRole() == UserRole.Registrar;
                ConfigureAdminShell();
                if (registrarShell)
                    BuildRegistrarNavigation();
                else
                    BuildAdminNavigation();
                InitializeApplicationPolicies();
                ShowPage("Dashboard");
                return;
            }
            else if (user.GetRole() == UserRole.Faculty)
            {
                facultyShell = true;
                ConfigureAdminShell();
                BuildFacultyNavigation();
                InitializeApplicationPolicies();
                ShowPage("Dashboard");
                return;
            }
            else
            {
                ConfigureLegacyShellAppearance();
                InitializeApplicationPolicies();
                string[] items = user.GetMenuItems(); // each role has its own menu
                foreach (string item in items)
                    flpMenu.Controls.Add(CreateMenuButton(item));
                ShowPage(items[0]);
            }
        }

        private void ConfigureAdminShell()
        {
            ApplyAdminShellAppearance();
            RefreshAcademicTermHeader();
        }

        private void RefreshAcademicTermHeader()
        {
            string termText = "No active academic term";
            try
            {
                var activeTerm = new AcademicTermRepository(DbConnectionFactory.Default).GetAll().FirstOrDefault(term => term.IsCurrent);
                string configuredTerm = activeTerm == null ? "" : activeTerm.Name;
                if (!string.IsNullOrWhiteSpace(configuredTerm))
                {
                    termText = configuredTerm;
                }
                else
                    termText = "No active academic term";
            }
            catch
            {
            }

            ApplyAcademicTermAppearance(termText);
        }

        private void InitializeApplicationPolicies()
        {
            try
            {
                string timeout = new SystemSettingsStore(DbConnectionFactory.Default).Get("SessionTimeoutMinutes", "30");
                int parsed;
                if (int.TryParse(timeout, out parsed) && parsed > 0)
                    sessionTimeoutMinutes = parsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load session timeout settings. The default 30-minute timeout will be used.\n\n" + ex.Message, "System Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            lastActivity = DateTime.Now;
            activityFilter = new ActivityMessageFilter(() => lastActivity = DateTime.Now);
            Application.AddMessageFilter(activityFilter);
            policyTimer.Interval = 30000;
            policyTimer.Tick += (sender, e) => CheckApplicationPolicies();
            policyTimer.Start();
            FormClosed += (sender, e) =>
            {
                policyTimer.Stop();
                policyTimer.Dispose();
                if (activityFilter != null)
                    Application.RemoveMessageFilter(activityFilter);
            };
        }

        private void CheckApplicationPolicies()
        {
            if (!timeoutNotified && DateTime.Now - lastActivity >= TimeSpan.FromMinutes(sessionTimeoutMinutes))
            {
                timeoutNotified = true;
                policyTimer.Stop();
                Session.Clear();
                MessageBox.Show("Your session has expired due to inactivity. Please sign in again.", "Session Timeout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            CheckScheduledBackup();
        }

        private void CheckScheduledBackup()
        {
            try
            {
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                string frequency = settings.Get("BackupSchedule", "Manual");
                if (frequency == "Manual")
                    return;
                string directory = settings.Get("BackupDirectory", "");
                if (string.IsNullOrWhiteSpace(directory))
                    return;
                string lastBackupText = settings.Get("LastBackup", "");
                DateTime lastBackup;
                TimeSpan interval = frequency == "Daily" ? TimeSpan.FromDays(1) : TimeSpan.FromDays(7);
                if (DateTime.TryParse(lastBackupText, CultureInfo.InvariantCulture, DateTimeStyles.None, out lastBackup) && DateTime.Now - lastBackup < interval)
                    return;
                if (DateTime.Now - lastBackupAttempt < TimeSpan.FromHours(1))
                    return;
                lastBackupAttempt = DateTime.Now;
                Directory.CreateDirectory(directory);
                string backupPath = Path.Combine(directory, "SubjectLoadingDB_auto_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql");
                DatabaseBackup.Create(DbConnectionFactory.Default, backupPath);
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                settings.Save(new Dictionary<string, string> { { "LastBackup", timestamp } });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scheduled database backup failed.\n\n" + ex.Message, "Backup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class ActivityMessageFilter : IMessageFilter
        {
            private readonly Action recordActivity;
            public ActivityMessageFilter(Action recordActivity)
            {
                this.recordActivity = recordActivity;
            }

            public bool PreFilterMessage(ref Message message)
            {
                if ((message.Msg >= 0x0200 && message.Msg <= 0x020E) || (message.Msg >= 0x0100 && message.Msg <= 0x0109))
                    recordActivity();
                return false;
            }
        }

        /// <summary>Highlights the menu item and shows its page in the content panel.</summary>
        private void ShowPage(string name)
        {
            activePageName = name;
            UpdateNavigationAppearance(name);
            while (pnlContent.Controls.Count > 0)
                pnlContent.Controls[0].Dispose();
            UserControl page;
            switch (name)
            {
                case "Dashboard":
                    page = facultyShell ? (UserControl)new FacultyDashboardPageControl(ShowPage) : registrarShell ? (UserControl)new RegistrarDashboardControl() : new DashBoard(ShowPage);
                    break;
                case "Department Program":
                    page = new DepartmentsProgramsControl(ShowPage);
                    break;
                case "Academic Term":
                    var termPage = new AcademicTermsAdminControl();
                    termPage.CurrentTermChanged += (sender, args) => RefreshAcademicTermHeader();
                    page = termPage;
                    break;
                case "Audit Logs":
                    page = new AuditLogsAdminControl();
                    break;
                case "Faculty Loading":
                    page = registrarShell ? (UserControl)new RegistrarSubjectLoadingControl() : new AdminFacultyLoadingModule();
                    break;
                case "Faculty Management":
                    page = registrarShell ? (UserControl)new RegistrarFacultyManagementControl(ShowPage) : new AdminFacultyLoadingModule();
                    break;
                case "User Management":
                    page = new UserManagementControl(ShowPage);
                    break;
                case "Subjects":
                    page = new AdminSubjectsControl();
                    break;
                case "Rooms":
                    page = facultyShell ? (UserControl)new FacultyRoomAssignmentsPageControl(ShowPage) : new RoomManagementControl();
                    break;
                case "Schedules":
                    page = new AdminScheduleManagementControl();
                    break;
                case "System Settings":
                    page = new SystemSettings();
                    break;
                case "System Configuration":
                    page = new SystemSettings();
                    break;
                case "My Teaching Load":
                    page = new FacultyTeachingLoadPageControl(ShowPage);
                    break;
                case "My Class Schedule":
                    page = new FacultyClassSchedulePageControl(ShowPage);
                    break;
                case "Room Assignments":
                    page = new FacultyRoomAssignmentsPageControl(ShowPage);
                    break;
                case "Room Availability":
                    page = new FacultyRoomAssignmentsPageControl(ShowPage);
                    break;
                case "Schedule Change Request":
                    page = new FacultyScheduleChangePageControl(ShowPage);
                    break;
                case "Overload Request":
                    page = new FacultyOverloadRequestPageControl(ShowPage);
                    break;
                case "Notifications":
                    page = new FacultyNotificationsPageControl(ShowPage);
                    break;
                case "My Profile":
                    page = new FacultyProfilePageControl(ShowPage);
                    break;
                case "Subject Loading":
                    page = new RegistrarSubjectLoadingControl();
                    break;
                case "Room Assignment":
                    page = new RegistrarRoomAssignmentControl();
                    break;
                case "Subject Management":
                    page = registrarShell ? (UserControl)new RegistrarSubjectManagementControl() : new AdminSubjectsControl();
                    break;
                case "Subject Offerings":
                    page = new RegistrarSubjectOfferingsControl();
                    break;
                case "Section Management":
                    page = new RegistrarSectionManagementControl();
                    break;
                case "Room Management":
                    page = registrarShell ? (UserControl)new RegistrarRoomManagementControl() : new RoomManagementControl();
                    break;
                case "Schedule Management":
                    page = registrarShell ? (UserControl)new RegistrarScheduleManagementControl() : new AdminScheduleManagementControl();
                    break;
                case "Conflict Monitoring":
                    page = new RegistrarConflictMonitoringControl();
                    break;
                case "Requests & Approvals":
                    page = new RegistrarRequestsApprovalsControl();
                    break;
                case "Reports":
                    page = registrarShell ? (UserControl)new RegistrarReportsPageControl() : new AdminReportsControl();
                    break;
                default:
                    page = new PlaceholderControl(name);
                    break; // replace as each module is built
            }

            page.Dock = DockStyle.Fill;
            if (adminShell != null && !(page is DashBoard) && !(page is FacultyPortalControl) && !(page is DepartmentsProgramsControl) && !(page is AcademicTermsAdminControl) && !(page is AuditLogsAdminControl) && !(page is RegistrarDashboardControl) && !(page is RegistrarSubjectOfferingsControl) && !(page is RegistrarSectionManagementControl) && !(page is RegistrarFacultyManagementControl) && !(page is RegistrarSubjectLoadingControl) && !(page is RegistrarRoomAssignmentControl) && !(page is RegistrarScheduleManagementControl) && !(page is RegistrarConflictMonitoringControl) && !(page is RegistrarRequestsApprovalsControl) && !(page is RegistrarReportsPageControl) && !(page is RegistrarRoomManagementControl) && !(page is RegistrarSubjectManagementControl))
                AdminPageStyle.StyleExistingAdminPage(page);
            pnlContent.Controls.Add(page);
        }

        private static string FacultyActionLabel(string page)
        {
            switch (page)
            {
                case "Dashboard":
                    return "Request Schedule Change";
                case "My Teaching Load":
                    return "Request Overload";
                case "My Class Schedule":
                    return "Request Change";
                case "Rooms":
                    return "Request Room Change";
                case "Room Assignments":
                    return "Request Room Change";
                default:
                    return null;
            }
        }

        private static string FacultyActionTarget(string page)
        {
            return page == "My Teaching Load" ? "Overload Request" : "Schedule Change Request";
        }
    }
}
