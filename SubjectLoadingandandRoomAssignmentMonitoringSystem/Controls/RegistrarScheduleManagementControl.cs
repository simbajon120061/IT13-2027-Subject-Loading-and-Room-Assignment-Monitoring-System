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
        private bool conflictCheckFailed;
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
            foreach (IGrouping<string, Schedule> section in allSchedules.Where(schedule => !string.IsNullOrWhiteSpace(schedule.Section)).GroupBy(schedule => schedule.Section.Trim(), StringComparer.OrdinalIgnoreCase).OrderBy(group => group.Key))
            {
                sectionPicker.Items.Add(new SectionChoice { Section = section.Key, Enrollment = section.Select(schedule => schedule.ExpectedEnrollment).DefaultIfEmpty(0).Max() });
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
            List<Schedule> completeSection = allSchedules.Where(schedule => string.Equals(schedule.Section, section, StringComparison.OrdinalIgnoreCase) && schedule.StatusText != "Cancelled").ToList();
            List<Schedule> sectionSchedules = completeSection.Where(MatchesScheduleView).OrderBy(schedule => schedule.StartTime).ThenBy(schedule => schedule.SubjectCode).ToList();
            if (selectedSchedule != null && !sectionSchedules.Any(schedule => schedule.ScheduleId == selectedSchedule.ScheduleId))
                selectedSchedule = null;
            timetableTitle.Text = (masterMode ? "Schedule Master List" : "Weekly Timetable") + SectionTitleSuffix();
            conflictCheckFailed = false;
            List<ConflictItem> conflicts = LoadConflicts(completeSection);
            conflictingScheduleIds = new HashSet<int>(conflicts.SelectMany(conflict => conflict.Second == null ? new[] { conflict.First.ScheduleId } : new[] { conflict.First.ScheduleId, conflict.Second.ScheduleId }));
            conflictCount.Text = conflicts.Count + " Active";
            bool hasConflicts = conflicts.Count > 0;
            conflictCount.BackColor = hasConflicts ? Color.FromArgb(255, 231, 231) : Color.FromArgb(220, 249, 231);
            conflictCount.ForeColor = hasConflicts ? Color.FromArgb(174, 30, 30) : Color.FromArgb(13, 102, 53);
            bool fullyPublished = completeSection.Count > 0 && completeSection.All(schedule => schedule.StatusText == "Published");
            string modeText = fullyPublished ? "Published" : "Draft Mode";
            timetableStatus.Text = modeText + " · " + (hasConflicts ? conflicts.Count + (conflicts.Count == 1 ? " Conflict Flagged" : " Conflicts Flagged") : "No Conflicts");
            timetableStatus.ForeColor = hasConflicts ? Color.Firebrick : Color.FromArgb(77, 91, 89);
            conflictEmpty.Text = "No conflicts detected for this section.";
            if (conflictCheckFailed)
            {
                conflictCount.Text = "Unchecked";
                conflictCount.BackColor = Color.FromArgb(255, 241, 204);
                conflictCount.ForeColor = Color.FromArgb(128, 78, 9);
                timetableStatus.Text = "Conflict check unavailable";
                timetableStatus.ForeColor = Color.Firebrick;
                conflictEmpty.Text = "Unable to verify conflicts. Run Conflict Check before publishing.";
            }
            conflictEmpty.Visible = conflicts.Count == 0;
            conflictList.Visible = conflicts.Count > 0;
            BuildConflictCards(conflicts);
            masterList.DataSource = null;
            masterList.DataSource = sectionSchedules.Select(schedule => new ScheduleRow(schedule)).ToList();
            PopulateWeeklyGrid(sectionSchedules, conflicts);
            btnPublish.Enabled = completeSection.Count > 0 && !conflictCheckFailed && conflicts.Count == 0 && completeSection.All(s => s.FacultyId > 0);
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
                    conflictCheckFailed = true;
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
            return value.ToString("hh:mm");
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
                if (weeklyGrid != null) weeklyGrid.SelectedScheduleId = schedule.ScheduleId;
                timetableStatus.Text = schedule.SubjectCode + " · " + schedule.Days + " " + schedule.TimeText;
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
                if (weeklyGrid != null) weeklyGrid.SelectedScheduleId = row.Schedule.ScheduleId;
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
            bool saved = false;
            try
            {
                List<User> faculty = new UserRepository(DbConnectionFactory.Default).Search("", UserRole.Faculty, UserStatus.Active);
                if (faculty.Count == 0)
                {
                    MessageBox.Show("Create an active faculty account before creating a class schedule.", "Create Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var chooser = new FacultyChooserDialog(faculty))
                {
                    if (chooser.ShowDialog(this) != DialogResult.OK) return;
                    Schedule affected;
                    if (AdminScheduleManagementControl.CreateScheduleForFaculty(chooser.SelectedFaculty, this, out affected))
                    {
                        saved = true;
                        ShowScheduleResult(affected);
                    }
                }
            }
            catch (Exception ex)
            {
                if (saved) btnPublish.Enabled = false;
                MessageBox.Show((saved ? "The class was saved, but the automatic check could not finish. Run Conflict Check to refresh the results." : "Unable to create the schedule.") + "\n\n" + ex.Message, "Create Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowScheduleResult(Schedule affected)
        {
            repository.RecheckConflicts();
            SetView(false);
            loading = true;
            scheduleViewFilter.SelectedItem = "Weekly view";
            loading = false;
            ReloadSchedules(affected.Section);
            var selected = allSchedules.FirstOrDefault(s => s.ScheduleId == affected.ScheduleId);
            if (selected == null) return;
            SelectSchedule(selected);
            if (conflictCheckFailed)
            {
                timetableStatus.Text = "Saved · Run Conflict Check to verify all classes";
                timetableStatus.ForeColor = Color.Firebrick;
                return;
            }
            bool hasConflict = repository.FindConflicts(selected, selected.ScheduleId).Count > 0;
            timetableStatus.Text = hasConflict ? "Conflict detected · Review the conflict panel" : "Checked automatically · No conflicts";
            timetableStatus.ForeColor = hasConflict ? Color.Firebrick : Color.FromArgb(21, 91, 55);
            if (hasConflict) conflictList.Focus();
            else if (!conflictList.Visible) conflictEmpty.Text = selected.SubjectCode + " is ready in the timetable. No conflicts found for this section.";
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
                    int selectedScheduleId = selectedSchedule.ScheduleId;
                    string section = selectedSchedule.Section;
                    selectedSchedule = null;
                    ShowScheduleResult(new Schedule { ScheduleId = selectedScheduleId, Section = section });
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
                repository.RecheckConflicts();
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
                string section = (sectionPicker.SelectedItem as SectionChoice)?.Section;
                repository.RecheckConflicts();
                ReloadSchedules(section);
                timetableStatus.Text = conflictCheckFailed ? "Check incomplete · Try again before publishing" : conflictingScheduleIds.Count > 0 ? "Check complete · Conflicts need review" : "Check complete · No conflicts in this section";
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
            List<Schedule> sectionSchedules = allSchedules.Where(schedule => string.Equals(schedule.Section, choice.Section, StringComparison.OrdinalIgnoreCase) && schedule.StatusText != "Cancelled").ToList();
            if (sectionSchedules.Any(schedule => schedule.FacultyId <= 0))
            {
                MessageBox.Show("Assign faculty to all subjects in this section before publishing.", "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            List<ConflictItem> conflicts = LoadConflicts(sectionSchedules);
            if (conflictCheckFailed)
            {
                MessageBox.Show("Conflicts could not be verified. Run Conflict Check before publishing.", "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (conflicts.Count > 0)
            {
                MessageBox.Show("Resolve the detected conflicts for " + choice.Section + " before publishing.", "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Publish " + sectionSchedules.Count + " schedule(s) for " + choice.Section + "?", "Publish Schedule", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                repository.PublishSection(choice.Section);
                ReloadSchedules(choice.Section);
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
                return "Section: " + Section + " (" + Enrollment + " students)";
            }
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

    }
}
