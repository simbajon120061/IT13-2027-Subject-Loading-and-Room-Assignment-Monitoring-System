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
        private User faculty;
        private int unitLimit = 21;
        private int currentUnits;
        private int loadProgressPercent;
        private bool loaded;
        private bool arrangingRoomAssignments;
        private int roomCardPage;
        public FacultyPortalControl() : this("Dashboard", null)
        {
        }

        public FacultyPortalControl(string pageName) : this(pageName, null)
        {
        }

        public FacultyPortalControl(string pageName, Action<string> navigateTo)
        {
            requestedPage = string.IsNullOrWhiteSpace(pageName) ? "Dashboard" : pageName;
            navigate = navigateTo;
            InitializeComponent();
            InitializeTeachingPagesAppearance();
            AddScheduleAndRoomViewFilters();
            InitializeAccountPagesAppearance();
            SelectPage(requestedPage);
            InitializeFacultyButtonAppearance();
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
                if (loaded)
                    BindSchedule(subjects.GroupBy(item => item.SubjectId).ToDictionary(group => group.Key, group => group.First().Units));
            };
            AddViewFilter(tabSchedule, scheduleViewFilter, "Schedule view");
            roomAssignmentViewFilter = CreateScheduleViewFilter();
            roomAssignmentViewFilter.SelectedIndexChanged += (sender, e) =>
            {
                if (loaded)
                    BindRoomAssignments();
            };
            AddViewFilter(tabRoomAssignments, roomAssignmentViewFilter, "Room assignment view");
        }

        private void GoTo(string page)
        {
            if (navigate != null)
                navigate(page);
            else
                SelectPage(page);
        }

        private void LoadFacultyData()
        {
            if (loaded)
                return;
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
                facultySchedules = allSchedules.Where(item => item.FacultyId == faculty.UserId && string.Equals(item.Status, "Published", StringComparison.OrdinalIgnoreCase)).ToList();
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
                foreach (DataGridView grid in new[]
                {
                    gridDashboardLoad,
                    gridTeachingLoad,
                    gridSchedule,
                    gridAvailability,
                    gridChangeHistory,
                    gridOverloadHistory
                }

                )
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
            int pending = changeRequests.Count(item => IsStatus(item.Status, "Pending")) + overloadRequests.Count(item => IsStatus(item.Status, "Pending"));
            lblMetricRequests.Text = pending.ToString();
            gridDashboardLoad.Rows.Clear();
            foreach (Schedule item in facultySchedules.OrderBy(item => item.StartTime).Take(8))
                AddScheduleRow(gridDashboardLoad, item, unitsBySubject, false);
            ScheduleChangeRequest recent = changeRequests.OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            FacultyOverloadRequest recentOverload = overloadRequests.OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            if (recentOverload != null && (recent == null || recentOverload.SubmittedAt > recent.SubmittedAt))
                UpdateDashboardRequest("Overload Request — " + recentOverload.SubjectCode + " (+" + recentOverload.RequestedUnits + " units)", "Submitted " + recentOverload.SubmittedAt.ToString("MMM dd, yyyy") + " · " + recentOverload.Reason, recentOverload.Status);
            else if (recent != null)
                UpdateDashboardRequest(recent.ChangeType + " — " + recent.SubjectCode + " · " + recent.Section, "Submitted " + recent.SubmittedAt.ToString("MMM dd, yyyy") + " · " + recent.ProposedAssignment, recent.Status);
            else
                UpdateDashboardRequest("No requests submitted yet.", "Your schedule and overload requests will appear here.", "");
            bool published = facultySchedules.Count > 0;
            lblDashboardNotificationTitle.Text = published ? "Official Schedule Published" : currentUnits > unitLimit ? "Teaching Load Requires Review" : "Recent Schedule & Request Updates";
            lblDashboardNotification.Text = published ? "The Registrar published your official class assignments for " + facultySchedules.Count + (facultySchedules.Count == 1 ? " class." : " classes.") : currentUnits > unitLimit ? "Your current load is above the regular unit cap. Review your overload request status." : recent == null && recentOverload == null ? "No new schedule or request updates." : "Latest request status: " + (recentOverload != null && (recent == null || recentOverload.SubmittedAt > recent.SubmittedAt) ? recentOverload.Status : recent.Status) + ".";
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
                if (subject == null)
                    continue;
                lectureHours += subject.LectureHours;
                labHours += subject.LabHours;
            }

            FacultyOverloadRequest pendingOverload = overloadRequests.Where(item => IsStatus(item.Status, "Pending")).OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            string overloadNote = pendingOverload == null ? "No pending overload request" : "Pending Overload: +" + pendingOverload.RequestedUnits + " units (" + pendingOverload.SubjectCode + ")";
            lblLoadBreakdown.Text = "Lecture: " + lectureHours.ToString("0.#") + " hrs/wk  ·  Laboratory: " + labHours.ToString("0.#") + " hrs/wk  ·  " + overloadNote;
            gridTeachingLoad.Rows.Clear();
            foreach (Schedule item in facultySchedules.OrderBy(item => item.StartTime))
                AddScheduleRow(gridTeachingLoad, item, unitsBySubject, true);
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
                grid.Rows.Add(code, subjectTitle, schedule.Section, schedule.Days + " · " + schedule.TimeText, schedule.Room, unitsHours, status);
            else
                grid.Rows.Add(code, subjectTitle, schedule.Section, schedule.Days + " · " + schedule.TimeText, schedule.Room, unitsHours);
        }

        private int GetWeeklyHours(Schedule schedule, Dictionary<int, int> unitsBySubject)
        {
            Subject subject = subjects.FirstOrDefault(item => item.SubjectId == schedule.SubjectId);
            if (subject != null)
                return (int)Math.Ceiling(subject.LectureHours + subject.LabHours);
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
            var timeRows = visibleSchedules.GroupBy(item => FormatClock(item.StartTime) + "–" + FormatClock(item.EndTime)).OrderBy(group => group.Min(item => item.StartTime));
            foreach (var group in timeRows)
            {
                var cells = new object[gridSchedule.Columns.Count];
                cells[0] = group.Key;
                foreach (Schedule item in group)
                {
                    Subject subject = subjects.FirstOrDefault(candidate => candidate.SubjectId == item.SubjectId);
                    RoomRecord room = rooms.FirstOrDefault(candidate => string.Equals(candidate.Name, item.Room, StringComparison.OrdinalIgnoreCase));
                    string subjectCode = subject == null ? item.SubjectCode : subject.Code;
                    string roomType = room == null ? "" : room.RoomType ?? "";
                    if (roomType.IndexOf("computer", StringComparison.OrdinalIgnoreCase) >= 0)
                        roomType = "Comp Lab";
                    else if (roomType.IndexOf("lecture", StringComparison.OrdinalIgnoreCase) >= 0)
                        roomType = "Lecture";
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

        private void BindRoomAssignments()
        {
            roomCardPage = 0;
            foreach (Control card in roomCards.Controls.Cast<Control>().ToArray())
                card.Dispose();
            int width = Math.Max(280, roomCards.ClientSize.Width - 16);
            foreach (var group in facultySchedules.Where(item => !string.IsNullOrWhiteSpace(item.Room) && MatchesRoomAssignmentView(item)).GroupBy(item => item.Room, StringComparer.OrdinalIgnoreCase).OrderBy(group => group.Key))
            {
                RoomRecord room = rooms.FirstOrDefault(roomRow => string.Equals(roomRow.Name, group.Key, StringComparison.OrdinalIgnoreCase));
                List<string> assignmentsForRoom = group.GroupBy(schedule => new { schedule.SubjectId, schedule.Days, schedule.StartTime, schedule.EndTime }).OrderBy(slot => slot.Min(schedule => schedule.StartTime)).Select(slot =>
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

            if (roomCards.Controls.Count == 0)
                roomCards.Controls.Add(EmptyMessage("No room assignments have been published for your classes."));
            LayoutRoomAssignments();
        }

        private bool MatchesScheduleView(Schedule schedule)
        {
            return MatchesSelectedDay(schedule, scheduleViewFilter);
        }

        private bool MatchesRoomAssignmentView(Schedule schedule)
        {
            return MatchesSelectedDay(schedule, roomAssignmentViewFilter);
        }

        private static bool MatchesSelectedDay(Schedule schedule, ComboBox filter)
        {
            string selected = filter == null ? "Week view" : Convert.ToString(filter.SelectedItem);
            return selected == "Week view" || selected == "Semester view" || schedule.DayTokens().Any(day => day.StartsWith(selected.Substring(0, 3), StringComparison.OrdinalIgnoreCase));
        }

        private static string RoomDisplayTitle(string roomType)
        {
            if (roomType.IndexOf("computer", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Computer Laboratory";
            if (roomType.IndexOf("lecture", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Lecture Room";
            if (roomType.IndexOf("lab", StringComparison.OrdinalIgnoreCase) >= 0)
                return roomType;
            if (roomType.IndexOf("general", StringComparison.OrdinalIgnoreCase) >= 0)
                return "General Classroom";
            return roomType == "Room type not specified" ? "Assigned Classroom" : roomType + " Room";
        }

        private static string FormatRoomTime(TimeSpan time)
        {
            return DateTime.Today.Add(time).ToString("hh:mm tt");
        }

        private void BindRequestChoices()
        {
            cboRequestType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestSchedule.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestDay.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOverloadOffering.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequestSchedule.Items.Clear();
            foreach (Schedule item in facultySchedules.OrderBy(item => item.StartTime))
                cboRequestSchedule.Items.Add(new ClassChoice(item));
            cboRequestSchedule.DisplayMember = "Display";
            if (cboRequestSchedule.Items.Count > 0)
                cboRequestSchedule.SelectedIndex = 0;
            cboRequestRoom.Items.Clear();
            foreach (RoomRecord room in rooms)
                cboRequestRoom.Items.Add(room.Name);
            if (cboRequestRoom.Items.Count > 0)
                cboRequestRoom.SelectedIndex = 0;
            cboRequestDay.Items.Clear();
            foreach (string days in facultySchedules.Select(item => item.Days).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct(StringComparer.OrdinalIgnoreCase))
                cboRequestDay.Items.Add(days);
            foreach (string days in new[]
            {
                "Mon/Wed",
                "Tue/Thu",
                "Monday",
                "Tuesday",
                "Wednesday",
                "Thursday",
                "Friday"
            }

            )
                if (!cboRequestDay.Items.Cast<object>().Any(item => string.Equals(Convert.ToString(item), days, StringComparison.OrdinalIgnoreCase)))
                    cboRequestDay.Items.Add(days);
            cboOverloadOffering.Items.Clear();
            foreach (Subject subject in subjects.Where(item => item.ActiveThisTerm || string.Equals(item.Status, "Active", StringComparison.OrdinalIgnoreCase)))
                cboOverloadOffering.Items.Add(new OfferingChoice(subject));
            cboOverloadOffering.DisplayMember = "Display";
            if (cboOverloadOffering.Items.Count > 0)
                cboOverloadOffering.SelectedIndex = 0;
            SetRequestDefaults();
        }

        private void SetRequestDefaults()
        {
            ClassChoice choice = cboRequestSchedule.SelectedItem as ClassChoice;
            if (choice == null)
            {
                lblRequestSelectedClass.Text = "Select a class";
                return;
            }

            Schedule schedule = choice.Schedule;
            lblRequestSelectedClass.Text = schedule.SubjectCode + " · " + schedule.Section;
            int dayIndex = cboRequestDay.Items.IndexOf(schedule.Days);
            if (dayIndex >= 0)
                cboRequestDay.SelectedIndex = dayIndex;
            timeRequestStart.Value = DateTime.Today.Add(schedule.StartTime);
            timeRequestEnd.Value = DateTime.Today.Add(schedule.EndTime);
            int roomIndex = cboRequestRoom.Items.IndexOf(schedule.Room);
            if (roomIndex >= 0)
                cboRequestRoom.SelectedIndex = roomIndex;
        }

        private void BindRequestHistory()
        {
            gridChangeHistory.Rows.Clear();
            var historyRows = changeRequests.Select(request => new { request.SubmittedAt, Type = RequestHistoryType(request.ChangeType), Details = request.SubjectCode + (string.IsNullOrWhiteSpace(request.Section) ? "" : " · " + request.Section) + (string.IsNullOrWhiteSpace(request.ProposedAssignment) ? "" : " — " + request.ProposedAssignment), request.Status }).Concat(overloadRequests.Select(request => new { request.SubmittedAt, Type = "Overload", Details = request.SubjectCode + " " + request.SubjectTitle + " (+" + request.RequestedUnits + " units)", request.Status })).OrderByDescending(item => item.SubmittedAt).ToList();
            foreach (var request in historyRows)
                gridChangeHistory.Rows.Add(request.SubmittedAt.ToString("MMM dd,\nyyyy"), request.Type, request.Details, request.Status);
            lblRequestCount.Text = historyRows.Count + (historyRows.Count == 1 ? " request submitted" : " requests submitted");
            if (gridChangeHistory.Rows.Count == 0)
                gridChangeHistory.Rows.Add("—", "—", "No requests submitted yet.", "—");
        }

        private static string RequestHistoryType(string changeType)
        {
            if (!string.IsNullOrWhiteSpace(changeType) && changeType.IndexOf("room", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Room Swap";
            return "Schedule Change";
        }

        private void BindOverloadHistory()
        {
            gridOverloadHistory.Rows.Clear();
            lblOverloadRequestCount.Text = overloadRequests.Count + (overloadRequests.Count == 1 ? " request" : " requests");
            foreach (FacultyOverloadRequest request in overloadRequests.OrderByDescending(item => item.SubmittedAt))
                gridOverloadHistory.Rows.Add("Current term", request.SubjectCode + " · " + request.SubjectTitle, "+" + request.RequestedUnits + " units (" + (request.CurrentUnits + request.RequestedUnits) + " total)", request.Status);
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
            lblOverloadSelectedUnits.Text = choice == null ? "Select a subject offering." : choice.Subject.Units + " Units (+" + Math.Max(0, currentUnits + extra - unitLimit) + " Overload)";
        }

        private void BindAvailability()
        {
            if (gridAvailability == null || rooms == null)
                return;
            gridAvailability.Rows.Clear();
            string type = Convert.ToString(cboAvailabilityType.SelectedItem) ?? "All Room Types";
            int selectedDay = cboAvailabilityDay == null ? 0 : cboAvailabilityDay.SelectedIndex;
            string[] dayNames =
            {
                "Monday",
                "Tuesday",
                "Wednesday",
                "Thursday",
                "Friday"
            };
            string[] dayShortNames =
            {
                "Mon",
                "Tue",
                "Wed",
                "Thu",
                "Fri"
            };
            int firstDay = selectedDay <= 0 ? 0 : selectedDay - 1;
            int lastDay = selectedDay <= 0 ? dayNames.Length - 1 : firstDay;
            foreach (RoomRecord room in rooms.Where(item => type == "All Room Types" || string.Equals(item.RoomType, type, StringComparison.OrdinalIgnoreCase)).OrderBy(item => item.Name))
            {
                var roomSchedules = allSchedules.Where(item => string.Equals(item.Room, room.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                var openSlots = new List<OpenRoomSlot>();
                for (int dayIndex = firstDay; dayIndex <= lastDay; dayIndex++)
                {
                    var daySchedules = roomSchedules.Where(item => item.DayTokens().Any(token => token.StartsWith(dayShortNames[dayIndex], StringComparison.OrdinalIgnoreCase))).ToList();
                    TimeSpan? openStart = null;
                    TimeSpan campusStart = TimeSpan.FromHours(8);
                    TimeSpan campusEnd = TimeSpan.FromHours(17);
                    for (TimeSpan cursor = campusStart; cursor < campusEnd; cursor = cursor.Add(TimeSpan.FromMinutes(30)))
                    {
                        TimeSpan next = cursor.Add(TimeSpan.FromMinutes(30));
                        bool occupied = daySchedules.Any(item => item.StartTime < next && item.EndTime > cursor);
                        if (!occupied && !openStart.HasValue)
                            openStart = cursor;
                        if (occupied && openStart.HasValue)
                        {
                            AddOpenRoomSlot(openSlots, dayShortNames[dayIndex], openStart.Value, cursor);
                            openStart = null;
                        }
                    }

                    if (openStart.HasValue)
                        AddOpenRoomSlot(openSlots, dayShortNames[dayIndex], openStart.Value, campusEnd);
                }

                if (openSlots.Count == 0)
                    continue;
                string slotText = string.Join("; ", openSlots.OrderBy(item => item.Start).ThenBy(item => item.End).Take(2).Select(item => string.Join("/", item.Days) + " " + FormatOpenWindow(item.Start, item.End)));
                string roomType = string.IsNullOrWhiteSpace(room.RoomType) ? "Room" : room.RoomType.Trim();
                string capacityLabel = room.Capacity <= 0 ? "Not set" : room.Capacity + (roomType.IndexOf("lab", StringComparison.OrdinalIgnoreCase) >= 0 ? " workstations" : " seats");
                gridAvailability.Rows.Add(room.Name, AvailabilityTypeAndWing(room, roomType), capacityLabel, slotText, "Available", "Request Slot");
            }

            lblRoomCount.Text = "Showing " + gridAvailability.Rows.Count + " open room slots";
        }

        private static void AddOpenRoomSlot(List<OpenRoomSlot> slots, string day, TimeSpan start, TimeSpan end)
        {
            if (end - start < TimeSpan.FromHours(1))
                return;
            OpenRoomSlot existing = slots.FirstOrDefault(item => item.Start == start && item.End == end);
            if (existing == null)
            {
                existing = new OpenRoomSlot
                {
                    Start = start,
                    End = end
                };
                slots.Add(existing);
            }

            existing.Days.Add(day);
        }

        private static string AvailabilityTypeAndWing(RoomRecord room, string roomType)
        {
            string code = (room.Name ?? "").Trim();
            string location = code.Equals("LAB-206", StringComparison.OrdinalIgnoreCase) ? "Science Wing" : code.Equals("RM-305", StringComparison.OrdinalIgnoreCase) || code.Equals("RM-301", StringComparison.OrdinalIgnoreCase) ? "Main Bldg" : code.Equals("LAB-108", StringComparison.OrdinalIgnoreCase) ? "Eng. Wing" : code.Equals("AUD-101", StringComparison.OrdinalIgnoreCase) ? "Ground Floor" : "";
            return string.IsNullOrEmpty(location) ? roomType : roomType + " · " + location;
        }

        private static string FormatOpenWindow(TimeSpan start, TimeSpan end)
        {
            string startPeriod = start.Hours >= 12 ? "PM" : "AM";
            string endPeriod = end.Hours >= 12 ? "PM" : "AM";
            string startClock = FormatTwelveHourClock(start);
            if (startPeriod != endPeriod)
                startClock += " " + startPeriod;
            return startClock + "–" + FormatTwelveHourClock(end) + " " + endPeriod;
        }

        private static string FormatTwelveHourClock(TimeSpan time)
        {
            int hour = time.Hours % 12;
            if (hour == 0)
                hour = 12;
            return hour.ToString("00") + ":" + time.Minutes.ToString("00");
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
                AddNotification(request.ChangeType + " — " + request.SubjectCode, request.Status + " · Submitted " + request.SubmittedAt.ToString("MMM dd, yyyy") + "\n" + request.ProposedAssignment, request.SubmittedAt.ToString("MMM dd"));
            }

            foreach (FacultyOverloadRequest request in overloadRequests.OrderByDescending(item => item.SubmittedAt).Take(3))
                AddNotification("Overload Request — " + request.SubjectCode, request.Status + " · " + request.RequestedUnits + " additional unit(s) · " + request.Reason, request.SubmittedAt.ToString("MMM dd"));
            if (notificationCards.Controls.Count == 0)
                notificationCards.Controls.Add(EmptyMessage("No notifications yet. Updates about published schedules and requests will appear here."));
        }

        private void MarkNotificationsRead()
        {
            foreach (Control control in notificationCards.Controls)
            {
                var note = control as RoundedPanel;
                if (note == null)
                    continue;
                note.Tag = false;
                note.BackColor = Color.White;
                var layout = note.Controls.Count == 0 ? null : note.Controls[0] as TableLayoutPanel;
                if (layout != null)
                    layout.BackColor = Color.White;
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
            foreach (TextBox box in new[]
            {
                txtProfileEmail,
                txtNotificationEmail
            }

            )
                box.Text = email;
            LoadContactPreferences();
        }

        private void LoadContactPreferences()
        {
            try
            {
                using (var connection = DbConnectionFactory.Default.CreateConnection())
                using (var command = new MySqlCommand(@"SELECT ContactNumber, ConsultationHours FROM FacultyProfilePreferences WHERE FacultyId = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", faculty.UserId);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        string phone = "";
                        string hours = "";
                        if (reader.Read())
                        {
                            phone = reader.GetString(0);
                            hours = reader.GetString(1);
                        }

                        txtProfilePhone.Text = txtNotificationPhone.Text = phone;
                        txtConsultationHours.Text = txtNotificationHours.Text = hours;
                    }
                }
            }
            catch
            {
            }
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
                if (edited == null)
                    throw new InvalidOperationException("Your faculty account could not be found.");
                edited.Email = emailBox.Text.Trim();
                if (!new UserRepository(DbConnectionFactory.Default).Update(edited))
                    throw new InvalidOperationException("Your profile could not be saved.");
                using (var connection = DbConnectionFactory.Default.CreateConnection())
                using (var command = new MySqlCommand(@"INSERT INTO FacultyProfilePreferences (FacultyId,ContactNumber,ConsultationHours) VALUES (@id,@phone,@hours)
                    ON DUPLICATE KEY UPDATE ContactNumber=@phone, ConsultationHours=@hours", connection))
                {
                    command.Parameters.AddWithValue("@id", faculty.UserId);
                    command.Parameters.AddWithValue("@phone", phoneBox.Text.Trim());
                    command.Parameters.AddWithValue("@hours", hoursBox.Text.Trim());
                    connection.Open();
                    command.ExecuteNonQuery();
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
                if (choice == null)
                    throw new InvalidOperationException("Select one of your assigned classes.");
                if (string.IsNullOrWhiteSpace(txtRequestReason.Text))
                    throw new InvalidOperationException("Enter a reason for your request.");
                if (timeRequestEnd.Value.TimeOfDay <= timeRequestStart.Value.TimeOfDay)
                    throw new InvalidOperationException("The end time must be later than the start time.");
                string type = Convert.ToString(cboRequestType.SelectedItem) == "Room Swap" ? "Room change" : "Time/day change";
                new ScheduleChangeRequestRepository(DbConnectionFactory.Default).Create(new ScheduleChangeRequest { ScheduleId = choice.Schedule.ScheduleId, FacultyId = faculty.UserId, ChangeType = type, ProposedDays = cboRequestDay.Text.Trim(), ProposedStartTime = timeRequestStart.Value.TimeOfDay, ProposedEndTime = timeRequestEnd.Value.TimeOfDay, ProposedRoom = Convert.ToString(cboRequestRoom.SelectedItem), Reason = txtRequestReason.Text.Trim() });
                MessageBox.Show("Your request was submitted for Registrar review.", "Schedule Change Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRequestRefresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The schedule-change request could not be submitted.\n\n" + ex.Message, "Schedule Change Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadRequestRefresh()
        {
            changeRequests = new ScheduleChangeRequestRepository(DbConnectionFactory.Default).GetForFaculty(faculty.UserId);
            BindRequestHistory();
            BindNotifications();
            ScheduleChangeRequest recent = changeRequests.OrderByDescending(item => item.SubmittedAt).FirstOrDefault();
            if (recent == null)
                UpdateDashboardRequest("No requests submitted yet.", "Your schedule and overload requests will appear here.", "");
            else
                UpdateDashboardRequest(recent.ChangeType + " — " + recent.SubjectCode + " · " + recent.Section, "Submitted " + recent.SubmittedAt.ToString("MMM dd, yyyy") + " · " + recent.ProposedAssignment, recent.Status);
        }

        private void SubmitOverloadRequest()
        {
            try
            {
                OfferingChoice choice = cboOverloadOffering.SelectedItem as OfferingChoice;
                if (choice == null)
                    throw new InvalidOperationException("Select a subject offering.");
                if (string.IsNullOrWhiteSpace(txtOverloadReason.Text))
                    throw new InvalidOperationException("Enter a justification for the additional units.");
                var repository = new FacultyOverloadRequestRepository(DbConnectionFactory.Default);
                repository.Create(new FacultyOverloadRequest { FacultyId = faculty.UserId, SubjectId = choice.Subject.SubjectId, RequestedUnits = choice.Subject.Units, CurrentUnits = currentUnits, MaximumUnits = unitLimit, Reason = txtOverloadReason.Text.Trim() });
                MessageBox.Show("Your overload request was sent to the Registrar for review.", "Overload Request", MessageBoxButtons.OK, MessageBoxIcon.Information);
                overloadRequests = repository.GetForFaculty(faculty.UserId);
                BindOverloadHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The overload request could not be submitted.\n\n" + ex.Message, "Overload Request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static int DayColumn(string day)
        {
            switch ((day ?? "").Trim().ToUpperInvariant())
            {
                case "MON":
                case "MONDAY":
                    return 1;
                case "TUE":
                case "TUESDAY":
                    return 2;
                case "WED":
                case "WEDNESDAY":
                    return 3;
                case "THU":
                case "THURSDAY":
                    return 4;
                case "FRI":
                case "FRIDAY":
                    return 5;
                case "SAT":
                case "SATURDAY":
                    return 6;
                default:
                    return 0;
            }
        }

        private static bool IsStatus(string actual, string expected)
        {
            return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
        }

        private sealed class ClassChoice
        {
            public Schedule Schedule { get; private set; }

            public string Display
            {
                get
                {
                    return Schedule.SubjectCode + " · " + Schedule.Section + " (" + Schedule.Days + " " + Schedule.TimeText + ")";
                }
            }

            public ClassChoice(Schedule schedule)
            {
                Schedule = schedule;
            }

            public override string ToString()
            {
                return Display;
            }
        }

        private sealed class OfferingChoice
        {
            public Subject Subject { get; private set; }

            public string Display
            {
                get
                {
                    return Subject.Code + " · " + Subject.Title + " (" + Subject.Units + " units)";
                }
            }

            public OfferingChoice(Subject subject)
            {
                Subject = subject;
            }

            public override string ToString()
            {
                return Display;
            }
        }
    }
}
