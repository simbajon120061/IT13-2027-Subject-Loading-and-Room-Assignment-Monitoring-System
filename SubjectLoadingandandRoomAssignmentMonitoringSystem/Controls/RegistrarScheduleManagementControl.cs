using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarScheduleManagementControl : UserControl
    {
        private ScheduleRepository repository;
        private List<Schedule> allSchedules = new List<Schedule>();
        private bool masterMode;
        private bool loading;
        private Schedule selectedSchedule;
        private HashSet<int> conflictingScheduleIds = new HashSet<int>();
        public RegistrarScheduleManagementControl()
        {
            InitializeComponent();
            InitializeScheduleAppearance();
            sectionPicker.SelectedIndexChanged += SectionPicker_SelectedIndexChanged;
            sectionPickerHost.SizeChanged += SectionPickerHost_SizeChanged;
            btnWeekly.Click += (sender, args) => SetView(false);
            btnMaster.Click += (sender, args) => SetView(true);
            btnCheckConflicts.Click += BtnCheckConflicts_Click;
            btnPublish.Click += BtnPublish_Click;
            btnCreateSchedule.Click += BtnCreateSchedule_Click;
            btnEditSchedule.Click += BtnEditSchedule_Click;
            btnDeleteSchedule.Click += BtnDeleteSchedule_Click;
            InitializeScheduleButtonAppearance();
            UpdateSelectionActions();
            masterList.SelectionChanged += MasterList_SelectionChanged;
            InitializeScheduleLayoutEvents();
            Load += RegistrarScheduleManagementControl_Load;
        }

        private void RegistrarScheduleManagementControl_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
                return;
            try
            {
                repository = new ScheduleRepository(DbConnectionFactory.Default);
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                if (!TimeSpan.TryParse(settings.Get("DayStart", "08:00"), out campusStart))
                    campusStart = TimeSpan.FromHours(8);
                if (!TimeSpan.TryParse(settings.Get("DayEnd", "17:00"), out campusEnd) || campusEnd <= campusStart)
                    campusEnd = campusStart.Add(TimeSpan.FromHours(9));
                if (!int.TryParse(settings.Get("SlotLength", "60"), out intervalMinutes) || intervalMinutes < 15)
                    intervalMinutes = 60;
                allSchedules = repository.GetAll();
                PopulateSections();
                RefreshPage();
            }
            catch (Exception ex)
            {
                allSchedules.Clear();
                PopulateSections();
                RefreshPage();
                conflictEmpty.Text = "Schedules could not be loaded. Check the database connection and try again.";
                MessageBox.Show("Unable to load schedules.\n\n" + ex.Message, "Schedule Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateSections()
        {
            loading = true;
            sectionPicker.Items.Clear();
            foreach (IGrouping<string, Schedule> section in allSchedules.GroupBy(ViewKey, StringComparer.OrdinalIgnoreCase).OrderBy(group => group.Key))
            {
                sectionPicker.Items.Add(new SectionChoice { Section = section.Key, Kind = viewByFilter.SelectedIndex, Enrollment = section.Select(schedule => schedule.ExpectedEnrollment).DefaultIfEmpty(0).Max() });
            }

            if (sectionPicker.Items.Count > 0)
            {
                sectionPicker.SelectedIndex = 0;
                sectionPicker.Enabled = true;
            }
            else
            {
                sectionPicker.Items.Add("No scheduled sections");
                sectionPicker.SelectedIndex = 0;
                sectionPicker.Enabled = false;
            }

            loading = false;
        }

        private void SectionPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading)
                RefreshPage();
        }

        private void SectionPickerHost_SizeChanged(object sender, EventArgs e)
        {
            CenterSectionPicker();
        }

        private void SetView(bool showMasterList)
        {
            masterMode = showMasterList;
            btnWeekly.BackColor = showMasterList ? Color.White : Color.FromArgb(0, 75, 69);
            btnWeekly.ForeColor = showMasterList ? Color.FromArgb(62, 73, 71) : Color.White;
            btnWeekly.FlatAppearance.BorderColor = showMasterList ? Color.FromArgb(158, 182, 177) : Color.FromArgb(73, 138, 131);
            btnMaster.BackColor = showMasterList ? Color.FromArgb(0, 75, 69) : Color.White;
            btnMaster.ForeColor = showMasterList ? Color.White : Color.FromArgb(62, 73, 71);
            btnMaster.FlatAppearance.BorderColor = showMasterList ? Color.FromArgb(73, 138, 131) : Color.FromArgb(158, 182, 177);
            masterList.Visible = showMasterList;
            if (weeklyGrid != null)
                weeklyGrid.Visible = !showMasterList;
            timetableTitle.Text = (showMasterList ? "Schedule Master List" : "Weekly Timetable") + SectionTitleSuffix();
        }

        private void RefreshPage()
        {
            SectionChoice choice = sectionPicker.SelectedItem as SectionChoice;
            string section = choice == null ? "" : choice.Section;
            List<Schedule> sectionSchedules = allSchedules.Where(schedule => string.Equals(ViewKey(schedule), section, StringComparison.OrdinalIgnoreCase)).Where(MatchesScheduleView).OrderBy(schedule => schedule.StartTime).ThenBy(schedule => schedule.SubjectCode).ToList();
            if (selectedSchedule != null && !sectionSchedules.Any(schedule => schedule.ScheduleId == selectedSchedule.ScheduleId))
                selectedSchedule = null;
            timetableTitle.Text = (masterMode ? "Schedule Master List" : "Weekly Timetable") + SectionTitleSuffix();
            List<ConflictItem> conflicts = LoadConflicts(sectionSchedules);
            conflictingScheduleIds = new HashSet<int>(conflicts.SelectMany(conflict => conflict.Second == null ? new[] { conflict.First.ScheduleId } : new[] { conflict.First.ScheduleId, conflict.Second.ScheduleId }));
            conflictCount.Text = conflicts.Count + " Active";
            bool hasConflicts = conflicts.Count > 0;
            conflictCount.BackColor = hasConflicts ? Color.FromArgb(255, 231, 231) : Color.FromArgb(220, 249, 231);
            conflictCount.ForeColor = hasConflicts ? Color.FromArgb(174, 30, 30) : Color.FromArgb(13, 102, 53);
            bool fullyPublished = sectionSchedules.Count > 0 && sectionSchedules.All(schedule => schedule.StatusText == "Published");
            string modeText = fullyPublished ? "Published" : "Draft Mode";
            timetableStatus.Text = modeText + " · " + (hasConflicts ? conflicts.Count + (conflicts.Count == 1 ? " Conflict Flagged" : " Conflicts Flagged") : "No Conflicts");
            conflictEmpty.Visible = conflicts.Count == 0;
            conflictList.Visible = conflicts.Count > 0;
            BuildConflictCards(conflicts);
            masterList.DataSource = null;
            masterList.DataSource = sectionSchedules.Select(schedule => new ScheduleRow(schedule)).ToList();
            PopulateWeeklyGrid(sectionSchedules, conflicts);
            btnPublish.Enabled = sectionSchedules.Count > 0 && conflicts.Count == 0 && sectionSchedules.All(item => item.FacultyId > 0 && !string.IsNullOrWhiteSpace(item.Room));
            btnPublish.BackColor = btnPublish.Enabled ? Color.FromArgb(0, 75, 69) : Color.FromArgb(151, 174, 171);
            UpdateSelectionActions();
            masterList.Visible = masterMode;
            if (weeklyGrid != null)
                weeklyGrid.Visible = !masterMode;
        }

        private bool MatchesScheduleView(Schedule schedule)
        {
            string selected = Convert.ToString(scheduleViewFilter.SelectedItem);
            return string.IsNullOrEmpty(selected) || selected == "Weekly view" || HasDay(schedule, selected.Substring(0, 3));
        }

        private string SectionTitleSuffix()
        {
            SectionChoice choice = sectionPicker.SelectedItem as SectionChoice;
            return choice == null ? "" : " — " + choice.Section;
        }

        private List<ConflictItem> LoadConflicts(List<Schedule> sectionSchedules)
        {
            var result = new List<ConflictItem>();
            if (repository == null)
                return result;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Schedule schedule in sectionSchedules)
            {
                try
                {
                    foreach (Schedule other in repository.FindConflicts(schedule, schedule.ScheduleId))
                    {
                        int first = Math.Min(schedule.ScheduleId, other.ScheduleId);
                        int second = Math.Max(schedule.ScheduleId, other.ScheduleId);
                        string key = first + ":" + second;
                        if (!seen.Add(key))
                            continue;
                        result.Add(new ConflictItem(schedule, other, GetConflictType(schedule, other)));
                    }
                }
                catch
                {
                    // Keep the schedule view usable if conflict settings cannot be read.
                    // The explicit check action reports the underlying error to the user.
                    if (schedule.StatusText == "Conflict")
                    {
                        string key = "status:" + schedule.ScheduleId;
                        if (seen.Add(key))
                            result.Add(new ConflictItem(schedule, null, "Conflict flagged"));
                    }
                }
            }

            return result;
        }

        private static string GetConflictType(Schedule first, Schedule second)
        {
            if (!string.IsNullOrWhiteSpace(first.Room) && string.Equals(first.Room, second.Room, StringComparison.OrdinalIgnoreCase))
                return "Room double-booking · " + first.Room;
            if (string.Equals(first.Section, second.Section, StringComparison.OrdinalIgnoreCase))
                return "Section time overlap · " + first.Section;
            return "Faculty time overlap · " + first.FacultyName;
        }

        private void AttachScheduleSelection(Control control, Schedule schedule)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (sender, args) => SelectSchedule(schedule);
            foreach (Control child in control.Controls)
                AttachScheduleSelection(child, schedule);
        }

        private static bool HasDay(Schedule schedule, string day)
        {
            string[] aliases;
            switch (day)
            {
                case "Mon":
                    aliases = new[]
                    {
                        "MON",
                        "MONDAY",
                        "M"
                    };
                    break;
                case "Tue":
                    aliases = new[]
                    {
                        "TUE",
                        "TUESDAY",
                        "T"
                    };
                    break;
                case "Wed":
                    aliases = new[]
                    {
                        "WED",
                        "WEDNESDAY",
                        "W"
                    };
                    break;
                case "Thu":
                    aliases = new[]
                    {
                        "THU",
                        "THURSDAY",
                        "R"
                    };
                    break;
                case "Fri":
                    aliases = new[]
                    {
                        "FRI",
                        "FRIDAY",
                        "F"
                    };
                    break;
                case "Sat":
                    aliases = new[]
                    {
                        "SAT",
                        "SATURDAY",
                        "S"
                    };
                    break;
                default:
                    return false;
            }

            return schedule.DayTokens().Any(token => aliases.Contains(token, StringComparer.OrdinalIgnoreCase));
        }

        private static string FormatTime(TimeSpan time)
        {
            DateTime value = DateTime.Today.Add(time);
            return value.ToString("HH:mm");
        }

        private void BuildConflictCards(List<ConflictItem> conflicts)
        {
            conflictList.SuspendLayout();
            foreach (Control control in conflictList.Controls.Cast<Control>().ToList())
            {
                conflictList.Controls.Remove(control);
                control.Dispose();
            }

            foreach (ConflictItem conflict in conflicts)
                conflictList.Controls.Add(CreateConflictCard(conflict));
            conflictList.ResumeLayout();
            LayoutConflictCards();
        }

        private void ConflictList_SizeChanged(object sender, EventArgs e)
        {
            LayoutConflictCards();
        }

        private void SelectSchedule(Schedule schedule)
        {
            selectedSchedule = schedule;
            UpdateSelectionActions();
            if (masterMode)
            {
                foreach (DataGridViewRow row in masterList.Rows)
                {
                    ScheduleRow item = row.DataBoundItem as ScheduleRow;
                    if (item != null && item.Schedule.ScheduleId == schedule.ScheduleId)
                    {
                        row.Selected = true;
                        masterList.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
            else
            {
                SetView(false);
                HighlightScheduleTiles(weeklyGrid, schedule);
                timetableStatus.Text = schedule.SubjectCode + " · " + schedule.Days + " " + schedule.TimeText;
            }
        }

        private void HighlightScheduleTiles(Control parent, Schedule selected)
        {
            foreach (Control child in parent.Controls)
            {
                RoundedPanel tile = child as RoundedPanel;
                Schedule schedule = tile == null ? null : tile.Tag as Schedule;
                if (schedule != null && schedule.ScheduleId == selected.ScheduleId)
                    tile.BorderColor = Color.FromArgb(0, 75, 69);
                else if (schedule != null)
                    tile.BorderColor = conflictingScheduleIds.Contains(schedule.ScheduleId) ? Color.FromArgb(210, 56, 56) : Color.FromArgb(239, 243, 242);
                HighlightScheduleTiles(child, selected);
            }
        }

        private void MasterList_SelectionChanged(object sender, EventArgs e)
        {
            if (masterList.CurrentRow == null)
                return;
            ScheduleRow row = masterList.CurrentRow.DataBoundItem as ScheduleRow;
            if (row != null)
            {
                selectedSchedule = row.Schedule;
                UpdateSelectionActions();
            }
        }

        private void UpdateSelectionActions()
        {
            bool enabled = selectedSchedule != null && repository != null;
            btnEditSchedule.Enabled = enabled;
            btnDeleteSchedule.Enabled = enabled;
            btnEditSchedule.BackColor = enabled ? Color.White : Color.FromArgb(238, 241, 240);
            btnDeleteSchedule.BackColor = enabled ? Color.White : Color.FromArgb(238, 241, 240);
        }

        private void ReloadSchedules(string preferredSection = null)
        {
            allSchedules = repository.GetAll();
            PopulateSections();
            if (!string.IsNullOrWhiteSpace(preferredSection))
            {
                for (int index = 0; index < sectionPicker.Items.Count; index++)
                {
                    SectionChoice item = sectionPicker.Items[index] as SectionChoice;
                    if (item != null && string.Equals(item.Section, preferredSection, StringComparison.OrdinalIgnoreCase))
                    {
                        sectionPicker.SelectedIndex = index;
                        break;
                    }
                }
            }

            RefreshPage();
        }

        private void BtnCreateSchedule_Click(object sender, EventArgs e)
        {
            if (repository == null)
                return;
            List<User> faculty = new UserRepository(DbConnectionFactory.Default).Search("", UserRole.Faculty, UserStatus.Active);
            if (faculty.Count == 0)
            {
                MessageBox.Show("Create an active faculty account before creating a class schedule.", "Create Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var chooser = new FacultyChooserDialog(faculty))
            {
                if (chooser.ShowDialog(this) != DialogResult.OK)
                    return;
                if (AdminScheduleManagementControl.AddClassForFaculty(chooser.SelectedFaculty, this))
                {
                    ReloadSchedules();
                    MessageBox.Show("The class schedule was created as a draft. Run the conflict check before publishing.", "Create Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEditSchedule_Click(object sender, EventArgs e)
        {
            if (repository == null || selectedSchedule == null)
                return;
            using (var dialog = new ScheduleAssignmentDialog(selectedSchedule))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                try
                {
                    repository.UpdateAssignment(selectedSchedule.ScheduleId, dialog.Days, dialog.StartTime, dialog.EndTime, dialog.Room);
                    string section = selectedSchedule.Section;
                    selectedSchedule = null;
                    ReloadSchedules(section);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The schedule was not changed.\n\n" + ex.Message, "Edit Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnDeleteSchedule_Click(object sender, EventArgs e)
        {
            if (repository == null || selectedSchedule == null)
                return;
            Schedule schedule = selectedSchedule;
            if (MessageBox.Show("Delete " + schedule.SubjectCode + " for " + schedule.Section + "? This cannot be undone.", "Delete Schedule", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                repository.Delete(schedule.ScheduleId);
                selectedSchedule = null;
                ReloadSchedules(schedule.Section);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to delete the schedule.\n\n" + ex.Message, "Delete Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckConflicts_Click(object sender, EventArgs e)
        {
            if (repository == null)
                return;
            try
            {
                repository.RecheckConflicts();
                allSchedules = repository.GetAll();
                PopulateSections();
                RefreshPage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to run the conflict check.\n\n" + ex.Message, "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPublish_Click(object sender, EventArgs e)
        {
            if (repository == null)
                return;
            SectionChoice choice = sectionPicker.SelectedItem as SectionChoice;
            if (choice == null)
                return;
            List<Schedule> sectionSchedules = allSchedules.Where(schedule => string.Equals(ViewKey(schedule), choice.Section, StringComparison.OrdinalIgnoreCase)).ToList();
            List<ConflictItem> conflicts = LoadConflicts(sectionSchedules);
            if (conflicts.Count > 0)
            {
                MessageBox.Show("Resolve the detected conflicts for " + choice.Section + " before publishing.", "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Publish " + sectionSchedules.Count + " schedule(s) for " + choice.Section + "?", "Publish Schedule", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                foreach (Schedule schedule in sectionSchedules)
                    repository.SetStatus(schedule.ScheduleId, "Published");
                allSchedules = repository.GetAll();
                PopulateSections();
                RefreshPage();
                timetableStatus.Text = choice.Section + " schedule published";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to publish the selected section.\n\n" + ex.Message, "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed partial class FacultyChooserDialog : Form
        {
            public User SelectedFaculty
            {
                get
                {
                    return faculty.SelectedItem as User;
                }
            }

            public FacultyChooserDialog(List<User> facultyMembers)
            {
                InitializeFacultyChooserAppearance(facultyMembers);
            }
        }

        private sealed partial class ScheduleAssignmentDialog : Form
        {
            public string Days
            {
                get
                {
                    return days.SelectedDays;
                }
            }

            public TimeSpan StartTime
            {
                get
                {
                    return start.Value.TimeOfDay;
                }
            }

            public TimeSpan EndTime
            {
                get
                {
                    return end.Value.TimeOfDay;
                }
            }

            public string Room
            {
                get
                {
                    RoomRecord selected = room.SelectedItem as RoomRecord;
                    return selected == null ? "" : selected.Name;
                }
            }

            public ScheduleAssignmentDialog(Schedule schedule)
            {
                InitializeAssignmentAppearance(schedule);
                room.DataSource = new RoomRepository(DbConnectionFactory.Default).GetAll().Where(item => item.IsActive).ToList();
                AddRow("Room", room, 194);
                days.SelectedDays = schedule.Days;
                start.Value = DateTime.Today.Add(schedule.StartTime);
                end.Value = DateTime.Today.Add(schedule.EndTime);
                RoomRecord selectedRoom = ((List<RoomRecord>)room.DataSource).FirstOrDefault(item => string.Equals(item.Name, schedule.Room, StringComparison.OrdinalIgnoreCase));
                room.SelectedItem = selectedRoom;
                InitializeAssignmentButtons();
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

            private void Save_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(Days))
                {
                    MessageBox.Show("Select at least one class day.", "Edit Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(Days) || room.SelectedItem == null || EndTime <= StartTime)
                {
                    MessageBox.Show("Enter class days, a valid time range, and a room.", "Edit Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private sealed class SectionChoice
        {
            public string Section { get; set; }
            public int Enrollment { get; set; }

            public override string ToString()
            {
                return (Kind == 0 ? "Section: " : Kind == 1 ? "Faculty: " : Kind == 2 ? "Room: " : "Subject: ") + Section;
            }

            public int Kind { get; set; }
        }

        private sealed class ScheduleRow
        {
            public Schedule Schedule { get; private set; }

            public string Subject
            {
                get
                {
                    return Schedule.SubjectCode;
                }
            }

            public string ClassSection
            {
                get
                {
                    return Schedule.Section;
                }
            }

            public string Faculty
            {
                get
                {
                    return Schedule.FacultyName;
                }
            }

            public string Days
            {
                get
                {
                    return Schedule.Days;
                }
            }

            public string Time
            {
                get
                {
                    return Schedule.TimeText;
                }
            }

            public string Room
            {
                get
                {
                    return Schedule.RoomText;
                }
            }

            public string Status
            {
                get
                {
                    return Schedule.StatusText;
                }
            }

            public ScheduleRow(Schedule schedule)
            {
                Schedule = schedule;
            }
        }

        private sealed class ConflictItem
        {
            public Schedule First { get; private set; }
            public Schedule Second { get; private set; }
            public string Type { get; private set; }
            public string Description { get; private set; }

            public ConflictItem(Schedule first, Schedule second, string type)
            {
                First = first;
                Second = second;
                Type = type;
                Description = second == null ? first.SubjectCode + " · " + first.Section + " · " + first.Days + " " + first.TimeText : first.SubjectCode + " / " + second.SubjectCode + " overlap on " + first.Days + " at " + first.TimeText + " (" + first.Section + ").";
            }
        }

        private struct TimeRange : IEquatable<TimeRange>
        {
            public TimeSpan Start { get; private set; }
            public TimeSpan End { get; private set; }

            public TimeRange(TimeSpan start, TimeSpan end)
            {
                Start = start;
                End = end;
            }

            public bool Equals(TimeRange other)
            {
                return Start == other.Start && End == other.End;
            }

            public override bool Equals(object obj)
            {
                return obj is TimeRange && Equals((TimeRange)obj);
            }

            public override int GetHashCode()
            {
                return Start.GetHashCode() * 397 ^ End.GetHashCode();
            }
        }

        private readonly ComboBox viewByFilter = new ComboBox();
        private TimeSpan campusStart = TimeSpan.FromHours(8);
        private TimeSpan campusEnd = TimeSpan.FromHours(17);
        private int intervalMinutes = 60;
        private string ViewKey(Schedule schedule)
        {
            switch (viewByFilter.SelectedIndex)
            {
                case 1:
                    return schedule.FacultyId > 0 ? schedule.FacultyName + " (FAC-" + schedule.FacultyId + ")" : "Faculty unassigned";
                case 2:
                    return string.IsNullOrWhiteSpace(schedule.Room) ? "Room unassigned" : schedule.Room;
                case 3:
                    return schedule.SubjectCode;
                default:
                    return schedule.Section ?? "Section unassigned";
            }
        }
    }
}
