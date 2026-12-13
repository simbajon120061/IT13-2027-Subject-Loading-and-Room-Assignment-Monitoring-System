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
        private static readonly Color SidebarColor = Color.FromArgb(27, 48, 80);
        private static readonly Color ActiveColor = Color.FromArgb(47, 111, 220);
        private static readonly Color AdminSidebarColor = Color.FromArgb(0, 69, 65);
        private static readonly Color AdminHoverColor = Color.FromArgb(14, 103, 95);

        private static readonly Color HoverColor = Color.FromArgb(37, 64, 105);
        private static readonly Font MenuFont = new Font("Segoe UI", 10F);
        private static readonly Font MenuFontActive = new Font("Segoe UI", 10F);
        private readonly Timer policyTimer = new Timer();
        private ActivityMessageFilter activityFilter;
        private DateTime lastActivity;
        private DateTime lastBackupAttempt;
        private int sessionTimeoutMinutes = 30;
        private bool timeoutNotified;
        private TableLayoutPanel adminShell;
        private RoundedPanel adminRoleBadge;
        private bool registrarShell;
        private bool facultyShell;
        private bool facultyActionAvailable;
        private string activePageName;

        public MainForm()
        {
            InitializeComponent();
            ConfigureHeaderControls();
            WindowState = FormWindowState.Maximized;
            adminHeader.Resize += (s, e) => LayoutAdminHeader();
            adminPageTitle.TextChanged += (s, e) => LayoutAdminHeader();
            adminTermButton.Click += (s, e) => ShowPage("Academic Term");
            adminNotificationButton.Click += (s, e) => ShowPage(facultyShell ? "Notifications" : "Dashboard");
            facultyHeaderAction.Click += (s, e) => ShowPage(FacultyActionTarget(activePageName));
            adminTermButton.Paint += (s, e) => DrawRoundedButtonBorder(adminTermButton, e.Graphics, 8);
            adminNotificationButton.Paint += (s, e) => DrawNotificationButton(adminNotificationButton, e.Graphics);
            var headerTips = new ToolTip();
            headerTips.SetToolTip(adminTermButton, "Open Academic Term Management");
            headerTips.SetToolTip(adminNotificationButton, "View notifications");
            headerTips.SetToolTip(btnLogout, "Log out of this account");
            pnlUser.Resize += (s, e) => LayoutAdminFooter();
            Load += MainForm_Load;
            btnLogout.Click += (s, e) => { Session.Clear(); Close(); };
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
            lblUserRole.Text = user.GetRole() == UserRole.Faculty
                ? (string.IsNullOrWhiteSpace(user.DepartmentName) ? "Faculty" : user.DepartmentName)
                : user.RoleName;
            if (user.GetRole() == UserRole.Admin || user.GetRole() == UserRole.Registrar)
            {
                registrarShell = user.GetRole() == UserRole.Registrar;
                ConfigureAdminShell();
                if (registrarShell) BuildRegistrarNavigation();
                else BuildAdminNavigation();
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
                adminShellTable.Visible = false;
                statusStrip1.Visible = true;
                adminShellTable.Controls.Remove(pnlSidebar);
                adminShellTable.Controls.Remove(pnlContent);
                Controls.Add(pnlContent); Controls.Add(statusStrip1); Controls.Add(pnlSidebar);
                pnlSidebar.Visible = true; pnlSidebar.Width = 204; pnlSidebar.Dock = DockStyle.Left;
                pnlContent.Visible = true; pnlContent.Dock = DockStyle.Fill; pnlContent.Padding = new Padding(12);
                statusStrip1.Dock = DockStyle.Bottom;
                lblAppName.Text = "Class Scheduler"; lblAppName.AutoSize = true; lblAppName.Location = new Point(23, 29);
                // Restore the existing non-Admin palette; only the Admin shell uses teal.
                pnlSidebar.BackColor = SidebarColor;
                flpMenu.BackColor = SidebarColor;
                pnlUser.BackColor = SidebarColor;
                btnLogout.BackColor = ActiveColor;
                btnLogout.FlatAppearance.MouseOverBackColor = HoverColor;
                flpMenu.Controls.Clear();
                int sidebarWidth = flpMenu.Parent.ClientSize.Width;
                int textWidth = sidebarWidth - 40;
                lblUserName.AutoSize = false; lblUserName.AutoEllipsis = true; lblUserName.Font = new Font("Segoe UI Semibold", 9.5F);
                lblUserName.ForeColor = Color.White; lblUserName.Size = new Size(textWidth, 22); lblUserName.Left = 20;
                lblUserRole.AutoSize = false; lblUserRole.AutoEllipsis = true; lblUserRole.Font = new Font("Segoe UI", 9F);
                lblUserRole.ForeColor = Color.FromArgb(148, 163, 184); lblUserRole.Size = new Size(textWidth, 20); lblUserRole.Left = 20; lblUserRole.Top = lblUserName.Bottom;
                btnLogout.Text = "Log out"; btnLogout.Left = 20; btnLogout.Width = textWidth; btnLogout.Top = 75; btnLogout.Height = 36;
                InitializeApplicationPolicies();
                string[] items = user.GetMenuItems();     // each role has its own menu
                foreach (string item in items) flpMenu.Controls.Add(CreateMenuButton(item));
                ShowPage(items[0]);
            }
        }

        private void ConfigureAdminShell()
        {
            statusStrip1.Visible = false;
            adminShell = adminShellTable;
            adminShellTable.Visible = true;
            if (facultyShell)
            {
                adminShellTable.ColumnStyles[0].Width = 256F;
                pnlSidebar.Dock = DockStyle.Fill;
                pnlSidebar.Resize -= FacultySidebar_Resize;
                pnlSidebar.Resize += FacultySidebar_Resize;
                FacultySidebar_Resize(this, EventArgs.Empty);
            }
            pnlSidebar.Visible = true;
            pnlUser.Height = registrarShell || facultyShell ? 108 : 156;
            btnAdminConfiguration.Visible = !registrarShell && !facultyShell;
            pnlSidebar.BackColor = AdminSidebarColor;
            lblAppName.Text = registrarShell ? "▣  Academic Pulse\n     Registrar Operations" : facultyShell ? "▣  Academic Pulse\n     Faculty Portal" : "▣  Academic Pulse\n     Admin Control";
            flpMenu.BackColor = AdminSidebarColor;
            pnlUser.BackColor = AdminSidebarColor;
            lblUserName.ForeColor = Color.White;
            lblUserRole.ForeColor = Color.FromArgb(145, 195, 189);
            btnLogout.Text = "Log out";
            btnLogout.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = AdminHoverColor;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 119, 109);
            SetRoundedButton(btnLogout, 7);
            LayoutAdminFooter();
            ConfigureAdminRoleBadge();
            lblUserName.SetBounds(58, 14, 146, 22); lblUserName.AutoSize = false; lblUserName.AutoEllipsis = true;
            lblUserRole.SetBounds(58, 37, 146, 20); lblUserRole.AutoSize = false; lblUserRole.AutoEllipsis = true;
            lblAdminAvatar.Visible = registrarShell || facultyShell;
            if (registrarShell || facultyShell)
            {
                User signedIn = Session.CurrentUser;
                lblAdminAvatar.Text = string.Concat((signedIn.FullName ?? "Registrar").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => part.Substring(0, 1).ToUpperInvariant()));
                lblAdminAvatar.SetBounds(16, 18, 34, 34);
                lblAdminAvatar.BackColor = facultyShell ? Color.FromArgb(153, 83, 0) : AdminHoverColor;
                using (var avatarPath = new GraphicsPath())
                {
                    avatarPath.AddEllipse(0, 0, 34, 34);
                    if (lblAdminAvatar.Region != null) lblAdminAvatar.Region.Dispose();
                    lblAdminAvatar.Region = new Region(avatarPath);
                }
                lblUserName.SetBounds(58, 14, 146, 22);
                lblUserRole.SetBounds(58, 37, 146, 20);
            }
            btnLogout.Text = "Log out";
            btnLogout.BackColor = Color.FromArgb(0, 90, 83);
            btnLogout.FlatAppearance.MouseOverBackColor = AdminHoverColor;
            LayoutAdminFooter();
            string termText = "No active academic term";
            try
            {
                string configuredTerm = new SystemSettingsStore(DbConnectionFactory.Default).Get("CurrentTerm", "");
                if (!string.IsNullOrWhiteSpace(configuredTerm))
                {
                    termText = configuredTerm;
                }
                else termText = "No active academic term";
            }
            catch { }
            adminTermButton.Text = FormatAcademicTerm(termText);
            facultyActionAvailable = false;
            facultyHeaderAction.Visible = false;
            LayoutAdminHeader();
            pnlContent.BackColor = Color.FromArgb(247, 249, 247);
            pnlContent.Padding = new Padding(24, 20, 24, 20);
            adminShellTable.BringToFront();
        }

        private void ConfigureAdminRoleBadge()
        {
            if (adminRoleBadge == null)
            {
                flpMenu.Controls.Remove(lblAdminSystem);
                adminRoleBadge = new RoundedPanel
                {
                    Height = 26,
                    Margin = new Padding(0, 4, 0, 2),
                    BackColor = AdminHoverColor,
                    BorderColor = AdminHoverColor,
                    CornerRadius = 8,
                    Padding = Padding.Empty
                };
                adminRoleBadge.Paint += (s, e) =>
                {
                    const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
                    using (var captionFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                    using (var accessFont = new Font("Segoe UI", 7.5F))
                    {
                        int accessLeft = adminRoleBadge.ClientSize.Width - 96;
                        TextRenderer.DrawText(e.Graphics, registrarShell ? "REGISTRAR" : facultyShell ? "FACULTY" : "SYSTEM ADMIN", captionFont,
                            new Rectangle(10, 0, Math.Max(92, accessLeft - 16), adminRoleBadge.ClientSize.Height),
                            Color.White, flags | TextFormatFlags.Left);
                        TextRenderer.DrawText(e.Graphics, registrarShell ? "Scheduling" : facultyShell ? "Read & Request" : "Full Access", accessFont,
                            new Rectangle(accessLeft, 0, 86, adminRoleBadge.ClientSize.Height),
                            Color.FromArgb(190, 224, 219), flags | TextFormatFlags.Right);
                    }
                };
                flpMenu.Controls.Add(adminRoleBadge);
                flpMenu.Controls.SetChildIndex(adminRoleBadge, 0);
                flpMenu.SizeChanged += (s, e) => LayoutAdminRoleBadge();
            }
            LayoutAdminRoleBadge();
        }

        private void LayoutAdminRoleBadge()
        {
            if (adminRoleBadge == null) return;
            adminRoleBadge.Width = Math.Max(180, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal);
            adminRoleBadge.Invalidate();
        }

        private void LayoutAdminFooter()
        {
            if (adminShell == null || pnlUser == null || btnLogout == null) return;
            int left = registrarShell || facultyShell ? 58 : 20;
            int width = Math.Max(104, pnlUser.ClientSize.Width - left - 16);
            int accountOffset = registrarShell || facultyShell ? 0 : 48;
            if (accountOffset > 0)
                btnAdminConfiguration.SetBounds(12, 4, Math.Max(104, pnlUser.ClientSize.Width - 24), 36);
            lblUserName.SetBounds(left, accountOffset + 12, width, 22);
            lblUserName.AutoSize = false;
            lblUserName.AutoEllipsis = true;
            lblUserRole.SetBounds(left, accountOffset + 34, width, 20);
            lblUserRole.AutoSize = false;
            lblUserRole.AutoEllipsis = true;
            btnLogout.Text = "Log out";
            btnLogout.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLogout.AccessibleName = "Log out";
            btnLogout.SetBounds(left, accountOffset + 61, width, 28);
            if (registrarShell || facultyShell)
            {
                lblAdminAvatar.Visible = true;
            }
        }

        private void ConfigureHeaderControls()
        {
            adminPageTitle.AutoSize = false;
            adminPageTitle.AutoEllipsis = true;
            adminPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            adminHeader.Margin = Padding.Empty;

            adminTermButton.AutoSize = false;
            adminTermButton.AutoEllipsis = true;
            adminTermButton.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            adminTermButton.ForeColor = Color.FromArgb(44, 61, 59);
            adminTermButton.BackColor = Color.FromArgb(244, 247, 246);
            adminTermButton.FlatAppearance.BorderSize = 0;
            adminTermButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 241, 239);
            adminTermButton.TextImageRelation = TextImageRelation.ImageBeforeText;
            adminTermButton.ImageAlign = ContentAlignment.MiddleLeft;
            adminTermButton.TextAlign = ContentAlignment.MiddleCenter;
            adminTermButton.Padding = new Padding(10, 0, 10, 0);
            adminTermButton.Cursor = Cursors.Hand;
            adminTermButton.Image = CreateCalendarIcon(Math.Max(16, 16 * adminHeader.DeviceDpi / 96));
            adminTermButton.Text = FormatAcademicTerm(adminTermButton.Text);
            Disposed += (s, e) => adminTermButton.Image.Dispose();

            adminNotificationButton.Text = "";
            adminNotificationButton.AccessibleName = "Notifications";
            adminNotificationButton.AccessibleDescription = "Open notifications";
            adminNotificationButton.Cursor = Cursors.Hand;
            adminNotificationButton.Visible = true;
            adminNotificationButton.ForeColor = Color.FromArgb(44, 61, 59);
            adminNotificationButton.FlatAppearance.BorderSize = 0;
            adminNotificationButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 246, 244);

            facultyHeaderAction.AutoSize = false;
            facultyHeaderAction.AutoEllipsis = true;
            facultyHeaderAction.FlatAppearance.MouseOverBackColor = AdminHoverColor;
            SetRoundedButton(adminTermButton, 8);
            SetRoundedButton(adminNotificationButton, 8);
            SetRoundedButton(facultyHeaderAction, 8);
            LayoutAdminHeader();
        }

        private static string FormatAcademicTerm(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "No active term";
            Match year = Regex.Match(value, @"\b\d{4}\s*[-\u2013]\s*\d{4}\b");
            Match semester = Regex.Match(value, @"\b([12])(?:st|nd)?\s*sem(?:ester)?\b", RegexOptions.IgnoreCase);
            string semesterText = semester.Success ? (semester.Groups[1].Value == "1" ? "1st Semester" : "2nd Semester") : "";
            if (year.Success)
            {
                string academicYear = Regex.Replace(year.Value, @"\s", "").Replace('\u2013', '-');
                return "AY " + academicYear + (semesterText.Length > 0 ? " \u00b7 " + semesterText : "");
            }
            return semesterText.Length > 0 ? semesterText : value.Trim();
        }

        private static Image CreateCalendarIcon(int size)
        {
            var icon = new Bitmap(size, size);
            using (Graphics graphics = Graphics.FromImage(icon))
            using (var pen = new Pen(Color.FromArgb(74, 100, 95), 1.3F))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.ScaleTransform(size / 16F, size / 16F);
                graphics.DrawRectangle(pen, 2, 3.5F, 12, 10.5F);
                graphics.DrawLine(pen, 2, 6.5F, 14, 6.5F);
                graphics.DrawLine(pen, 5, 1.5F, 5, 5);
                graphics.DrawLine(pen, 11, 1.5F, 11, 5);
                graphics.DrawLine(pen, 5, 9, 7, 9);
                graphics.DrawLine(pen, 9, 9, 11, 9);
                graphics.DrawLine(pen, 5, 11.5F, 7, 11.5F);
                graphics.DrawLine(pen, 9, 11.5F, 11, 11.5F);
            }
            return icon;
        }

        private void LayoutAdminHeader()
        {
            if (adminHeader == null) return;
            float scale = adminHeader.DeviceDpi / 96F;
            int inset = (int)(20 * scale);
            int gap = (int)(8 * scale);
            int height = Math.Max(1, Math.Min((int)(32 * scale), adminHeader.ClientSize.Height - (int)(16 * scale)));
            int top = Math.Max(0, (adminHeader.ClientSize.Height - height) / 2);
            int right = Math.Max(inset, adminHeader.ClientSize.Width - inset);

            adminNotificationButton.SetBounds(Math.Max(inset, right - height), top, height, height);
            right = adminNotificationButton.Left - gap;
            int preferredTermWidth = Math.Min((int)(256 * scale),
                TextRenderer.MeasureText(adminTermButton.Text, adminTermButton.Font).Width + (int)(44 * scale));
            int termWidth = Math.Max(1, Math.Min(preferredTermWidth, right - inset - (int)(160 * scale)));
            adminTermButton.SetBounds(Math.Max(inset, right - termWidth), top, termWidth, height);
            right = adminTermButton.Left - gap;

            bool showAction = facultyShell && facultyActionAvailable && adminHeader.ClientSize.Width >= (int)(760 * scale);
            facultyHeaderAction.Visible = showAction;
            if (showAction)
            {
                int actionWidth = (int)(172 * scale);
                facultyHeaderAction.SetBounds(right - actionWidth, top, actionWidth, height);
                right = facultyHeaderAction.Left - gap;
            }
            adminPageTitle.SetBounds(inset, 0, Math.Max(1, right - inset - gap), adminHeader.ClientSize.Height);
        }

        private static void SetRoundedButton(Button button, int radius)
        {
            Action update = () =>
            {
                if (button.Width < 2 || button.Height < 2) return;
                using (var path = new GraphicsPath())
                {
                    int diameter = Math.Min(radius * 2, Math.Min(button.Width, button.Height));
                    path.AddArc(0, 0, diameter, diameter, 180, 90);
                    path.AddArc(button.Width - diameter, 0, diameter, diameter, 270, 90);
                    path.AddArc(button.Width - diameter, button.Height - diameter, diameter, diameter, 0, 90);
                    path.AddArc(0, button.Height - diameter, diameter, diameter, 90, 90);
                    path.CloseFigure();
                    if (button.Region != null) button.Region.Dispose();
                    button.Region = new Region(path);
                }
            };
            button.Resize += (s, e) => update();
            update();
        }

        private static void DrawRoundedButtonBorder(Button button, Graphics graphics, int radius)
        {
            if (button.Width < 2 || button.Height < 2) return;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedButtonPath(button.Width - 1, button.Height - 1, radius))
            using (var pen = new Pen(Color.FromArgb(190, 204, 201), 1F))
                graphics.DrawPath(pen, path);
        }

        private static void DrawNotificationButton(Button button, Graphics graphics)
        {
            DrawRoundedButtonBorder(button, graphics, 8);
            GraphicsState state = graphics.Save();
            float iconScale = Math.Min(button.Width, button.Height) / 36F;
            graphics.TranslateTransform((button.Width - 36F * iconScale) / 2F, (button.Height - 36F * iconScale) / 2F);
            graphics.ScaleTransform(iconScale, iconScale);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bell = new GraphicsPath())
            using (var pen = new Pen(Color.FromArgb(44, 61, 59), 1.6F))
            using (var dotBrush = new SolidBrush(Color.FromArgb(176, 91, 20)))
            {
                bell.StartFigure();
                bell.AddBezier(11, 22, 12, 20, 12, 18, 12, 16);
                bell.AddBezier(12, 16, 12, 12, 14, 9, 18, 9);
                bell.AddBezier(18, 9, 22, 9, 24, 12, 24, 16);
                bell.AddBezier(24, 16, 24, 18, 24, 20, 25, 22);
                bell.AddLine(25, 22, 27, 24);
                bell.AddLine(27, 24, 9, 24);
                bell.AddLine(9, 24, 11, 22);
                graphics.DrawPath(pen, bell);
                graphics.DrawArc(pen, 14, 25, 8, 5, 0, 180);
                graphics.FillEllipse(dotBrush, 24, 6, 6, 6);
            }
            graphics.Restore(state);
        }

        private static GraphicsPath RoundedButtonPath(int width, int height, int radius)
        {
            var path = new GraphicsPath();
            if (width < 2 || height < 2) return path;
            int diameter = Math.Min(radius * 2, Math.Min(width, height));
            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(width - diameter, 0, diameter, diameter, 270, 90);
            path.AddArc(width - diameter, height - diameter, diameter, diameter, 0, 90);
            path.AddArc(0, height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void BuildAdminNavigation()
        {
            // All seven Admin links are defined in MainForm.Designer.cs.
        }

        private void BuildRegistrarNavigation()
        {
            flpMenu.Controls.Clear();
            flpMenu.Controls.Add(adminRoleBadge);
            flpMenu.Controls.SetChildIndex(adminRoleBadge, 0);
            AddRegistrarLink("Dashboard", "▦");
            AddRegistrarLink("Subject Management", "▤");
            AddRegistrarLink("Subject Offerings", "⊞");
            AddRegistrarLink("Section Management", "♟");
            AddRegistrarLink("Faculty Management", "♙");
            AddRegistrarLink("Faculty Loading", "▣");
            AddRegistrarLink("Room Management", "◫");
            AddRegistrarLink("Room Assignment", "▯");
            AddRegistrarLink("Schedule Management", "▦");
            AddRegistrarLink("Conflict Monitoring", "⚠");
            AddRegistrarLink("Requests & Approvals", "▧");
            AddRegistrarLink("Reports", "▥");
        }

        private void BuildFacultyNavigation()
        {
            flpMenu.Controls.Clear();
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.WrapContents = false;
            flpMenu.AutoScroll = true;
            flpMenu.Controls.Add(adminRoleBadge);
            flpMenu.Controls.SetChildIndex(adminRoleBadge, 0);
            AddFacultySection("MY TEACHING");
            AddFacultyLink("Dashboard", "▦");
            AddFacultyLink("My Teaching Load", "▤");
            AddFacultyLink("Rooms", "◫");
            AddFacultyLink("My Class Schedule", "▥");
            AddFacultySection("REQUESTS & ACCOUNT");
            AddFacultyLink("Schedule Change Request", "▧");
            AddFacultyLink("Overload Request", "⊕");
            AddFacultyLink("Notifications", "♧", "2");
            AddFacultyLink("My Profile", "◎");
        }

        private void FacultySidebar_Resize(object sender, EventArgs e)
        {
            if (!facultyShell || flpMenu == null || pnlSidebar == null) return;
            flpMenu.SetBounds(4, 80, Math.Max(220, pnlSidebar.ClientSize.Width - 8), Math.Max(180, pnlSidebar.ClientSize.Height - 190));
            pnlUser.SetBounds(0, Math.Max(0, pnlSidebar.ClientSize.Height - 112), pnlSidebar.ClientSize.Width, 108);
            foreach (Control control in flpMenu.Controls)
            {
                Button button = control as Button;
                if (button != null) button.Width = Math.Max(190, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal - 16);
                Label section = control as Label;
                if (section != null) section.Width = Math.Max(190, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal - 16);
            }
            LayoutAdminRoleBadge();
        }

        private void AddFacultySection(string text)
        {
            flpMenu.Controls.Add(new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(145, 195, 189),
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                AutoSize = false,
                Width = Math.Max(180, flpMenu.ClientSize.Width - 16),
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Margin = new Padding(0, 8, 0, 1)
            });
        }

        private void AddFacultyLink(string route, string glyph, string count = null)
        {
            Button button = CreateMenuButton(route);
            button.Text = glyph + "   " + route + (count == null ? "" : "     " + count);
            button.Width = Math.Max(180, flpMenu.ClientSize.Width - 16);
            button.Height = 35;
            button.Margin = new Padding(0, 0, 0, 2);
            button.Padding = new Padding(12, 0, 8, 0);
            button.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            button.AccessibleName = route;
            flpMenu.Controls.Add(button);
        }

        private void AddRegistrarLink(string route, string glyph, string count = null)
        {
            Button button = CreateMenuButton(route);
            button.Text = glyph + "   " + route + (count == null ? "" : "     " + count);
            button.Width = Math.Max(180, flpMenu.ClientSize.Width - 16);
            button.Height = 36;
            button.Margin = new Padding(0, 0, 0, 2);
            button.Padding = new Padding(12, 0, 8, 0);
            button.AccessibleName = route;
            button.Tag = false;
            SetRoundedButton(button, 8);
            flpMenu.Controls.Add(button);
        }

        private Button[] AdminNavButtons()
        {
            return new[] { btnAdminDashboard, btnAdminUsers, btnAdminDepartments, btnAdminTerms,
                btnAdminConfiguration, btnAdminAudit, btnAdminReports };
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
                string backupPath = Path.Combine(directory, "SubjectLoadingDB_auto_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql");
                DatabaseBackup.Create(DbConnectionFactory.Default, backupPath);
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
                AccessibleName = text,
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
            activePageName = name;
            foreach (Button b in flpMenu.Controls.OfType<Button>().Concat(new[] { btnAdminConfiguration }))
            {
                string route = string.IsNullOrEmpty(b.AccessibleName) ? b.Text : b.AccessibleName;
                bool active = route == name;
                b.Tag = active;
                b.BackColor = active ? (adminShell == null ? ActiveColor : Color.White)
                    : (adminShell == null ? SidebarColor : AdminSidebarColor);
                b.ForeColor = active
                    ? (adminShell == null ? Color.White : Color.FromArgb(0, 68, 63))
                    : (adminShell == null ? Color.FromArgb(213, 222, 236) : Color.White);
                b.Font = active ? MenuFontActive : MenuFont;
                b.FlatAppearance.MouseOverBackColor = active
                    ? (adminShell == null ? ActiveColor : Color.White)
                    : (adminShell == null ? HoverColor : AdminHoverColor);
                b.Invalidate();
            }

            if (adminPageTitle != null)
            {
                switch (name)
                {
                    case "Dashboard": adminPageTitle.Text = facultyShell ? "Faculty Dashboard & Teaching Load" : registrarShell ? "Registrar Dashboard" : "Admin Dashboard"; break;
                    case "My Teaching Load": adminPageTitle.Text = "My Teaching Load"; break;
                    case "My Class Schedule": adminPageTitle.Text = "My Class Schedule"; break;
                    case "Rooms": adminPageTitle.Text = facultyShell ? "Rooms: Assignments & Availability" : "Room Management"; break;
                    case "Room Assignments": adminPageTitle.Text = "Rooms: Assignments & Availability"; break;
                    case "Room Availability": adminPageTitle.Text = "Rooms: Assignments & Availability"; break;
                    case "Schedule Change Request": adminPageTitle.Text = "Schedule Change Request"; break;
                    case "Overload Request": adminPageTitle.Text = "Overload Request"; break;
                    case "Notifications": adminPageTitle.Text = "Notifications"; break;
                    case "My Profile": adminPageTitle.Text = "My Profile"; break;
                    case "Room Management": adminPageTitle.Text = registrarShell ? "Room Management & Availability" : name; break;
                    case "Schedule Management": adminPageTitle.Text = "Class Schedule & Conflict Monitor"; break;
                    case "Conflict Monitoring": adminPageTitle.Text = "Schedule & Conflict Monitoring"; break;
                    case "Requests & Approvals": adminPageTitle.Text = "Requests, Approvals & Reports"; break;
                    case "Reports": adminPageTitle.Text = registrarShell ? "Registrar Reports & Export" : "Reports & Analytics"; break;
                    case "User Management": adminPageTitle.Text = "Admin Dashboard & User Management"; break;
                    case "Department Program": adminPageTitle.Text = "Departments & Programs"; break;
                    case "Academic Term": adminPageTitle.Text = "Academic Term Management"; break;
                    case "Audit Logs": adminPageTitle.Text = "Audit Logs & Activity Monitoring"; break;
                    default: adminPageTitle.Text = name; break;
                }
                if (facultyShell)
                {
                    string action = FacultyActionLabel(name);
                    facultyActionAvailable = action != null;
                    facultyHeaderAction.Text = action ?? "";
                    LayoutAdminHeader();
                }
            }

            while (pnlContent.Controls.Count > 0) pnlContent.Controls[0].Dispose();

            UserControl page;
            switch (name)
            {
                case "Dashboard": page = facultyShell ? (UserControl)new FacultyDashboardPageControl(ShowPage) : registrarShell ? (UserControl)new RegistrarDashboardControl() : new DashBoard(ShowPage); break;
                case "Department Program": page = new DepartmentsProgramsControl(ShowPage); break;
                case "Academic Term": page = new AcademicTermsAdminControl(); break;
                case "Audit Logs": page = new AuditLogsAdminControl(); break;
                case "Faculty Loading": page = registrarShell ? (UserControl)new RegistrarSubjectLoadingControl() : new AdminFacultyLoadingModule(); break;
                case "Faculty Management": page = registrarShell ? (UserControl)new RegistrarFacultyManagementControl(ShowPage) : new AdminFacultyLoadingModule(); break;
                case "User Management": page = new UserManagementControl(ShowPage); break;
                case "Subjects": page = new AdminSubjectsControl(); break;
                case "Rooms": page = facultyShell ? (UserControl)new FacultyRoomAssignmentsPageControl(ShowPage) : new RoomManagementControl(); break;
                case "Schedules": page = new AdminScheduleManagementControl(); break;
                case "System Settings": page = new SystemSettings(); break;
                case "System Configuration": page = new SystemSettings(); break;
                case "My Teaching Load": page = new FacultyTeachingLoadPageControl(ShowPage); break;
                case "My Class Schedule": page = new FacultyClassSchedulePageControl(ShowPage); break;
                case "Room Assignments": page = new FacultyRoomAssignmentsPageControl(ShowPage); break;
                case "Room Availability": page = new FacultyRoomAssignmentsPageControl(ShowPage); break;
                case "Schedule Change Request": page = new FacultyScheduleChangePageControl(ShowPage); break;
                case "Overload Request": page = new FacultyOverloadRequestPageControl(ShowPage); break;
                case "Notifications": page = new FacultyNotificationsPageControl(ShowPage); break;
                case "My Profile": page = new FacultyProfilePageControl(ShowPage); break;
                case "Subject Loading": page = new RegistrarSubjectLoadingControl(); break;
                case "Room Assignment": page = new RegistrarRoomAssignmentControl(); break;
                case "Subject Management": page = registrarShell ? (UserControl)new RegistrarSubjectManagementControl() : new AdminSubjectsControl(); break;
                case "Subject Offerings": page = new RegistrarSubjectOfferingsControl(); break;
                case "Section Management": page = new RegistrarSectionManagementControl(); break;
                case "Room Management": page = registrarShell ? (UserControl)new RegistrarRoomManagementControl() : new RoomManagementControl(); break;
                case "Schedule Management": page = registrarShell ? (UserControl)new RegistrarScheduleManagementControl() : new AdminScheduleManagementControl(); break;
                case "Conflict Monitoring": page = new RegistrarConflictMonitoringControl(); break;
                case "Requests & Approvals": page = new RegistrarRequestsApprovalsControl(); break;
                case "Reports": page = registrarShell ? (UserControl)new RegistrarReportsPageControl() : new AdminReportsControl(); break;
                default: page = new PlaceholderControl(name); break;   // replace as each module is built
            }
            page.Dock = DockStyle.Fill;
            if (adminShell != null && !(page is DashBoard) && !(page is FacultyPortalControl) &&
                !(page is DepartmentsProgramsControl) && !(page is AcademicTermsAdminControl) &&
                !(page is AuditLogsAdminControl) && !(page is RegistrarDashboardControl) &&
                !(page is RegistrarSubjectOfferingsControl) &&
                !(page is RegistrarSectionManagementControl) && !(page is RegistrarFacultyManagementControl) &&
                !(page is RegistrarSubjectLoadingControl) && !(page is RegistrarRoomAssignmentControl) &&
                !(page is RegistrarScheduleManagementControl) && !(page is RegistrarConflictMonitoringControl) &&
                !(page is RegistrarRequestsApprovalsControl) && !(page is RegistrarReportsPageControl) &&
                !(page is RegistrarRoomManagementControl) && !(page is RegistrarSubjectManagementControl))
                AdminPageStyle.StyleExistingAdminPage(page);
            pnlContent.Controls.Add(page);
        }

        private static string FacultyActionLabel(string page)
        {
            switch (page)
            {
                case "Dashboard": return "Request Schedule Change";
                case "My Teaching Load": return "Request Overload";
                case "My Class Schedule": return "Request Change";
                case "Rooms": return "Request Room Change";
                case "Room Assignments": return "Request Room Change";
                default: return null;
            }
        }

        private static string FacultyActionTarget(string page)
        {
            return page == "My Teaching Load" ? "Overload Request" : "Schedule Change Request";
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
            public string Building { get { return Room.Building; } }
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
            private readonly TextBox txtBuilding = new TextBox();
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
                ClientSize = new Size(390, 266);
                AddRow("Room name", txtName, 18);
                AddRow("Building", txtBuilding, 54);
                AddRow("Capacity (0 = unknown)", nudCapacity, 90);
                AddRow("Room type", txtType, 126);
                chkActive.Text = "Active and available for scheduling";
                chkActive.Location = new Point(145, 164);
                chkActive.AutoSize = true;
                Controls.Add(chkActive);
                nudCapacity.Minimum = 0;
                nudCapacity.Maximum = 10000;
                txtName.MaxLength = 50;
                txtBuilding.MaxLength = 100;
                txtType.MaxLength = 50;
                txtName.Text = room == null ? "" : room.Name;
                txtBuilding.Text = room == null ? "" : room.Building;
                nudCapacity.Value = room == null ? 0 : room.Capacity;
                txtType.Text = room == null ? "General" : room.RoomType;
                chkActive.Checked = room == null || room.IsActive;
                var save = new Button { Text = "Save", Location = new Point(194, 210), Size = new Size(82, 32), DialogResult = DialogResult.None };
                save.Click += Save_Click;
                var cancel = new Button { Text = "Cancel", Location = new Point(286, 210), Size = new Size(82, 32), DialogResult = DialogResult.Cancel };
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
                    Building = txtBuilding.Text.Trim(),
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
