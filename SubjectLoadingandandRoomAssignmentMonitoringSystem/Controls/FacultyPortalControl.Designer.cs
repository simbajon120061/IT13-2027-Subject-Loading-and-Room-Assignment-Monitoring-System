using System.Drawing;
using System;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class FacultyPortalControl
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl facultyTabs;
        private TabPage tabDashboard, tabTeachingLoad, tabSchedule, tabRoomAssignments, tabRoomAvailability;
        private TabPage tabChangeRequest, tabOverloadRequest, tabNotifications, tabProfile;
        private DataGridView gridDashboardLoad, gridTeachingLoad, gridSchedule, gridAvailability, gridChangeHistory, gridOverloadHistory;
        private FlowLayoutPanel roomCards, notificationCards;
        private ComboBox cboRequestSchedule, cboRequestType, cboRequestRoom, cboRequestDay;
        private ComboBox cboOverloadOffering, cboAvailabilityDay, cboAvailabilityType;
        private DateTimePicker timeRequestStart, timeRequestEnd;
        private TextBox txtRequestReason, txtOverloadReason, txtProfileEmail, txtProfilePhone, txtConsultationHours;
        private TextBox txtNotificationEmail, txtNotificationPhone, txtNotificationHours;
        private Label lblMetricSubjects, lblMetricUnits, lblMetricHours, lblMetricRequests, lblLoadAllocation, lblLoadHours;
        private Label lblLoadBreakdown, lblLoadSections;
        private Label lblDashboardPending, lblDashboardNotification, lblRoomCount, lblScheduleUnits;
        private Label lblRequestCount, lblOverloadRequestCount;
        private Label lblProfileName, lblProfileRole, lblProfileId, lblProfileStatus, lblProfileUnitCap, lblProfileSpecialization, lblProfileInitials;
        private Label lblDashboardPendingTitle, lblDashboardPendingBadge, lblDashboardNotificationTitle;
        private Label lblScheduleCalendarTitle;
        private Label lblOverloadProjection, lblRequestSelectedClass, lblOverloadSelectedUnits;
        private Button btnRequestSubmit, btnOverloadSubmit, btnSaveProfile, btnSaveNotificationProfile, btnScheduleChange, btnMarkNotificationsRead;
        private Panel notificationIdentity;
        private RoundedPanel profileAvatar, profileStatusBadge;
        private RoundedPanel loadProgressTrack, loadProgressFill;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            facultyTabs = new TabControl();
            tabDashboard = new TabPage();
            tabDashboard.Text = "Faculty Dashboard & Teaching Load";
            tabDashboard.BackColor = Color.FromArgb(247, 249, 247);
            tabDashboard.Padding = Padding.Empty;
            tabTeachingLoad = new TabPage();
            tabTeachingLoad.Text = "My Teaching Load";
            tabTeachingLoad.BackColor = Color.FromArgb(247, 249, 247);
            tabTeachingLoad.Padding = Padding.Empty;
            tabSchedule = new TabPage();
            tabSchedule.Text = "My Class Schedule";
            tabSchedule.BackColor = Color.FromArgb(247, 249, 247);
            tabSchedule.Padding = Padding.Empty;
            tabRoomAssignments = new TabPage();
            tabRoomAssignments.Text = "Room Assignment Viewer";
            tabRoomAssignments.BackColor = Color.FromArgb(247, 249, 247);
            tabRoomAssignments.Padding = Padding.Empty;
            tabRoomAvailability = new TabPage();
            tabRoomAvailability.Text = "Room Availability Viewer";
            tabRoomAvailability.BackColor = Color.FromArgb(247, 249, 247);
            tabRoomAvailability.Padding = Padding.Empty;
            tabChangeRequest = new TabPage();
            tabChangeRequest.Text = "Schedule Change Request";
            tabChangeRequest.BackColor = Color.FromArgb(247, 249, 247);
            tabChangeRequest.Padding = Padding.Empty;
            tabOverloadRequest = new TabPage();
            tabOverloadRequest.Text = "Overload Request";
            tabOverloadRequest.BackColor = Color.FromArgb(247, 249, 247);
            tabOverloadRequest.Padding = Padding.Empty;
            tabNotifications = new TabPage();
            tabNotifications.Text = "Notifications";
            tabNotifications.BackColor = Color.FromArgb(247, 249, 247);
            tabNotifications.Padding = Padding.Empty;
            tabProfile = new TabPage();
            tabProfile.Text = "My Profile";
            tabProfile.BackColor = Color.FromArgb(247, 249, 247);
            tabProfile.Padding = Padding.Empty;
            facultyTabs.Dock = DockStyle.Fill;
            facultyTabs.Controls.AddRange(new Control[] { tabDashboard, tabTeachingLoad, tabSchedule, tabRoomAssignments,
                tabChangeRequest, tabOverloadRequest, tabNotifications, tabProfile });
            facultyTabs.Name = "facultyTabs";
            facultyTabs.SelectedIndex = 0;
            Controls.Add(facultyTabs);
            Name = "FacultyPortalControl";
            BackColor = Color.FromArgb(247, 249, 247);
            Size = new Size(980, 700);
        }

        private static Label TextLabel(string text, float size = 9F, bool bold = false)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(36, 48, 46), Margin = new Padding(0) };
        }

        private static RoundedPanel Card(string title, string subtitle = null)
        {
            var card = new RoundedPanel
            {
                Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(16),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = subtitle == null ? 2 : 3,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, subtitle == null ? 26 : 24));
            if (subtitle != null) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var heading = TextLabel(title, 11F, true);
            heading.Dock = DockStyle.Fill; heading.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(heading, 0, 0);
            int bodyRow = 1;
            if (subtitle != null)
            {
                var sub = TextLabel(subtitle, 8.5F);
                sub.Dock = DockStyle.Fill; sub.ForeColor = Color.FromArgb(83, 98, 95); sub.TextAlign = ContentAlignment.TopLeft;
                layout.Controls.Add(sub, 0, 1); bodyRow = 2;
            }
            var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty, Name = "cardBody" };
            layout.Controls.Add(body, 0, bodyRow);
            card.Controls.Add(layout);
            return card;
        }

        private static DataGridView Grid(params string[] headers)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, RowHeadersVisible = false, AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None, GridColor = Color.FromArgb(218, 227, 224),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 38, RowTemplate = { Height = 46 },
                ColumnHeadersDefaultCellStyle = { BackColor = Color.FromArgb(241, 245, 243), ForeColor = Color.FromArgb(57, 71, 68),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Padding = new Padding(8, 0, 0, 0), SelectionBackColor = Color.FromArgb(241, 245, 243),
                    SelectionForeColor = Color.FromArgb(57, 71, 68) },
                DefaultCellStyle = { BackColor = Color.White, ForeColor = Color.FromArgb(35, 45, 43), Font = new Font("Segoe UI", 9F),
                    Padding = new Padding(8, 0, 4, 0), SelectionBackColor = Color.FromArgb(229, 241, 238), SelectionForeColor = Color.FromArgb(24, 45, 42) },
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(249, 251, 250) }
            };
            foreach (string header in headers)
                grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header, Name = header.Replace(" ", ""), SortMode = DataGridViewColumnSortMode.NotSortable });
            return grid;
        }

        private static TableLayoutPanel Columns(int count, params float[] widths)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = count, RowCount = 1, BackColor = Color.FromArgb(247, 249, 247), Margin = Padding.Empty, Padding = Padding.Empty };
            for (int i = 0; i < count; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, widths.Length > i ? widths[i] : 100F / count));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            return table;
        }

        private static TableLayoutPanel Rows(int count, params float[] heights)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = count,
                BackColor = Color.FromArgb(247, 249, 247), Margin = Padding.Empty, Padding = Padding.Empty };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < count; i++) table.RowStyles.Add(new RowStyle(heights.Length > i ? SizeType.Absolute : SizeType.Percent, heights.Length > i ? heights[i] : 100));
            return table;
        }

        private static Panel Body(RoundedPanel card) { return card.Controls[0].Controls[card.Controls[0].Controls.Count - 1] as Panel; }

        private static void AddGrid(RoundedPanel card, DataGridView grid) { Body(card).Controls.Add(grid); }

        private static Button ActionButton(string caption, bool primary = true)
        {
            return new Button { Text = caption, Dock = DockStyle.Fill, Height = 38, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false,
                BackColor = primary ? Color.FromArgb(0, 75, 69) : Color.FromArgb(241, 245, 243),
                ForeColor = primary ? Color.White : Color.FromArgb(35, 55, 51), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                FlatAppearance = { BorderSize = primary ? 0 : 1, BorderColor = Color.FromArgb(193, 207, 203) }, Cursor = Cursors.Hand, Margin = new Padding(0) };
        }

        private static Control Field(string caption, Control input)
        {
            int inputHeight = input is TextBox && ((TextBox)input).Multiline ? Math.Max(76, input.Height) : 38;
            var stack = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 1, RowCount = 2, Height = 22 + inputHeight,
                Margin = new Padding(0, 0, 0, 12), BackColor = Color.White };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 22)); stack.RowStyles.Add(new RowStyle(SizeType.Absolute, inputHeight));
            var label = TextLabel(caption, 8.5F, true); label.Dock = DockStyle.Fill; label.TextAlign = ContentAlignment.MiddleLeft;
            input.Dock = DockStyle.Fill; input.Font = new Font("Segoe UI", 9F); input.Margin = new Padding(0);
            if (input is TextBox) { input.BackColor = Color.FromArgb(248, 250, 249); input.ForeColor = Color.FromArgb(43, 56, 53); }
            if (input is ComboBox) { ((ComboBox)input).DropDownStyle = ComboBoxStyle.DropDownList; input.BackColor = Color.FromArgb(248, 250, 249); }
            stack.Controls.Add(label, 0, 0); stack.Controls.Add(input, 0, 1);
            return stack;
        }

        private static void FitStack(Panel body, FlowLayoutPanel stack)
        {
            stack.Dock = DockStyle.Fill;
            body.Controls.Add(stack);
            Action fit = () =>
            {
                int width = Math.Max(120, stack.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
                foreach (Control child in stack.Controls)
                {
                    child.Width = width;
                }
            };
            body.Resize += (sender, args) => fit();
            stack.SizeChanged += (sender, args) => fit();
            fit();
        }

        private static TableLayoutPanel Metric(string caption, string value, string note, string glyph, Color iconBack,
            Color iconFore, out Label valueLabel)
        {
            var card = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8, Padding = new Padding(14), Margin = Padding.Empty };
            var stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, BackColor = Color.White };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); stack.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38));
            stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            var title = TextLabel(caption, 8.5F, true); title.Dock = DockStyle.Fill; title.TextAlign = ContentAlignment.MiddleLeft;
            var icon = new RoundedPanel { Dock = DockStyle.Fill, BackColor = iconBack, BorderColor = iconBack, CornerRadius = 7, Margin = Padding.Empty };
            var iconLabel = new Label { Text = glyph, Dock = DockStyle.Fill, ForeColor = iconFore, BackColor = Color.Transparent,
                Font = new Font("Segoe MDL2 Assets", 14F), TextAlign = ContentAlignment.MiddleCenter, Margin = Padding.Empty };
            icon.Controls.Add(iconLabel);
            valueLabel = TextLabel(value, 22F, true); valueLabel.Dock = DockStyle.Fill; valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            var detail = TextLabel(note, 8F); detail.Dock = DockStyle.Fill; detail.ForeColor = Color.FromArgb(88, 105, 101); detail.TextAlign = ContentAlignment.MiddleLeft;
            stack.Controls.Add(title, 0, 0); stack.Controls.Add(icon, 1, 0); stack.Controls.Add(valueLabel, 0, 1); stack.SetColumnSpan(valueLabel, 2);
            stack.Controls.Add(detail, 0, 2); stack.SetColumnSpan(detail, 2); card.Controls.Add(stack);
            var outer = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1, BackColor = Color.FromArgb(247, 249, 247), Margin = Padding.Empty };
            outer.Controls.Add(card, 0, 0); return outer;
        }

        private void BuildDashboard()
        {
            var root = Rows(3, 150, 266, 154);
            root.BackColor = Color.White;
            tabDashboard.BackColor = Color.White;
            var metrics = Columns(4, 25, 25, 25, 25);
            metrics.BackColor = Color.White;
            Control subjectsMetric = Metric("Assigned Subjects", "0", "Published assignments", "\uE8F1", Color.FromArgb(220, 235, 231), Color.FromArgb(0, 75, 69), out lblMetricSubjects);
            Control unitsMetric = Metric("Teaching Units", "0", "Regular unit cap", "\uE823", Color.FromArgb(220, 235, 231), Color.FromArgb(0, 75, 69), out lblMetricUnits);
            Control hoursMetric = Metric("Weekly Hours", "0 hrs", "Across assigned classes", "\uE121", Color.FromArgb(220, 235, 231), Color.FromArgb(0, 75, 69), out lblMetricHours);
            Control requestsMetric = Metric("Pending Requests", "0", "Awaiting review", "\uE8A7", Color.FromArgb(255, 242, 199), Color.FromArgb(143, 70, 12), out lblMetricRequests);
            subjectsMetric.Margin = new Padding(0, 0, 8, 0); unitsMetric.Margin = new Padding(4, 0, 4, 0);
            hoursMetric.Margin = new Padding(4, 0, 4, 0); requestsMetric.Margin = new Padding(8, 0, 0, 0);
            metrics.Controls.Add(subjectsMetric, 0, 0); metrics.Controls.Add(unitsMetric, 1, 0);
            metrics.Controls.Add(hoursMetric, 2, 0); metrics.Controls.Add(requestsMetric, 3, 0);
            metrics.Margin = new Padding(0, 0, 0, 16);
            root.Controls.Add(metrics, 0, 0);
            var loadCard = Card("My Official Teaching Load & Room Assignments", "Published by the Office of the University Registrar. Submit a request for any schedule adjustments.");
            gridDashboardLoad = Grid("Subject Code", "Subject Title", "Section", "Schedule", "Assigned Room", "Units / Hrs");
            AddGrid(loadCard, gridDashboardLoad); loadCard.Margin = new Padding(0, 0, 0, 16); root.Controls.Add(loadCard, 0, 1);
            var bottom = Columns(2, 50, 50);
            bottom.BackColor = Color.White;
            var requestCard = Card("My Submitted Requests", "Recent schedule and overload requests");
            requestCard.Margin = new Padding(0, 0, 8, 0);
            var pendingPanel = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 247, 246), BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 6, Padding = new Padding(12) };
            var pendingLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.FromArgb(244, 247, 246) };
            pendingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); pendingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84));
            pendingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); pendingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            lblDashboardPendingTitle = TextLabel("No requests submitted yet.", 9F, true); lblDashboardPendingTitle.AutoSize = false; lblDashboardPendingTitle.Dock = DockStyle.Fill; lblDashboardPendingTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblDashboardPendingBadge = TextLabel("", 7.5F, true); lblDashboardPendingBadge.AutoSize = false; lblDashboardPendingBadge.Dock = DockStyle.Fill;
            lblDashboardPendingBadge.TextAlign = ContentAlignment.MiddleCenter; lblDashboardPendingBadge.BackColor = Color.FromArgb(255, 242, 199); lblDashboardPendingBadge.ForeColor = Color.FromArgb(143, 70, 12);
            lblDashboardPending = TextLabel("Your schedule and overload requests will appear here.", 8.5F); lblDashboardPending.AutoSize = false; lblDashboardPending.Dock = DockStyle.Fill; lblDashboardPending.TextAlign = ContentAlignment.TopLeft; lblDashboardPending.AutoEllipsis = true;
            pendingLayout.Controls.Add(lblDashboardPendingTitle, 0, 0); pendingLayout.Controls.Add(lblDashboardPendingBadge, 1, 0);
            pendingLayout.Controls.Add(lblDashboardPending, 0, 1); pendingLayout.SetColumnSpan(lblDashboardPending, 2);
            pendingPanel.Controls.Add(pendingLayout); Body(requestCard).Controls.Add(pendingPanel);
            var noticeCard = Card("Recent Notifications", "Schedule and request updates");
            noticeCard.Margin = new Padding(8, 0, 0, 0);
            var noticePanel = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 247, 246), BorderColor = Color.FromArgb(244, 247, 246), CornerRadius = 6, Padding = new Padding(12) };
            var noticeLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.FromArgb(244, 247, 246) };
            noticeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42)); noticeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            noticeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28)); noticeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var noticeIcon = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(220, 235, 231), BorderColor = Color.FromArgb(220, 235, 231), CornerRadius = 6 };
            noticeIcon.Controls.Add(new Label { Text = "\uE789", Dock = DockStyle.Fill, Font = new Font("Segoe MDL2 Assets", 13F), ForeColor = Color.FromArgb(0, 75, 69), TextAlign = ContentAlignment.MiddleCenter });
            lblDashboardNotificationTitle = TextLabel("No recent notifications.", 9F, true); lblDashboardNotificationTitle.AutoSize = false; lblDashboardNotificationTitle.Dock = DockStyle.Fill; lblDashboardNotificationTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblDashboardNotification = TextLabel("Schedule and request updates will appear here.", 8.5F); lblDashboardNotification.AutoSize = false; lblDashboardNotification.Dock = DockStyle.Fill; lblDashboardNotification.TextAlign = ContentAlignment.TopLeft; lblDashboardNotification.AutoEllipsis = true;
            noticeLayout.Controls.Add(noticeIcon, 0, 0); noticeLayout.Controls.Add(lblDashboardNotificationTitle, 1, 0);
            noticeLayout.Controls.Add(lblDashboardNotification, 1, 1);
            noticePanel.Controls.Add(noticeLayout); Body(noticeCard).Controls.Add(noticePanel);
            bottom.Controls.Add(requestCard, 0, 0); bottom.Controls.Add(noticeCard, 1, 0); bottom.ColumnStyles[1].SizeType = SizeType.Percent;
            root.Controls.Add(bottom, 0, 2); tabDashboard.Controls.Add(root);
        }

        private void BuildTeachingLoad()
        {
            var root = Rows(2, 172);
            var summary = Columns(2, 67, 33);
            summary.Margin = new Padding(0, 0, 0, 24);
            var allocation = Card("Regular Teaching Load Allocation", "Full-time faculty regular cap is 21 units. Additional subjects require Registrar overload approval.");
            allocation.Margin = new Padding(0, 0, 8, 0);
            var allocBody = Body(allocation);
            var allocStack = Rows(3, 24, 10, 24);
            lblLoadAllocation = TextLabel("0 / 0 Units (0%)", 12F, true); lblLoadAllocation.Dock = DockStyle.Fill; lblLoadAllocation.TextAlign = ContentAlignment.MiddleRight; lblLoadAllocation.ForeColor = Color.FromArgb(0, 75, 69);
            loadProgressTrack = new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(225, 235, 232), BorderColor = Color.FromArgb(225, 235, 232), CornerRadius = 6, Padding = Padding.Empty, Margin = Padding.Empty };
            loadProgressFill = new RoundedPanel { Dock = DockStyle.None, Width = 0, BackColor = Color.FromArgb(0, 75, 69), BorderColor = Color.FromArgb(0, 75, 69), CornerRadius = 6, Padding = Padding.Empty, Margin = Padding.Empty };
            loadProgressTrack.Controls.Add(loadProgressFill);
            loadProgressTrack.SizeChanged += (sender, args) => UpdateLoadProgress();
            lblLoadBreakdown = TextLabel("Lecture: 0 hrs/wk  ·  Laboratory: 0 hrs/wk  ·  No pending overload request", 8F);
            lblLoadBreakdown.Dock = DockStyle.Fill; lblLoadBreakdown.TextAlign = ContentAlignment.MiddleLeft; lblLoadBreakdown.AutoEllipsis = true;
            allocStack.Controls.Add(lblLoadAllocation, 0, 0); allocStack.Controls.Add(loadProgressTrack, 0, 1); allocStack.Controls.Add(lblLoadBreakdown, 0, 2); allocBody.Controls.Add(allocStack);
            var hours = Card("Total Contact Hours");
            hours.Margin = new Padding(8, 0, 0, 0);
            var hoursStack = Rows(2, 48);
            lblLoadHours = TextLabel("0 hrs/wk", 23F, true); lblLoadHours.Dock = DockStyle.Fill; lblLoadHours.TextAlign = ContentAlignment.MiddleLeft;
            lblLoadSections = TextLabel("Across 0 assigned sections", 8.5F); lblLoadSections.Dock = DockStyle.Fill; lblLoadSections.ForeColor = Color.FromArgb(83, 98, 95); lblLoadSections.TextAlign = ContentAlignment.TopLeft;
            hoursStack.Controls.Add(lblLoadHours, 0, 0); hoursStack.Controls.Add(lblLoadSections, 0, 1); Body(hours).Controls.Add(hoursStack);
            summary.Controls.Add(allocation, 0, 0); summary.Controls.Add(hours, 1, 0); root.Controls.Add(summary, 0, 0);
            var assigned = Card("Assigned Subjects — Current Semester", "View published subjects, assigned units, and total weekly teaching hours.");
            gridTeachingLoad = Grid("Code", "Subject Title", "Section", "Schedule", "Room", "Units / Hrs", "Status"); AddGrid(assigned, gridTeachingLoad);
            root.Controls.Add(assigned, 0, 1); tabTeachingLoad.Controls.Add(root);
        }

        private void BuildSchedule()
        {
            var root = Rows(2);
            root.RowStyles[0].SizeType = SizeType.Percent;
            root.RowStyles[0].Height = 100;
            root.RowStyles[1].SizeType = SizeType.Absolute;
            root.RowStyles[1].Height = 78;
            var calendar = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(8), BackColor = Color.White,
                BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8, Margin = new Padding(0, 0, 0, 12) };
            var calendarLayout = Rows(2, 48);
            var calendarHeader = Columns(2, 70, 30);
            var scheduleCopy = Rows(2, 22);
            lblScheduleCalendarTitle = TextLabel("My Class Schedule", 11F, true); lblScheduleCalendarTitle.Dock = DockStyle.Fill; lblScheduleCalendarTitle.TextAlign = ContentAlignment.MiddleLeft;
            var scheduleDescription = TextLabel("View personal teaching schedules by day, week, or semester.", 8F);
            scheduleDescription.Dock = DockStyle.Fill; scheduleDescription.TextAlign = ContentAlignment.TopLeft; scheduleDescription.ForeColor = Color.FromArgb(83, 98, 95);
            lblScheduleUnits = TextLabel("0 Units · 0 Weekly Hours", 8F); lblScheduleUnits.Dock = DockStyle.Fill; lblScheduleUnits.TextAlign = ContentAlignment.MiddleRight; lblScheduleUnits.ForeColor = Color.FromArgb(83, 98, 95);
            scheduleCopy.Controls.Add(lblScheduleCalendarTitle, 0, 0); scheduleCopy.Controls.Add(scheduleDescription, 0, 1);
            calendarHeader.Controls.Add(scheduleCopy, 0, 0); calendarHeader.Controls.Add(lblScheduleUnits, 1, 0);
            gridSchedule = Grid("Time", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat");
            gridSchedule.Columns[0].FillWeight = 72F;
            for (int i = 1; i < gridSchedule.Columns.Count; i++) gridSchedule.Columns[i].FillWeight = 145F;
            gridSchedule.Columns[0].DefaultCellStyle.Font = new Font("Consolas", 8F);
            gridSchedule.ColumnHeadersHeight = 28;
            gridSchedule.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            gridSchedule.RowTemplate.Height = 54;
            gridSchedule.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridSchedule.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            gridSchedule.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            gridSchedule.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            calendarLayout.Controls.Add(calendarHeader, 0, 0); calendarLayout.Controls.Add(gridSchedule, 0, 1); calendar.Controls.Add(calendarLayout); root.Controls.Add(calendar, 0, 0);
            var footer = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(12), BackColor = Color.White,
                BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8, Margin = Padding.Empty };
            var row = Columns(2, 78, 22);
            var footerCopy = Rows(2, 22);
            var footerTitle = TextLabel("Room Availability Viewer (Read-Only)", 10F, true); footerTitle.Dock = DockStyle.Fill; footerTitle.TextAlign = ContentAlignment.MiddleLeft;
            var info = TextLabel("Check open rooms before submitting a schedule change request. Review available rooms and time slots.", 8F); info.Dock = DockStyle.Fill; info.TextAlign = ContentAlignment.TopLeft; info.ForeColor = Color.FromArgb(83, 98, 95); info.AutoEllipsis = true;
            footerCopy.Controls.Add(footerTitle, 0, 0); footerCopy.Controls.Add(info, 0, 1);
            btnScheduleChange = ActionButton("Submit Change Request", false); btnScheduleChange.Height = 36;
            var buttonHost = Rows(3, 13, 28, 13); buttonHost.Controls.Add(btnScheduleChange, 0, 1);
            row.Controls.Add(footerCopy, 0, 0); row.Controls.Add(buttonHost, 1, 0); footer.Controls.Add(row); root.Controls.Add(footer, 0, 1);
            tabSchedule.Controls.Add(root);
        }

        private void BuildRoomAssignments()
        {
            combinedRoomsRoot = Rows(2, 280);
            roomPageViewport = new Panel { Dock = DockStyle.Fill, AutoScroll = false, Margin = Padding.Empty,
                BackColor = Color.FromArgb(247, 249, 247) };
            roomPageViewport.Controls.Add(combinedRoomsRoot);
            roomPageViewport.ClientSizeChanged += (sender, args) => LayoutRoomAssignments();
            var assigned = Card("My Room Assignments", "Published classrooms and laboratories for your assigned subjects.");
            assigned.Margin = new Padding(0, 0, 0, 12);
            assigned.Padding = new Padding(12);
            ((TableLayoutPanel)assigned.Controls[0]).RowStyles[1].Height = 20;
            roomCards = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = false, WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.FromArgb(247, 249, 247), Padding = new Padding(0), Margin = Padding.Empty };
            roomCards.ClientSizeChanged += (sender, args) => LayoutRoomAssignments();
            roomCardPager = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Margin = Padding.Empty, Padding = Padding.Empty, Visible = false };
            previousRoomPage = new Button { Text = "Previous rooms", AutoSize = true, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F), Margin = new Padding(8, 2, 0, 0) };
            nextRoomPage = new Button { Text = "Next rooms", AutoSize = true, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F), Margin = new Padding(8, 2, 0, 0) };
            roomCardPageLabel = TextLabel("", 8F);
            roomCardPageLabel.Margin = new Padding(0, 7, 0, 0);
            previousRoomPage.Click += (sender, args) => { roomCardPage--; LayoutRoomAssignments(); };
            nextRoomPage.Click += (sender, args) => { roomCardPage++; LayoutRoomAssignments(); };
            roomCardPager.Controls.Add(nextRoomPage);
            roomCardPager.Controls.Add(previousRoomPage);
            roomCardPager.Controls.Add(roomCardPageLabel);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                int previewWidth = Math.Max(300, (Size.Width - 32) / 2);
                roomCards.Controls.Add(CreateRoomAssignmentCard("LAB-204", new RoomRecord { Name = "LAB-204", Capacity = 40, RoomType = "Computer Lab" },
                    "CS 304 — Operating Systems (BSCS-3A)\nMon/Wed · 10:00–11:30 AM", previewWidth,
                    "Science & Tech Wing · 2nd Floor", "Equipment: Linux/Windows Dual-Boot, Projector, Gigabit LAN"));
                roomCards.Controls.Add(CreateRoomAssignmentCard("LAB-206", new RoomRecord { Name = "LAB-206", Capacity = 40, RoomType = "Computer Lab" },
                    "CS 202 — Data Structures (BSCS-2A & 2B)\nMon–Thu · 01:00–02:30 PM", previewWidth,
                    "Science & Tech Wing · 2nd Floor", "Equipment: JetBrains IDE Suite, Smart Display, Whiteboard"));
                roomCards.Controls.Add(CreateRoomAssignmentCard("RM-302", new RoomRecord { Name = "RM-302", Capacity = 45, RoomType = "Lecture Room" },
                    "CS 401 — Artificial Intelligence (BSCS-4A)\nTue/Thu · 08:30–10:00 AM", previewWidth,
                    "Main Academic Building · 3rd Floor", "Equipment: HDMI Projector, Wireless Mic, Dual Whiteboards"));
                roomCards.Controls.Add(CreateRoomAssignmentCard("RM-305", new RoomRecord { Name = "RM-305", Capacity = 45, RoomType = "Lecture Room" },
                    "CS 307 — Software Engineering I (BSCS-3B)\nFri · 08:30–11:30 AM", previewWidth,
                    "Main Academic Building · 3rd Floor", "Equipment: HDMI Projector, Movable Collaborative Tables"));
            }
            var assignmentBody = Rows(2);
            assignmentBody.BackColor = Color.White;
            assignmentBody.RowStyles[0].SizeType = SizeType.Percent;
            assignmentBody.RowStyles[0].Height = 100;
            assignmentBody.RowStyles[1].SizeType = SizeType.AutoSize;
            assignmentBody.Controls.Add(roomCards, 0, 0);
            assignmentBody.Controls.Add(roomCardPager, 0, 1);
            Body(assigned).Controls.Add(assignmentBody);
            combinedRoomsRoot.Controls.Add(assigned, 0, 0);
            tabRoomAssignments.Controls.Add(roomPageViewport);
        }

        private void BuildRoomAvailability()
        {
            var root = Rows(3, 52, 12);
            var filter = new RoundedPanel
            {
                Name = "availabilityFilterBar", Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(12, 8, 12, 8),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var line = new TableLayoutPanel
            {
                Name = "availabilityFilterLayout", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Margin = Padding.Empty, Padding = Padding.Empty, BackColor = Color.White
            };
            line.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            line.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
            line.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            line.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            cboAvailabilityDay = new ComboBox
            {
                Name = "cboAvailabilityDay", Anchor = AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList,
                DropDownWidth = 190,
                Font = new Font("Segoe UI", 9F), BackColor = Color.FromArgb(248, 250, 249), Margin = new Padding(0, 1, 12, 1),
                Items = { "All Days (Mon–Fri)", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" }, SelectedIndex = 0
            };
            cboAvailabilityType = new ComboBox
            {
                Name = "cboAvailabilityType", Anchor = AnchorStyles.Left | AnchorStyles.Right, DropDownStyle = ComboBoxStyle.DropDownList,
                DropDownWidth = 220,
                Font = new Font("Segoe UI", 9F), BackColor = Color.FromArgb(248, 250, 249), Margin = new Padding(0, 1, 0, 1),
                Items = { "All Room Types", "Lecture Room", "Computer Lab", "Hardware Lab" }, SelectedIndex = 0
            };
            lblRoomCount = TextLabel("Showing 0 open room slots", 8.5F);
            lblRoomCount.AutoSize = false;
            lblRoomCount.AutoEllipsis = true;
            lblRoomCount.Dock = DockStyle.Fill; lblRoomCount.TextAlign = ContentAlignment.MiddleRight; lblRoomCount.ForeColor = Color.FromArgb(83, 98, 95);
            line.Controls.Add(cboAvailabilityDay, 0, 0); line.Controls.Add(cboAvailabilityType, 1, 0); line.Controls.Add(lblRoomCount, 2, 0);
            filter.Controls.Add(line); root.Controls.Add(filter, 0, 0);

            var list = Card("Open Campus Rooms", "Check available rooms before submitting a schedule change request to the Registrar.");
            list.Name = "openCampusRoomsCard";
            list.Padding = new Padding(12);
            ((TableLayoutPanel)list.Controls[0]).RowStyles[1].Height = 22;
            gridAvailability = Grid("Room", "Type & Wing", "Capacity", "Open Time Slots", "Status", "Action");
            gridAvailability.Name = "gridAvailability";
            gridAvailability.ColumnHeadersHeight = 36;
            gridAvailability.RowTemplate.Height = 38;
            gridAvailability.Columns[0].FillWeight = 12F;
            gridAvailability.Columns[1].FillWeight = 25F;
            gridAvailability.Columns[2].FillWeight = 12F;
            gridAvailability.Columns[3].FillWeight = 26F;
            gridAvailability.Columns[4].FillWeight = 12F;
            gridAvailability.Columns.RemoveAt(5);
            gridAvailability.Columns.Add(new DataGridViewLinkColumn
            {
                Name = "Action", HeaderText = "Action", Text = "Request Slot", UseColumnTextForLinkValue = true,
                FillWeight = 13F, SortMode = DataGridViewColumnSortMode.NotSortable, TrackVisitedState = false,
                LinkColor = Color.FromArgb(0, 75, 69), ActiveLinkColor = Color.FromArgb(0, 75, 69),
                VisitedLinkColor = Color.FromArgb(0, 75, 69), LinkBehavior = LinkBehavior.NeverUnderline,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) }
            });
            gridAvailability.Columns[0].DefaultCellStyle.Font = new Font("Consolas", 8.5F);
            gridAvailability.Columns[3].DefaultCellStyle.Font = new Font("Consolas", 8F);
            gridAvailability.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            AddGrid(list, gridAvailability);
            root.Controls.Add(list, 0, 2);

            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                lblRoomCount.Text = "Showing 5 open room slots";
                gridAvailability.Rows.Add("LAB-206", "Computer Lab · Science Wing", "40 workstations", "Mon/Wed 03:00–04:30 PM", "Available", "Request Slot");
                gridAvailability.Rows.Add("RM-305", "Lecture Room · Main Bldg", "45 seats", "Tue/Thu 10:00–11:30 AM", "Available", "Request Slot");
                gridAvailability.Rows.Add("RM-301", "Lecture Room · Main Bldg", "40 seats", "Fri 08:30–11:30 AM", "Available", "Request Slot");
                gridAvailability.Rows.Add("LAB-108", "Embedded Lab · Eng. Wing", "35 workstations", "Thu 02:30–04:30 PM", "Available", "Request Slot");
                gridAvailability.Rows.Add("AUD-101", "Auditorium · Ground Floor", "120 seats", "Fri 01:00–05:00 PM", "Available", "Request Slot");
            }
            // Availability is deliberately read-only. A faculty member may submit a
            // request for an open slot, but cannot alter an existing room assignment.
            combinedRoomsRoot.Controls.Add(root, 0, 1);
        }

        private void BuildChangeRequest()
        {
            var root = new TableLayoutPanel
            {
                Name = "scheduleChangeRequestLayout", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2,
                Padding = new Padding(24, 24, 24, 0), Margin = Padding.Empty, BackColor = Color.FromArgb(247, 249, 247)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 520F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var form = new RoundedPanel
            {
                Name = "submitRequestCard", Dock = DockStyle.Top, Height = 520, Margin = Padding.Empty, Padding = new Padding(18),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var formLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var formTitle = TextLabel("Schedule Change Request", 11F, true);
            formTitle.Dock = DockStyle.Fill; formTitle.TextAlign = ContentAlignment.MiddleLeft;
            var formSubtitle = TextLabel("Submit requests for changes in class schedules.", 8.5F);
            formSubtitle.Dock = DockStyle.Fill; formSubtitle.ForeColor = Color.FromArgb(83, 98, 95); formSubtitle.TextAlign = ContentAlignment.TopLeft;
            var formDivider = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(193, 207, 203), Margin = new Padding(0, 0, 0, 8) };
            var formBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(0, 10, 0, 0) };
            formLayout.Controls.Add(formTitle, 0, 0); formLayout.Controls.Add(formSubtitle, 0, 1);
            formLayout.Controls.Add(formDivider, 0, 2); formLayout.Controls.Add(formBody, 0, 3); form.Controls.Add(formLayout);

            cboRequestType = new ComboBox { Name = "cboRequestType", Items = { "Schedule Change Request", "Room Swap" }, SelectedIndex = 0 };
            cboRequestSchedule = new ComboBox { Name = "cboRequestSchedule", Items = { "CS 304 · BSCS-3A (Mon/Wed 10:00–11:30 AM)" }, SelectedIndex = 0 };
            cboRequestDay = new ComboBox { Name = "cboRequestDay", Items = { "Mon/Wed", "Tue/Thu", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" }, SelectedIndex = 0 };
            cboRequestRoom = new ComboBox { Name = "cboRequestRoom", Items = { "LAB-206", "LAB-204", "RM-305" }, SelectedIndex = 0 };
            timeRequestStart = new DateTimePicker { Name = "timeRequestStart", Format = DateTimePickerFormat.Custom, CustomFormat = "hh:mm tt", ShowUpDown = true, Value = DateTime.Today.AddHours(10) };
            timeRequestEnd = new DateTimePicker { Name = "timeRequestEnd", Format = DateTimePickerFormat.Custom, CustomFormat = "hh:mm tt", ShowUpDown = true, Value = DateTime.Today.AddHours(11).AddMinutes(30) };
            txtRequestReason = new TextBox { Name = "txtRequestReason", Multiline = true, Height = 74, ScrollBars = ScrollBars.Vertical };
            lblRequestSelectedClass = TextLabel("Select a class", 8F); lblRequestSelectedClass.Height = 20; lblRequestSelectedClass.Visible = false;

            var fields = new TableLayoutPanel { Name = "requestFieldsLayout", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            Control categoryField = Field("Request Category", cboRequestType); categoryField.Dock = DockStyle.Fill; categoryField.Margin = Padding.Empty;
            Control scheduleField = Field("Subject & Section", cboRequestSchedule); scheduleField.Dock = DockStyle.Fill; scheduleField.Margin = Padding.Empty;
            Control reasonField = Field("Reason for Request", txtRequestReason); reasonField.Dock = DockStyle.Fill; reasonField.Margin = Padding.Empty;

            var preferenceLayout = new TableLayoutPanel { Name = "preferredSlotLayout", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            preferenceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            preferenceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            preferenceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            preferenceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            var preferenceTitle = TextLabel("Preferred Time / Room", 8.5F, true); preferenceTitle.Dock = DockStyle.Fill; preferenceTitle.TextAlign = ContentAlignment.MiddleLeft;
            var preferenceLabels = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            preferenceLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            preferenceLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            preferenceLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            preferenceLabels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            string[] preferenceCaptions = { "Days", "Start", "End", "Room" };
            for (int i = 0; i < preferenceCaptions.Length; i++)
            {
                var caption = TextLabel(preferenceCaptions[i], 7.5F, true); caption.Dock = DockStyle.Fill;
                caption.ForeColor = Color.FromArgb(83, 98, 95); preferenceLabels.Controls.Add(caption, i, 0);
            }
            var preferenceInputs = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            preferenceInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            preferenceInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            preferenceInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            preferenceInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            foreach (Control input in new Control[] { cboRequestDay, timeRequestStart, timeRequestEnd, cboRequestRoom })
            {
                input.Dock = DockStyle.Fill; input.Font = new Font("Segoe UI", 8F); input.Margin = new Padding(0, 0, 5, 0);
                if (input is ComboBox) { ((ComboBox)input).DropDownStyle = ComboBoxStyle.DropDownList; input.BackColor = Color.FromArgb(248, 250, 249); }
            }
            preferenceInputs.Controls.Add(cboRequestDay, 0, 0); preferenceInputs.Controls.Add(timeRequestStart, 1, 0);
            preferenceInputs.Controls.Add(timeRequestEnd, 2, 0); preferenceInputs.Controls.Add(cboRequestRoom, 3, 0);
            preferenceLayout.Controls.Add(preferenceTitle, 0, 0); preferenceLayout.Controls.Add(preferenceLabels, 0, 1); preferenceLayout.Controls.Add(preferenceInputs, 0, 2);

            btnRequestSubmit = ActionButton("Submit Request to Registrar"); btnRequestSubmit.Height = 38; btnRequestSubmit.Margin = Padding.Empty;
            fields.Controls.Add(categoryField, 0, 0); fields.Controls.Add(scheduleField, 0, 2);
            fields.Controls.Add(preferenceLayout, 0, 4); fields.Controls.Add(reasonField, 0, 6); fields.Controls.Add(btnRequestSubmit, 0, 8);
            formBody.Controls.Add(fields);

            var history = new RoundedPanel
            {
                Name = "requestHistoryCard", Dock = DockStyle.Top, Height = 270, Margin = Padding.Empty, Padding = new Padding(0),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var historyLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            historyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var historyHeader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.White,
                Padding = new Padding(16, 8, 16, 4), Margin = Padding.Empty };
            historyHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F)); historyHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            historyHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); historyHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            var historyTitle = TextLabel("My Request History", 11F, true); historyTitle.Dock = DockStyle.Fill; historyTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblRequestCount = TextLabel("0 requests submitted", 8F); lblRequestCount.Dock = DockStyle.Fill; lblRequestCount.TextAlign = ContentAlignment.MiddleRight;
            lblRequestCount.ForeColor = Color.FromArgb(83, 98, 95);
            var historySubtitle = TextLabel("Previous schedule adjustments and room change requests.", 8F);
            historySubtitle.Dock = DockStyle.Fill; historySubtitle.TextAlign = ContentAlignment.MiddleLeft; historySubtitle.ForeColor = Color.FromArgb(83, 98, 95);
            historyHeader.Controls.Add(historyTitle, 0, 0); historyHeader.Controls.Add(lblRequestCount, 1, 0);
            historyHeader.Controls.Add(historySubtitle, 0, 1); historyHeader.SetColumnSpan(historySubtitle, 2);
            gridChangeHistory = Grid("Date", "Type", "Details", "Status");
            gridChangeHistory.Name = "gridChangeHistory"; gridChangeHistory.ColumnHeadersHeight = 34; gridChangeHistory.RowTemplate.Height = 56;
            gridChangeHistory.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridChangeHistory.Columns[0].FillWeight = 19F; gridChangeHistory.Columns[1].FillWeight = 21F;
            gridChangeHistory.Columns[2].FillWeight = 40F; gridChangeHistory.Columns[3].FillWeight = 20F;
            gridChangeHistory.Columns[0].DefaultCellStyle.Font = new Font("Consolas", 8F);
            gridChangeHistory.Columns[1].DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            gridChangeHistory.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            historyLayout.Controls.Add(historyHeader, 0, 0); historyLayout.Controls.Add(gridChangeHistory, 0, 1); history.Controls.Add(historyLayout);

            root.Controls.Add(form, 0, 0); root.Controls.Add(history, 2, 0);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                lblRequestCount.Text = "3 requests submitted";
                gridChangeHistory.Rows.Add("Dec 09,\n2026", "Overload", "CS 402 Machine Learning (+3 units)", "Pending");
                gridChangeHistory.Rows.Add("Nov 28,\n2026", "Room Swap", "CS 202 moved to LAB-206 for IDE setup", "Approved");
                gridChangeHistory.Rows.Add("Nov 14,\n2026", "Schedule\nChange", "CS 304 move to 07:30 AM (Section conflict)", "Rejected");
            }
            tabChangeRequest.Controls.Add(root);
        }

        private void BuildOverloadRequest()
        {
            var root = new TableLayoutPanel
            {
                Name = "overloadRequestLayout", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2,
                Padding = new Padding(24, 24, 24, 0), Margin = Padding.Empty, BackColor = Color.FromArgb(247, 249, 247)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 500F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var form = new RoundedPanel
            {
                Name = "overloadRequestFormCard", Dock = DockStyle.Top, Height = 500, Margin = Padding.Empty, Padding = new Padding(18),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var formLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var formTitle = TextLabel("Overload Request", 11F, true);
            formTitle.Dock = DockStyle.Fill; formTitle.TextAlign = ContentAlignment.MiddleLeft;
            var formSubtitle = TextLabel("Submit a request for an additional teaching load, if applicable.", 8.5F);
            formSubtitle.Dock = DockStyle.Fill; formSubtitle.ForeColor = Color.FromArgb(83, 98, 95); formSubtitle.TextAlign = ContentAlignment.TopLeft;
            var formDivider = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(193, 207, 203), Margin = new Padding(0, 0, 0, 8) };
            var formBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(0, 10, 0, 0) };
            formLayout.Controls.Add(formTitle, 0, 0); formLayout.Controls.Add(formSubtitle, 0, 1);
            formLayout.Controls.Add(formDivider, 0, 2); formLayout.Controls.Add(formBody, 0, 3); form.Controls.Add(formLayout);

            cboOverloadOffering = new ComboBox
            {
                Name = "cboOverloadOffering", Items = { "CS 402 · Machine Learning (BSCS-4A, 3 units)" }, SelectedIndex = 0
            };
            lblOverloadProjection = TextLabel("24 / 27 Max Units", 9F, true);
            lblOverloadProjection.Dock = DockStyle.Fill; lblOverloadProjection.TextAlign = ContentAlignment.MiddleRight;
            lblOverloadProjection.ForeColor = Color.FromArgb(100, 56, 0); lblOverloadProjection.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            lblOverloadSelectedUnits = TextLabel("3 Units (+3 Overload)", 8.5F);
            lblOverloadSelectedUnits.Dock = DockStyle.Fill; lblOverloadSelectedUnits.TextAlign = ContentAlignment.MiddleLeft;
            lblOverloadSelectedUnits.ForeColor = Color.FromArgb(67, 78, 76);
            txtOverloadReason = new TextBox { Name = "txtOverloadReason", Multiline = true, Height = 76, ScrollBars = ScrollBars.Vertical };

            var fields = new TableLayoutPanel { Name = "overloadFieldsLayout", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));

            var projectionPanel = new RoundedPanel
            {
                Name = "projectedLoadPanel", Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(10, 4, 10, 4),
                BackColor = Color.FromArgb(255, 242, 199), BorderColor = Color.FromArgb(255, 242, 199), CornerRadius = 7
            };
            var projectionLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent, Margin = Padding.Empty, Padding = Padding.Empty };
            projectionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F)); projectionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            var projectionCaption = TextLabel("Projected Load with Request", 8F, true);
            projectionCaption.Dock = DockStyle.Fill; projectionCaption.TextAlign = ContentAlignment.MiddleLeft; projectionCaption.ForeColor = Color.FromArgb(100, 56, 0);
            projectionLayout.Controls.Add(projectionCaption, 0, 0); projectionLayout.Controls.Add(lblOverloadProjection, 1, 0); projectionPanel.Controls.Add(projectionLayout);

            Control offeringField = Field("Subject Offering", cboOverloadOffering); offeringField.Dock = DockStyle.Fill; offeringField.Margin = Padding.Empty;
            var unitsField = new TableLayoutPanel { Name = "additionalUnitsField", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            unitsField.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            unitsField.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); unitsField.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            var unitsCaption = TextLabel("Additional Units Requested", 8.5F, true); unitsCaption.Dock = DockStyle.Fill; unitsCaption.TextAlign = ContentAlignment.MiddleLeft;
            var unitsValue = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 10, 0), Margin = Padding.Empty,
                BackColor = Color.FromArgb(244, 247, 246), BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 6 };
            unitsValue.Controls.Add(lblOverloadSelectedUnits);
            unitsField.Controls.Add(unitsCaption, 0, 0); unitsField.Controls.Add(unitsValue, 0, 1);

            Control justificationField = Field("Justification", txtOverloadReason); justificationField.Dock = DockStyle.Fill; justificationField.Margin = Padding.Empty;
            btnOverloadSubmit = ActionButton("Submit Overload Request"); btnOverloadSubmit.Height = 38; btnOverloadSubmit.Margin = Padding.Empty;
            fields.Controls.Add(projectionPanel, 0, 0); fields.Controls.Add(offeringField, 0, 2);
            fields.Controls.Add(unitsField, 0, 4); fields.Controls.Add(justificationField, 0, 6); fields.Controls.Add(btnOverloadSubmit, 0, 8);
            formBody.Controls.Add(fields);

            var history = new RoundedPanel
            {
                Name = "overloadHistoryCard", Dock = DockStyle.Top, Height = 218, Margin = Padding.Empty, Padding = Padding.Empty,
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var historyLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F)); historyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var historyHeader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(16, 8, 16, 4), Margin = Padding.Empty };
            historyHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F)); historyHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            historyHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); historyHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            var historyTitle = TextLabel("My Overload Requests", 11F, true); historyTitle.Dock = DockStyle.Fill; historyTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblOverloadRequestCount = TextLabel("2 requests", 8F); lblOverloadRequestCount.Dock = DockStyle.Fill;
            lblOverloadRequestCount.TextAlign = ContentAlignment.MiddleRight; lblOverloadRequestCount.ForeColor = Color.FromArgb(83, 98, 95);
            var historySubtitle = TextLabel("Track pending and reviewed overload requests.", 8F);
            historySubtitle.Dock = DockStyle.Fill; historySubtitle.TextAlign = ContentAlignment.MiddleLeft; historySubtitle.ForeColor = Color.FromArgb(83, 98, 95);
            historyHeader.Controls.Add(historyTitle, 0, 0); historyHeader.Controls.Add(lblOverloadRequestCount, 1, 0);
            historyHeader.Controls.Add(historySubtitle, 0, 1); historyHeader.SetColumnSpan(historySubtitle, 2);
            gridOverloadHistory = Grid("Term", "Subject & Section", "Overload", "Status");
            gridOverloadHistory.Name = "gridOverloadHistory"; gridOverloadHistory.ColumnHeadersHeight = 34; gridOverloadHistory.RowTemplate.Height = 60;
            gridOverloadHistory.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridOverloadHistory.Columns[0].FillWeight = 16F; gridOverloadHistory.Columns[1].FillWeight = 35F;
            gridOverloadHistory.Columns[2].FillWeight = 25F; gridOverloadHistory.Columns[3].FillWeight = 24F;
            gridOverloadHistory.Columns[0].DefaultCellStyle.Font = new Font("Consolas", 8F);
            gridOverloadHistory.Columns[2].DefaultCellStyle.Font = new Font("Consolas", 8F);
            gridOverloadHistory.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            historyLayout.Controls.Add(historyHeader, 0, 0); historyLayout.Controls.Add(gridOverloadHistory, 0, 1); history.Controls.Add(historyLayout);

            root.Controls.Add(form, 0, 0); root.Controls.Add(history, 2, 0);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                gridOverloadHistory.Rows.Add("AY 26–27\n1st", "CS 402 · Machine Learning\nBSCS-4A", "+3 units (24 total)", "Pending Registrar");
                gridOverloadHistory.Rows.Add("AY 25–26\n2nd", "CS 499 · Capstone Advising\nBSCS-4B", "+3 units (24 total)", "Approved");
            }
            tabOverloadRequest.Controls.Add(root);
        }

        private void BuildNotifications()
        {
            var root = new TableLayoutPanel
            {
                Name = "notificationsPageLayout", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Padding = new Padding(24), Margin = Padding.Empty, BackColor = Color.FromArgb(247, 249, 247)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var notes = new RoundedPanel
            {
                Name = "notificationsCard", Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = Padding.Empty,
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var notesLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            notesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            notesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F)); notesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var notesHeader = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
                BackColor = Color.White, Padding = new Padding(16, 8, 16, 8), Margin = Padding.Empty };
            notesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F)); notesHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            notesHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); notesHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var notesTitle = TextLabel("Notifications", 11F, true);
            notesTitle.Dock = DockStyle.Fill; notesTitle.TextAlign = ContentAlignment.MiddleLeft; notesTitle.UseMnemonic = false;
            var notesSubtitle = TextLabel("Receive announcements, schedule updates, and request status notifications.", 8F);
            notesSubtitle.Dock = DockStyle.Fill; notesSubtitle.TextAlign = ContentAlignment.TopLeft; notesSubtitle.ForeColor = Color.FromArgb(83, 98, 95);
            btnMarkNotificationsRead = new Button
            {
                Name = "btnMarkNotificationsRead", Text = "Mark all as read", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
                BackColor = Color.White, ForeColor = Color.FromArgb(0, 75, 69), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight, Cursor = Cursors.Hand, Margin = Padding.Empty,
                UseVisualStyleBackColor = false, FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(244, 248, 247) }
            };
            notesHeader.Controls.Add(notesTitle, 0, 0); notesHeader.Controls.Add(notesSubtitle, 0, 1);
            notesHeader.Controls.Add(btnMarkNotificationsRead, 1, 0); notesHeader.SetRowSpan(btnMarkNotificationsRead, 2);
            var notesBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(16, 0, 16, 10) };
            notificationCards = new FlowLayoutPanel
            {
                Name = "notificationCards", Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                AutoScroll = true, BackColor = Color.White, Padding = Padding.Empty, Margin = Padding.Empty
            };
            notificationCards.SizeChanged += (sender, args) => ResizeNotificationCards();
            notesBody.Controls.Add(notificationCards);
            notesLayout.Controls.Add(notesHeader, 0, 0); notesLayout.Controls.Add(notesBody, 0, 1); notes.Controls.Add(notesLayout);

            var profile = new RoundedPanel
            {
                Name = "notificationProfileCard", Dock = DockStyle.Top, Height = 403, Margin = Padding.Empty, Padding = new Padding(16),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var profileLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            profileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            profileLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            notificationIdentity = new Panel { Name = "notificationIdentity", Dock = DockStyle.Fill, Height = 70, BackColor = Color.White, Margin = Padding.Empty };
            var profileDivider = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(193, 207, 203), Margin = new Padding(0, 4, 0, 8) };
            var profileBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(0, 12, 0, 0) };
            profileLayout.Controls.Add(notificationIdentity, 0, 0); profileLayout.Controls.Add(profileDivider, 0, 1); profileLayout.Controls.Add(profileBody, 0, 2);
            profile.Controls.Add(profileLayout);

            txtNotificationEmail = new TextBox { Name = "txtNotificationEmail" };
            txtNotificationPhone = new TextBox { Name = "txtNotificationPhone" };
            txtNotificationHours = new TextBox { Name = "txtNotificationHours" };
            var preferences = new TableLayoutPanel { Name = "notificationPreferencesLayout", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            preferences.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            Control emailField = Field("Institutional Email", txtNotificationEmail); emailField.Dock = DockStyle.Fill; emailField.Margin = Padding.Empty;
            Control phoneField = Field("Contact Number", txtNotificationPhone); phoneField.Dock = DockStyle.Fill; phoneField.Margin = Padding.Empty;
            Control hoursField = Field("Preferred Consultation Hours", txtNotificationHours); hoursField.Dock = DockStyle.Fill; hoursField.Margin = Padding.Empty;
            btnSaveNotificationProfile = ActionButton("Update Contact Info"); btnSaveNotificationProfile.Height = 38; btnSaveNotificationProfile.Margin = Padding.Empty;
            preferences.Controls.Add(emailField, 0, 0); preferences.Controls.Add(phoneField, 0, 2);
            preferences.Controls.Add(hoursField, 0, 4); preferences.Controls.Add(btnSaveNotificationProfile, 0, 6);
            profileBody.Controls.Add(preferences);

            root.Controls.Add(notes, 0, 0); root.Controls.Add(profile, 2, 0); tabNotifications.Controls.Add(root);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                SetProfileIdentity(notificationIdentity, new Faculty { UserId = 2019, FullName = "Dr. Elena Reyes", DepartmentName = "Computer Science" });
                AddNotification("1st Semester Schedule Published", "Registrar Clarissa Ramos finalized room assignments for BSCS-2A, BSCS-3A, and BSCS-4A.", "2h ago");
                AddNotification("Room Swap Approved — CS 202", "Your request to move CS 202 to LAB-206 has been approved by the Registrar.", "Nov 28");
                txtNotificationEmail.Text = "e.reyes@stclaire.edu";
                txtNotificationPhone.Text = "+63 917 555 0148";
                txtNotificationHours.Text = "Mon/Wed 02:30 PM – 04:00 PM";
            }
        }

        private void BuildProfile()
        {
            var root = new TableLayoutPanel
            {
                Name = "facultyProfileLayout", Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1,
                Padding = new Padding(24), Margin = Padding.Empty, BackColor = Color.FromArgb(247, 249, 247)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var summary = new RoundedPanel
            {
                Name = "facultyProfileSummaryCard", Dock = DockStyle.Top, Height = 240, Margin = Padding.Empty, Padding = new Padding(18),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var summaryLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var summaryIdentity = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            summaryIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
            summaryIdentity.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            summaryIdentity.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            profileAvatar = new RoundedPanel { Name = "profileAvatar", Width = 56, Height = 56, Anchor = AnchorStyles.None,
                CornerRadius = 28, BackColor = Color.FromArgb(153, 83, 0), BorderColor = Color.FromArgb(153, 83, 0), Margin = Padding.Empty, Padding = Padding.Empty };
            lblProfileInitials = TextLabel("ER", 12F, true); lblProfileInitials.Dock = DockStyle.Fill; lblProfileInitials.AutoSize = false;
            lblProfileInitials.TextAlign = ContentAlignment.MiddleCenter; lblProfileInitials.ForeColor = Color.White;
            profileAvatar.Controls.Add(lblProfileInitials);
            var identityText = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            identityText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            identityText.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            identityText.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            identityText.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            lblProfileName = TextLabel("Dr. Elena Reyes", 11F, true); lblProfileName.Dock = DockStyle.Fill; lblProfileName.TextAlign = ContentAlignment.MiddleLeft;
            lblProfileRole = TextLabel("Associate Professor · Computer Science", 8.5F); lblProfileRole.Dock = DockStyle.Fill;
            lblProfileRole.TextAlign = ContentAlignment.MiddleLeft; lblProfileRole.ForeColor = Color.FromArgb(82, 98, 94);
            lblProfileName.AutoSize = false; lblProfileName.AutoEllipsis = true;
            lblProfileRole.AutoSize = false; lblProfileRole.AutoEllipsis = true;
            lblProfileId = TextLabel("FAC-2019", 8F); lblProfileId.Dock = DockStyle.Fill; lblProfileId.TextAlign = ContentAlignment.MiddleLeft;
            lblProfileId.Font = new Font("Consolas", 8F); lblProfileId.ForeColor = Color.FromArgb(0, 75, 69);
            identityText.Controls.Add(lblProfileName, 0, 0); identityText.Controls.Add(lblProfileRole, 0, 1); identityText.Controls.Add(lblProfileId, 0, 2);
            summaryIdentity.Controls.Add(profileAvatar, 0, 0); summaryIdentity.Controls.Add(identityText, 1, 0);
            var summaryDivider = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(193, 207, 203), Margin = Padding.Empty };
            var summaryDetails = new TableLayoutPanel { Dock = DockStyle.Top, Height = 116, ColumnCount = 2, RowCount = 3,
                BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(0, 8, 0, 0) };
            summaryDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            summaryDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            summaryDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            summaryDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            summaryDetails.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            var employmentCaption = TextLabel("Employment Status", 8.5F, true); employmentCaption.Dock = DockStyle.Fill; employmentCaption.TextAlign = ContentAlignment.MiddleLeft; employmentCaption.ForeColor = Color.FromArgb(74, 90, 86);
            profileStatusBadge = new RoundedPanel { Name = "profileStatusBadge", Width = 80, Height = 28, Anchor = AnchorStyles.Right,
                BackColor = Color.FromArgb(218, 250, 231), BorderColor = Color.FromArgb(218, 250, 231), CornerRadius = 14,
                Margin = Padding.Empty, Padding = Padding.Empty };
            lblProfileStatus = TextLabel("Active", 8F, true); lblProfileStatus.Dock = DockStyle.Fill;
            lblProfileStatus.AutoSize = false; lblProfileStatus.Margin = Padding.Empty; lblProfileStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblProfileStatus.ForeColor = Color.FromArgb(21, 101, 57); profileStatusBadge.Controls.Add(lblProfileStatus);
            var unitCaption = TextLabel("Regular Unit Cap", 8.5F, true); unitCaption.Dock = DockStyle.Fill; unitCaption.TextAlign = ContentAlignment.MiddleLeft; unitCaption.ForeColor = Color.FromArgb(74, 90, 86);
            lblProfileUnitCap = TextLabel("21 Units", 8.5F); lblProfileUnitCap.Dock = DockStyle.Fill; lblProfileUnitCap.TextAlign = ContentAlignment.MiddleRight;
            var specializationCaption = TextLabel("Specialization", 8.5F, true); specializationCaption.Dock = DockStyle.Fill; specializationCaption.TextAlign = ContentAlignment.MiddleLeft; specializationCaption.ForeColor = Color.FromArgb(74, 90, 86);
            lblProfileSpecialization = TextLabel("AI & Operating Systems", 8.5F); lblProfileSpecialization.Dock = DockStyle.Fill; lblProfileSpecialization.TextAlign = ContentAlignment.MiddleRight;
            summaryDetails.Controls.Add(employmentCaption, 0, 0); summaryDetails.Controls.Add(profileStatusBadge, 1, 0);
            summaryDetails.Controls.Add(unitCaption, 0, 1); summaryDetails.Controls.Add(lblProfileUnitCap, 1, 1);
            summaryDetails.Controls.Add(specializationCaption, 0, 2); summaryDetails.Controls.Add(lblProfileSpecialization, 1, 2);
            summaryLayout.Controls.Add(summaryIdentity, 0, 0); summaryLayout.Controls.Add(summaryDivider, 0, 1); summaryLayout.Controls.Add(summaryDetails, 0, 2); summary.Controls.Add(summaryLayout);

            var contact = new RoundedPanel
            {
                Name = "facultyProfileContactCard", Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(20),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8
            };
            var contactLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            contactLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contactLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            contactLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            contactLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            contactLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var contactTitle = TextLabel("My Profile", 11F, true);
            contactTitle.Dock = DockStyle.Fill; contactTitle.TextAlign = ContentAlignment.MiddleLeft; contactTitle.UseMnemonic = false;
            var contactSubtitle = TextLabel("View and update permitted personal information.", 8.5F);
            contactSubtitle.Dock = DockStyle.Fill; contactSubtitle.ForeColor = Color.FromArgb(83, 98, 95); contactSubtitle.TextAlign = ContentAlignment.TopLeft;
            var contactDivider = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(193, 207, 203), Margin = new Padding(0, 0, 0, 8) };
            var contactBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(0, 12, 0, 0) };
            contactLayout.Controls.Add(contactTitle, 0, 0); contactLayout.Controls.Add(contactSubtitle, 0, 1);
            contactLayout.Controls.Add(contactDivider, 0, 2); contactLayout.Controls.Add(contactBody, 0, 3); contact.Controls.Add(contactLayout);

            txtProfileEmail = new TextBox { Name = "txtProfileEmail" };
            txtProfilePhone = new TextBox { Name = "txtProfilePhone" };
            txtConsultationHours = new TextBox { Name = "txtConsultationHours" };
            var preferences = new TableLayoutPanel { Name = "profilePreferencesLayout", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 7,
                BackColor = Color.White, Margin = Padding.Empty, Padding = Padding.Empty };
            preferences.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            preferences.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            Control emailField = Field("Institutional Email", txtProfileEmail); emailField.Dock = DockStyle.Fill; emailField.Margin = Padding.Empty;
            Control phoneField = Field("Contact Number", txtProfilePhone); phoneField.Dock = DockStyle.Fill; phoneField.Margin = Padding.Empty;
            Control hoursField = Field("Preferred Consultation Hours", txtConsultationHours); hoursField.Dock = DockStyle.Fill; hoursField.Margin = Padding.Empty;
            btnSaveProfile = ActionButton("Save Profile Changes"); btnSaveProfile.Dock = DockStyle.Right; btnSaveProfile.Width = 164; btnSaveProfile.Height = 36; btnSaveProfile.Margin = Padding.Empty;
            var saveHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = Padding.Empty };
            saveHost.Controls.Add(btnSaveProfile);
            preferences.Controls.Add(emailField, 0, 0); preferences.Controls.Add(phoneField, 0, 2);
            preferences.Controls.Add(hoursField, 0, 4); preferences.Controls.Add(saveHost, 0, 6); contactBody.Controls.Add(preferences);

            root.Controls.Add(summary, 0, 0); root.Controls.Add(contact, 2, 0); tabProfile.Controls.Add(root);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            {
                txtProfileEmail.Text = "e.reyes@stclaire.edu";
                txtProfilePhone.Text = "+63 917 555 0148";
                txtConsultationHours.Text = "Mon/Wed 02:30 PM – 04:00 PM";
            }
        }
    }
}
