using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class AdminScheduleManagementControl : UserControl
    {
        private readonly ScheduleRepository repository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
        private readonly UserRepository userRepository = new UserRepository(DbConnectionFactory.Default);
        private List<Schedule> schedules = new List<Schedule>();
        private List<Subject> subjects = new List<Subject>();
        private List<User> faculty = new List<User>();
        private bool loading;
        public AdminScheduleManagementControl()
        {
            InitializeComponent();
            ConfigureControls();
            WireEvents();
            Load += AdminScheduleManagementControl_Load;
        }

        private void WireEvents()
        {
            txtSearch.TextChanged += FilterChanged;
            cboSelectionFilter.SelectedIndexChanged += FilterChanged;
            cboFacultyFilter.SelectedIndexChanged += FilterChanged;
            cboRoomFilter.SelectedIndexChanged += FilterChanged;
            cboStatusFilter.SelectedIndexChanged += FilterChanged;
            btnAddClass.Click += btnAddClass_Click;
            btnPublish.Click += btnPublish_Click;
            btnRerunCheck.Click += btnRerunCheck_Click;
            btnResolve.Click += btnResolve_Click;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        }

        private void AdminScheduleManagementControl_Load(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                LoadScheduleChoices();
                faculty = userRepository.Search("", UserRole.Faculty, UserStatus.Active);
                schedules = repository.GetAll();
                PopulateFilters();
                loading = false;
                LoadSchedules();
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Unable to load schedules.\n\n" + ex.Message, "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadScheduleChoices()
        {
            subjects = subjectRepository.Search("", "", "", "Active").Where(subject => subject.ActiveThisTerm).ToList();
        }

        private void PopulateFilters()
        {
            FillFilter(cboSelectionFilter, "All sections", schedules.Select(s => s.Section));
            FillFilter(cboFacultyFilter, "All faculty", faculty.Select(f => f.UserId + "|" + f.FullName));
            FillFilter(cboRoomFilter, "All rooms", schedules.Select(s => s.Room));
        }

        private static void FillFilter(ComboBox combo, string allText, IEnumerable<string> values)
        {
            combo.Items.Clear();
            combo.Items.Add(allText);
            foreach (string value in values.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().OrderBy(v => v))
                combo.Items.Add(value);
            combo.SelectedIndex = 0;
        }

        private void LoadSchedules()
        {
            string selection = SelectedFilter(cboSelectionFilter, "All sections");
            string room = SelectedFilter(cboRoomFilter, "All rooms");
            string status = SelectedFilter(cboStatusFilter, "All statuses");
            int? facultyId = SelectedFacultyId();
            schedules = repository.Search(txtSearch.Text.Trim(), facultyId, selection, room, status);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = schedules;
            lblCount.Text = schedules.Count + (schedules.Count == 1 ? " class" : " classes");
            LayoutPage();
            UpdateConflictPanel();
        }

        private int? SelectedFacultyId()
        {
            string value = SelectedFilter(cboFacultyFilter, "All faculty");
            if (string.IsNullOrEmpty(value))
                return null;
            int id;
            return int.TryParse(value.Split('|')[0], out id) ? (int? )id : null;
        }

        private static string SelectedFilter(ComboBox combo, string allText)
        {
            string value = Convert.ToString(combo.SelectedItem);
            if (string.IsNullOrEmpty(value) || value == allText)
                return "";
            return value;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (loading || !IsHandleCreated)
                return;
            try
            {
                LoadSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            try
            {
                LoadScheduleChoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to refresh available subjects.\n\n" + ex.Message, "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (subjects.Count == 0)
            {
                MessageBox.Show("There are no active subjects for the current term. Activate a subject in Subjects first.", "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new ScheduleDialog(subjects, faculty))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (!IsFacultyLoadAllowed(dialog.Schedule, FindForm()))
                        return;
                    repository.Add(dialog.Schedule);
                    ReloadAfterChange();
                    MessageBox.Show("Class added successfully. Conflict status was checked automatically.", "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            Schedule selected = SelectedSchedule();
            if (selected == null)
            {
                MessageBox.Show("Select a class first.", "Schedules");
                return;
            }

            if (repository.FindConflicts(selected, selected.ScheduleId).Count > 0)
            {
                MessageBox.Show("This class has a conflict and cannot be published. Resolve it first.", "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            repository.SetStatus(selected.ScheduleId, "Published");
            ReloadAfterChange();
        }

        private void btnRerunCheck_Click(object sender, EventArgs e)
        {
            try
            {
                int count = repository.RecheckConflicts();
                ReloadAfterChange();
                MessageBox.Show(count + (count == 1 ? " conflict found." : " conflicts found."), "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResolve_Click(object sender, EventArgs e)
        {
            Schedule selected = SelectedSchedule();
            if (selected == null)
            {
                MessageBox.Show("Select a class first.", "Schedules");
                return;
            }

            if (MessageBox.Show("Remove the selected class to resolve this conflict?", "Resolve Conflict", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            repository.Delete(selected.ScheduleId);
            ReloadAfterChange();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            UpdateConflictPanel();
        }

        private void UpdateConflictPanel()
        {
            Schedule selected = SelectedSchedule();
            if (selected == null)
            {
                lblFormId.Text = "Select a class to check conflicts";
                return;
            }

            int conflicts = repository.FindConflicts(selected, selected.ScheduleId).Count;
            lblFormId.Text = conflicts + (conflicts == 1 ? " conflict" : " conflicts") + " for " + selected.SubjectCode + " / " + selected.Section;
            lblFormTitle.Text = conflicts == 0 ? "Conflict Check: Clear" : "Conflict Check: Needs Attention";
            lblFormTitle.ForeColor = conflicts == 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
        }

        private Schedule SelectedSchedule()
        {
            return dataGridView1.CurrentRow == null ? null : dataGridView1.CurrentRow.DataBoundItem as Schedule;
        }

        private void ReloadAfterChange()
        {
            loading = true;
            schedules = repository.GetAll();
            FillFilter(cboSelectionFilter, "All sections", schedules.Select(s => s.Section));
            FillFilter(cboRoomFilter, "All rooms", schedules.Select(s => s.Room));
            loading = false;
            LoadSchedules();
        }

        public static bool AddClassForFaculty(User selectedFaculty, IWin32Window owner)
        {
            return AddClassForFaculty(selectedFaculty, owner, null);
        }

        public static bool AddClassForFaculty(User selectedFaculty, IWin32Window owner, Subject preselectedSubject)
        {
            Schedule affectedSchedule;
            return AddClassForFaculty(selectedFaculty, owner, preselectedSubject, out affectedSchedule);
        }

        public static bool CreateScheduleForFaculty(User selectedFaculty, IWin32Window owner, out Schedule affectedSchedule)
        {
            return AddClassForFaculty(selectedFaculty, owner, null, out affectedSchedule);
        }

        private static bool AddClassForFaculty(User selectedFaculty, IWin32Window owner, Subject preselectedSubject, out Schedule affectedSchedule)
        {
            affectedSchedule = null;
            if (selectedFaculty == null)
                throw new ArgumentNullException("selectedFaculty");
            var scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
            var currentSchedules = scheduleRepository.GetAll();
            int? subjectId = preselectedSubject == null ? (int?)null : preselectedSubject.SubjectId;
            var unassigned = FacultyLoadingService.AvailableClasses(selectedFaculty.UserId, currentSchedules, subjectId);
            bool hasUnassignedClasses = currentSchedules.Any(s => s.FacultyId == 0 && s.StatusText != "Cancelled" && (!subjectId.HasValue || s.SubjectId == subjectId.Value));
            if (hasUnassignedClasses)
            {
                if (unassigned.Count == 0)
                {
                    MessageBox.Show("No unassigned classes fit " + selectedFaculty.FullName + "'s available times. Choose another faculty member or adjust a class schedule.", "No Available Classes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                using (var dialog = new UnassignedClassPickerDialog(unassigned, selectedFaculty.FullName))
                {
                    if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                    if (dialog.SelectedSchedule == null) return false;
                    scheduleRepository.AssignFaculty(dialog.SelectedSchedule.ScheduleId, selectedFaculty.UserId);
                    affectedSchedule = dialog.SelectedSchedule;
                    return true;
                }
            }
            List<Subject> activeSubjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "Active");
            if (activeSubjects.Count == 0)
            {
                MessageBox.Show("Add an active subject before assigning a faculty load.", "Faculty Loading", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            bool addedAnyClass = false;
            Subject nextPreselectedSubject = preselectedSubject;
            while (true)
            {
                using (var dialog = new ScheduleDialog(activeSubjects, new List<User> { selectedFaculty }, selectedFaculty, nextPreselectedSubject))
                {
                    if (dialog.ShowDialog(owner) != DialogResult.OK)
                        return addedAnyClass;
                    if (!IsFacultyLoadAllowed(dialog.Schedule, owner))
                        return addedAnyClass;

                    dialog.Schedule.ScheduleId = scheduleRepository.Add(dialog.Schedule);
                    affectedSchedule = dialog.Schedule;
                    addedAnyClass = true;
                    if (!dialog.AddAnotherSubject)
                        return true;
                }

                // Keep the faculty selected, but let the registrar choose a different subject.
                nextPreselectedSubject = null;
            }
        }

        private static bool IsFacultyLoadAllowed(Schedule candidate, IWin32Window owner)
        {
            var scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
            List<Subject> subjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "");
            Dictionary<int, int> unitsBySubject = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            if (!unitsBySubject.ContainsKey(candidate.SubjectId))
                throw new InvalidOperationException("The selected subject is no longer available.");
            int currentUnits = Schedule.DistinctClasses(scheduleRepository.GetAll().Where(schedule => schedule.FacultyId == candidate.FacultyId)).Sum(schedule => unitsBySubject.ContainsKey(schedule.SubjectId) ? unitsBySubject[schedule.SubjectId] : 0);
            int addedUnits = unitsBySubject[candidate.SubjectId];
            var settings = new SystemSettingsStore(DbConnectionFactory.Default);
            int defaultMax;
            if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMax))
                defaultMax = 24;
            int maxUnits = new FacultyLoadRepository(DbConnectionFactory.Default).GetMaxUnits(candidate.FacultyId, defaultMax);
            int overloadCap;
            if (!int.TryParse(settings.Get("OverloadCapUnits", "6"), out overloadCap))
                overloadCap = 6;
            int proposedUnits = currentUnits + addedUnits;
            if (proposedUnits > maxUnits + overloadCap)
            {
                MessageBox.Show("This assignment would exceed the faculty member's maximum load and overload cap (" + maxUnits + " + " + overloadCap + " units).", "Faculty Loading", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (proposedUnits > maxUnits && settings.Get("OverloadApproval", "Required") == "Required")
            {
                FacultyLoadRepository loadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
                if (!loadRepository.IsOverloadApproved(candidate.FacultyId) && MessageBox.Show("This assignment brings the load to " + proposedUnits + " units, above the " + maxUnits + " unit limit. Approve this faculty member for overload?", "Approve Overload", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return false;
                loadRepository.SetOverloadApproval(candidate.FacultyId, true);
            }

            return true;
        }

        private sealed partial class ScheduleDialog : Form
        {
            private List<SubjectOffering> currentTermOfferings = new List<SubjectOffering>();
            public Schedule Schedule { get; private set; }
            public bool AddAnotherSubject { get; private set; }

            public ScheduleDialog(List<Subject> subjects, List<User> facultyList, User preselectedFaculty = null, Subject preselectedSubject = null)
            {
                InitializeClassDialogAppearance();
                subject.DataSource = subjects;
                subject.DisplayMember = "ScheduleDisplay";
                if (preselectedSubject != null)
                    subject.SelectedItem = subjects.FirstOrDefault(item => item.SubjectId == preselectedSubject.SubjectId);
                faculty.DataSource = facultyList;
                faculty.DisplayMember = "FullName";
                if (preselectedFaculty != null)
                {
                    faculty.SelectedItem = preselectedFaculty;
                    faculty.Enabled = false;
                }

                room.DropDownStyle = ComboBoxStyle.DropDownList;
                room.DisplayMember = "DisplayName";
                room.DataSource = new RoomRepository(DbConnectionFactory.Default).GetAll().Where(availableRoom => availableRoom.IsActive).ToList();
                InitializeClassDialogFields(preselectedFaculty != null);
                currentTermOfferings = new SubjectOfferingRepository(DbConnectionFactory.Default).GetAll();
                subject.SelectedIndexChanged += (sender, args) => LoadOfferedSections();
                LoadOfferedSections();
            }

            private void LoadOfferedSections()
            {
                Subject selectedSubject = subject.SelectedItem as Subject;
                List<string> offeredSections = selectedSubject == null
                    ? new List<string>()
                    : currentTermOfferings
                        .Where(offering => offering.SubjectId == selectedSubject.SubjectId &&
                            string.Equals(offering.StatusText, "Active", StringComparison.OrdinalIgnoreCase))
                        .SelectMany(offering => (offering.Sections ?? string.Empty).Split(','))
                        .Select(sectionCode => sectionCode.Trim())
                        .Where(sectionCode => sectionCode.Length > 0)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(sectionCode => sectionCode, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                section.BeginUpdate();
                section.Items.Clear();
                if (offeredSections.Count == 0)
                {
                    section.Items.Add("No sections available");
                    section.SelectedIndex = 0;
                    section.Enabled = false;
                }
                else
                {
                    section.Items.Add("Select section");
                    section.Items.AddRange(offeredSections.Cast<object>().ToArray());
                    section.SelectedIndex = 0;
                    section.Enabled = true;
                }
                section.EndUpdate();
            }

            private static int ninety()
            {
                return 90;
            }

            private static DateTimePicker CreateTimePicker()
            {
                return new DateTimePicker
                {
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "HH:mm",
                    ShowUpDown = true
                };
            }

            private static string ValidateScheduleSettings(Schedule candidate)
            {
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                TimeSpan dayStart;
                TimeSpan dayEnd;
                if (!TimeSpan.TryParse(settings.Get("DayStart", "08:00"), out dayStart))
                    dayStart = TimeSpan.FromHours(8);
                if (!TimeSpan.TryParse(settings.Get("DayEnd", SchedulingHours.DefaultDayEnd), out dayEnd))
                    dayEnd = SchedulingHours.End;
                if (candidate.StartTime < dayStart || candidate.EndTime > dayEnd)
                    return "Class times must be within the configured day (" + dayStart.ToString(@"hh\:mm") + "-" + dayEnd.ToString(@"hh\:mm") + ").";
                int slotLength;
                if (!int.TryParse(settings.Get("SlotLength", "60"), out slotLength) || slotLength <= 0)
                    slotLength = 60;
                if ((candidate.EndTime - candidate.StartTime).TotalMinutes % slotLength != 0)
                    return "Class duration must be a multiple of the configured " + slotLength + " minute slot length.";
                string classDays = settings.Get("ClassDays", "Mon-Fri");
                var allowedDays = classDays == "Mon-Sun" ? new[]
                {
                    "MON",
                    "TUE",
                    "WED",
                    "THU",
                    "FRI",
                    "SAT",
                    "SUN"
                }

                : classDays == "Mon-Sat" ? new[]
                {
                    "MON",
                    "TUE",
                    "WED",
                    "THU",
                    "FRI",
                    "SAT"
                }

                : new[]
                {
                    "MON",
                    "TUE",
                    "WED",
                    "THU",
                    "FRI"
                };
                string[] tokens = candidate.DayTokens().Select(day =>
                {
                    string normalized = new string(day.Where(character => !char.IsWhiteSpace(character)).ToArray()).ToUpperInvariant();
                    switch (normalized)
                    {
                        case "MONDAY": return "MON";
                        case "TUESDAY": return "TUE";
                        case "WEDNESDAY": return "WED";
                        case "THURSDAY": return "THU";
                        case "FRIDAY": return "FRI";
                        default: return normalized;
                    }
                }).ToArray();
                if (tokens.Length == 0 || tokens.Any(day => !allowedDays.Contains(day)))
                    return "Enter valid class days within the configured " + classDays + " schedule.";
                return null;
            }

            private void Save_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(days.SelectedDays))
                {
                    MessageBox.Show("Select at least one class day.", "Add Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (section.SelectedIndex <= 0 || string.Equals(Convert.ToString(section.SelectedItem), "No sections available", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Select a section from the list for this subject.", "Add Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (subject.SelectedItem == null || faculty.SelectedItem == null || string.IsNullOrWhiteSpace(room.Text))
                {
                    MessageBox.Show("Complete all class fields.", "Add Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (end.Value.TimeOfDay <= start.Value.TimeOfDay)
                {
                    MessageBox.Show("End time must be later than start time.", "Add Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (room.Text.Trim().Length > 50)
                {
                    MessageBox.Show("Room name must be 50 characters or fewer.", "Add Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedSubject = (Subject)subject.SelectedItem;
                var selectedFaculty = (User)faculty.SelectedItem;
                Schedule candidate = new Schedule
                {
                    SubjectId = selectedSubject.SubjectId,
                    FacultyId = selectedFaculty.UserId,
                    Section = Convert.ToString(section.SelectedItem).Trim(),
                    Days = days.SelectedDays,
                    StartTime = start.Value.TimeOfDay,
                    EndTime = end.Value.TimeOfDay,
                    Room = ((RoomRecord)room.SelectedItem).Name,
                    ExpectedEnrollment = (int)enrollment.Value
                };
                string settingsError = ValidateScheduleSettings(candidate);
                if (!string.IsNullOrEmpty(settingsError))
                {
                    MessageBox.Show(settingsError, "Scheduling Rules", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Schedule = candidate;
                AddAnotherSubject = false;
                DialogResult = DialogResult.OK;
                Close();
            }

            private void SaveAndAddAnotherSubject_Click(object sender, EventArgs e)
            {
                Save_Click(sender, e);
                if (DialogResult == DialogResult.OK)
                    AddAnotherSubject = true;
            }
        }
    }
}
