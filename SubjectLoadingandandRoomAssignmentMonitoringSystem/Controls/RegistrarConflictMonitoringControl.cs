using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarConflictMonitoringControl : UserControl
    {
        private readonly HashSet<string> reviewedIssueKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<FilterDefinition> filters = new List<FilterDefinition>();
        private readonly List<Button> filterButtons = new List<Button>();
        private ScheduleRepository scheduleRepository;
        private SubjectRepository subjectRepository;
        private RoomRepository roomRepository;
        private UserRepository userRepository;
        private DepartmentRepository departmentRepository;
        private FacultyLoadRepository facultyLoadRepository;
        private ScheduleChangeRequestRepository requestRepository;
        private SystemSettingsStore settingsStore;
        private List<Schedule> schedules = new List<Schedule>();
        private List<Subject> subjects = new List<Subject>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private List<User> faculty = new List<User>();
        private List<Department> departments = new List<Department>();
        private List<ScheduleChangeRequest> requests = new List<ScheduleChangeRequest>();
        private List<ScheduleIssue> activeIssues = new List<ScheduleIssue>();
        private List<ScheduleIssue> resolvedIssues = new List<ScheduleIssue>();
        private HashSet<int> conflictingScheduleIds = new HashSet<int>();
        private Dictionary<int, Subject> subjectsById = new Dictionary<int, Subject>();
        private Dictionary<int, User> facultyById = new Dictionary<int, User>();
        private Dictionary<string, string> settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private ScheduleIssue selectedIssue;
        private List<SlotChoice> availableSlots = new List<SlotChoice>();
        private bool loading;
        private bool validatingSelection;
        private string selectedFilter = "All";
        private int resolvedToday;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        public RegistrarConflictMonitoringControl()
        {
            InitializeComponent();
            InitializeConflictDashboardAppearance();
            search.TextChanged += (sender, args) => BindIssueList();
            departmentFilter.SelectedIndexChanged += (sender, args) => BindIssueList();
            slotPicker.SelectedIndexChanged += (sender, args) => UpdatePrecheck();
            roomPicker.SelectedIndexChanged += RoomPicker_SelectedIndexChanged;
            InitializeResolutionPickerAppearance();
            btnRunScan.Click += BtnRunScan_Click;
            btnMarkReviewed.Click += BtnMarkReviewed_Click;
            btnApplyResolution.Click += BtnApplyResolution_Click;
            btnApproveOverload.Click += BtnApproveOverload_Click;
            InitializeConflictLayoutEvents();
            InitializeFilters();
            InitializeConflictLayout();
            Load += RegistrarConflictMonitoringControl_Load;
        }

        private void InitializeFilters()
        {
            filters.Add(new FilterDefinition("All", "All (0)"));
            filters.Add(new FilterDefinition("Section", "Section"));
            filters.Add(new FilterDefinition("Room", "Room"));
            filters.Add(new FilterDefinition("Faculty", "Faculty"));
            filters.Add(new FilterDefinition("Overload", "Overload"));
            filters.Add(new FilterDefinition("Resolved", "Resolved (0)"));
            RebuildFilterButtons();
        }

        private void RegistrarConflictMonitoringControl_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;
            try
            {
                DbConnectionFactory factory = DbConnectionFactory.Default;
                scheduleRepository = new ScheduleRepository(factory);
                subjectRepository = new SubjectRepository(factory);
                roomRepository = new RoomRepository(factory);
                userRepository = new UserRepository(factory);
                departmentRepository = new DepartmentRepository(factory);
                facultyLoadRepository = new FacultyLoadRepository(factory);
                requestRepository = new ScheduleChangeRequestRepository(factory);
                settingsStore = new SystemSettingsStore(factory);
                LoadData();
            }
            catch (Exception ex)
            {
                ShowLoadFailure(ex);
            }
        }

        private void LoadData()
        {
            loading = true;
            schedules = scheduleRepository.GetAll().Where(s => !string.Equals(s.StatusText, "Cancelled", StringComparison.OrdinalIgnoreCase)).ToList();
            subjects = subjectRepository.Search("", "", "", "Active").Where(subject => subject.ActiveThisTerm && subject.StatusText == "Active").ToList();
            rooms = roomRepository.GetAll().Where(room => room.IsActive).ToList();
            faculty = userRepository.Search("", UserRole.Faculty, UserStatus.Active);
            departments = departmentRepository.GetAll();
            requests = requestRepository.GetAll();
            settings = settingsStore.GetAll();
            resolvedToday = requestRepository.GetReviewedTodayCount();
            subjectsById = subjects.Concat(scheduleRepositorySubjects()).GroupBy(subject => subject.SubjectId).ToDictionary(group => group.Key, group => group.First());
            facultyById = faculty.ToDictionary(user => user.UserId, user => user);
            PopulateDepartmentFilter();
            BuildIssues();
            UpdateMetrics();
            BuildReadinessCards();
            RebuildFilterButtons();
            loading = false;
            BindIssueList();
        }

        private IEnumerable<Subject> scheduleRepositorySubjects()
        {
            // Include inactive or not-current-term subjects already attached to schedules.
            return subjectRepository.Search("", "", "", "");
        }

        private void PopulateDepartmentFilter()
        {
            string current = Convert.ToString(departmentFilter.SelectedItem);
            departmentFilter.Items.Clear();
            departmentFilter.Items.Add("All Departments");
            foreach (Department department in departments.OrderBy(item => item.Name))
                departmentFilter.Items.Add(department.Name);
            int index = string.IsNullOrWhiteSpace(current) ? 0 : departmentFilter.Items.IndexOf(current);
            departmentFilter.SelectedIndex = index < 0 ? 0 : index;
        }

        private void BuildIssues()
        {
            activeIssues.Clear();
            resolvedIssues.Clear();
            conflictingScheduleIds.Clear();
            var seenPairs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool blockRoom = ReadSetting("BlockRoomConflicts", true);
            bool blockFaculty = ReadSetting("BlockFacultyConflicts", true);
            bool blockSection = ReadSetting("BlockSectionConflicts", true);
            foreach (Schedule first in schedules.OrderBy(schedule => schedule.StartTime).ThenBy(schedule => schedule.SubjectCode))
            {
                foreach (Schedule second in schedules.Where(schedule => schedule.ScheduleId > first.ScheduleId))
                {
                    if (!first.Overlaps(second))
                        continue;
                    bool sameSection = blockSection && Equal(first.Section, second.Section);
                    bool sameRoom = blockRoom && Equal(first.Room, second.Room);
                    bool sameFaculty = blockFaculty && first.FacultyId > 0 && first.FacultyId == second.FacultyId;
                    if (!sameSection && !sameRoom && !sameFaculty)
                        continue;
                    string pairKey = first.ScheduleId + ":" + second.ScheduleId;
                    if (!seenPairs.Add(pairKey))
                        continue;
                    // A single pair can have more than one problem (for example,
                    // the same section can also double-book a room). Keep each
                    // conflict visible instead of hiding all but the first match.
                    if (sameSection)
                        activeIssues.Add(CreateScheduleConflictIssue(first, second, IssueKind.SectionOverlap));
                    if (sameRoom)
                        activeIssues.Add(CreateScheduleConflictIssue(first, second, IssueKind.RoomCollision));
                    if (sameFaculty)
                        activeIssues.Add(CreateScheduleConflictIssue(first, second, IssueKind.FacultyOverlap));
                    conflictingScheduleIds.Add(first.ScheduleId);
                    conflictingScheduleIds.Add(second.ScheduleId);
                }
            }

            BuildOverloadIssues();
            BuildResolvedRequestIssues();
            activeIssues = activeIssues.OrderBy(issue => issue.Kind == IssueKind.Overload ? 1 : 0).ThenBy(issue => issue.Primary.StartTime).ThenBy(issue => issue.Title).ToList();
            resolvedIssues = resolvedIssues.OrderByDescending(issue => issue.SubmittedAt).ToList();
        }

        private ScheduleIssue CreateScheduleConflictIssue(Schedule first, Schedule second, IssueKind kind)
        {
            string department = GetScheduleDepartment(first);
            if (string.IsNullOrWhiteSpace(department))
                department = GetScheduleDepartment(second);
            string title;
            string description;
            string kindLabel;
            if (kind == IssueKind.SectionOverlap)
            {
                kindLabel = "Section Overlap";
                title = (first.Section ?? "Section") + " has two overlapping subjects";
                description = first.SubjectCode + " (" + first.Room + ", " + first.FacultyName + ") collides with " + second.SubjectCode + " (" + second.Room + ", " + second.FacultyName + ").";
            }
            else if (kind == IssueKind.RoomCollision)
            {
                kindLabel = "Room Collision";
                title = (first.Room ?? "Room") + " is double-booked";
                description = first.SubjectCode + " (" + first.Section + ") overlaps with " + second.SubjectCode + " (" + second.Section + ") in the same room.";
            }
            else
            {
                kindLabel = "Faculty Overlap";
                title = (first.FacultyName ?? "Faculty member") + " is assigned twice";
                description = first.SubjectCode + " (" + first.Section + ") overlaps with " + second.SubjectCode + " (" + second.Section + ") for the same faculty member.";
            }

            return new ScheduleIssue
            {
                Key = "schedule:" + first.ScheduleId + ":" + second.ScheduleId,
                Kind = kind,
                KindLabel = kindLabel,
                Severity = "Critical",
                Title = title,
                Description = description,
                TimeText = FormatDays(first.Days) + "  " + FormatTime(first.StartTime) + "–" + FormatTime(first.EndTime),
                Department = department,
                Primary = first,
                Secondary = second,
                Recommendation = "Move " + first.SubjectCode + " (" + first.Section + ") to an open time slot and room."
            };
        }

        private void BuildOverloadIssues()
        {
            int defaultMaximum;
            if (!int.TryParse(GetSetting("FullTimeMaxUnits", "24"), out defaultMaximum))
                defaultMaximum = 24;
            foreach (IGrouping<int, Schedule> load in schedules.Where(schedule => schedule.FacultyId > 0).GroupBy(schedule => schedule.FacultyId))
            {
                int assigned = Schedule.DistinctClasses(load).Sum(schedule => subjectsById.ContainsKey(schedule.SubjectId) ? subjectsById[schedule.SubjectId].Units : 0);
                int maximum = facultyLoadRepository.GetMaxUnits(load.Key, defaultMaximum);
                if (assigned <= maximum || facultyLoadRepository.IsOverloadApproved(load.Key))
                    continue;
                User person;
                facultyById.TryGetValue(load.Key, out person);
                Schedule primary = load.OrderByDescending(schedule => subjectsById.ContainsKey(schedule.SubjectId) ? subjectsById[schedule.SubjectId].Units : 0).First();
                activeIssues.Add(new ScheduleIssue { Key = "overload:" + load.Key, Kind = IssueKind.Overload, KindLabel = "Overload Alert", Severity = "Warning", Title = (person == null ? primary.FacultyName : person.FullName) + " exceeds the regular unit cap", Description = "Current teaching load is " + assigned + " units against a " + maximum + " unit limit. Approve the overload or adjust the faculty assignments.", TimeText = assigned + " / " + maximum + " Units", Department = person == null ? GetScheduleDepartment(primary) : person.DepartmentName, Primary = primary, LoadUnits = assigned, MaximumUnits = maximum, Recommendation = "Review the current load before approving an overload." });
            }
        }

        private void BuildResolvedRequestIssues()
        {
            foreach (ScheduleChangeRequest request in requests.Where(item => string.Equals(item.Status, "Approved", StringComparison.OrdinalIgnoreCase) || string.Equals(item.Status, "Rejected", StringComparison.OrdinalIgnoreCase)))
            {
                User person;
                facultyById.TryGetValue(request.FacultyId, out person);
                resolvedIssues.Add(new ScheduleIssue { Key = "request:" + request.RequestId, Kind = IssueKind.ResolvedRequest, KindLabel = request.Status + " Request", Severity = "Resolved", Title = request.SubjectCode + " · " + request.Section + " schedule change", Description = request.ChangeType + ": " + request.Reason, TimeText = request.ProposedDays + "  " + FormatTime(request.ProposedStartTime) + "–" + FormatTime(request.ProposedEndTime), Department = person == null ? "" : person.DepartmentName, PrimaryRequest = request, SubmittedAt = request.SubmittedAt, Recommendation = request.ProposedAssignment });
            }
        }

        private void UpdateMetrics()
        {
            int critical = activeIssues.Count(issue => issue.Severity == "Critical");
            int overloads = activeIssues.Count(issue => issue.Kind == IssueKind.Overload);
            activeValue.Text = activeIssues.Count.ToString();
            activeNote.Text = critical + " critical · " + overloads + " overload" + (overloads == 1 ? "" : "s");
            int clearClasses = Math.Max(0, schedules.Count - conflictingScheduleIds.Count);
            double health = schedules.Count == 0 ? 100D : clearClasses * 100D / schedules.Count;
            healthValue.Text = health.ToString("0.0") + "%";
            healthNote.Text = clearClasses + " / " + schedules.Count + " classes clear";
            HashSet<int> scheduledSubjects = new HashSet<int>(schedules.Select(schedule => schedule.SubjectId));
            int unassigned = subjects.Count(subject => !scheduledSubjects.Contains(subject.SubjectId));
            unassignedValue.Text = unassigned.ToString();
            unassignedNote.Text = "Active subjects without a class";
            resolvedValue.Text = resolvedToday.ToString();
            resolvedNote.Text = "Requests reviewed today";
        }

        private void BuildReadinessCards()
        {
            readinessItems.SuspendLayout();
            foreach (Control control in readinessItems.Controls.Cast<Control>().ToList())
            {
                readinessItems.Controls.Remove(control);
                control.Dispose();
            }

            List<Department> ordered = departments.OrderBy(department => department.Name).Take(3).ToList();
            int cardCount = Math.Max(1, ordered.Count);
            if (ordered.Count == 0)
            {
                readinessItems.Controls.Add(CreateReadinessCard("No departments", 0, 0, cardCount, true));
            }
            else
            {
                for (int index = 0; index < ordered.Count; index++)
                {
                    Department department = ordered[index];
                    List<Schedule> departmentSchedules = schedules.Where(schedule => string.Equals(GetScheduleDepartment(schedule), department.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    int classes = departmentSchedules.Count;
                    int clear = departmentSchedules.Count(schedule => !conflictingScheduleIds.Contains(schedule.ScheduleId));
                    readinessItems.Controls.Add(CreateReadinessCard(department.Name, clear, classes, cardCount, index == ordered.Count - 1));
                }
            }

            readinessItems.ResumeLayout();
            LayoutReadinessCard();
            ResizeReadinessCards();
        }

        private void FilterButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
                return;
            selectedFilter = Convert.ToString(button.Tag);
            foreach (Button item in filterButtons)
                StyleFilterButton(item);
            BindIssueList();
        }

        private void BindIssueList()
        {
            if (issuesList == null || loading)
                return;
            string department = Convert.ToString(departmentFilter.SelectedItem);
            IEnumerable<ScheduleIssue> source = selectedFilter == "Resolved" ? resolvedIssues : activeIssues;
            if (selectedFilter != "All" && selectedFilter != "Resolved")
                source = source.Where(issue => FilterCategory(issue.Kind) == selectedFilter);
            if (!string.IsNullOrWhiteSpace(department) && department != "All Departments")
                source = source.Where(issue => Equal(issue.Department, department));
            string keyword = (search.Text ?? "").Trim();
            if (!string.IsNullOrEmpty(keyword))
                source = source.Where(issue => (issue.Title + " " + issue.Description + " " + issue.TimeText + " " + issue.Department + " " + issue.KindLabel).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            List<ScheduleIssue> visible = source.ToList();
            int unfilteredCount = selectedFilter == "Resolved" ? resolvedIssues.Count : selectedFilter == "All" ? activeIssues.Count : activeIssues.Count(issue => FilterCategory(issue.Kind) == selectedFilter);
            issueCount.Text = "Showing " + visible.Count + " of " + unfilteredCount;
            issuesList.SuspendLayout();
            foreach (Control control in issuesList.Controls.Cast<Control>().ToList())
            {
                issuesList.Controls.Remove(control);
                control.Dispose();
            }

            foreach (ScheduleIssue issue in visible)
                issuesList.Controls.Add(CreateIssueCard(issue));
            if (visible.Count == 0)
                issuesList.Controls.Add(CreateEmptyIssueCard(selectedFilter == "Resolved" ? "No reviewed schedule requests are available." : "No issues match these filters."));
            issuesList.ResumeLayout();
            ResizeIssueCards();
            if (selectedIssue == null || !visible.Any(issue => issue.Key == selectedIssue.Key))
                selectedIssue = visible.FirstOrDefault();
            if (selectedIssue == null)
                ShowEmptyDetail();
            else
                ShowIssueDetail(selectedIssue);
        }

        private void AttachIssueClick(Control control, ScheduleIssue issue)
        {
            control.Click += (sender, args) =>
            {
                selectedIssue = issue;
                BindIssueList();
            };
            foreach (Control child in control.Controls)
                AttachIssueClick(child, issue);
        }

        private void ShowIssueDetail(ScheduleIssue issue)
        {
            detailBadge.Text = issue.KindLabel.ToUpperInvariant() + "  ·  " + issue.TimeText;
            detailBadge.ForeColor = issue.Kind == IssueKind.ResolvedRequest ? Color.FromArgb(15, 107, 54) : issue.Severity == "Warning" ? Color.FromArgb(159, 84, 10) : Color.FromArgb(174, 30, 30);
            detailCode.Text = issue.Kind == IssueKind.ResolvedRequest ? "REQ-" + issue.PrimaryRequest.RequestId.ToString("000") : issue.Kind == IssueKind.Overload ? "LOAD-" + issue.Primary.FacultyId.ToString("000") : "CNF-" + Math.Min(issue.Primary.ScheduleId, issue.Secondary.ScheduleId).ToString("000");
            detailTitle.Text = issue.Kind == IssueKind.ResolvedRequest ? "Reviewed Schedule Change" : issue.Kind == IssueKind.Overload ? "Faculty Overload Review" : "Resolve Colliding Schedules";
            detailDescription.Text = issue.Description;
            if (issue.Kind == IssueKind.ResolvedRequest)
            {
                conflictATitle.Text = issue.PrimaryRequest.SubjectCode + " · Current";
                conflictABody.Text = issue.PrimaryRequest.CurrentAssignment;
                conflictBTitle.Text = issue.PrimaryRequest.SubjectCode + " · Proposed";
                conflictBBody.Text = issue.PrimaryRequest.ProposedAssignment;
                recommendationBody.Text = issue.PrimaryRequest.Status + " by Registrar";
            }
            else if (issue.Kind == IssueKind.Overload)
            {
                User person;
                facultyById.TryGetValue(issue.Primary.FacultyId, out person);
                conflictATitle.Text = person == null ? issue.Primary.FacultyName : person.FullName;
                conflictABody.Text = "Assigned teaching units: " + issue.LoadUnits;
                conflictBTitle.Text = "Regular limit";
                conflictBBody.Text = issue.MaximumUnits + " units · approval is not recorded";
                recommendationBody.Text = "Approving records an overload authorization for this faculty member.";
                SetPrecheck("Review this load against the faculty member’s assigned unit limit.", Color.FromArgb(255, 242, 199), Color.FromArgb(159, 84, 10), false);
            }
            else
            {
                conflictATitle.Text = issue.Primary.SubjectCode + "  ·  " + issue.Primary.Section;
                conflictABody.Text = issue.Primary.FacultyName + " · " + issue.Primary.Room + "\n" + FormatDays(issue.Primary.Days) + "  " + FormatTime(issue.Primary.StartTime) + "–" + FormatTime(issue.Primary.EndTime);
                conflictBTitle.Text = issue.Secondary.SubjectCode + "  ·  " + issue.Secondary.Section;
                conflictBBody.Text = issue.Secondary.FacultyName + " · " + issue.Secondary.Room + "\n" + FormatDays(issue.Secondary.Days) + "  " + FormatTime(issue.Secondary.StartTime) + "–" + FormatTime(issue.Secondary.EndTime);
                ConfigureResolutionOptions(issue);
            }

            bool isConflict = IsScheduleConflict(issue.Kind);
            bool isOverload = issue.Kind == IssueKind.Overload;
            bool isResolved = issue.Kind == IssueKind.ResolvedRequest;
            SetDetailRows(isConflict);
            overrideTitle.Visible = isConflict;
            overrideLayout.Visible = isConflict;
            recommendationCard.Visible = !isResolved;
            precheck.Visible = isConflict || isOverload;
            btnMarkReviewed.Visible = !isResolved;
            btnApplyResolution.Visible = isConflict;
            btnApproveOverload.Visible = isOverload;
            btnApplyResolution.Enabled = isConflict;
            UpdatePrecheck();
        }

        private void ShowEmptyDetail()
        {
            selectedIssue = null;
            detailBadge.Text = "SCHEDULE REVIEW";
            detailBadge.ForeColor = Color.FromArgb(0, 75, 69);
            detailCode.Text = "";
            detailTitle.Text = "No issue selected";
            detailDescription.Text = "Choose a detected issue to review its details and resolution options.";
            conflictATitle.Text = "Class A";
            conflictABody.Text = "Schedule details will appear here.";
            conflictBTitle.Text = "Class B";
            conflictBBody.Text = "Schedule details will appear here.";
            recommendationBody.Text = "A conflict-free suggestion will appear when an issue is selected.";
            recommendationCard.Visible = false;
            overrideTitle.Visible = false;
            overrideLayout.Visible = false;
            precheck.Visible = false;
            conflictPairLayout.Visible = false;
            actionLayout.Visible = false;
            btnMarkReviewed.Visible = false;
            btnApplyResolution.Visible = false;
            btnApproveOverload.Visible = false;
            if (detailLayout != null)
            {
                detailLayout.RowStyles[4].SizeType = SizeType.Absolute;
                detailLayout.RowStyles[4].Height = 0F;
                detailLayout.RowStyles[5].SizeType = SizeType.Absolute;
                detailLayout.RowStyles[5].Height = 0F;
                detailLayout.RowStyles[6].Height = 0F;
                detailLayout.RowStyles[7].Height = 0F;
                detailLayout.RowStyles[8].Height = 0F;
                detailLayout.RowStyles[9].SizeType = SizeType.Absolute;
                detailLayout.RowStyles[9].Height = 0F;
            }
        }

        private void ConfigureResolutionOptions(ScheduleIssue issue)
        {
            validatingSelection = true;
            roomPicker.Items.Clear();
            List<RoomChoice> choices = rooms.Select(room => new RoomChoice(room, IsRoomTypeCompatible(issue.Primary, room), IsRoomCapacityCompatible(issue.Primary, room))).OrderByDescending(room => room.IsEligible).ThenBy(room => room.Name, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (RoomChoice room in choices)
                roomPicker.Items.Add(room);
            RoomChoice selectedRoom = choices.FirstOrDefault(room => Equal(room.Name, issue.Primary.Room) && room.IsEligible) ?? choices.FirstOrDefault(room => room.IsEligible) ?? choices.FirstOrDefault(room => Equal(room.Name, issue.Primary.Room)) ?? choices.FirstOrDefault();
            if (selectedRoom != null)
                roomPicker.SelectedItem = selectedRoom;
            availableSlots = BuildSlotChoices(issue.Primary, selectedRoom == null ? issue.Primary.Room : selectedRoom.Name);
            slotPicker.Items.Clear();
            foreach (SlotChoice choice in availableSlots)
                slotPicker.Items.Add(choice);
            if (slotPicker.Items.Count > 0)
                slotPicker.SelectedIndex = 0;
            validatingSelection = false;
            SlotChoice suggestion = availableSlots.FirstOrDefault(choice => choice.IsConflictFree);
            RoomChoice currentRoom = roomPicker.SelectedItem as RoomChoice;
            recommendationBody.Text = suggestion == null ? "No conflict-free slot is available with the current room. Choose another room or time to re-check." : "Move " + issue.Primary.SubjectCode + " (" + issue.Primary.Section + ") to " + suggestion.DisplayText + " in " + (currentRoom == null ? "the selected room" : currentRoom.Name) + ".";
            UpdatePrecheck();
        }

        private void RoomPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!validatingSelection && selectedIssue != null && IsScheduleConflict(selectedIssue.Kind))
            {
                SlotChoice previous = slotPicker.SelectedItem as SlotChoice;
                RoomChoice room = roomPicker.SelectedItem as RoomChoice;
                validatingSelection = true;
                availableSlots = BuildSlotChoices(selectedIssue.Primary, room == null ? selectedIssue.Primary.Room : room.Name);
                slotPicker.Items.Clear();
                foreach (SlotChoice choice in availableSlots)
                    slotPicker.Items.Add(choice);
                int index = availableSlots.FindIndex(choice => previous != null && Equal(choice.Day, previous.Day) && choice.Start == previous.Start);
                slotPicker.SelectedIndex = index >= 0 ? index : availableSlots.Count > 0 ? 0 : -1;
                validatingSelection = false;
            }

            UpdatePrecheck();
        }

        private List<SlotChoice> BuildSlotChoices(Schedule schedule, string roomName)
        {
            var result = new List<SlotChoice>();
            TimeSpan duration = schedule.EndTime - schedule.StartTime;
            if (duration <= TimeSpan.Zero)
                duration = TimeSpan.FromMinutes(90);
            string[] days =
            {
                "Mon",
                "Tue",
                "Wed",
                "Thu",
                "Fri"
            };
            TimeSpan[] starts = Enumerable.Range(0, (SchedulingHours.LastMinute - 8 * 60) / 30)
                .Select(index => TimeSpan.FromMinutes(8 * 60 + index * 30)).ToArray();
            List<string> currentDays = schedule.DayTokens().Select(NormalizeDay).Where(day => day != null).Distinct().ToList();
            if (currentDays.Count == 0)
                currentDays.AddRange(days);
            string dayGroup = string.Join(",", currentDays);
            foreach (TimeSpan start in starts)
            {
                TimeSpan end = start + duration;
                if (end > SchedulingHours.End)
                    continue;
                var candidate = CopySchedule(schedule);
                candidate.Days = dayGroup;
                candidate.StartTime = start;
                candidate.EndTime = end;
                candidate.Room = roomName;
                bool free = !HasLocalConflict(candidate, schedule.ScheduleId);
                result.Add(new SlotChoice(dayGroup, start, end, free, start == schedule.StartTime && Equal(dayGroup, schedule.Days)));
            }

            // Preserve each current weekday when it is a single-day schedule, while also allowing another weekday.
            if (currentDays.Count == 1)
            {
                foreach (string day in days.Where(item => !Equal(item, currentDays[0])))
                {
                    foreach (TimeSpan start in starts)
                    {
                        TimeSpan end = start + duration;
                        if (end > SchedulingHours.End)
                            continue;
                        var candidate = CopySchedule(schedule);
                        candidate.Days = day;
                        candidate.StartTime = start;
                        candidate.EndTime = end;
                        candidate.Room = roomName;
                        result.Add(new SlotChoice(day, start, end, !HasLocalConflict(candidate, schedule.ScheduleId), false));
                    }
                }
            }

            if (result.Count == 0)
                result.Add(new SlotChoice(schedule.Days, schedule.StartTime, schedule.EndTime, false, true));
            return result.OrderByDescending(choice => choice.IsConflictFree).ThenBy(choice => choice.Start).ThenBy(choice => DayOrder(choice.Day)).ToList();
        }

        private void UpdatePrecheck()
        {
            if (validatingSelection || selectedIssue == null || !IsScheduleConflict(selectedIssue.Kind))
                return;
            SlotChoice slot = slotPicker.SelectedItem as SlotChoice;
            RoomChoice room = roomPicker.SelectedItem as RoomChoice;
            if (slot == null || room == null)
            {
                SetPrecheck("Choose an available time slot and room.", Color.FromArgb(241, 244, 243), Color.FromArgb(62, 73, 71), false);
                return;
            }

            Schedule candidate = CopySchedule(selectedIssue.Primary);
            candidate.Days = slot.Day;
            candidate.StartTime = slot.Start;
            candidate.EndTime = slot.End;
            candidate.Room = room.Name;
            if (!room.IsTypeCompatible)
            {
                SetPrecheck("Room type mismatch. This class requires a " + RequiredRoomType(selectedIssue.Primary) + ".", Color.FromArgb(255, 237, 235), Color.FromArgb(174, 30, 30), false);
                return;
            }

            if (!room.IsCapacityCompatible)
            {
                SetPrecheck("Room capacity is below the expected enrollment of " + candidate.ExpectedEnrollment + " students.", Color.FromArgb(255, 242, 199), Color.FromArgb(159, 84, 10), false);
                return;
            }

            List<Schedule> conflicts = FindLocalConflicts(candidate, selectedIssue.Primary.ScheduleId);
            if (conflicts.Count > 0)
            {
                SetPrecheck("Pre-check: " + conflicts.Count + " secondary class conflict(s). Choose another time or room.", Color.FromArgb(255, 237, 235), Color.FromArgb(174, 30, 30), false);
                return;
            }

            RoomRecord roomRecord = rooms.FirstOrDefault(item => Equal(item.Name, room.Name));
            if (roomRecord != null && roomRecord.Capacity > 0 && candidate.ExpectedEnrollment > roomRecord.Capacity)
            {
                SetPrecheck("Pre-check: Room capacity " + roomRecord.Capacity + " is below enrollment " + candidate.ExpectedEnrollment + ".", Color.FromArgb(255, 242, 199), Color.FromArgb(159, 84, 10), false);
                return;
            }

            SetPrecheck("✓  Pre-check: 0 secondary faculty, room, or section conflicts.", Color.FromArgb(220, 249, 231), Color.FromArgb(15, 107, 54), true);
            recommendationBody.Text = "Move " + selectedIssue.Primary.SubjectCode + " (" + selectedIssue.Primary.Section + ") to " + slot.DisplayText + " in " + room.Name + ".";
        }

        private void SetPrecheck(string text, Color backColor, Color foreColor, bool canApply)
        {
            precheck.Text = text;
            precheck.BackColor = backColor;
            precheck.ForeColor = foreColor;
            btnApplyResolution.Enabled = canApply;
        }

        private void BtnRunScan_Click(object sender, EventArgs e)
        {
            try
            {
                int conflictCount = scheduleRepository.RecheckConflicts();
                LoadData();
                MessageBox.Show("Full scan complete. " + conflictCount + (conflictCount == 1 ? " schedule conflict was" : " schedule conflicts were") + " flagged.", "Conflict Monitoring", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to complete the conflict scan.\n\n" + ex.Message, "Conflict Monitoring", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMarkReviewed_Click(object sender, EventArgs e)
        {
            if (selectedIssue == null)
                return;
            reviewedIssueKeys.Add(selectedIssue.Key);
            BindIssueList();
        }

        private void BtnApplyResolution_Click(object sender, EventArgs e)
        {
            if (selectedIssue == null || !IsScheduleConflict(selectedIssue.Kind))
                return;
            SlotChoice slot = slotPicker.SelectedItem as SlotChoice;
            RoomChoice room = roomPicker.SelectedItem as RoomChoice;
            if (slot == null || room == null || !btnApplyResolution.Enabled)
                return;
            try
            {
                scheduleRepository.UpdateAssignment(selectedIssue.Primary.ScheduleId, slot.Day, slot.Start, slot.End, room.Name);
                reviewedIssueKeys.Remove(selectedIssue.Key);
                LoadData();
                MessageBox.Show("The schedule was updated and checked for conflicts.", "Conflict Resolution", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to apply this resolution.\n\n" + ex.Message, "Conflict Resolution", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnApproveOverload_Click(object sender, EventArgs e)
        {
            if (selectedIssue == null || selectedIssue.Kind != IssueKind.Overload)
                return;
            if (MessageBox.Show("Approve the overload for " + selectedIssue.Primary.FacultyName + "?", "Approve Overload", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                facultyLoadRepository.SetOverloadApproval(selectedIssue.Primary.FacultyId, true);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to approve this overload.\n\n" + ex.Message, "Approve Overload", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasLocalConflict(Schedule candidate, int excludedId)
        {
            return FindLocalConflicts(candidate, excludedId).Count > 0;
        }

        private List<Schedule> FindLocalConflicts(Schedule candidate, int excludedId)
        {
            bool blockRoom = ReadSetting("BlockRoomConflicts", true);
            bool blockFaculty = ReadSetting("BlockFacultyConflicts", true);
            bool blockSection = ReadSetting("BlockSectionConflicts", true);
            return schedules.Where(other => other.ScheduleId != excludedId && candidate.Overlaps(other) && ((blockRoom && Equal(candidate.Room, other.Room)) || (blockFaculty && candidate.FacultyId > 0 && candidate.FacultyId == other.FacultyId) || (blockSection && Equal(candidate.Section, other.Section)))).ToList();
        }

        private string GetScheduleDepartment(Schedule schedule)
        {
            Subject subject;
            return subjectsById.TryGetValue(schedule.SubjectId, out subject) ? subject.DepartmentName : "";
        }

        private string RequiredRoomType(Schedule schedule)
        {
            Subject subject;
            bool requiresLab = subjectsById.TryGetValue(schedule.SubjectId, out subject) && (subject.RequiresLab || subject.LabUnits > 0);
            string code = schedule.SubjectCode ?? "";
            string title = schedule.SubjectTitle ?? "";
            if (code.StartsWith("CPE", StringComparison.OrdinalIgnoreCase) || title.IndexOf("embedded", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("hardware", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Hardware Lab";
            return requiresLab ? "Computer Lab" : "Lecture";
        }

        private bool IsRoomTypeCompatible(Schedule schedule, RoomRecord room)
        {
            string actual = (room.RoomType ?? "").Trim().ToLowerInvariant();
            string required = RequiredRoomType(schedule);
            if (required == "Hardware Lab")
                return actual.Contains("hardware") || actual.Contains("engineering");
            if (required == "Computer Lab")
                return (actual.Contains("computer") || actual.Contains("data") || actual.Contains("ai") || (actual.Contains("lab") && !actual.Contains("hardware"))) && !actual.Contains("lecture");
            return actual.Contains("lecture") || actual == "general";
        }

        private static bool IsRoomCapacityCompatible(Schedule schedule, RoomRecord room)
        {
            return schedule.ExpectedEnrollment <= 0 || (room.Capacity > 0 && room.Capacity >= schedule.ExpectedEnrollment);
        }

        private bool ReadSetting(string key, bool fallback)
        {
            string value;
            bool parsed;
            return settings.TryGetValue(key, out value) && bool.TryParse(value, out parsed) ? parsed : fallback;
        }

        private string GetSetting(string key, string fallback)
        {
            string value;
            return settings.TryGetValue(key, out value) ? value : fallback;
        }

        private void ShowLoadFailure(Exception ex)
        {
            loading = false;
            activeIssues.Clear();
            resolvedIssues.Clear();
            activeValue.Text = "—";
            activeNote.Text = "Schedule data could not be loaded";
            issueCount.Text = "Unable to scan";
            issuesList.Controls.Clear();
            issuesList.Controls.Add(CreateEmptyIssueCard("Connect to the database and run the scan again."));
            ShowEmptyDetail();
            MessageBox.Show("Unable to load conflict monitoring data.\n\n" + ex.Message, "Conflict Monitoring", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static bool IsScheduleConflict(IssueKind kind)
        {
            return kind == IssueKind.SectionOverlap || kind == IssueKind.RoomCollision || kind == IssueKind.FacultyOverlap;
        }

        private static string FilterCategory(IssueKind kind)
        {
            switch (kind)
            {
                case IssueKind.SectionOverlap:
                    return "Section";
                case IssueKind.RoomCollision:
                    return "Room";
                case IssueKind.FacultyOverlap:
                    return "Faculty";
                case IssueKind.Overload:
                    return "Overload";
                default:
                    return "Resolved";
            }
        }

        private static Schedule CopySchedule(Schedule source)
        {
            return new Schedule
            {
                ScheduleId = source.ScheduleId,
                SubjectId = source.SubjectId,
                SubjectCode = source.SubjectCode,
                SubjectTitle = source.SubjectTitle,
                FacultyId = source.FacultyId,
                FacultyName = source.FacultyName,
                Section = source.Section,
                Days = source.Days,
                StartTime = source.StartTime,
                EndTime = source.EndTime,
                Room = source.Room,
                ExpectedEnrollment = source.ExpectedEnrollment,
                Status = source.Status
            };
        }

        private static bool Equal(string left, string right)
        {
            return string.Equals((left ?? "").Trim(), (right ?? "").Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private static string FormatDays(string days)
        {
            return string.Join(",", (days ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(NormalizeDay).Where(day => day != null).Distinct());
        }

        private static string NormalizeDay(string day)
        {
            if (string.IsNullOrWhiteSpace(day))
                return null;
            string value = day.Trim().ToUpperInvariant();
            if (value.StartsWith("MON") || value == "M")
                return "Mon";
            if (value.StartsWith("TUE") || value == "T")
                return "Tue";
            if (value.StartsWith("WED") || value == "W")
                return "Wed";
            if (value.StartsWith("THU") || value == "R")
                return "Thu";
            if (value.StartsWith("FRI") || value == "F")
                return "Fri";
            return null;
        }

        private static int DayOrder(string day)
        {
            string normalized = NormalizeDay(day);
            switch (normalized)
            {
                case "Mon":
                    return 0;
                case "Tue":
                    return 1;
                case "Wed":
                    return 2;
                case "Thu":
                    return 3;
                case "Fri":
                    return 4;
                default:
                    return 5;
            }
        }

        private static string FormatTime(TimeSpan time)
        {
            return DateTime.Today.Add(time).ToString("hh:mm tt");
        }

        private sealed class FilterDefinition
        {
            public string Key { get; private set; }
            public string Text { get; private set; }

            public FilterDefinition(string key, string text)
            {
                Key = key;
                Text = text;
            }
        }

        private sealed class ScheduleIssue
        {
            public string Key { get; set; }
            public IssueKind Kind { get; set; }
            public string KindLabel { get; set; }
            public string Severity { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string TimeText { get; set; }
            public string Department { get; set; }
            public string Recommendation { get; set; }
            public Schedule Primary { get; set; }
            public Schedule Secondary { get; set; }
            public ScheduleChangeRequest PrimaryRequest { get; set; }
            public int LoadUnits { get; set; }
            public int MaximumUnits { get; set; }
            public DateTime SubmittedAt { get; set; }
        }

        private enum IssueKind
        {
            SectionOverlap,
            RoomCollision,
            FacultyOverlap,
            Overload,
            ResolvedRequest
        }

        private sealed class SlotChoice
        {
            public string Day { get; private set; }
            public TimeSpan Start { get; private set; }
            public TimeSpan End { get; private set; }
            public bool IsConflictFree { get; private set; }
            public bool IsCurrent { get; private set; }

            public string DisplayText
            {
                get
                {
                    return Day + " " + FormatTime(Start) + "–" + FormatTime(End);
                }
            }

            public SlotChoice(string day, TimeSpan start, TimeSpan end, bool free, bool current)
            {
                Day = day;
                Start = start;
                End = end;
                IsConflictFree = free;
                IsCurrent = current;
            }

            public override string ToString()
            {
                return DisplayText + (IsConflictFree ? "  ·  Available" : "  ·  Conflict");
            }
        }

        private sealed class RoomChoice
        {
            public string Name { get; private set; }
            public string Type { get; private set; }
            public int Capacity { get; private set; }
            public bool IsTypeCompatible { get; private set; }
            public bool IsCapacityCompatible { get; private set; }

            public bool IsEligible
            {
                get
                {
                    return IsTypeCompatible && IsCapacityCompatible;
                }
            }

            public RoomChoice(RoomRecord room, bool typeCompatible, bool capacityCompatible)
            {
                Name = room.Name;
                Type = room.RoomType;
                Capacity = room.Capacity;
                IsTypeCompatible = typeCompatible;
                IsCapacityCompatible = capacityCompatible;
            }

            public override string ToString()
            {
                string description = Name + " · " + Type + (Capacity > 0 ? " (" + Capacity + " seats)" : "");
                if (!IsTypeCompatible)
                    return description + " · Type mismatch";
                if (!IsCapacityCompatible)
                    return description + " · Capacity too small";
                return description + " · Eligible";
            }
        }
    }
}
