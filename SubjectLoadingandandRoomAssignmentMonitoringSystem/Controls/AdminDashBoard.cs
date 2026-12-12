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
        private readonly TableLayoutPanel layout = new TableLayoutPanel();
        private readonly Label[] metricValues = new Label[4];
        private readonly Label[] metricDetails = new Label[4];
        private readonly Label[] summaries = new Label[3];
        private readonly Label notice = new Label();
        private bool loading;

        public DashBoard() : this(null) { }

        public DashBoard(Action<string> navigate)
        {
            this.navigate = navigate;
            BackColor = AdminPageStyle.Canvas;
            Font = new Font("Segoe UI", 9F);
            AutoScroll = true;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                Size = new Size(1280, 860);
            BuildDashboard();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                SetMetric(0, "128", "4 Admin, 6 Reg");
                SetMetric(1, "45", "42 loaded");
                SetMetric(2, "5", "12 programs");
                SetMetric(3, "1", "Open");
                summaries[0].Text = "142 Subjects";
                summaries[1].Text = "42 Rooms";
                summaries[2].Text = "118 Classes";
                activityGrid.Rows.Add("Clarissa Ramos published schedule batch #14\nRegistrar · 24 class schedules finalized for BSCS & BSIT", "10:14 AM");
                activityGrid.Rows.Add("Arthur Dizon updated max teaching load limit\nSystem Configuration · Regular cap set to 21 units", "09:30 AM");
                activityGrid.Rows.Add("Created faculty account FAC-2088\nUser Management · Assigned to Computer Engineering", "Yesterday");
                notice.Text = "⚠  3 faculty accounts have not yet been assigned to a department.";
                notice.BackColor = Color.FromArgb(255, 243, 199);
                notice.ForeColor = Color.FromArgb(120, 68, 0);
            }
            Load += (sender, args) => LoadDashboardData();
            Resize += (sender, args) => AdjustLayout();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                AdjustLayout();
        }

        private void BuildDashboard()
        {
            activityGrid = new DataGridView();
            layout.Dock = DockStyle.Top;
            layout.Height = 574;
            layout.Padding = new Padding(0, 0, 0, 4);
            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout);

            var metrics = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = AdminPageStyle.Canvas };
            for (int i = 0; i < 4; i++) metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            string[] labels = { "Total Users", "Faculty Members", "Departments", "Active Terms" };
            string[] metricIcons = { "\uE716", "\uE77B", "\uE80F", "\uE787" };
            for (int i = 0; i < labels.Length; i++)
            {
                var card = CreateCard();
                card.Margin = new Padding(0, 0, i == 3 ? 0 : 16, 14);
                var title = AdminPageStyle.Label(labels[i], 9, true);
                title.Location = new Point(18, 18);
                title.AutoSize = true;
                metricValues[i] = new Label { Text = "—", AutoSize = true, Location = new Point(18, 47), Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = AdminPageStyle.Ink };
                metricDetails[i] = new Label { Text = "Loading", AutoSize = false, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5F), ForeColor = AdminPageStyle.Muted };
                Label icon = AddIconBadge(card, metricIcons[i], 18);
                card.Controls.Add(title); card.Controls.Add(metricValues[i]); card.Controls.Add(metricDetails[i]);
                int metricIndex = i;
                card.SizeChanged += (s, e) => LayoutMetric(card, metricValues[metricIndex], metricDetails[metricIndex], icon);
                metrics.Controls.Add(card, i, 0);
            }
            layout.Controls.Add(metrics, 0, 0);

            var summary = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = AdminPageStyle.Canvas, Padding = Padding.Empty };
            for (int i = 0; i < 3; i++) summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            string[] summaryTitles = { "Catalog Subjects", "Campus Rooms", "Active Schedules" };
            string[] summaryIcons = { "\uE8F1", "\uE80F", "\uE823" };
            for (int i = 0; i < summaryTitles.Length; i++)
            {
                var card = CreateCard();
                card.Margin = new Padding(0, 0, i == 2 ? 0 : 16, 8);
                var title = AdminPageStyle.Label(summaryTitles[i], 8, true);
                title.Location = new Point(16, 12);
                summaries[i] = new Label { Text = "Loading…", AutoSize = false, Location = new Point(16, 31), Size = new Size(220, 28), Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = AdminPageStyle.Ink, AutoEllipsis = true };
                Label icon = AddIconBadge(card, summaryIcons[i], 16);
                card.Controls.Add(title); card.Controls.Add(summaries[i]);
                card.SizeChanged += (s, e) =>
                {
                    summaries[Array.IndexOf(summaryTitles, title.Text)].Width = Math.Max(100, card.ClientSize.Width - 76);
                    Control badge = icon.Tag as Control;
                    if (badge != null) badge.Location = new Point(card.ClientSize.Width - 52, 14);
                };
                summary.Controls.Add(card, i, 0);
            }
            layout.Controls.Add(summary, 0, 1);

            var sectionRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = AdminPageStyle.Canvas };
            sectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            sectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            activityTitle = new Label { Text = "Recent Sign-ins", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = AdminPageStyle.Ink };
            var auditLink = new LinkLabel { Text = "View Audit Logs  →", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, LinkColor = AdminPageStyle.Teal, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), LinkBehavior = LinkBehavior.HoverUnderline };
            auditLink.LinkClicked += (s, e) => Go("Audit Logs");
            sectionRow.Controls.Add(activityTitle, 0, 0); sectionRow.Controls.Add(auditLink, 1, 0);
            layout.Controls.Add(sectionRow, 0, 2);

            var lower = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = AdminPageStyle.Canvas };
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60)); lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            var activityCard = CreateCard(); activityCard.Dock = DockStyle.Fill; activityCard.Margin = new Padding(0, 0, 16, 0); activityCard.Padding = new Padding(14, 10, 14, 10);
            ConfigureActivityGrid(); activityCard.Controls.Add(activityGrid);
            var setupCard = CreateCard(); setupCard.Dock = DockStyle.Fill; setupCard.Margin = new Padding(0); setupCard.Padding = new Padding(16);
            var setupTitle = new Label { Text = "System Notifications & Quick Setup", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = AdminPageStyle.Ink };
            notice.Text = "Loading system status…"; notice.Dock = DockStyle.Top; notice.AutoSize = true;
            notice.Padding = new Padding(10, 8, 8, 6); notice.BackColor = Color.FromArgb(255, 243, 199);
            notice.ForeColor = Color.FromArgb(120, 68, 0); notice.Font = new Font("Segoe UI", 8.5F); notice.AutoEllipsis = true;
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 10, 0, 0), BackColor = Color.White };
            actions.Controls.Add(ActionButton("＋   Create Registrar or Faculty Account", "User Management"));
            actions.Controls.Add(ActionButton("▣   Configure Upcoming Academic Term", "Academic Term"));
            actions.Controls.Add(ActionButton("⚙   Adjust Teaching Load Policies", "System Configuration"));
            actions.SizeChanged += (s, e) => { foreach (Control button in actions.Controls) button.Width = Math.Max(180, actions.ClientSize.Width - actions.Padding.Horizontal - 4); };
            setupCard.SizeChanged += (s, e) => notice.MaximumSize = new Size(Math.Max(180, setupCard.ClientSize.Width - setupCard.Padding.Horizontal), 0);
            var refresh = AdminPageStyle.Button("↻  Refresh Dashboard"); refresh.Dock = DockStyle.Bottom; refresh.Height = 34; refresh.Click += (s, e) => LoadDashboardData();
            setupCard.Controls.Add(actions); setupCard.Controls.Add(notice); setupCard.Controls.Add(setupTitle); setupCard.Controls.Add(refresh);
            lower.Controls.Add(activityCard, 0, 0); lower.Controls.Add(setupCard, 1, 0);
            layout.Controls.Add(lower, 0, 3);
        }

        private static Panel CreateCard()
        {
            return new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.White, BorderColor = AdminPageStyle.Line, CornerRadius = 9, Padding = new Padding(14) };
        }

        private static Label AddIconBadge(Control parent, string glyph, int padding)
        {
            var badge = new Panel { Size = new Size(36, 36), BackColor = Color.FromArgb(224, 237, 234), Location = new Point(parent.ClientSize.Width - 52, padding), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            var icon = new Label { Text = glyph, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe MDL2 Assets", 14F), ForeColor = AdminPageStyle.Teal };
            badge.Controls.Add(icon);
            parent.Controls.Add(badge);
            var badgeHandle = new Label { Tag = badge };
            return badgeHandle;
        }

        private static void LayoutMetric(Control card, Label value, Label detail, Label badgeHandle)
        {
            Control badge = badgeHandle.Tag as Control;
            int right = card.ClientSize.Width - 16;
            if (badge != null) badge.Location = new Point(right - badge.Width, 14);
            value.Location = new Point(18, 48);
            value.MaximumSize = new Size(Math.Max(80, card.ClientSize.Width - 42), 0);
            if (card.ClientSize.Width < 250)
            {
                detail.SetBounds(18, 91, Math.Max(110, card.ClientSize.Width - 36), 20);
                detail.TextAlign = ContentAlignment.MiddleLeft;
            }
            else
            {
                detail.SetBounds(Math.Max(112, right - 120), 57, 104, 25);
                detail.TextAlign = ContentAlignment.MiddleRight;
            }
        }

        private Button ActionButton(string text, string route)
        {
            var button = new Button { Text = text + "     →", Width = 300, Height = 38, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 4, 0), Margin = new Padding(0, 0, 0, 7), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = AdminPageStyle.Ink, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderColor = AdminPageStyle.Line; button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 245, 243);
            button.Click += (s, e) => Go(route);
            return button;
        }

        private void ConfigureActivityGrid()
        {
            activityGrid.Dock = DockStyle.Fill;
            activityGrid.BackgroundColor = Color.White;
            activityGrid.BorderStyle = BorderStyle.None;
            activityGrid.GridColor = AdminPageStyle.Line;
            activityGrid.EnableHeadersVisualStyles = false;
            activityGrid.ColumnHeadersVisible = false;
            activityGrid.RowHeadersVisible = false;
            activityGrid.ReadOnly = true;
            activityGrid.AllowUserToAddRows = false;
            activityGrid.AllowUserToDeleteRows = false;
            activityGrid.AllowUserToResizeRows = false;
            activityGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            activityGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            activityGrid.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F), ForeColor = AdminPageStyle.Ink, BackColor = Color.White, SelectionBackColor = Color.FromArgb(239, 245, 243), SelectionForeColor = AdminPageStyle.Ink, Padding = new Padding(6, 8, 6, 8), WrapMode = DataGridViewTriState.True };
            activityGrid.RowTemplate.Height = 58;
            activityGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Activity", FillWeight = 66, SortMode = DataGridViewColumnSortMode.NotSortable });
            activityGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "When", FillWeight = 34, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        private void LoadDashboardData()
        {
            if (loading || IsDisposed) return;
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
                if (activityGrid.Rows.Count == 0) activityGrid.Rows.Add("No recent sign-ins\nAuthentication activity", "—");
                activityGrid.ClearSelection();

                var messages = new List<string>();
                if (unassignedFaculty > 0) messages.Add(unassignedFaculty + " faculty account(s) have no department assigned.");
                if (conflicts > 0) messages.Add(conflicts + " schedule conflict(s) need review.");
                if (!termActive) messages.Add("There is no open academic term.");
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
                foreach (Label value in metricValues) value.Text = "—";
                notice.Text = "Dashboard data could not be loaded.\n" + ex.Message;
                notice.BackColor = Color.FromArgb(254, 226, 226);
                notice.ForeColor = Color.FromArgb(153, 27, 27);
            }
            finally { loading = false; }
        }

        private void SetMetric(int index, string value, string detail)
        {
            metricValues[index].Text = value;
            metricDetails[index].Text = detail;
        }

        private void Go(string route)
        {
            if (navigate != null) navigate(route);
        }

        private void AdjustLayout()
        {
            int width = Math.Max(ClientSize.Width, 600);
            bool narrow = width < 850;
            layout.Width = ClientSize.Width;
            layout.RowStyles[0].Height = narrow ? 240 : 136;
            layout.RowStyles[1].Height = narrow ? 250 : 122;
            layout.RowStyles[2].Height = 38;
            TableLayoutPanel metrics = layout.GetControlFromPosition(0, 0) as TableLayoutPanel;
            TableLayoutPanel summary = layout.GetControlFromPosition(0, 1) as TableLayoutPanel;
            TableLayoutPanel lower = layout.GetControlFromPosition(0, 3) as TableLayoutPanel;
            if (metrics == null || summary == null || lower == null) return;
            metrics.ColumnCount = narrow ? 2 : 4;
            metrics.RowCount = narrow ? 2 : 1;
            metrics.RowStyles.Clear();
            for (int i = 0; i < metrics.ColumnCount; i++) { metrics.ColumnStyles[i].SizeType = SizeType.Percent; metrics.ColumnStyles[i].Width = 100F / metrics.ColumnCount; }
            if (narrow) { metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); }
            for (int i = 0; i < metrics.Controls.Count; i++)
                metrics.SetCellPosition(metrics.Controls[i], new TableLayoutPanelCellPosition(narrow ? i % 2 : i, narrow ? i / 2 : 0));
            summary.ColumnCount = narrow ? 1 : 3;
            summary.RowCount = narrow ? 3 : 1;
            summary.RowStyles.Clear();
            for (int i = 0; i < summary.ColumnCount; i++) { summary.ColumnStyles[i].SizeType = SizeType.Percent; summary.ColumnStyles[i].Width = 100F / summary.ColumnCount; }
            if (narrow) for (int i = 0; i < 3; i++) summary.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
            for (int i = 0; i < summary.Controls.Count; i++)
                summary.SetCellPosition(summary.Controls[i], new TableLayoutPanelCellPosition(narrow ? 0 : i, narrow ? i : 0));
            lower.SuspendLayout();
            lower.ColumnCount = narrow ? 1 : 2;
            lower.RowCount = narrow ? 2 : 1;
            lower.ColumnStyles.Clear(); lower.RowStyles.Clear();
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, narrow ? 100 : 60));
            if (!narrow) lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            if (narrow)
            {
                lower.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                lower.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                lower.SetCellPosition(lower.Controls[0], new TableLayoutPanelCellPosition(0, 0));
                lower.SetCellPosition(lower.Controls[1], new TableLayoutPanelCellPosition(0, 1));
            }
            else
            {
                lower.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                lower.SetCellPosition(lower.Controls[0], new TableLayoutPanelCellPosition(0, 0));
                lower.SetCellPosition(lower.Controls[1], new TableLayoutPanelCellPosition(1, 0));
            }
            lower.ResumeLayout(true);
            layout.Height = Math.Max(narrow ? 1216 : 602, ClientSize.Height);
            AutoScrollMinSize = new Size(0, layout.Height);
        }

        // Retained for compatibility with the existing WinForms designer resource.
        private void page_Paint(object sender, PaintEventArgs e) { }
        private void lblSchedulesSummary_Click(object sender, EventArgs e) { }

        private void lower_Paint(object sender, PaintEventArgs e)
        {

        }

        private void summary_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
