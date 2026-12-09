using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Drawing;
using System.Windows.Forms;



namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    public partial class MainForm : Form
    {
        private static readonly Color SidebarColor = Color.FromArgb(27, 48, 80);
        private static readonly Color ActiveColor = Color.FromArgb(47, 111, 220);

        public MainForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            btnLogout.Click += (s, e) => { Session.Clear(); Close(); };
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            User user = Session.CurrentUser;
            lblUserName.Text = user.FullName;
            lblUserRole.Text = user.RoleName;   // polymorphism: Admin, Registrar or Faculty

            string[] items = user.GetMenuItems();     // each role has its own menu
            foreach (string item in items) flpMenu.Controls.Add(CreateMenuButton(item));
            ShowPage(items[0]);
        }

        private Button CreateMenuButton(string text)
        {
            var button = new Button
            {
                Text = text,
                Width = flpMenu.Width,
                Height = 40,
                Margin = new Padding(0),
                Padding = new Padding(20, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = SidebarColor,
                ForeColor = Color.FromArgb(213, 222, 236),
                Font = new Font("Segoe UI", 10.5f)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (s, e) => ShowPage(text);
            return button;
        }

        /// <summary>Highlights the menu item and shows its page in the content panel.</summary>
        private void ShowPage(string name)
        {
            foreach (Button b in flpMenu.Controls)
            {
                bool active = b.Text == name;
                b.BackColor = active ? ActiveColor : SidebarColor;
                b.ForeColor = active ? Color.White : Color.FromArgb(213, 222, 236);
            }

            while (pnlContent.Controls.Count > 0) pnlContent.Controls[0].Dispose();

            UserControl page;
            switch (name)
            {
                case "Dashboard": page = new DashBoard(); break;
                case "Faculty Loading": page = new AdminFacultyLoadingModule(); break;
                case "Faculty Management": page = new AdminFacultyLoadingModule(); break;
                case "User Management": page = new UserManagementControl(); break;
                case "Subjects": page = new AdminSubjectsControl(); break;
                case "Schedules": page = new AdminScheduleManagementControl(); break;
                case "System Settings": page = new SystemSettings(); break;
                case "My Schedule": page = new FacultyScheduleControl(); break;
                case "Room Assignments": page = new FacultyRoomsControl(); break;
                case "Request Schedule Change": page = new FacultyRequestChangeControl(); break;
                case "Subject Loading": page = new RegistrarSubjectLoadingControl(); break;
                case "Room Assignment": page = new RegistrarRoomAssignmentControl(); break;
                case "Reports": page = new RegistrarReportsControl(); break;
                default: page = new PlaceholderControl(name); break;   // replace as each module is built
            }
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
    }
}
