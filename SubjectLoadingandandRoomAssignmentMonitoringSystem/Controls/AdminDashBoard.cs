using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class DashBoard : UserControl
    {
        private readonly UserRepository userRepository = new UserRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private bool loading;

        private readonly Label lblAlertRooms = new Label();
        private readonly Label lblAlertRoomsDetail = new Label();
        private readonly Label lblAlertSubjects = new Label();
        private readonly Label lblAlertSubjectsDetail = new Label();

        public DashBoard()
        {
            InitializeComponent();
            ConfigureDashboard();
            Load += DashBoard_Load;
            Resize += DashBoard_Resize;
        }

        private void ConfigureDashboard()
        {
            BackColor = Color.FromArgb(245, 247, 251);
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblTerm.Font = new Font("Segoe UI", 10F);
            cmbTerm.Font = new Font("Segoe UI", 10F);
            cmbTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTerm.Items.Add("1st Sem 2026-2027");
            cmbTerm.Items.Add("2nd Sem 2026-2027");
            string currentTerm = new SystemSettingsStore(DbConnectionFactory.Default).Get("CurrentTerm", "1st Sem 2026-2027");
            cmbTerm.SelectedIndex = Math.Max(0, cmbTerm.Items.IndexOf(currentTerm));
            cmbTerm.SelectedIndexChanged += (sender, e) => LoadDashboardData();

            ConfigureCard(panel2, lblNumber1, lblDescription1);
            ConfigureCard(panel3, lblNumber2, lblDescription2);
            ConfigureCard(panel4, lblNumber3, lblDescription3);
            ConfigureCard(panel5, lblNumber4, lblDescription4);

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns.Add("Room", "Room");
            dataGridView1.Columns.Add("Classes", "Classes");
            dataGridView1.Columns.Add("Hours", "Weekly Hours");
            dataGridView1.Columns.Add("Utilization", "Utilization");

            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.None;
            lblNotification.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button1.Text = "Refresh Dashboard";
            button1.BackColor = Color.FromArgb(47, 111, 220);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Click += (sender, e) => LoadDashboardData();

            foreach (Label title in new[] { lblConflict, lblDownload, lblRequest, lblAccounts })
            {
                title.Font = new Font("Segoe UI Semibold", 10.5F);
                title.ForeColor = Color.FromArgb(24, 39, 61);
            }
            foreach (Label detail in new[] { lblDescreption1, lblDescreption2, lblDescreption3, lblDescreption4 })
            {
                detail.Font = new Font("Segoe UI", 9F);
                detail.ForeColor = Color.FromArgb(107, 114, 128); // soft gray
            }
            button1.Font = new Font("Segoe UI Semibold", 9.5F);
            button1.Cursor = Cursors.Hand;

            lblRoomUtilizationThisWeek.AutoSize = true;
            lblRoomUtilizationThisWeek.BackColor = Color.Transparent;
            lblRoomUtilizationThisWeek.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRoomUtilizationThisWeek.ForeColor = Color.FromArgb(24, 39, 61);

            foreach (Label title in new[] { lblAlertRooms, lblAlertSubjects })
            {
                title.AutoSize = true;
                title.Font = new Font("Segoe UI Semibold", 10.5F);
                panel1.Controls.Add(title);
            }
            foreach (Label detail in new[] { lblAlertRoomsDetail, lblAlertSubjectsDetail })
            {
                detail.AutoSize = true;
                detail.Font = new Font("Segoe UI", 9F);
                detail.ForeColor = Color.FromArgb(107, 114, 128);
                panel1.Controls.Add(detail);
            }
        }

        private static void ConfigureCard(Panel card, Label number, Label description)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            number.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            number.ForeColor = Color.FromArgb(47, 111, 220);
            description.Font = new Font("Segoe UI", 9.5F);
            description.ForeColor = Color.FromArgb(75, 85, 99);
        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            if (loading || !IsHandleCreated) return;
            try
            {
                loading = true;
                List<User> users = userRepository.GetAll();
                List<Subject> subjects = subjectRepository.Search("", "", "", "");
                List<Schedule> schedules = scheduleRepository.GetAll();
                int conflicts = schedules.Count(schedule => schedule.StatusText == "Conflict");
                int activeUsers = users.Count(user => user.Status == UserStatus.Active);
                int facultyCount = users.Count(user => user.GetRole() == UserRole.Faculty);
                List<RoomUtilization> roomUtilization = BuildRoomUtilization(schedules);
                int roomsUsed = roomUtilization.Count;

                lblNumber1.Text = activeUsers.ToString();
                lblDescription1.Text = "Active user accounts";
                lblNumber2.Text = subjects.Count.ToString();
                lblDescription2.Text = "Subjects available";
                lblNumber3.Text = schedules.Count.ToString();
                lblDescription3.Text = "Classes scheduled";
                lblNumber4.Text = conflicts.ToString();
                lblDescription4.Text = "Open conflicts";

                lblConflict.Text = "Room utilization";
                lblDescreption1.Text = roomUtilization.Count == 0
                    ? "No rooms scheduled this week"
                    : roomUtilization[0].Room + ": " + roomUtilization[0].UtilizationText;
                lblDownload.Text = conflicts == 0 ? "No schedule conflicts" : conflicts + " schedule conflict(s)";
                lblDescreption2.Text = conflicts == 0 ? "Schedules are clear" : "Review the Schedules page";
                lblRequest.Text = facultyCount + " faculty account(s)";
                lblDescreption3.Text = "Available for loading";
                lblAccounts.Text = users.Count(user => user.Status != UserStatus.Active) + " inactive or locked";
                lblDescreption4.Text = "Review User Management";

                Color ok = Color.FromArgb(22, 163, 74);     // green
                Color warn = Color.FromArgb(220, 38, 38);   // red

                lblDownload.ForeColor = conflicts == 0 ? ok : warn;
                lblAccounts.ForeColor = users.Count(u => u.Status != UserStatus.Active) == 0 ? ok : warn;
                int busyRooms = roomUtilization.Count(r => r.Utilization >= 80);
                lblAlertRooms.Text = busyRooms == 0 ? "No rooms over 80% used" : busyRooms + " room(s) over 80% used";
                lblAlertRoomsDetail.Text = busyRooms == 0 ? "Room usage is healthy" : "Review the Rooms page";
                lblAlertRooms.ForeColor = busyRooms == 0 ? ok : warn;

                int unscheduled = subjects.Count(s => !schedules.Any(sc => sc.SubjectCode == s.Code));
                lblAlertSubjects.Text = unscheduled == 0 ? "All subjects scheduled" : unscheduled + " subject(s) not scheduled";
                lblAlertSubjectsDetail.Text = unscheduled == 0 ? "Nothing to assign" : "Assign them in Schedules";
                lblAlertSubjects.ForeColor = unscheduled == 0 ? ok : warn;
                lblRoomUtilizationThisWeek.Text = "Room Utilization This Week";

                dataGridView1.Rows.Clear();
                foreach (RoomUtilization room in roomUtilization)
                {
                    dataGridView1.Rows.Add(room.Room, room.ClassCount, room.WeeklyHours.ToString("0.0") + " hrs",
                        room.UtilizationText);
                }
                if (dataGridView1.Rows.Count == 0)
                    dataGridView1.Rows.Add("-", "0", "0.0 hrs", "No scheduled rooms");
            }
            catch (Exception ex)
            {
                lblNumber1.Text = "-";
                lblNumber2.Text = "-";
                lblNumber3.Text = "-";
                lblNumber4.Text = "-";
                lblConflict.Text = "Dashboard data unavailable";
                lblDescreption1.Text = ex.Message;
            }
            finally
            {
                loading = false;
                LayoutDashboard();
            }
        }

        private static List<RoomUtilization> BuildRoomUtilization(List<Schedule> schedules)
        {
            return schedules
                .Where(schedule => !string.IsNullOrWhiteSpace(schedule.Room))
                .GroupBy(schedule => schedule.Room, StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    double hours = group.Sum(schedule =>
                        Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) *
                        Math.Max(1, schedule.DayTokens().Count()));
                    return new RoomUtilization
                    {
                        Room = group.Key,
                        ClassCount = group.Count(),
                        WeeklyHours = hours,
                        Utilization = Math.Min(100, hours / 40.0 * 100)
                    };
                })
                .OrderByDescending(room => room.WeeklyHours)
                .ToList();
        }

        private sealed class RoomUtilization
        {
            public string Room { get; set; }
            public int ClassCount { get; set; }
            public double WeeklyHours { get; set; }
            public double Utilization { get; set; }
            public string UtilizationText { get { return Utilization.ToString("0") + "% utilized"; } }
        }

        private void DashBoard_Resize(object sender, EventArgs e)
        {
            LayoutDashboard();
        }

        private void LayoutDashboard()
        {
            int width = Math.Max(ClientSize.Width, 760);
            int height = Math.Max(ClientSize.Height, 480);
            const int margin = 24;
            const int gap = 16;
            const int headerHeight = 72;
            const int cardHeight = 112;
            int cardWidth = Math.Max(150, (width - (margin * 2) - (gap * 3)) / 4);

            lblTitle.Location = new Point(margin, 18);
            cmbTerm.Location = new Point(width - margin - cmbTerm.Width, 18);
            lblTerm.Location = new Point(cmbTerm.Left - lblTerm.Width - 8, 21);

            panel2.SetBounds(margin, headerHeight, cardWidth, cardHeight);
            panel3.SetBounds(panel2.Right + gap, headerHeight, cardWidth, cardHeight);
            panel4.SetBounds(panel3.Right + gap, headerHeight, cardWidth, cardHeight);
            panel5.SetBounds(panel4.Right + gap, headerHeight, Math.Max(150, width - panel4.Right - margin), cardHeight);
            LayoutCard(panel2, lblNumber1, lblDescription1);
            LayoutCard(panel3, lblNumber2, lblDescription2);
            LayoutCard(panel4, lblNumber3, lblDescription3);
            LayoutCard(panel5, lblNumber4, lblDescription4);

            int bodyTop = headerHeight + cardHeight + gap;
            int bodyHeight = Math.Max(180, height - bodyTop - margin);
            int notificationWidth = Math.Min(300, Math.Max(235, width / 4));
            int gridWidth = Math.Max(300, width - (margin * 2) - notificationWidth - gap);
            const int sectionTitleHeight = 36;

            lblRoomUtilizationThisWeek.Location = new Point(margin, bodyTop);
            dataGridView1.SetBounds(margin, bodyTop + sectionTitleHeight, gridWidth, bodyHeight - sectionTitleHeight);
            panel1.SetBounds(margin + gridWidth + gap, bodyTop, notificationWidth, bodyHeight);
            lblNotification.Location = new Point(12, 12);
            lblConflict.Location = new Point(16, 58);
            lblDescreption1.Location = new Point(16, 82);
            lblDownload.Location = new Point(16, 126);
            lblDescreption2.Location = new Point(16, 150);
            lblRequest.Location = new Point(16, 194);
            lblDescreption3.Location = new Point(16, 218);
            lblAccounts.Location = new Point(16, 262);
            lblDescreption4.Location = new Point(16, 286);
            lblAlertRooms.Location = new Point(16, 330);
            lblAlertRoomsDetail.Location = new Point(16, 354);
            lblAlertSubjects.Location = new Point(16, 398);
            lblAlertSubjectsDetail.Location = new Point(16, 422);
            button1.SetBounds(16, Math.Max(320, bodyHeight - 54), notificationWidth - 32, 36);
        }

        private static void LayoutCard(Panel card, Label number, Label description)
        {
            number.Location = new Point(16, 20);
            description.Location = new Point(16, 70);
        }
    }
}
