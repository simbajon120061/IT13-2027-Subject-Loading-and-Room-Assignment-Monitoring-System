using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using MySqlConnector;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>
    /// Shared faculty page host. Each menu interface has a dedicated page control that
    /// selects and previews its corresponding designer page.
    /// </summary>
    public partial class FacultyPortalControl : UserControl
    {
        private readonly string requestedPage;
        private readonly Action<string> navigate;
        private List<Schedule> facultySchedules = new List<Schedule>();
        private List<Schedule> allSchedules = new List<Schedule>();
        private List<Subject> subjects = new List<Subject>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private List<ScheduleChangeRequest> changeRequests = new List<ScheduleChangeRequest>();
        private List<FacultyOverloadRequest> overloadRequests = new List<FacultyOverloadRequest>();
        private TableLayoutPanel combinedRoomsRoot;
        private User faculty;
        private int unitLimit = 21;
        private int currentUnits;
        private int loadProgressPercent;
        private bool loaded;
        private ComboBox scheduleViewFilter;
        private ComboBox roomAssignmentViewFilter;
        private Panel roomPageViewport;
        private bool arrangingRoomAssignments;
        private int roomCardPage;
        private FlowLayoutPanel roomCardPager;
        private Label roomCardPageLabel;
        private Button previousRoomPage, nextRoomPage;

        public FacultyPortalControl() : this("Dashboard", null) { }

        public FacultyPortalControl(string pageName) : this(pageName, null) { }

        public FacultyPortalControl(string pageName, Action<string> navigateTo)
        {
            requestedPage = string.IsNullOrWhiteSpace(pageName) ? "Dashboard" : pageName;
            navigate = navigateTo;
            InitializeComponent();
            BuildDashboard();
            BuildTeachingLoad();
            BuildSchedule();
            BuildRoomAssignments();
            BuildRoomAvailability();
            AddScheduleAndRoomViewFilters();
            BuildChangeRequest();
            BuildOverloadRequest();
            BuildNotifications();
            BuildProfile();
            facultyTabs.Appearance = TabAppearance.FlatButtons;
            facultyTabs.ItemSize = new Size(0, 1);
            facultyTabs.SizeMode = TabSizeMode.Fixed;
            SelectPage(requestedPage);
            foreach (Button button in new[] { btnRequestSubmit, btnOverloadSubmit, btnSaveProfile, btnSaveNotificationProfile,
                btnScheduleChange }) ApplyRoundedButton(button, 8);
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                Load += (sender, args) => LoadFacultyData();
                btnScheduleChange.Click += (sender, args) => GoTo("Schedule Change Request");
                btnRequestSubmit.Click += (sender, args) => SubmitScheduleChange();
                btnOverloadSubmit.Click += (sender, args) => SubmitOverloadRequest();
                btnSaveProfile.Click += (sender, args) => SaveProfile(false);
                btnSaveNotificationProfile.Click += (sender, args) => SaveProfile(true);
                btnMarkNotificationsRead.Click += (sender, args) => MarkNotificationsRead();
                lblDashboardPendingBadge.SizeChanged += (sender, args) => RoundStatusBadge();
                gridSchedule.CellPainting += PaintScheduleCell;
                gridAvailability.CellPainting += PaintAvailabilityStatusCell;
                gridChangeHistory.CellPainting += PaintRequestHistoryBadgeCell;
                gridOverloadHistory.CellPainting += PaintOverloadHistoryStatusCell;
                gridAvailability.CellContentClick += (sender, args) =>
                {
                    if (args.RowIndex >= 0 && args.ColumnIndex == gridAvailability.Columns.Count - 1)
                        GoTo("Schedule Change Request");
                };
                cboRequestSchedule.SelectedIndexChanged += (sender, args) => SetRequestDefaults();
                cboOverloadOffering.SelectedIndexChanged += (sender, args) => UpdateOverloadProjection();
                cboAvailabilityDay.SelectedIndexChanged += (sender, args) => BindAvailability();
                cboAvailabilityType.SelectedIndexChanged += (sender, args) => BindAvailability();
            }
        }

        private void AddScheduleAndRoomViewFilters()
        {
            scheduleViewFilter = CreateScheduleViewFilter();
            scheduleViewFilter.SelectedIndexChanged += (sender, e) =>
            {
                if (loaded) BindSchedule(subjects.GroupBy(item => item.SubjectId).ToDictionary(group => group.Key, group => group.First().Units));
            };
            AddViewFilter(tabSchedule, scheduleViewFilter, "Schedule view");

            roomAssignmentViewFilter = CreateScheduleViewFilter();
            roomAssignmentViewFilter.SelectedIndexChanged += (sender, e) => { if (loaded) BindRoomAssignments(); };
            AddViewFilter(tabRoomAssignments, roomAssignmentViewFilter, "Room assignment view");
        }

        private static ComboBox CreateScheduleViewFilter()
        {
            var filter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155, Font = new Font("Segoe UI", 8.5F) };
            filter.Items.AddRange(new object[] { "Week view", "Semester view", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            filter.SelectedIndex = 0;
            return filter;
        }

        private static void AddViewFilter(TabPage page, ComboBox filter, string label)
        {
            var content = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            foreach (Control child in page.Controls.Cast<Control>().ToArray()) content.Controls.Add(child);
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2,
                Margin = Padding.Empty, Padding = Padding.Empty, BackColor = page.BackColor
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var bar = new FlowLayoutPanel
            {
                Name = "viewFilterBar", Dock = DockStyle.Fill, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true,
                Padding = new Padding(0, 0, 0, 12), Margin = Padding.Empty,
                BackColor = page.BackColor
            };
            var caption = new Label
            {
                Text = label, AutoSize = true, Margin = new Padding(0, 5, 14, 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 57, 54)
            };
            filter.Width = 200;
            filter.DropDownWidth = 220;
            filter.Margin = Padding.Empty;
            bar.Controls.Add(caption);
            bar.Controls.Add(filter);
            layout.Controls.Add(bar, 0, 0);
            layout.Controls.Add(content, 0, 1);
            page.Controls.Add(layout);
        }

        private void SelectPage(string name)
        {
            TabPage selected = facultyTabs.TabPages.Cast<TabPage>().FirstOrDefault(tab =>
                string.Equals(tab.Text, name, StringComparison.OrdinalIgnoreCase));
            if (selected == null)
            {
                if (string.Equals(name, "My Class Schedule", StringComparison.OrdinalIgnoreCase)) selected = tabSchedule;
                else if (string.Equals(name, "Room Assignments", StringComparison.OrdinalIgnoreCase)) selected = tabRoomAssignments;
                else if (string.Equals(name, "Room Availability", StringComparison.OrdinalIgnoreCase)) selected = tabRoomAvailability;
                else if (string.Equals(name, "Notifications", StringComparison.OrdinalIgnoreCase)) selected = tabNotifications;
            }
            if (selected != null) facultyTabs.SelectedTab = selected;
        }

        private void GoTo(string page)
        {
            if (navigate != null) navigate(page);
            else SelectPage(page);
        }

        private void LoadFacultyData()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                faculty = Session.CurrentUser;
                if (faculty == null || faculty.GetRole() != UserRole.Faculty)
                    throw new InvalidOperationException("Sign in with a faculty account to view this portal.");
                DbConnectionFactory factory = DbConnectionFactory.Default;
                var scheduleRepository = new ScheduleRepository(factory);
                var subjectRepository = new SubjectRepository(factory);
                var roomRepository = new RoomRepository(factory);
                var requestRepository = new ScheduleChangeRequestRepository(factory);
                var overloadRequestRepository = new FacultyOverloadRequestRepository(factory);
                var loadRepository = new FacultyLoadRepository(factory);
                allSchedules = scheduleRepository.GetAll();
                // Faculty receive their official load only after the Registrar has
                // completed validation and published the schedule for the term.
                // Draft and conflict records remain available to Registrar workflows
                // but are not exposed as finalized faculty assignments.
                facultySchedules = allSchedules.Where(item => item.FacultyId == faculty.UserId &&
                    string.Equals(item.Status, "Published", StringComparison.OrdinalIgnoreCase)).ToList();
                subjects = subjectRepository.Search("", "", "", "");
                rooms = roomRepository.GetAll().Where(item => item.IsActive).ToList();
                cboAvailabilityType.Items.Clear();
                cboAvailabilityType.Items.Add("All Room Types");
                foreach (string roomType in rooms.Select(item => item.RoomType).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(item => item))
                    cboAvailabilityType.Items.Add(roomType);
                cboAvailabilityType.SelectedIndex = 0;
                changeRequests = requestRepository.GetForFaculty(faculty.UserId);
                overloadRequests = overloadRequestRepository.GetForFaculty(faculty.UserId);
                unitLimit = loadRepository.GetMaxUnits(faculty.UserId, 21);
                var unitsBySubject = subjects.ToDictionary(item => item.SubjectId, item => item.Units);
                currentUnits = facultySchedules.Sum(item => unitsBySubject.ContainsKey(item.SubjectId) ? unitsBySubject[item.SubjectId] : 0);
                BindDashboard(unitsBySubject);
                BindTeachingLoad(unitsBySubject);
                BindSchedule(unitsBySubject);
                BindRoomAssignments();
                BindRequestChoices();
                BindRequestHistory();
                BindOverloadHistory();
                BindAvailability();
                BindNotifications();
                BindProfile();
            }
            catch (Exception ex)
            {
                foreach (DataGridView grid in new[] { gridDashboardLoad, gridTeachingLoad, gridSchedule, gridAvailability, gridChangeHistory, gridOverloadHistory })
                    grid.Rows.Clear();
                lblDashboardPendingTitle.Text = "Faculty data could not be loaded.";
                lblDashboardPending.Text = ex.Message;
                lblDashboardPendingBadge.Visible = false;
                lblDashboardNotificationTitle.Text = "No dashboard updates";
                lblDashboardNotification.Text = "Check the database connection and reopen this page.";
            }
        }

        private void BindDashboard(Dictionary<int, int> unitsBySubject)
        {
            int weeklyHours = facultySchedules.Sum(item => GetWeeklyHours(item, unitsBySubject));
            lblMetricSubjects.Text = facultySchedules.Count.ToString();
            lblMetricUnits.Text = currentUnits.ToString();
            lblMetricHours.Text = weeklyHours + " hrs";
            int pending = changeRequests.Count(item => IsStatus(item.Status, "Pending")) +
                overloadRequests.Count(item => IsStatus(item.Status, "Pending"));
            lblMetricRequests.Text = pending.ToString();
            gridDashboardLoad.Rows.Clear();
            foreach (Schedule item in facultySchedules.OrderBy(item => item.StartTime).Take(8))
                AddScheduleRow(gridDashboardLoad, item, unitsBySubject, false);
            ScheduleChangeRequest recent = changeRequests.OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            FacultyOverloadRequest recentOverload = overloadRequests.OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            if (recentOverload != null && (recent == null || recentOverload.SubmittedAt > recent.SubmittedAt))
                UpdateDashboardRequest("Overload Request — " + recentOverload.SubjectCode + " (+" + recentOverload.RequestedUnits + " units)",
                    "Submitted " + recentOverload.SubmittedAt.ToString("MMM dd, yyyy") + " · " + recentOverload.Reason, recentOverload.Status);
            else if (recent != null)
                UpdateDashboardRequest(recent.ChangeType + " — " + recent.SubjectCode + " · " + recent.Section,
                    "Submitted " + recent.SubmittedAt.ToString("MMM dd, yyyy") + " · " + recent.ProposedAssignment, recent.Status);
            else UpdateDashboardRequest("No requests submitted yet.", "Your schedule and overload requests will appear here.", "");
            bool published = facultySchedules.Count > 0;
            lblDashboardNotificationTitle.Text = published ? "Official Schedule Published" :
                currentUnits > unitLimit ? "Teaching Load Requires Review" : "Recent Schedule & Request Updates";
            lblDashboardNotification.Text = published
                ? "The Registrar published your official class assignments for " + facultySchedules.Count +
                  (facultySchedules.Count == 1 ? " class." : " classes.")
                : currentUnits > unitLimit ? "Your current load is above the regular unit cap. Review your overload request status."
                : recent == null && recentOverload == null ? "No new schedule or request updates."
                : "Latest request status: " + (recentOverload != null && (recent == null || recentOverload.SubmittedAt > recent.SubmittedAt) ? recentOverload.Status : recent.Status) + ".";
        }

        private void UpdateDashboardRequest(string title, string details, string status)
        {
            lblDashboardPendingTitle.Text = title;
            lblDashboardPending.Text = details;
            lblDashboardPendingBadge.Text = status ?? "";
            lblDashboardPendingBadge.Visible = !string.IsNullOrWhiteSpace(status);
            if (string.Equals(status, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                lblDashboardPendingBadge.BackColor = Color.FromArgb(219, 249, 231);
                lblDashboardPendingBadge.ForeColor = Color.FromArgb(14, 93, 54);
            }
            else if (string.Equals(status, "Rejected", StringComparison.OrdinalIgnoreCase))
            {
                lblDashboardPendingBadge.BackColor = Color.FromArgb(255, 224, 222);
                lblDashboardPendingBadge.ForeColor = Color.FromArgb(166, 27, 31);
            }
            else
            {
                lblDashboardPendingBadge.BackColor = Color.FromArgb(255, 242, 199);
                lblDashboardPendingBadge.ForeColor = Color.FromArgb(143, 70, 12);
            }
            RoundStatusBadge();
        }

        private void RoundStatusBadge()
        {
            if (lblDashboardPendingBadge == null || lblDashboardPendingBadge.Width < 2 || lblDashboardPendingBadge.Height < 2) return;
            int diameter = Math.Min(16, Math.Min(lblDashboardPendingBadge.Width, lblDashboardPendingBadge.Height));
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(lblDashboardPendingBadge.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(lblDashboardPendingBadge.Width - diameter, lblDashboardPendingBadge.Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, lblDashboardPendingBadge.Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                if (lblDashboardPendingBadge.Region != null) lblDashboardPendingBadge.Region.Dispose();
                lblDashboardPendingBadge.Region = new Region(path);
            }
        }

        private void BindTeachingLoad(Dictionary<int, int> unitsBySubject)
        {
            int hours = facultySchedules.Sum(item => GetWeeklyHours(item, unitsBySubject));
            lblLoadAllocation.Text = currentUnits + " / " + unitLimit + " Units (" + (unitLimit == 0 ? 0 : Math.Min(100, currentUnits * 100 / unitLimit)) + "%)";
            lblLoadHours.Text = hours + " hrs/wk";
            loadProgressPercent = Math.Min(100, unitLimit <= 0 ? 0 : currentUnits * 100 / unitLimit);
            UpdateLoadProgress();
            lblLoadSections.Text = "Across " + facultySchedules.Count + " assigned sections";

            decimal lectureHours = 0m;
            decimal labHours = 0m;
            foreach (Schedule schedule in facultySchedules)
            {
                Subject subject = subjects.FirstOrDefault(item => item.SubjectId == schedule.SubjectId);
                if (subject == null) continue;
                lectureHours += subject.LectureHours;
                labHours += subject.LabHours;
            }
            FacultyOverloadRequest pendingOverload = overloadRequests
                .Where(item => IsStatus(item.Status, "Pending"))
                .OrderByDescending(item => item.SubmittedAt)
                .FirstOrDefault();
            string overloadNote = pendingOverload == null
                ? "No pending overload request"
                : "Pending Overload: +" + pendingOverload.RequestedUnits + " units (" + pendingOverload.SubjectCode + ")";
            lblLoadBreakdown.Text = "Lecture: " + lectureHours.ToString("0.#") + " hrs/wk  ·  Laboratory: " +
                labHours.ToString("0.#") + " hrs/wk  ·  " + overloadNote;
            gridTeachingLoad.Rows.Clear();
            foreach (Schedule item in facultySchedules.OrderBy(item => item.StartTime))
                AddScheduleRow(gridTeachingLoad, item, unitsBySubject, true);
        }

        private void UpdateLoadProgress()
        {
            if (loadProgressTrack == null || loadProgressFill == null) return;
            int width = (int)Math.Round(loadProgressTrack.ClientSize.Width * (loadProgressPercent / 100.0));
            loadProgressFill.SetBounds(0, 0, width, loadProgressTrack.ClientSize.Height);
        }

        private void AddScheduleRow(DataGridView grid, Schedule schedule, Dictionary<int, int> unitsBySubject, bool includeStatus)
        {
            Subject subject = subjects.FirstOrDefault(item => item.SubjectId == schedule.SubjectId);
            int units = unitsBySubject.ContainsKey(schedule.SubjectId) ? unitsBySubject[schedule.SubjectId] : 0;
            string subjectTitle = subject == null ? schedule.SubjectTitle : subject.Title;
            string code = subject == null ? schedule.SubjectCode : subject.Code;
            string unitsHours = units + " u / " + (subject == null ? units : GetWeeklyHours(schedule, unitsBySubject)) + " hrs";
            string status = string.IsNullOrWhiteSpace(schedule.Status) ? "Confirmed" : schedule.Status;
            if (includeStatus)
                grid.Rows.Add(code, subjectTitle, schedule.Section, schedule.Days + " · " + schedule.TimeText,
                    schedule.Room, unitsHours, status);
            else
                grid.Rows.Add(code, subjectTitle, schedule.Section, schedule.Days + " · " + schedule.TimeText,
                    schedule.Room, unitsHours);
        }

        private int GetWeeklyHours(Schedule schedule, Dictionary<int, int> unitsBySubject)
        {
            Subject subject = subjects.FirstOrDefault(item => item.SubjectId == schedule.SubjectId);
            if (subject != null) return (int)Math.Ceiling(subject.LectureHours + subject.LabHours);
            return (int)Math.Ceiling((schedule.EndTime - schedule.StartTime).TotalHours * Math.Max(1, schedule.DayTokens().Count()));
        }

        private void BindSchedule(Dictionary<int, int> unitsBySubject)
        {
            string selectedView = Convert.ToString(scheduleViewFilter.SelectedItem);
            int selectedDay = DayColumn(selectedView);
            lblScheduleCalendarTitle.Text = selectedDay == 0 ? "My Class Schedule" : "My Class Schedule - " + selectedView;
            lblScheduleUnits.Text = currentUnits + " Units · " + facultySchedules.Sum(item => GetWeeklyHours(item, unitsBySubject)) + " Weekly Hours";
            gridSchedule.Rows.Clear();
            for (int column = 1; column < gridSchedule.Columns.Count; column++)
                gridSchedule.Columns[column].Visible = true;
            gridSchedule.Columns[0].FillWeight = 72F;
            var visibleSchedules = facultySchedules.Where(MatchesScheduleView).ToList();
            var timeRows = visibleSchedules.GroupBy(item => FormatClock(item.StartTime) + "–" + FormatClock(item.EndTime))
                .OrderBy(group => group.Min(item => item.StartTime));
            foreach (var group in timeRows)
            {
                var cells = new object[gridSchedule.Columns.Count]; cells[0] = group.Key;
                foreach (Schedule item in group)
                {
                    Subject subject = subjects.FirstOrDefault(candidate => candidate.SubjectId == item.SubjectId);
                    RoomRecord room = rooms.FirstOrDefault(candidate => string.Equals(candidate.Name, item.Room, StringComparison.OrdinalIgnoreCase));
                    string subjectCode = subject == null ? item.SubjectCode : subject.Code;
                    string roomType = room == null ? "" : room.RoomType ?? "";
                    if (roomType.IndexOf("computer", StringComparison.OrdinalIgnoreCase) >= 0) roomType = "Comp Lab";
                    else if (roomType.IndexOf("lecture", StringComparison.OrdinalIgnoreCase) >= 0) roomType = "Lecture";
                    string roomText = string.IsNullOrWhiteSpace(roomType) ? item.Room : item.Room + " (" + roomType + ")";
                    string text = subjectCode + "  •  " + item.Section + "\n" + roomText;
                    foreach (string token in item.DayTokens())
                    {
                        int column = DayColumn(token);
                        if (column > 0 && (selectedDay == 0 || column == selectedDay))
                            cells[column] = string.IsNullOrEmpty(Convert.ToString(cells[column])) ? text : cells[column] + "\n\n" + text;
                    }
                }
                gridSchedule.Rows.Add(cells);
            }
            gridSchedule.ClearSelection();
            gridSchedule.CurrentCell = null;
        }

        private static string FormatClock(TimeSpan time)
        {
            return DateTime.Today.Add(time).ToString("hh:mm");
        }

        private void PaintScheduleCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == 0 || string.IsNullOrWhiteSpace(Convert.ToString(e.FormattedValue))) return;
            e.PaintBackground(e.CellBounds, true);
            Rectangle cardBounds = Rectangle.Inflate(e.CellBounds, -4, -3);
            if (cardBounds.Width < 8 || cardBounds.Height < 8) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(Color.FromArgb(220, 232, 228)))
            {
                int radius = Math.Min(8, cardBounds.Height / 2);
                int diameter = radius * 2;
                path.AddArc(cardBounds.Left, cardBounds.Top, diameter, diameter, 180, 90);
                path.AddArc(cardBounds.Right - diameter, cardBounds.Top, diameter, diameter, 270, 90);
                path.AddArc(cardBounds.Right - diameter, cardBounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(cardBounds.Left, cardBounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                e.Graphics.FillPath(brush, path);
            }
            string[] lines = Convert.ToString(e.FormattedValue).Split('\n');
            Rectangle textBounds = Rectangle.Inflate(cardBounds, -8, -5);
            if (lines.Length > 0)
            {
                using (var codeFont = new Font("Consolas", 7.5F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, lines[0], codeFont, textBounds, Color.FromArgb(0, 75, 69),
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            if (lines.Length > 1)
            {
                Rectangle detailBounds = textBounds; detailBounds.Y += 17; detailBounds.Height = Math.Max(0, detailBounds.Height - 17);
                using (var detailFont = new Font("Segoe UI", 8F))
                    TextRenderer.DrawText(e.Graphics, string.Join(" ", lines.Skip(1)), detailFont, detailBounds, Color.FromArgb(45, 57, 54),
                        TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private void BindRoomAssignments()
        {
            roomCardPage = 0;
            foreach (Control card in roomCards.Controls.Cast<Control>().ToArray()) card.Dispose();
            int width = Math.Max(280, roomCards.ClientSize.Width - 16);
            foreach (var group in facultySchedules.Where(item => !string.IsNullOrWhiteSpace(item.Room) && MatchesRoomAssignmentView(item))
                .GroupBy(item => item.Room, StringComparer.OrdinalIgnoreCase).OrderBy(group => group.Key))
            {
                RoomRecord room = rooms.FirstOrDefault(roomRow => string.Equals(roomRow.Name, group.Key, StringComparison.OrdinalIgnoreCase));
                List<string> assignmentsForRoom = group
                    .GroupBy(schedule => new { schedule.SubjectId, schedule.Days, schedule.StartTime, schedule.EndTime })
                    .OrderBy(slot => slot.Min(schedule => schedule.StartTime))
                    .Select(slot =>
                    {
                        Schedule first = slot.First();
                        string selectedView = Convert.ToString(roomAssignmentViewFilter.SelectedItem);
                        string displayDays = DayColumn(selectedView) > 0 ? selectedView : first.Days;
                        Subject subject = subjects.FirstOrDefault(candidate => candidate.SubjectId == first.SubjectId);
                        string code = subject == null ? first.SubjectCode : subject.Code;
                        string title = subject == null ? first.SubjectTitle : subject.Title;
                        string sections = string.Join(" & ", slot.Select(schedule => schedule.Section).Where(section => !string.IsNullOrWhiteSpace(section)).Distinct(StringComparer.OrdinalIgnoreCase));
                        string className = code + " — " + title + (sections.Length == 0 ? "" : " (" + sections + ")");
                        return className + Environment.NewLine + displayDays + " · " + FormatRoomTime(first.StartTime) + "–" + FormatRoomTime(first.EndTime);
                    }).ToList();
                string assignmentDetails = string.Join(Environment.NewLine + Environment.NewLine, assignmentsForRoom.Take(2));
                if (assignmentsForRoom.Count > 2)
                    assignmentDetails += Environment.NewLine + "and " + (assignmentsForRoom.Count - 2) + " more assigned classes";

                roomCards.Controls.Add(CreateRoomAssignmentCard(group.Key, room, assignmentDetails, width));
            }
            if (roomCards.Controls.Count == 0) roomCards.Controls.Add(EmptyMessage("No room assignments have been published for your classes."));
            LayoutRoomAssignments();
        }

        private bool MatchesScheduleView(Schedule schedule)
        {
            return MatchesSelectedDay(schedule, scheduleViewFilter);
        }

        private void LayoutRoomAssignments()
        {
            if (arrangingRoomAssignments || roomCards == null || combinedRoomsRoot == null || roomPageViewport == null) return;
            arrangingRoomAssignments = true;
            try
            {
                roomCards.AutoScroll = false;
                roomPageViewport.AutoScroll = false;
                int availableWidth = Math.Max(1, roomCards.ClientSize.Width);
                int columns = availableWidth >= 760 ? 2 : 1;
                int cardWidth = Math.Max(1, (availableWidth - columns * 12) / columns);
                int pages = Math.Max(1, (roomCards.Controls.Count + columns - 1) / columns);
                roomCardPage = Math.Max(0, Math.Min(roomCardPage, pages - 1));
                int first = roomCardPage * columns;
                int tallestCard = 0;
                roomCards.SuspendLayout();
                try
                {
                    for (int index = 0; index < roomCards.Controls.Count; index++)
                    {
                        Control control = roomCards.Controls[index];
                        bool onPage = index >= first && index < first + columns;
                        control.Visible = onPage;
                        if (!onPage) continue;
                        control.Width = cardWidth;
                        var card = control as RoundedPanel;
                        if (card != null) SizeRoomAssignmentCard(card);
                        tallestCard = Math.Max(tallestCard, control.Height);
                    }
                }
                finally { roomCards.ResumeLayout(true); }
                bool showPager = pages > 1;
                if (roomCardPager != null)
                {
                    roomCardPager.Visible = showPager;
                    previousRoomPage.Enabled = roomCardPage > 0;
                    nextRoomPage.Enabled = roomCardPage < pages - 1;
                    roomCardPageLabel.Text = "Rooms " + (first + 1) + "-" +
                        Math.Min(first + columns, roomCards.Controls.Count) + " of " + roomCards.Controls.Count;
                }
                int assignmentHeight = Math.Min(tallestCard + 86 + (showPager ? 32 : 0),
                    Math.Max(180, (int)(roomPageViewport.ClientSize.Height * 0.45)));
                combinedRoomsRoot.RowStyles[0].Height = assignmentHeight;
                int cardHeight = Math.Max(1, assignmentHeight - 86 - (showPager ? 32 : 0));
                for (int index = first; index < Math.Min(first + columns, roomCards.Controls.Count); index++)
                {
                    var card = roomCards.Controls[index] as RoundedPanel;
                    if (card != null) SizeRoomAssignmentCard(card, cardHeight);
                }
            }
            finally { arrangingRoomAssignments = false; }
        }

        private static int RoomLabelHeight(Label label, int width, int minimum)
        {
            return Math.Max(minimum, TextRenderer.MeasureText(label.Text, label.Font,
                new Size(Math.Max(1, width), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height);
        }

        private static void SizeRoomAssignmentCard(RoundedPanel card, int maximumHeight = 0)
        {
            var layout = card.Controls.OfType<TableLayoutPanel>().FirstOrDefault();
            if (layout == null) return;
            int width = Math.Max(1, card.Width - card.Padding.Horizontal);
            var topLine = (TableLayoutPanel)layout.GetControlFromPosition(0, 0);
            var badge = (RoundedPanel)topLine.GetControlFromPosition(1, 0);
            var badgeLabel = (Label)badge.Controls[0];
            topLine.ColumnStyles[1].Width = Math.Min(width / 2, TextRenderer.MeasureText(badgeLabel.Text, badgeLabel.Font).Width + 20);
            var title = (Label)layout.GetControlFromPosition(0, 1);
            var location = (Label)layout.GetControlFromPosition(0, 2);
            var assignmentPanel = (RoundedPanel)layout.GetControlFromPosition(0, 3);
            var assignment = (Label)assignmentPanel.Controls[0];
            var footer = (Label)layout.GetControlFromPosition(0, 4);
            footer.Visible = false;
            int[] heights =
            {
                Math.Max(24, badgeLabel.PreferredHeight + 6),
                RoomLabelHeight(title, width, title.PreferredHeight) + 4,
                RoomLabelHeight(location, width, location.PreferredHeight) + 4,
                RoomLabelHeight(assignment, width - assignmentPanel.Padding.Horizontal, 62) + assignmentPanel.Padding.Vertical + assignment.Font.Height + 4,
                0
            };
            for (int row = 0; row < heights.Length; row++)
            {
                layout.RowStyles[row].SizeType = SizeType.Absolute;
                layout.RowStyles[row].Height = heights[row];
            }
            card.Height = heights.Sum() + card.Padding.Vertical;
            if (maximumHeight > 0)
            {
                bool compact = card.Height > maximumHeight;
                card.Height = maximumHeight;
                layout.RowStyles[3].SizeType = SizeType.Percent;
                layout.RowStyles[3].Height = 100;
                assignment.AutoEllipsis = compact;
            }
            else assignment.AutoEllipsis = false;
        }

        private bool MatchesRoomAssignmentView(Schedule schedule)
        {
            return MatchesSelectedDay(schedule, roomAssignmentViewFilter);
        }

        private static bool MatchesSelectedDay(Schedule schedule, ComboBox filter)
        {
            string selected = filter == null ? "Week view" : Convert.ToString(filter.SelectedItem);
            return selected == "Week view" || selected == "Semester view" || schedule.DayTokens().Any(day =>
                day.StartsWith(selected.Substring(0, 3), StringComparison.OrdinalIgnoreCase));
        }

        private RoundedPanel CreateRoomAssignmentCard(string roomName, RoomRecord room, string assignmentDetails, int width,
            string roomLocation = null, string roomDetails = null)
        {
            string roomType = room == null || string.IsNullOrWhiteSpace(room.RoomType) ? "Room type not specified" : room.RoomType;
            bool hasCapacity = room != null && room.Capacity > 0;
            string capacity = !hasCapacity ? "Capacity not set" :
                room.Capacity + (roomType.IndexOf("lab", StringComparison.OrdinalIgnoreCase) >= 0 ? " Workstations" : " Seats");
            var card = new RoundedPanel { Width = width, Height = 220, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(12),
                BackColor = Color.White, BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 8 };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Color.White, Margin = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));

            var topLine = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White, Margin = Padding.Empty };
            topLine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            topLine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            topLine.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Math.Min(140, Math.Max(96, width / 3))));
            var roomCode = PortalLabel(roomName, 8.5F, true, Color.FromArgb(0, 75, 69));
            roomCode.Margin = Padding.Empty;
            roomCode.Font = new Font("Consolas", 8.5F, FontStyle.Bold);
            var capacityBadge = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(4, 0, 4, 0), Margin = Padding.Empty,
                CornerRadius = 8, BackColor = hasCapacity ? Color.FromArgb(220, 235, 231) : Color.FromArgb(255, 242, 199),
                BorderColor = hasCapacity ? Color.FromArgb(220, 235, 231) : Color.FromArgb(255, 242, 199) };
            var badgeText = PortalLabel(capacity, 8F, true, hasCapacity ? Color.FromArgb(0, 75, 69) : Color.FromArgb(143, 70, 12));
            badgeText.Margin = Padding.Empty;
            badgeText.TextAlign = ContentAlignment.MiddleCenter;
            capacityBadge.Controls.Add(badgeText);
            topLine.Controls.Add(roomCode, 0, 0); topLine.Controls.Add(capacityBadge, 1, 0);
            var assignmentPanel = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(9), Margin = new Padding(0, 2, 0, 2),
                BackColor = Color.FromArgb(241, 245, 243), BorderColor = Color.FromArgb(193, 207, 203), CornerRadius = 6 };
            var assignmentLabel = PortalLabel(assignmentDetails, 8F, false, Color.FromArgb(42, 55, 52));
            assignmentLabel.TextAlign = ContentAlignment.TopLeft;
            assignmentLabel.Margin = Padding.Empty;
            assignmentLabel.AutoEllipsis = false;
            assignmentPanel.Controls.Add(assignmentLabel);
            string location = string.IsNullOrWhiteSpace(roomLocation) ? "Room " + roomName + " · " + roomType : roomLocation;
            string footer = string.IsNullOrWhiteSpace(roomDetails)
                ? "Room type: " + roomType + " · Room details maintained by the Registrar"
                : roomDetails;
            layout.Controls.Add(topLine, 0, 0);
            layout.Controls.Add(PortalLabel(RoomDisplayTitle(roomType), 11F, true), 0, 1);
            layout.Controls.Add(PortalLabel(location, 8F, false, Color.FromArgb(82, 99, 95)), 0, 2);
            layout.Controls.Add(assignmentPanel, 0, 3);
            layout.Controls.Add(PortalLabel(footer, 7.5F, false, Color.FromArgb(82, 99, 95)), 0, 4);
            foreach (Label label in layout.Controls.OfType<Label>())
            {
                label.Margin = Padding.Empty;
                label.AutoEllipsis = false;
            }
            card.Controls.Add(layout);
            SizeRoomAssignmentCard(card);
            return card;
        }

        private static string RoomDisplayTitle(string roomType)
        {
            if (roomType.IndexOf("computer", StringComparison.OrdinalIgnoreCase) >= 0) return "Computer Laboratory";
            if (roomType.IndexOf("lecture", StringComparison.OrdinalIgnoreCase) >= 0) return "Lecture Room";
            if (roomType.IndexOf("lab", StringComparison.OrdinalIgnoreCase) >= 0) return roomType;
            if (roomType.IndexOf("general", StringComparison.OrdinalIgnoreCase) >= 0) return "General Classroom";
            return roomType == "Room type not specified" ? "Assigned Classroom" : roomType + " Room";
        }

        private static string FormatRoomTime(TimeSpan time)
        {
            return DateTime.Today.Add(time).ToString("hh:mm tt");
        }

        private static Label PortalLabel(string text, float size, bool bold, Color? color = null)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, AutoSize = false, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color ?? Color.FromArgb(35, 48, 45), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
        }

        private static Control EmptyMessage(string text)
        {
            return PortalLabel(text, 9F, false, Color.FromArgb(89, 104, 100));
        }

        private void BindRequestChoices()
        {
            cboRequestType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestDay.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOverloadOffering.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestSchedule.Items.Clear();
            foreach (Schedule item in facultySchedules.OrderBy(item => item.StartTime)) cboRequestSchedule.Items.Add(new ClassChoice(item));
            cboRequestSchedule.DisplayMember = "Display";
            if (cboRequestSchedule.Items.Count > 0) cboRequestSchedule.SelectedIndex = 0;
            cboRequestRoom.Items.Clear();
            foreach (RoomRecord room in rooms) cboRequestRoom.Items.Add(room.Name);
            if (cboRequestRoom.Items.Count > 0) cboRequestRoom.SelectedIndex = 0;
            cboRequestDay.Items.Clear();
            foreach (string days in facultySchedules.Select(item => item.Days).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct(StringComparer.OrdinalIgnoreCase))
                cboRequestDay.Items.Add(days);
            foreach (string days in new[] { "Mon/Wed", "Tue/Thu", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" })
                if (!cboRequestDay.Items.Cast<object>().Any(item => string.Equals(Convert.ToString(item), days, StringComparison.OrdinalIgnoreCase))) cboRequestDay.Items.Add(days);
            cboOverloadOffering.Items.Clear();
            foreach (Subject subject in subjects.Where(item => item.ActiveThisTerm || string.Equals(item.Status, "Active", StringComparison.OrdinalIgnoreCase)))
                cboOverloadOffering.Items.Add(new OfferingChoice(subject));
            cboOverloadOffering.DisplayMember = "Display";
            if (cboOverloadOffering.Items.Count > 0) cboOverloadOffering.SelectedIndex = 0;
            SetRequestDefaults();
        }

        private void SetRequestDefaults()
        {
            ClassChoice choice = cboRequestSchedule.SelectedItem as ClassChoice;
            if (choice == null) { lblRequestSelectedClass.Text = "Select a class"; return; }
            Schedule schedule = choice.Schedule;
            lblRequestSelectedClass.Text = schedule.SubjectCode + " · " + schedule.Section;
            int dayIndex = cboRequestDay.Items.IndexOf(schedule.Days);
            if (dayIndex >= 0) cboRequestDay.SelectedIndex = dayIndex;
            timeRequestStart.Value = DateTime.Today.Add(schedule.StartTime);
            timeRequestEnd.Value = DateTime.Today.Add(schedule.EndTime);
            int roomIndex = cboRequestRoom.Items.IndexOf(schedule.Room);
            if (roomIndex >= 0) cboRequestRoom.SelectedIndex = roomIndex;
        }

        private void BindRequestHistory()
        {
            gridChangeHistory.Rows.Clear();
            var historyRows = changeRequests.Select(request => new
                {
                    request.SubmittedAt,
                    Type = RequestHistoryType(request.ChangeType),
                    Details = request.SubjectCode + (string.IsNullOrWhiteSpace(request.Section) ? "" : " · " + request.Section) +
                        (string.IsNullOrWhiteSpace(request.ProposedAssignment) ? "" : " — " + request.ProposedAssignment),
                    request.Status
                })
                .Concat(overloadRequests.Select(request => new
                {
                    request.SubmittedAt,
                    Type = "Overload",
                    Details = request.SubjectCode + " " + request.SubjectTitle + " (+" + request.RequestedUnits + " units)",
                    request.Status
                }))
                .OrderByDescending(item => item.SubmittedAt)
                .ToList();

            foreach (var request in historyRows)
                gridChangeHistory.Rows.Add(request.SubmittedAt.ToString("MMM dd,\nyyyy"), request.Type, request.Details, request.Status);
            lblRequestCount.Text = historyRows.Count + (historyRows.Count == 1 ? " request submitted" : " requests submitted");
            if (gridChangeHistory.Rows.Count == 0) gridChangeHistory.Rows.Add("—", "—", "No requests submitted yet.", "—");
        }

        private static string RequestHistoryType(string changeType)
        {
            if (!string.IsNullOrWhiteSpace(changeType) && changeType.IndexOf("room", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Room Swap";
            return "Schedule Change";
        }

        private void PaintRequestHistoryBadgeCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || (e.ColumnIndex != 1 && e.ColumnIndex != 3)) return;
            string value = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(value) || value == "—") return;
            string normalized = value.Replace("\r", "").Replace("\n", " ").Trim();
            Color background;
            Color foreground;
            if (e.ColumnIndex == 1)
            {
                if (normalized.Equals("Overload", StringComparison.OrdinalIgnoreCase))
                {
                    background = Color.FromArgb(255, 242, 199); foreground = Color.FromArgb(143, 70, 12);
                }
                else
                {
                    background = Color.FromArgb(220, 235, 231); foreground = Color.FromArgb(0, 75, 69);
                }
            }
            else if (normalized.IndexOf("pending", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                background = Color.FromArgb(255, 242, 199); foreground = Color.FromArgb(143, 70, 12);
            }
            else if (normalized.IndexOf("approv", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                background = Color.FromArgb(218, 250, 231); foreground = Color.FromArgb(21, 101, 57);
            }
            else if (normalized.IndexOf("reject", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                background = Color.FromArgb(255, 220, 218); foreground = Color.FromArgb(164, 25, 25);
            }
            else return;

            e.PaintBackground(e.ClipBounds, true);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                int width = Math.Min(e.CellBounds.Width - 12, TextRenderer.MeasureText(normalized, font).Width + 20);
                width = Math.Max(52, width);
                var badge = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - width) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, width, 24);
                using (GraphicsPath path = RequestHistoryBadgePath(badge, 12))
                using (var brush = new SolidBrush(background))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
                TextRenderer.DrawText(e.Graphics, normalized, font, badge, foreground,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }

        private static GraphicsPath RequestHistoryBadgePath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void BindOverloadHistory()
        {
            gridOverloadHistory.Rows.Clear();
            lblOverloadRequestCount.Text = overloadRequests.Count + (overloadRequests.Count == 1 ? " request" : " requests");
            foreach (FacultyOverloadRequest request in overloadRequests.OrderByDescending(item => item.SubmittedAt))
                gridOverloadHistory.Rows.Add("Current term", request.SubjectCode + " · " + request.SubjectTitle,
                    "+" + request.RequestedUnits + " units (" + (request.CurrentUnits + request.RequestedUnits) + " total)", request.Status);
            if (gridOverloadHistory.Rows.Count == 0 && currentUnits > unitLimit)
                gridOverloadHistory.Rows.Add("Current term", "Teaching load", "+" + (currentUnits - unitLimit) + " units", "Pending Registrar");
            else if (gridOverloadHistory.Rows.Count == 0)
                gridOverloadHistory.Rows.Add("—", "No overload request", "Your current load is within the regular cap.", "—");
            UpdateOverloadProjection();
        }

        private void UpdateOverloadProjection()
        {
            OfferingChoice choice = cboOverloadOffering.SelectedItem as OfferingChoice;
            int extra = choice == null ? 0 : choice.Subject.Units;
            lblOverloadProjection.Text = (currentUnits + extra) + " / " + (unitLimit + 6) + " Max Units";
            lblOverloadSelectedUnits.Text = choice == null ? "Select a subject offering." :
                choice.Subject.Units + " Units (+" + Math.Max(0, currentUnits + extra - unitLimit) + " Overload)";
        }

        private void PaintOverloadHistoryStatusCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 3) return;
            string status = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(status) || status == "—") return;
            Color background;
            Color foreground;
            if (status.IndexOf("pending", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                background = Color.FromArgb(255, 242, 199); foreground = Color.FromArgb(143, 70, 12);
            }
            else if (status.IndexOf("approv", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                background = Color.FromArgb(218, 250, 231); foreground = Color.FromArgb(21, 101, 57);
            }
            else if (status.IndexOf("reject", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                background = Color.FromArgb(255, 220, 218); foreground = Color.FromArgb(164, 25, 25);
            }
            else return;

            e.PaintBackground(e.ClipBounds, true);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                int width = Math.Min(e.CellBounds.Width - 12, TextRenderer.MeasureText(status, font).Width + 18);
                width = Math.Max(52, width);
                var badge = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - width) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, width, 24);
                using (GraphicsPath path = RequestHistoryBadgePath(badge, 12))
                using (var brush = new SolidBrush(background))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
                TextRenderer.DrawText(e.Graphics, status, font, badge, foreground,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }

        private void BindAvailability()
        {
            if (gridAvailability == null || rooms == null) return;
            gridAvailability.Rows.Clear();
            string type = Convert.ToString(cboAvailabilityType.SelectedItem) ?? "All Room Types";
            int selectedDay = cboAvailabilityDay == null ? 0 : cboAvailabilityDay.SelectedIndex;
            string[] dayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
            string[] dayShortNames = { "Mon", "Tue", "Wed", "Thu", "Fri" };
            int firstDay = selectedDay <= 0 ? 0 : selectedDay - 1;
            int lastDay = selectedDay <= 0 ? dayNames.Length - 1 : firstDay;

            foreach (RoomRecord room in rooms.Where(item => type == "All Room Types" ||
                string.Equals(item.RoomType, type, StringComparison.OrdinalIgnoreCase)).OrderBy(item => item.Name))
            {
                var roomSchedules = allSchedules.Where(item => string.Equals(item.Room, room.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                var openSlots = new List<OpenRoomSlot>();
                for (int dayIndex = firstDay; dayIndex <= lastDay; dayIndex++)
                {
                    var daySchedules = roomSchedules.Where(item => item.DayTokens().Any(token =>
                        token.StartsWith(dayShortNames[dayIndex], StringComparison.OrdinalIgnoreCase))).ToList();
                    TimeSpan? openStart = null;
                    TimeSpan campusStart = TimeSpan.FromHours(8);
                    TimeSpan campusEnd = TimeSpan.FromHours(17);
                    for (TimeSpan cursor = campusStart; cursor < campusEnd; cursor = cursor.Add(TimeSpan.FromMinutes(30)))
                    {
                        TimeSpan next = cursor.Add(TimeSpan.FromMinutes(30));
                        bool occupied = daySchedules.Any(item => item.StartTime < next && item.EndTime > cursor);
                        if (!occupied && !openStart.HasValue) openStart = cursor;
                        if (occupied && openStart.HasValue)
                        {
                            AddOpenRoomSlot(openSlots, dayShortNames[dayIndex], openStart.Value, cursor);
                            openStart = null;
                        }
                    }
                    if (openStart.HasValue) AddOpenRoomSlot(openSlots, dayShortNames[dayIndex], openStart.Value, campusEnd);
                }

                if (openSlots.Count == 0) continue;
                string slotText = string.Join("; ", openSlots.OrderBy(item => item.Start).ThenBy(item => item.End)
                    .Take(2).Select(item => string.Join("/", item.Days) + " " + FormatOpenWindow(item.Start, item.End)));
                string roomType = string.IsNullOrWhiteSpace(room.RoomType) ? "Room" : room.RoomType.Trim();
                string capacityLabel = room.Capacity <= 0 ? "Not set" : room.Capacity +
                    (roomType.IndexOf("lab", StringComparison.OrdinalIgnoreCase) >= 0 ? " workstations" : " seats");
                gridAvailability.Rows.Add(room.Name, AvailabilityTypeAndWing(room, roomType), capacityLabel, slotText, "Available", "Request Slot");
            }
            lblRoomCount.Text = "Showing " + gridAvailability.Rows.Count + " open room slots";
        }

        private static void AddOpenRoomSlot(List<OpenRoomSlot> slots, string day, TimeSpan start, TimeSpan end)
        {
            if (end - start < TimeSpan.FromHours(1)) return;
            OpenRoomSlot existing = slots.FirstOrDefault(item => item.Start == start && item.End == end);
            if (existing == null)
            {
                existing = new OpenRoomSlot { Start = start, End = end };
                slots.Add(existing);
            }
            existing.Days.Add(day);
        }

        private static string AvailabilityTypeAndWing(RoomRecord room, string roomType)
        {
            string code = (room.Name ?? "").Trim();
            string location = code.Equals("LAB-206", StringComparison.OrdinalIgnoreCase) ? "Science Wing" :
                code.Equals("RM-305", StringComparison.OrdinalIgnoreCase) || code.Equals("RM-301", StringComparison.OrdinalIgnoreCase) ? "Main Bldg" :
                code.Equals("LAB-108", StringComparison.OrdinalIgnoreCase) ? "Eng. Wing" :
                code.Equals("AUD-101", StringComparison.OrdinalIgnoreCase) ? "Ground Floor" : "";
            return string.IsNullOrEmpty(location) ? roomType : roomType + " · " + location;
        }

        private static string FormatOpenWindow(TimeSpan start, TimeSpan end)
        {
            string startPeriod = start.Hours >= 12 ? "PM" : "AM";
            string endPeriod = end.Hours >= 12 ? "PM" : "AM";
            string startClock = FormatTwelveHourClock(start);
            if (startPeriod != endPeriod) startClock += " " + startPeriod;
            return startClock + "–" + FormatTwelveHourClock(end) + " " + endPeriod;
        }

        private static string FormatTwelveHourClock(TimeSpan time)
        {
            int hour = time.Hours % 12;
            if (hour == 0) hour = 12;
            return hour.ToString("00") + ":" + time.Minutes.ToString("00");
        }

        private void PaintAvailabilityStatusCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 4 || !string.Equals(Convert.ToString(e.FormattedValue), "Available", StringComparison.OrdinalIgnoreCase)) return;
            e.PaintBackground(e.ClipBounds, true);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            Rectangle badge = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2,
                Math.Max(64, Math.Min(82, e.CellBounds.Width - 16)), 22);
            using (GraphicsPath path = AvailabilityBadgePath(badge, 11))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(218, 250, 231)))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
            }
            TextRenderer.DrawText(e.Graphics, "Available", new Font("Segoe UI", 8F, FontStyle.Bold), badge,
                Color.FromArgb(21, 101, 57), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private static GraphicsPath AvailabilityBadgePath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed class OpenRoomSlot
        {
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
            public List<string> Days { get; } = new List<string>();
        }

        private void BindNotifications()
        {
            notificationCards.Controls.Clear();
            btnMarkNotificationsRead.Enabled = true;
            btnMarkNotificationsRead.Text = "Mark all as read";
            if (allSchedules.Any(item => string.Equals(item.Status, "Published", StringComparison.OrdinalIgnoreCase)))
                AddNotification("Class Schedule Published", "The Registrar has published your official class assignments for the active term.", DateTime.Today.ToString("MMM dd"));
            foreach (ScheduleChangeRequest request in changeRequests.OrderByDescending(item => item.SubmittedAt).Take(4))
            {
                AddNotification(request.ChangeType + " — " + request.SubjectCode,
                    request.Status + " · Submitted " + request.SubmittedAt.ToString("MMM dd, yyyy") + "\n" + request.ProposedAssignment,
                    request.SubmittedAt.ToString("MMM dd"));
            }
            foreach (FacultyOverloadRequest request in overloadRequests.OrderByDescending(item => item.SubmittedAt).Take(3))
                AddNotification("Overload Request — " + request.SubjectCode,
                    request.Status + " · " + request.RequestedUnits + " additional unit(s) · " + request.Reason,
                    request.SubmittedAt.ToString("MMM dd"));
            if (notificationCards.Controls.Count == 0) notificationCards.Controls.Add(EmptyMessage("No notifications yet. Updates about published schedules and requests will appear here."));
        }

        private void AddNotification(string heading, string detailText, string dateText)
        {
            bool isUnread = heading.IndexOf("published", StringComparison.OrdinalIgnoreCase) >= 0;
            Color surface = isUnread ? Color.FromArgb(243, 248, 247) : Color.White;
            var note = new RoundedPanel
            {
                Width = Math.Max(180, notificationCards.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4),
                Height = 72, Margin = new Padding(0, 0, 0, 6), Padding = new Padding(10),
                BackColor = surface, BorderColor = Color.FromArgb(214, 225, 222), CornerRadius = 6, Tag = isUnread
            };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = surface, Margin = Padding.Empty, Padding = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bool isPublished = heading.IndexOf("published", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isApproved = heading.IndexOf("approved", StringComparison.OrdinalIgnoreCase) >= 0;
            string glyph = isPublished ? "\uE789" : isApproved ? "\uE73E" : "\uE823";
            Color iconColor = isPublished ? Color.FromArgb(0, 75, 69) :
                isApproved ? Color.FromArgb(21, 101, 57) : Color.FromArgb(143, 93, 12);
            var icon = PortalLabel(glyph, 13F, true, iconColor);
            icon.Font = new Font("Segoe MDL2 Assets", 13F); icon.TextAlign = ContentAlignment.TopCenter; icon.Dock = DockStyle.Fill;
            icon.AutoEllipsis = false; icon.UseMnemonic = false;
            var title = PortalLabel(heading, 9F, true); title.Dock = DockStyle.Fill; title.UseMnemonic = false;
            var date = PortalLabel(dateText, 7.5F, false, Color.FromArgb(78, 94, 90)); date.Dock = DockStyle.Fill; date.TextAlign = ContentAlignment.TopRight;
            var detail = PortalLabel(detailText, 8F, false, Color.FromArgb(75, 91, 87)); detail.Dock = DockStyle.Fill; detail.TextAlign = ContentAlignment.TopLeft;
            layout.Controls.Add(icon, 0, 0); layout.SetRowSpan(icon, 2);
            layout.Controls.Add(title, 1, 0); layout.Controls.Add(date, 2, 0);
            layout.Controls.Add(detail, 1, 1); layout.SetColumnSpan(detail, 2);
            note.Controls.Add(layout); notificationCards.Controls.Add(note);
            ResizeNotificationCards();
        }

        private void ResizeNotificationCards()
        {
            if (notificationCards == null) return;
            int width = Math.Max(180, notificationCards.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4);
            foreach (Control control in notificationCards.Controls) control.Width = width;
        }

        private void MarkNotificationsRead()
        {
            foreach (Control control in notificationCards.Controls)
            {
                var note = control as RoundedPanel;
                if (note == null) continue;
                note.Tag = false;
                note.BackColor = Color.White;
                var layout = note.Controls.Count == 0 ? null : note.Controls[0] as TableLayoutPanel;
                if (layout != null) layout.BackColor = Color.White;
            }
            btnMarkNotificationsRead.Enabled = false;
            btnMarkNotificationsRead.Text = "All read";
        }

        private void BindProfile()
        {
            string email = faculty.Email ?? "";
            string[] nameParts = (faculty.FullName ?? "F").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            lblProfileInitials.Text = string.Concat(nameParts.Take(2).Select(item => item.Substring(0, 1).ToUpperInvariant()));
            lblProfileName.Text = faculty.FullName ?? "Faculty Member";
            string department = string.IsNullOrWhiteSpace(faculty.DepartmentName) ? "Faculty" : faculty.DepartmentName;
            lblProfileRole.Text = "Faculty · " + department;
            lblProfileId.Text = "FAC-" + faculty.UserId.ToString("0000");
            lblProfileStatus.Text = faculty.IsActive ? "Active" : "Inactive";
            lblProfileStatus.ForeColor = faculty.IsActive ? Color.FromArgb(21, 101, 57) : Color.FromArgb(111, 64, 52);
            profileStatusBadge.BackColor = faculty.IsActive ? Color.FromArgb(218, 250, 231) : Color.FromArgb(244, 235, 232);
            profileStatusBadge.BorderColor = profileStatusBadge.BackColor;
            lblProfileUnitCap.Text = unitLimit + " Units";
            lblProfileSpecialization.Text = "Not specified";
            SetProfileIdentity(notificationIdentity, faculty);
            foreach (TextBox box in new[] { txtProfileEmail, txtNotificationEmail }) box.Text = email;
            LoadContactPreferences();
        }

        private void SetProfileIdentity(Panel host, User user)
        {
            host.Controls.Clear();
            bool compactIdentity = string.Equals(host.Name, "notificationIdentity", StringComparison.OrdinalIgnoreCase);
            var avatar = new RoundedPanel { Width = 54, Height = 54, Left = 0, Top = 0, CornerRadius = 27,
                BackColor = Color.FromArgb(153, 83, 0), BorderColor = Color.FromArgb(153, 83, 0), Padding = Padding.Empty };
            var initials = string.Concat((user.FullName ?? "F").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(item => item.Substring(0, 1).ToUpperInvariant()));
            var avatarText = PortalLabel(initials, 12F, true, Color.White); avatarText.TextAlign = ContentAlignment.MiddleCenter; avatar.Controls.Add(avatarText);
            if (compactIdentity)
            {
                var identityLayout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.White,
                    Margin = Padding.Empty, Padding = Padding.Empty
                };
                identityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
                identityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                identityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
                identityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
                avatar.Anchor = AnchorStyles.None;
                var compactName = PortalLabel(user.FullName ?? "Faculty Member", 11F, true);
                compactName.Dock = DockStyle.Fill; compactName.TextAlign = ContentAlignment.MiddleLeft;
                var departmentName = string.IsNullOrWhiteSpace(user.DepartmentName) ? "Faculty" : user.DepartmentName;
                var compactDetails = PortalLabel("FAC-" + user.UserId.ToString("0000") + "  ·  " + departmentName,
                    8.5F, false, Color.FromArgb(43, 61, 57));
                compactDetails.Dock = DockStyle.Fill; compactDetails.TextAlign = ContentAlignment.MiddleLeft;
                identityLayout.Controls.Add(avatar, 0, 0); identityLayout.SetRowSpan(avatar, 2);
                identityLayout.Controls.Add(compactName, 1, 0); identityLayout.Controls.Add(compactDetails, 1, 1);
                host.Controls.Add(identityLayout);
                return;
            }
            var name = PortalLabel(user.FullName ?? "Faculty Member", 11F, true); name.SetBounds(66, 2, Math.Max(160, host.ClientSize.Width - 70), 25);
            string department = string.IsNullOrWhiteSpace(user.DepartmentName) ? "Faculty" : user.DepartmentName;
            var departmentLabel = PortalLabel(department, 8.5F, false, Color.FromArgb(82, 98, 94));
            departmentLabel.SetBounds(66, 27, Math.Max(160, host.ClientSize.Width - 70), 21);
            var id = PortalLabel("FAC-" + user.UserId.ToString("0000"), 8F, false, Color.FromArgb(0, 75, 69)); id.SetBounds(66, 47, Math.Max(160, host.ClientSize.Width - 70), 18);
            host.Controls.Add(avatar); host.Controls.Add(name); host.Controls.Add(departmentLabel); host.Controls.Add(id);
            if (host.Height > 100)
            {
                var separator = new Panel { BackColor = Color.FromArgb(193, 207, 203), Height = 1, Left = 0, Top = 76, Width = Math.Max(120, host.ClientSize.Width - 8), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
                host.Controls.Add(separator);
                AddProfileDetail(host, "Employment Status", user.IsActive ? "Active" : "Inactive", 100);
                AddProfileDetail(host, "Regular Unit Cap", unitLimit + " Units", 136);
                AddProfileDetail(host, "Department", string.IsNullOrWhiteSpace(user.DepartmentName) ? "Not assigned" : user.DepartmentName, 172);
            }
        }

        private static void AddProfileDetail(Panel host, string label, string value, int top)
        {
            var caption = PortalLabel(label, 8.5F, true, Color.FromArgb(74, 90, 86)); caption.SetBounds(0, top, 130, 25);
            var detail = PortalLabel(value, 8.5F, false); detail.SetBounds(132, top, Math.Max(100, host.ClientSize.Width - 140), 25);
            detail.TextAlign = ContentAlignment.MiddleRight; detail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            host.Controls.Add(caption); host.Controls.Add(detail);
        }

        private void LoadContactPreferences()
        {
            try
            {
                using (var connection = DbConnectionFactory.Default.CreateConnection())
                using (var command = new MySqlCommand(@"SELECT ContactNumber, ConsultationHours FROM FacultyProfilePreferences WHERE FacultyId = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", faculty.UserId); connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        string phone = ""; string hours = "";
                        if (reader.Read()) { phone = reader.GetString(0); hours = reader.GetString(1); }
                        txtProfilePhone.Text = txtNotificationPhone.Text = phone;
                        txtConsultationHours.Text = txtNotificationHours.Text = hours;
                    }
                }
            }
            catch { }
        }

        private void SaveProfile(bool fromNotifications)
        {
            try
            {
                TextBox emailBox = fromNotifications ? txtNotificationEmail : txtProfileEmail;
                TextBox phoneBox = fromNotifications ? txtNotificationPhone : txtProfilePhone;
                TextBox hoursBox = fromNotifications ? txtNotificationHours : txtConsultationHours;
                if (string.IsNullOrWhiteSpace(emailBox.Text) || !emailBox.Text.Contains("@"))
                    throw new InvalidOperationException("Enter a valid institutional email address.");
                User edited = new UserRepository(DbConnectionFactory.Default).GetById(faculty.UserId);
                if (edited == null) throw new InvalidOperationException("Your faculty account could not be found.");
                edited.Email = emailBox.Text.Trim();
                if (!new UserRepository(DbConnectionFactory.Default).Update(edited)) throw new InvalidOperationException("Your profile could not be saved.");
                using (var connection = DbConnectionFactory.Default.CreateConnection())
                using (var command = new MySqlCommand(@"INSERT INTO FacultyProfilePreferences (FacultyId,ContactNumber,ConsultationHours) VALUES (@id,@phone,@hours)
                    ON DUPLICATE KEY UPDATE ContactNumber=@phone, ConsultationHours=@hours", connection))
                {
                    command.Parameters.AddWithValue("@id", faculty.UserId); command.Parameters.AddWithValue("@phone", phoneBox.Text.Trim());
                    command.Parameters.AddWithValue("@hours", hoursBox.Text.Trim()); connection.Open(); command.ExecuteNonQuery();
                }
                faculty.Email = edited.Email;
                txtProfileEmail.Text = txtNotificationEmail.Text = edited.Email;
                txtProfilePhone.Text = txtNotificationPhone.Text = phoneBox.Text.Trim();
                txtConsultationHours.Text = txtNotificationHours.Text = hoursBox.Text.Trim();
                MessageBox.Show("Your contact information was saved.", "Faculty Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Your profile could not be saved.\n\n" + ex.Message, "Faculty Profile", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SubmitScheduleChange()
        {
            try
            {
                ClassChoice choice = cboRequestSchedule.SelectedItem as ClassChoice;
                if (choice == null) throw new InvalidOperationException("Select one of your assigned classes.");
                if (string.IsNullOrWhiteSpace(txtRequestReason.Text)) throw new InvalidOperationException("Enter a reason for your request.");
                if (timeRequestEnd.Value.TimeOfDay <= timeRequestStart.Value.TimeOfDay) throw new InvalidOperationException("The end time must be later than the start time.");
                string type = Convert.ToString(cboRequestType.SelectedItem) == "Room Swap" ? "Room change" : "Time/day change";
                new ScheduleChangeRequestRepository(DbConnectionFactory.Default).Create(new ScheduleChangeRequest
                {
                    ScheduleId = choice.Schedule.ScheduleId, FacultyId = faculty.UserId, ChangeType = type,
                    ProposedDays = cboRequestDay.Text.Trim(), ProposedStartTime = timeRequestStart.Value.TimeOfDay,
                    ProposedEndTime = timeRequestEnd.Value.TimeOfDay, ProposedRoom = Convert.ToString(cboRequestRoom.SelectedItem),
                    Reason = txtRequestReason.Text.Trim()
                });
                MessageBox.Show("Your request was submitted for Registrar review.", "Schedule Change Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRequestRefresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The schedule-change request could not be submitted.\n\n" + ex.Message,
                    "Schedule Change Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRequestRefresh()
        {
            changeRequests = new ScheduleChangeRequestRepository(DbConnectionFactory.Default).GetForFaculty(faculty.UserId);
            BindRequestHistory(); BindNotifications();
            ScheduleChangeRequest recent = changeRequests.OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            if (recent == null) UpdateDashboardRequest("No requests submitted yet.", "Your schedule and overload requests will appear here.", "");
            else UpdateDashboardRequest(recent.ChangeType + " — " + recent.SubjectCode + " · " + recent.Section,
                "Submitted " + recent.SubmittedAt.ToString("MMM dd, yyyy") + " · " + recent.ProposedAssignment, recent.Status);
        }

        private void SubmitOverloadRequest()
        {
            try
            {
                OfferingChoice choice = cboOverloadOffering.SelectedItem as OfferingChoice;
                if (choice == null) throw new InvalidOperationException("Select a subject offering.");
                if (string.IsNullOrWhiteSpace(txtOverloadReason.Text)) throw new InvalidOperationException("Enter a justification for the additional units.");
                var repository = new FacultyOverloadRequestRepository(DbConnectionFactory.Default);
                repository.Create(new FacultyOverloadRequest
                {
                    FacultyId = faculty.UserId, SubjectId = choice.Subject.SubjectId,
                    RequestedUnits = choice.Subject.Units, CurrentUnits = currentUnits,
                    MaximumUnits = unitLimit, Reason = txtOverloadReason.Text.Trim()
                });
                MessageBox.Show("Your overload request was sent to the Registrar for review.", "Overload Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                overloadRequests = repository.GetForFaculty(faculty.UserId);
                BindOverloadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The overload request could not be submitted.\n\n" + ex.Message,
                    "Overload Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static int DayColumn(string day)
        {
            switch ((day ?? "").Trim().ToUpperInvariant())
            {
                case "MON": case "MONDAY": return 1;
                case "TUE": case "TUESDAY": return 2;
                case "WED": case "WEDNESDAY": return 3;
                case "THU": case "THURSDAY": return 4;
                case "FRI": case "FRIDAY": return 5;
                case "SAT": case "SATURDAY": return 6;
                default: return 0;
            }
        }

        private static bool IsStatus(string actual, string expected)
        {
            return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
        }

        private static void ApplyRoundedButton(Button button, int radius)
        {
            Action update = () =>
            {
                if (button.Width < 2 || button.Height < 2) return;
                int diameter = Math.Min(radius * 2, Math.Min(button.Width, button.Height));
                using (var path = new GraphicsPath())
                {
                    path.AddArc(0, 0, diameter, diameter, 180, 90);
                    path.AddArc(button.Width - diameter, 0, diameter, diameter, 270, 90);
                    path.AddArc(button.Width - diameter, button.Height - diameter, diameter, diameter, 0, 90);
                    path.AddArc(0, button.Height - diameter, diameter, diameter, 90, 90);
                    path.CloseFigure();
                    if (button.Region != null) button.Region.Dispose();
                    button.Region = new Region(path);
                }
            };
            button.Resize += (sender, args) => update();
            update();
        }

        private sealed class ClassChoice
        {
            public Schedule Schedule { get; private set; }
            public string Display { get { return Schedule.SubjectCode + " · " + Schedule.Section + " (" + Schedule.Days + " " + Schedule.TimeText + ")"; } }
            public ClassChoice(Schedule schedule) { Schedule = schedule; }
            public override string ToString() { return Display; }
        }

        private sealed class OfferingChoice
        {
            public Subject Subject { get; private set; }
            public string Display { get { return Subject.Code + " · " + Subject.Title + " (" + Subject.Units + " units)"; } }
            public OfferingChoice(Subject subject) { Subject = subject; }
            public override string ToString() { return Display; }
        }
    }
}
