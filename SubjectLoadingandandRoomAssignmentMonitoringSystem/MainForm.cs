using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;



namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    public partial class MainForm : Form
    {
        private static readonly Color SidebarColor = Color.FromArgb(27, 48, 80);
        private static readonly Color ActiveColor = Color.FromArgb(47, 111, 220);

        private static readonly Color HoverColor = Color.FromArgb(37, 64, 105);
        private static readonly Font MenuFont = new Font("Segoe UI", 10F);
        private static readonly Font MenuFontActive = new Font("Segoe UI", 10F);
        private readonly Timer policyTimer = new Timer();
        private ActivityMessageFilter activityFilter;
        private DateTime lastActivity;
        private DateTime lastBackupAttempt;
        private int sessionTimeoutMinutes = 30;
        private bool timeoutNotified;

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
            int sidebarWidth = flpMenu.Parent.ClientSize.Width;   // width of the dark sidebar
            int textWidth = sidebarWidth - 40;                    // 20px margin on each side

            lblUserName.AutoSize = false;
            lblUserName.AutoEllipsis = true;
            lblUserName.Font = new Font("Segoe UI Semibold", 9.5F);
            lblUserName.ForeColor = Color.White;
            lblUserName.Size = new Size(textWidth, 22);
            lblUserName.Left = 20;

            lblUserRole.AutoSize = false;
            lblUserRole.AutoEllipsis = true;
            lblUserRole.Font = new Font("Segoe UI", 9F);
            lblUserRole.ForeColor = Color.FromArgb(148, 163, 184);
            lblUserRole.Size = new Size(textWidth, 20);
            lblUserRole.Left = 20;
            lblUserRole.Top = lblUserName.Bottom;

            btnLogout.Left = 20;
            btnLogout.Width = textWidth;
            InitializeApplicationPolicies();

            string[] items = user.GetMenuItems();     // each role has its own menu
            foreach (string item in items) flpMenu.Controls.Add(CreateMenuButton(item));
            ShowPage(items[0]);
        }

        private void InitializeApplicationPolicies()
        {
            try
            {
                string timeout = new SystemSettingsStore(DbConnectionFactory.Default).Get("SessionTimeoutMinutes", "30");
                int parsed;
                if (int.TryParse(timeout, out parsed) && parsed > 0) sessionTimeoutMinutes = parsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load session timeout settings. The default 30-minute timeout will be used.\n\n" + ex.Message,
                    "System Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (activityFilter != null) Application.RemoveMessageFilter(activityFilter);
            };
        }

        private void CheckApplicationPolicies()
        {
            if (!timeoutNotified && DateTime.Now - lastActivity >= TimeSpan.FromMinutes(sessionTimeoutMinutes))
            {
                timeoutNotified = true;
                policyTimer.Stop();
                Session.Clear();
                MessageBox.Show("Your session has expired due to inactivity. Please sign in again.",
                    "Session Timeout", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (frequency == "Manual") return;
                string directory = settings.Get("BackupDirectory", "");
                if (string.IsNullOrWhiteSpace(directory)) return;
                string lastBackupText = settings.Get("LastBackup", "");
                DateTime lastBackup;
                TimeSpan interval = frequency == "Daily" ? TimeSpan.FromDays(1) : TimeSpan.FromDays(7);
                if (DateTime.TryParse(lastBackupText, CultureInfo.InvariantCulture, DateTimeStyles.None, out lastBackup) &&
                    DateTime.Now - lastBackup < interval) return;
                if (DateTime.Now - lastBackupAttempt < TimeSpan.FromHours(1)) return;
                lastBackupAttempt = DateTime.Now;
                Directory.CreateDirectory(directory);
                string backupPath = Path.Combine(directory, "SubjectLoadingDB_auto_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
                using (var connection = DbConnectionFactory.Default.CreateConnection())
                using (var command = new System.Data.SqlClient.SqlCommand("BACKUP DATABASE [SubjectLoadingDB] TO DISK = @path WITH INIT", connection))
                {
                    command.Parameters.AddWithValue("@path", backupPath);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                settings.Save(new Dictionary<string, string> { { "LastBackup", timestamp } });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scheduled database backup failed.\n\n" + ex.Message,
                    "Backup", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if ((message.Msg >= 0x0200 && message.Msg <= 0x020E) ||
                    (message.Msg >= 0x0100 && message.Msg <= 0x0109))
                    recordActivity();
                return false;
            }
        }

        private Button CreateMenuButton(string text)
        {
            var button = new Button
            {
                Text = text,
                Width = flpMenu.Width,
                Height = 44,
                Margin = new Padding(0),
                Padding = new Padding(16, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = SidebarColor,
                ForeColor = Color.FromArgb(213, 222, 236),
                Font = MenuFont,
                Cursor = Cursors.Hand,
                Tag = false                       // false = not the active page
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = HoverColor;
            button.FlatAppearance.MouseDownBackColor = ActiveColor;

            // 4px white accent bar on the left of the active item
            button.Paint += (s, e) =>
            {
                var b = (Button)s;
                if (b.Tag is bool && (bool)b.Tag)
                    e.Graphics.FillRectangle(Brushes.White, 0, 0, 4, b.Height);
            };
            button.Click += (s, e) => ShowPage(text);
            return button;
        }

        /// <summary>Highlights the menu item and shows its page in the content panel.</summary>
        private void ShowPage(string name)
        {
            foreach (Button b in flpMenu.Controls)
            {
                bool active = b.Text == name;
                b.Tag = active;
                b.BackColor = active ? ActiveColor : SidebarColor;
                b.ForeColor = active ? Color.White : Color.FromArgb(213, 222, 236);
                b.Font = active ? MenuFontActive : MenuFont;
                b.FlatAppearance.MouseOverBackColor = active ? ActiveColor : HoverColor;
                b.Invalidate();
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
                case "Rooms": page = new RoomManagementControl(); break;
                case "Schedules": page = new AdminScheduleManagementControl(); break;
                case "System Settings": page = new SystemSettings(); break;
                case "My Schedule": page = new FacultyScheduleControl(); break;
                case "Room Assignments": page = new FacultyRoomsControl(); break;
                case "Request Schedule Change": page = new FacultyRequestChangeControl(); break;
                case "Subject Loading": page = new RegistrarSubjectLoadingControl(); break;
                case "Room Assignment": page = new RegistrarRoomAssignmentControl(); break;
                case "Reports": page = new AdminReportsControl(); break;
                default: page = new PlaceholderControl(name); break;   // replace as each module is built
            }
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
    }
}

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed class RoomManagementControl : UserControl
    {
        private readonly RoomRepository roomRepository = new RoomRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly TextBox txtSearch = new TextBox();
        private readonly Label lblCount = new Label();
        private readonly DataGridView grid = new DataGridView();
        private List<RoomView> rooms = new List<RoomView>();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated) SendMessage(box.Handle, 0x1501, 1, text);
            else box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        public RoomManagementControl()
        {
            BackColor = Color.FromArgb(245, 247, 251); Padding = new Padding(24, 16, 24, 16);
            var title = new Label { Text = "Rooms", Dock = DockStyle.Top, Height = 52,
                Padding = new Padding(0, 12, 0, 0), Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 39, 61) };
            var description = new Label { Text = "Manage room inventory, capacity, and availability.", Dock = DockStyle.Top,
                Height = 34, Padding = new Padding(2, 4, 0, 0), Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(75, 85, 99) };
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(16, 8, 8, 4),
                BackColor = Color.White, WrapContents = false };
            txtSearch.Width = 300;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Margin = new Padding(4, 5, 12, 4);
            txtSearch.AccessibleName = "Search rooms";
            SetHint(txtSearch, "Search room name or type...");
            txtSearch.TextChanged += (sender, e) => BindRooms();
            toolbar.Controls.Add(txtSearch);
            AddToolbarButton(toolbar, "Add Room", (sender, e) => EditRoom(null));
            AddToolbarButton(toolbar, "Edit Room", (sender, e) => EditRoom(SelectedRoom()));
            Button btnDelete = AddToolbarButton(toolbar, "Delete Room", (sender, e) => DeleteRoom());
            btnDelete.BackColor = Color.White;
            btnDelete.ForeColor = Color.Firebrick;
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            AddToolbarButton(toolbar, "Refresh", (sender, e) => LoadRooms());

            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Color.FromArgb(229, 231, 235);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            grid.RowTemplate.Height = 44;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            AddColumn("Name", "Room", 1.4F);
            AddColumn("CapacityText", "Capacity", 0.8F);
            AddColumn("RoomType", "Type", 1.0F);
            AddColumn("StatusText", "Status", 0.8F);
            AddColumn("ClassCount", "Scheduled Classes", 0.9F);
            AddColumn("WeeklyHoursText", "Weekly Hours", 0.9F);
            AddColumn("UtilizationText", "Utilization", 0.9F);
            grid.CellDoubleClick += (sender, e) => { if (e.RowIndex >= 0) EditRoom(SelectedRoom()); };
            lblCount.Dock = DockStyle.Bottom;
            lblCount.Height = 32;
            lblCount.Padding = new Padding(8, 7, 0, 0);
            lblCount.Font = new Font("Segoe UI", 9F);
            lblCount.ForeColor = Color.FromArgb(75, 85, 99);
            var gap = new Panel { Dock = DockStyle.Top, Height = 12 };
            Controls.Add(grid);
            Controls.Add(lblCount);
            Controls.Add(gap);
            Controls.Add(toolbar);
            Controls.Add(description);
            Controls.Add(title);
            Load += (sender, e) => LoadRooms();
        }

        private static Button AddToolbarButton(FlowLayoutPanel toolbar, string text, EventHandler click)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 32,
                Margin = new Padding(4),
                BackColor = Color.FromArgb(47, 111, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += click;
            toolbar.Controls.Add(button);
            return button;
        }

        private void AddColumn(string property, string header, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight });
        }

        private void LoadRooms()
        {
            try
            {
                List<Schedule> schedules = scheduleRepository.GetAll();
                rooms = roomRepository.GetAll().Select(room =>
                {
                    List<Schedule> assigned = schedules.Where(schedule =>
                        string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    double hours = assigned.Sum(schedule => Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) *
                        Math.Max(1, schedule.DayTokens().Count()));
                    return new RoomView
                    {
                        Room = room,
                        ClassCount = assigned.Count,
                        WeeklyHours = hours,
                        Utilization = Math.Min(100, hours / 40.0 * 100)
                    };
                }).OrderBy(view => view.Room.Name, StringComparer.OrdinalIgnoreCase).ToList();
                BindRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load rooms.\n\n" + ex.Message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindRooms()
        {
            string search = txtSearch.Text.Trim();
            List<RoomView> filtered = rooms.Where(view => view.Room.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                view.Room.RoomType.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            grid.DataSource = null;
            grid.DataSource = filtered;
            lblCount.Text = filtered.Count + (filtered.Count == 1 ? " room" : " rooms") +
                " shown - " + rooms.Count(view => view.Room.IsActive) + " active";
        }

        private RoomRecord SelectedRoom()
        {
            var view = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as RoomView;
            return view == null ? null : view.Room;
        }

        private void EditRoom(RoomRecord room)
        {
            using (var dialog = new RoomEditorDialog(room))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    if (room == null) roomRepository.Add(dialog.Room);
                    else roomRepository.Update(dialog.Room);
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save room.\n\n" + ex.Message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteRoom()
        {
            RoomRecord room = SelectedRoom();
            if (room == null) { MessageBox.Show("Select a room first.", "Rooms"); return; }
            if (MessageBox.Show("Delete " + room.Name + "? Rooms used by a schedule cannot be deleted; mark them inactive instead.",
                "Delete Room", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                roomRepository.Delete(room.RoomId);
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class RoomView
        {
            public RoomRecord Room { get; set; }
            public string Name { get { return Room.Name; } }
            public string CapacityText { get { return Room.Capacity == 0 ? "Not set" : Room.Capacity.ToString(); } }
            public string RoomType { get { return Room.RoomType; } }
            public string StatusText { get { return Room.IsActive ? "Active" : "Inactive"; } }
            public int ClassCount { get; set; }
            public double WeeklyHours { get; set; }
            public double Utilization { get; set; }
            public string WeeklyHoursText { get { return WeeklyHours.ToString("0.0") + " hrs"; } }
            public string UtilizationText { get { return Utilization.ToString("0") + "%"; } }
        }

        private sealed class RoomEditorDialog : Form
        {
            private readonly TextBox txtName = new TextBox();
            private readonly NumericUpDown nudCapacity = new NumericUpDown();
            private readonly TextBox txtType = new TextBox();
            private readonly CheckBox chkActive = new CheckBox();
            private readonly RoomRecord editing;
            public RoomRecord Room { get; private set; }

            public RoomEditorDialog(RoomRecord room)
            {
                editing = room;
                Text = room == null ? "Add Room" : "Edit Room";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(390, 230);
                AddRow("Room name", txtName, 18);
                AddRow("Capacity (0 = unknown)", nudCapacity, 54);
                AddRow("Room type", txtType, 90);
                chkActive.Text = "Active and available for scheduling";
                chkActive.Location = new Point(145, 128);
                chkActive.AutoSize = true;
                Controls.Add(chkActive);
                nudCapacity.Minimum = 0;
                nudCapacity.Maximum = 10000;
                txtName.MaxLength = 50;
                txtType.MaxLength = 50;
                txtName.Text = room == null ? "" : room.Name;
                nudCapacity.Value = room == null ? 0 : room.Capacity;
                txtType.Text = room == null ? "General" : room.RoomType;
                chkActive.Checked = room == null || room.IsActive;
                var save = new Button { Text = "Save", Location = new Point(194, 174), Size = new Size(82, 32), DialogResult = DialogResult.None };
                save.Click += Save_Click;
                var cancel = new Button { Text = "Cancel", Location = new Point(286, 174), Size = new Size(82, 32), DialogResult = DialogResult.Cancel };
                Controls.Add(save);
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }

            private void AddRow(string labelText, Control control, int y)
            {
                Controls.Add(new Label { Text = labelText, Location = new Point(18, y + 5), AutoSize = true });
                control.Location = new Point(145, y);
                control.Size = new Size(220, 26);
                Controls.Add(control);
            }

            private void Save_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtType.Text))
                {
                    MessageBox.Show("Room name and type are required.", "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Room = new RoomRecord
                {
                    RoomId = editing == null ? 0 : editing.RoomId,
                    Name = txtName.Text.Trim(),
                    Capacity = (int)nudCapacity.Value,
                    RoomType = txtType.Text.Trim(),
                    IsActive = chkActive.Checked
                };
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
