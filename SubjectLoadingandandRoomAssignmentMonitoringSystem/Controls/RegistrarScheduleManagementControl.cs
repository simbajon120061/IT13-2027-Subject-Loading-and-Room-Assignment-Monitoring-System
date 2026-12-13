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
        private TableLayoutPanel weeklyGrid;
        private bool masterMode;
        private bool loading;
        private Schedule selectedSchedule;
        private HashSet<int> conflictingScheduleIds = new HashSet<int>();
        private readonly ComboBox scheduleViewFilter = new ComboBox();
        private readonly Button btnCreateSchedule = new Button();
        private readonly Button btnEditSchedule = new Button();
        private readonly Button btnDeleteSchedule = new Button();

        public RegistrarScheduleManagementControl()
        {
            InitializeComponent();

            this.toolbarLayout.Controls.Add(this.CreateViewSelector(), 1, 0);
            ConfigureScheduleViewFilter();
            this.timetableLayout.Controls.Add(this.CreateTimetableHeader(), 0, 0);
            this.StyleToolbarButton(this.btnCheckConflicts, "☷  Run Conflict Check", false);
            this.StyleToolbarButton(this.btnPublish, "↑  Publish Schedule", true);
            this.StyleToolbarButton(this.btnCreateSchedule, "+ Create", true);
            this.StyleToolbarButton(this.btnEditSchedule, "Edit", false);
            this.StyleToolbarButton(this.btnDeleteSchedule, "Delete", false);
            foreach (Button button in new[] { btnCreateSchedule, btnEditSchedule, btnDeleteSchedule, btnCheckConflicts, btnPublish })
                button.Margin = new Padding(0, 4, 8, 4);
            btnPublish.Margin = new Padding(0, 4, 0, 4);
            ConfigureColumn(this.codeColumn, "Subject", "Subject", 78F, 80);
            ConfigureColumn(this.classColumn, "Class & Section", "ClassSection", 115F, 110);
            ConfigureColumn(this.facultyColumn, "Faculty", "Faculty", 120F, 100);
            ConfigureColumn(this.daysColumn, "Days", "Days", 82F, 70);
            ConfigureColumn(this.timeColumn, "Time", "Time", 90F, 82);
            ConfigureColumn(this.roomColumn, "Room", "Room", 74F, 62);
            ConfigureColumn(this.statusColumn, "Status", "Status", 78F, 72);

            sectionPicker.SelectedIndexChanged += SectionPicker_SelectedIndexChanged;
            sectionPickerHost.SizeChanged += SectionPickerHost_SizeChanged;
            btnWeekly.Click += (sender, args) => SetView(false);
            btnMaster.Click += (sender, args) => SetView(true);
            btnCheckConflicts.Click += BtnCheckConflicts_Click;
            btnPublish.Click += BtnPublish_Click;
            btnCreateSchedule.Click += BtnCreateSchedule_Click;
            btnEditSchedule.Click += BtnEditSchedule_Click;
            btnDeleteSchedule.Click += BtnDeleteSchedule_Click;
            ApplyRoundedButton(btnWeekly, 12);
            ApplyRoundedButton(btnMaster, 12);
            ApplyRoundedButton(btnCheckConflicts, 10);
            ApplyRoundedButton(btnPublish, 10);
            ApplyRoundedButton(btnCreateSchedule, 10);
            ApplyRoundedButton(btnEditSchedule, 10);
            ApplyRoundedButton(btnDeleteSchedule, 10);
            UpdateSelectionActions();
            masterList.SelectionChanged += MasterList_SelectionChanged;
            conflictList.SizeChanged += ConflictList_SizeChanged;
            conflictsCard.SizeChanged += ConflictsCard_SizeChanged;
            scheduleHost.SizeChanged += ScheduleHost_SizeChanged;

            CenterSectionPicker();

            Load += RegistrarScheduleManagementControl_Load;
        }

        private void ConfigureScheduleViewFilter()
        {
            scheduleViewFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            scheduleViewFilter.Name = "scheduleViewFilter";
            scheduleViewFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            scheduleViewFilter.Margin = new Padding(4, 0, 10, 0);
            scheduleViewFilter.Font = new Font("Segoe UI", 8.5F);
            scheduleViewFilter.Items.AddRange(new object[] { "Weekly view", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            scheduleViewFilter.SelectedIndex = 0;
            scheduleViewFilter.SelectedIndexChanged += (sender, e) => { if (!loading) RefreshPage(); };
            Control viewSelector = toolbarLayout.GetControlFromPosition(1, 0);
            viewSelector.Dock = DockStyle.Fill;
            viewSelector.Margin = new Padding(4, 4, 8, 4);
            toolbarLayout.SuspendLayout();
            toolbarLayout.ColumnCount = 8;
            toolbarLayout.RowCount = 1;
            toolbarLayout.ColumnStyles.Clear();
            foreach (float weight in new[] { 20F, 17F, 11F, 8F, 6F, 7F, 15F, 16F })
                toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, weight));
            toolbarLayout.RowStyles.Clear();
            toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            toolbarLayout.Controls.Add(scheduleViewFilter, 2, 0);
            toolbarLayout.Controls.Add(btnCreateSchedule, 3, 0);
            toolbarLayout.Controls.Add(btnEditSchedule, 4, 0);
            toolbarLayout.Controls.Add(btnDeleteSchedule, 5, 0);
            toolbarLayout.SetCellPosition(btnCheckConflicts, new TableLayoutPanelCellPosition(6, 0));
            toolbarLayout.SetCellPosition(btnPublish, new TableLayoutPanelCellPosition(7, 0));
            toolbarLayout.ResumeLayout(true);
        }

        private void RegistrarScheduleManagementControl_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;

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
                MessageBox.Show("Unable to load schedules.\n\n" + ex.Message,
                    "Schedule Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateSections()
        {
            loading = true;
            sectionPicker.Items.Clear();

            foreach (IGrouping<string, Schedule> section in allSchedules
                .Where(schedule => !string.IsNullOrWhiteSpace(schedule.Section))
                .GroupBy(schedule => schedule.Section.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderBy(group => group.Key))
            {
                sectionPicker.Items.Add(new SectionChoice
                {
                    Section = section.Key,
                    Enrollment = section.Select(schedule => schedule.ExpectedEnrollment).DefaultIfEmpty(0).Max()
                });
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
            if (!loading) RefreshPage();
        }

        private void SectionPickerHost_SizeChanged(object sender, EventArgs e)
        {
            CenterSectionPicker();
        }

        private void CenterSectionPicker()
        {
            if (sectionPickerHost == null || sectionPicker == null) return;
            int height = Math.Min(30, sectionPickerHost.ClientSize.Height);
            sectionPicker.SetBounds(0, Math.Max(0, (sectionPickerHost.ClientSize.Height - height) / 2),
                sectionPickerHost.ClientSize.Width, height);
        }

        private void SetView(bool showMasterList)
        {
            masterMode = showMasterList;
            btnWeekly.BackColor = showMasterList ? Color.White : Color.FromArgb(0, 75, 69);
            btnWeekly.ForeColor = showMasterList ? Color.FromArgb(62, 73, 71) : Color.White;
            btnWeekly.FlatAppearance.BorderColor = showMasterList
                ? Color.FromArgb(158, 182, 177) : Color.FromArgb(73, 138, 131);
            btnMaster.BackColor = showMasterList ? Color.FromArgb(0, 75, 69) : Color.White;
            btnMaster.ForeColor = showMasterList ? Color.White : Color.FromArgb(62, 73, 71);
            btnMaster.FlatAppearance.BorderColor = showMasterList
                ? Color.FromArgb(73, 138, 131) : Color.FromArgb(158, 182, 177);
            masterList.Visible = showMasterList;
            if (weeklyGrid != null) weeklyGrid.Visible = !showMasterList;
            timetableTitle.Text = (showMasterList ? "Schedule Master List" : "Weekly Timetable") + SectionTitleSuffix();
        }

        private void RefreshPage()
        {
            SectionChoice choice = sectionPicker.SelectedItem as SectionChoice;
            string section = choice == null ? "" : choice.Section;
            List<Schedule> sectionSchedules = allSchedules
                .Where(schedule => string.Equals(schedule.Section, section, StringComparison.OrdinalIgnoreCase))
                .Where(MatchesScheduleView)
                .OrderBy(schedule => schedule.StartTime)
                .ThenBy(schedule => schedule.SubjectCode)
                .ToList();

            if (selectedSchedule != null && !sectionSchedules.Any(schedule => schedule.ScheduleId == selectedSchedule.ScheduleId))
                selectedSchedule = null;

            timetableTitle.Text = (masterMode ? "Schedule Master List" : "Weekly Timetable") + SectionTitleSuffix();

            List<ConflictItem> conflicts = LoadConflicts(sectionSchedules);
            conflictingScheduleIds = new HashSet<int>(conflicts
                .SelectMany(conflict => conflict.Second == null
                    ? new[] { conflict.First.ScheduleId }
                    : new[] { conflict.First.ScheduleId, conflict.Second.ScheduleId }));
            conflictCount.Text = conflicts.Count + " Active";
            bool hasConflicts = conflicts.Count > 0;
            conflictCount.BackColor = hasConflicts ? Color.FromArgb(255, 231, 231) : Color.FromArgb(220, 249, 231);
            conflictCount.ForeColor = hasConflicts ? Color.FromArgb(174, 30, 30) : Color.FromArgb(13, 102, 53);
            bool fullyPublished = sectionSchedules.Count > 0 && sectionSchedules.All(schedule => schedule.StatusText == "Published");
            string modeText = fullyPublished ? "Published" : "Draft Mode";
            timetableStatus.Text = modeText + " · " + (hasConflicts
                ? conflicts.Count + (conflicts.Count == 1 ? " Conflict Flagged" : " Conflicts Flagged")
                : "No Conflicts");
            conflictEmpty.Visible = conflicts.Count == 0;
            conflictList.Visible = conflicts.Count > 0;
            BuildConflictCards(conflicts);

            masterList.DataSource = null;
            masterList.DataSource = sectionSchedules.Select(schedule => new ScheduleRow(schedule)).ToList();
            PopulateWeeklyGrid(sectionSchedules, conflicts);

            btnPublish.Enabled = sectionSchedules.Count > 0 && conflicts.Count == 0;
            btnPublish.BackColor = btnPublish.Enabled ? Color.FromArgb(0, 75, 69) : Color.FromArgb(151, 174, 171);
            UpdateSelectionActions();
            masterList.Visible = masterMode;
            if (weeklyGrid != null) weeklyGrid.Visible = !masterMode;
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
            if (repository == null) return result;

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
                        if (!seen.Add(key)) continue;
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
                        if (seen.Add(key)) result.Add(new ConflictItem(schedule, null, "Conflict flagged"));
                    }
                }
            }
            return result;
        }

        private static string GetConflictType(Schedule first, Schedule second)
        {
            if (!string.IsNullOrWhiteSpace(first.Room) &&
                string.Equals(first.Room, second.Room, StringComparison.OrdinalIgnoreCase))
                return "Room double-booking · " + first.Room;
            if (string.Equals(first.Section, second.Section, StringComparison.OrdinalIgnoreCase))
                return "Section time overlap · " + first.Section;
            return "Faculty time overlap · " + first.FacultyName;
        }

        private void PopulateWeeklyGrid(List<Schedule> sectionSchedules, List<ConflictItem> conflicts)
        {
            if (weeklyGrid != null)
            {
                scheduleHost.Controls.Remove(weeklyGrid);
                weeklyGrid.Dispose();
            }

            masterList.Visible = masterMode;
            weeklyGrid = new TableLayoutPanel();
            weeklyGrid.Dock = DockStyle.Fill;
            weeklyGrid.Margin = Padding.Empty;
            weeklyGrid.Padding = Padding.Empty;
            weeklyGrid.BackColor = Color.FromArgb(210, 220, 218);
            weeklyGrid.Name = "weeklyTimetableGrid";
            scheduleHost.Controls.Add(weeklyGrid);
            weeklyGrid.Visible = !masterMode;

            string[] dayNames = { "Time", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            weeklyGrid.ColumnCount = dayNames.Length;
            weeklyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
            for (int column = 1; column < dayNames.Length; column++)
                weeklyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 6F));
            for (int column = 0; column < dayNames.Length; column++)
                weeklyGrid.Controls.Add(CreateGridHeader(dayNames[column]), column, 0);

            if (sectionSchedules.Count == 0)
            {
                weeklyGrid.RowCount = 2;
                weeklyGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
                weeklyGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                var empty = new Label
                {
                    Text = "No schedules are available for this section.",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(108, 119, 117)
                };
                weeklyGrid.Controls.Add(empty, 0, 1);
                weeklyGrid.SetColumnSpan(empty, dayNames.Length);
                conflictEmpty.Text = "No conflicts detected for this section.";
                return;
            }

            List<TimeRange> timeRanges = sectionSchedules
                .Select(schedule => new TimeRange(schedule.StartTime, schedule.EndTime))
                .Distinct()
                .OrderBy(range => range.Start)
                .ThenBy(range => range.End)
                .ToList();

            weeklyGrid.RowCount = timeRanges.Count + 1;
            weeklyGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            for (int row = 1; row <= timeRanges.Count; row++)
                weeklyGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / timeRanges.Count));

            string selectedDay = Convert.ToString(scheduleViewFilter.SelectedItem);
            for (int row = 0; row < timeRanges.Count; row++)
            {
                TimeRange range = timeRanges[row];
                weeklyGrid.Controls.Add(CreateTimeCell(range), 0, row + 1);
                for (int dayColumn = 0; dayColumn < 6; dayColumn++)
                {
                    string day = dayNames[dayColumn + 1];
                    FlowLayoutPanel cell = CreateScheduleCell();
                    cell.SizeChanged += (sender, args) => ResizeScheduleTiles(cell);
                    bool showDay = string.IsNullOrEmpty(selectedDay) || selectedDay == "Weekly view" ||
                        selectedDay.StartsWith(day, StringComparison.OrdinalIgnoreCase);
                    List<Schedule> classes = sectionSchedules.Where(schedule =>
                        showDay && schedule.StartTime == range.Start && schedule.EndTime == range.End && HasDay(schedule, day)).ToList();
                    foreach (Schedule schedule in classes)
                    {
                        bool isConflict = conflictingScheduleIds.Contains(schedule.ScheduleId);
                        cell.Controls.Add(CreateScheduleTile(schedule, isConflict));
                    }
                    weeklyGrid.Controls.Add(cell, dayColumn + 1, row + 1);
                    ResizeScheduleTiles(cell);
                }
            }
        }

        private Control CreateGridHeader(string text)
        {
            var label = new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 4, 0),
                BackColor = Color.FromArgb(241, 244, 243),
                ForeColor = Color.FromArgb(62, 73, 71),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Margin = new Padding(0, 0, 1, 1)
            };
            return label;
        }

        private static Control CreateTimeCell(TimeRange range)
        {
            return new Label
            {
                Text = FormatTime(range.Start) + "–" + FormatTime(range.End),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(8, 14, 4, 4),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(62, 73, 71),
                Font = new Font("Consolas", 8F),
                Margin = new Padding(0, 0, 1, 1)
            };
        }

        private static FlowLayoutPanel CreateScheduleCell()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                BackColor = Color.White,
                Padding = new Padding(4),
                Margin = new Padding(0, 0, 1, 1)
            };
        }

        private RoundedPanel CreateScheduleTile(Schedule schedule, bool isConflict)
        {
            Color fill = isConflict ? Color.FromArgb(255, 232, 230) : Color.FromArgb(239, 243, 242);
            Color border = isConflict ? Color.FromArgb(211, 50, 50) : Color.FromArgb(239, 243, 242);
            var tile = new RoundedPanel
            {
                BackColor = fill,
                BorderColor = border,
                CornerRadius = 7,
                Padding = new Padding(8, 5, 5, 4),
                Margin = new Padding(0, 1, 0, 5),
                Height = 66,
                Width = Math.Max(1, (scheduleHost.ClientSize.Width - 140) / 6),
                Tag = schedule
            };

            var code = new Label
            {
                Text = schedule.SubjectCode ?? "Class",
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Consolas", 8F, FontStyle.Bold),
                ForeColor = isConflict ? Color.FromArgb(177, 24, 24) : Color.FromArgb(0, 75, 69),
                BackColor = fill,
                AutoEllipsis = true
            };
            var details = new Label
            {
                Text = (schedule.Room ?? "Room not set") + " · " + (schedule.FacultyName ?? "Faculty not set"),
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(62, 73, 71),
                BackColor = fill,
                AutoEllipsis = true
            };
            tile.Controls.Add(details);
            tile.Controls.Add(code);
            AttachScheduleSelection(tile, schedule);
            return tile;
        }

        private void AttachScheduleSelection(Control control, Schedule schedule)
        {
            control.Cursor = Cursors.Hand;
            control.Click += (sender, args) => SelectSchedule(schedule);
            foreach (Control child in control.Controls) AttachScheduleSelection(child, schedule);
        }

        private static bool HasDay(Schedule schedule, string day)
        {
            string[] aliases;
            switch (day)
            {
                case "Mon": aliases = new[] { "MON", "MONDAY", "M" }; break;
                case "Tue": aliases = new[] { "TUE", "TUESDAY", "T" }; break;
                case "Wed": aliases = new[] { "WED", "WEDNESDAY", "W" }; break;
                case "Thu": aliases = new[] { "THU", "THURSDAY", "R" }; break;
                case "Fri": aliases = new[] { "FRI", "FRIDAY", "F" }; break;
                case "Sat": aliases = new[] { "SAT", "SATURDAY", "S" }; break;
                default: return false;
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

        private RoundedPanel CreateConflictCard(ConflictItem conflict)
        {
            var card = new RoundedPanel
            {
                BackColor = Color.FromArgb(255, 239, 238),
                BorderColor = Color.FromArgb(210, 56, 56),
                CornerRadius = 8,
                Padding = new Padding(12),
                Height = 142,
                Width = Math.Max(190, conflictList.ClientSize.Width - 20),
                Margin = new Padding(0, 0, 0, 12),
                Tag = conflict
            };

            var heading = new Label
            {
                Text = conflict.Type,
                Location = new Point(12, 9),
                Size = new Size(card.Width - 24, 34),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(177, 24, 24),
                BackColor = card.BackColor,
                AutoEllipsis = true
            };
            var details = new Label
            {
                Text = conflict.Description,
                Location = new Point(12, 44),
                Size = new Size(card.Width - 24, 48),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(135, 32, 32),
                BackColor = card.BackColor,
                AutoEllipsis = true
            };
            var review = new Button
            {
                Text = "Review " + conflict.First.SubjectCode,
                Location = new Point(12, 99),
                Size = new Size(142, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(190, 31, 31),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            review.FlatAppearance.BorderSize = 0;
            ApplyRoundedButton(review, 8);
            review.Click += (sender, args) => SelectSchedule(conflict.First);
            card.Controls.Add(heading);
            card.Controls.Add(details);
            card.Controls.Add(review);
            return card;
        }

        private void ConflictList_SizeChanged(object sender, EventArgs e)
        {
            LayoutConflictCards();
        }

        private void ConflictsCard_SizeChanged(object sender, EventArgs e)
        {
            int width = Math.Max(100, conflictsCard.ClientSize.Width - 36);
            conflictCount.SetBounds(Math.Max(18, conflictsCard.ClientSize.Width - 84), 16, 66, 24);
            conflictEmpty.SetBounds(18, 62, width, 62);
            conflictList.SetBounds(18, 58, width, Math.Max(0, conflictsCard.ClientSize.Height - 76));
            LayoutConflictCards();
        }

        private void ScheduleHost_SizeChanged(object sender, EventArgs e)
        {
            if (weeklyGrid == null) return;
            ResizeScheduleTiles(weeklyGrid);
        }

        private static void ResizeScheduleTiles(Control parent)
        {
            int tileCount = parent.Controls.Cast<Control>().Count(control => control.Tag is Schedule);
            foreach (Control child in parent.Controls)
            {
                RoundedPanel tile = child as RoundedPanel;
                if (tile != null && tile.Tag is Schedule)
                {
                    tile.Width = Math.Max(1, parent.ClientSize.Width - parent.Padding.Horizontal - 2);
                    tile.Height = Math.Max(1, Math.Min(66, (parent.ClientSize.Height - parent.Padding.Vertical) /
                        Math.Max(1, tileCount) - tile.Margin.Vertical));
                }
                ResizeScheduleTiles(child);
            }
        }

        private void LayoutConflictCards()
        {
            foreach (Control control in conflictList.Controls)
            {
                control.Width = Math.Max(190, conflictList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 8);
                foreach (Control child in control.Controls)
                {
                    if (child is Label)
                        child.Width = control.Width - 24;
                }
            }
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
                    tile.BorderColor = conflictingScheduleIds.Contains(schedule.ScheduleId)
                        ? Color.FromArgb(210, 56, 56)
                        : Color.FromArgb(239, 243, 242);
                HighlightScheduleTiles(child, selected);
            }
        }

        private void MasterList_SelectionChanged(object sender, EventArgs e)
        {
            if (masterList.CurrentRow == null) return;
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
            if (repository == null) return;
            List<User> faculty = new UserRepository(DbConnectionFactory.Default)
                .Search("", UserRole.Faculty, UserStatus.Active);
            if (faculty.Count == 0)
            {
                MessageBox.Show("Create an active faculty account before creating a class schedule.",
                    "Create Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var chooser = new FacultyChooserDialog(faculty))
            {
                if (chooser.ShowDialog(this) != DialogResult.OK) return;
                if (AdminScheduleManagementControl.AddClassForFaculty(chooser.SelectedFaculty, this))
                {
                    ReloadSchedules();
                    MessageBox.Show("The class schedule was created as a draft. Run the conflict check before publishing.",
                        "Create Schedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEditSchedule_Click(object sender, EventArgs e)
        {
            if (repository == null || selectedSchedule == null) return;
            using (var dialog = new ScheduleAssignmentDialog(selectedSchedule))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    repository.UpdateAssignment(selectedSchedule.ScheduleId, dialog.Days, dialog.StartTime, dialog.EndTime, dialog.Room);
                    string section = selectedSchedule.Section;
                    selectedSchedule = null;
                    ReloadSchedules(section);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("The schedule was not changed.\n\n" + ex.Message,
                        "Edit Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnDeleteSchedule_Click(object sender, EventArgs e)
        {
            if (repository == null || selectedSchedule == null) return;
            Schedule schedule = selectedSchedule;
            if (MessageBox.Show("Delete " + schedule.SubjectCode + " for " + schedule.Section + "? This cannot be undone.",
                "Delete Schedule", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                repository.Delete(schedule.ScheduleId);
                selectedSchedule = null;
                ReloadSchedules(schedule.Section);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to delete the schedule.\n\n" + ex.Message,
                    "Delete Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckConflicts_Click(object sender, EventArgs e)
        {
            if (repository == null) return;
            try
            {
                repository.RecheckConflicts();
                allSchedules = repository.GetAll();
                PopulateSections();
                RefreshPage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to run the conflict check.\n\n" + ex.Message,
                    "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPublish_Click(object sender, EventArgs e)
        {
            if (repository == null) return;
            SectionChoice choice = sectionPicker.SelectedItem as SectionChoice;
            if (choice == null) return;

            List<Schedule> sectionSchedules = allSchedules
                .Where(schedule => string.Equals(schedule.Section, choice.Section, StringComparison.OrdinalIgnoreCase))
                .ToList();
            List<ConflictItem> conflicts = LoadConflicts(sectionSchedules);
            if (conflicts.Count > 0)
            {
                MessageBox.Show("Resolve the detected conflicts for " + choice.Section + " before publishing.",
                    "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Publish " + sectionSchedules.Count + " schedule(s) for " + choice.Section + "?",
                "Publish Schedule", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                MessageBox.Show("Unable to publish the selected section.\n\n" + ex.Message,
                    "Publish Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ApplyRoundedButton(Button button, int radius)
        {
            EventHandler resize = null;
            resize = (sender, args) =>
            {
                if (button.Width < 2 || button.Height < 2) return;
                float diameter = Math.Min(radius * 2F, Math.Min(button.Width, button.Height));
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
            button.SizeChanged += resize;
            resize(button, EventArgs.Empty);
        }

        private sealed class FacultyChooserDialog : Form
        {
            private readonly ComboBox faculty = new ComboBox();
            public User SelectedFaculty { get { return faculty.SelectedItem as User; } }

            public FacultyChooserDialog(List<User> facultyMembers)
            {
                Text = "Create Schedule";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(410, 126);
                Controls.Add(new Label { Text = "Faculty member", Location = new Point(18, 20), AutoSize = true });
                faculty.DropDownStyle = ComboBoxStyle.DropDownList;
                faculty.DisplayMember = "FullName";
                faculty.DataSource = facultyMembers;
                faculty.Location = new Point(18, 44);
                faculty.Size = new Size(374, 28);
                Controls.Add(faculty);
                var next = new Button { Text = "Continue", DialogResult = DialogResult.OK, Location = new Point(208, 84), Size = new Size(88, 30) };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(304, 84), Size = new Size(88, 30) };
                Controls.Add(next);
                Controls.Add(cancel);
                AcceptButton = next;
                CancelButton = cancel;
            }
        }

        private sealed class ScheduleAssignmentDialog : Form
        {
            private readonly TextBox days = new TextBox();
            private readonly DateTimePicker start = CreateTimePicker();
            private readonly DateTimePicker end = CreateTimePicker();
            private readonly ComboBox room = new ComboBox();
            public string Days { get { return days.Text.Trim(); } }
            public TimeSpan StartTime { get { return start.Value.TimeOfDay; } }
            public TimeSpan EndTime { get { return end.Value.TimeOfDay; } }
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
                Text = "Edit Schedule Assignment";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(420, 250);
                Controls.Add(new Label { Text = schedule.SubjectCode + " · " + schedule.Section, Location = new Point(18, 15), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
                AddRow("Days (Mon,Wed)", days, 50);
                AddRow("Start time", start, 86);
                AddRow("End time", end, 122);
                room.DropDownStyle = ComboBoxStyle.DropDownList;
                room.DisplayMember = "DisplayName";
                room.DataSource = new RoomRepository(DbConnectionFactory.Default).GetAll().Where(item => item.IsActive).ToList();
                AddRow("Room", room, 158);
                days.Text = schedule.Days;
                start.Value = DateTime.Today.Add(schedule.StartTime);
                end.Value = DateTime.Today.Add(schedule.EndTime);
                RoomRecord selectedRoom = ((List<RoomRecord>)room.DataSource).FirstOrDefault(item => string.Equals(item.Name, schedule.Room, StringComparison.OrdinalIgnoreCase));
                room.SelectedItem = selectedRoom;
                var save = new Button { Text = "Save Changes", Location = new Point(212, 206), Size = new Size(96, 30) };
                save.Click += Save_Click;
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(316, 206), Size = new Size(88, 30) };
                Controls.Add(save);
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }

            private static DateTimePicker CreateTimePicker()
            {
                return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true };
            }

            private void AddRow(string caption, Control control, int y)
            {
                Controls.Add(new Label { Text = caption, Location = new Point(18, y + 5), AutoSize = true });
                control.Location = new Point(150, y);
                control.Size = new Size(254, 26);
                Controls.Add(control);
            }

            private void Save_Click(object sender, EventArgs e)
            {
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
            public string Subject { get { return Schedule.SubjectCode; } }
            public string ClassSection { get { return Schedule.Section; } }
            public string Faculty { get { return Schedule.FacultyName; } }
            public string Days { get { return Schedule.Days; } }
            public string Time { get { return Schedule.TimeText; } }
            public string Room { get { return Schedule.RoomText; } }
            public string Status { get { return Schedule.StatusText; } }
            public ScheduleRow(Schedule schedule) { Schedule = schedule; }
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
                Description = second == null
                    ? first.SubjectCode + " · " + first.Section + " · " + first.Days + " " + first.TimeText
                    : first.SubjectCode + " / " + second.SubjectCode + " overlap on " +
                      first.Days + " at " + first.TimeText + " (" + first.Section + ").";
            }
        }

        private struct TimeRange : IEquatable<TimeRange>
        {
            public TimeSpan Start { get; private set; }
            public TimeSpan End { get; private set; }
            public TimeRange(TimeSpan start, TimeSpan end) { Start = start; End = end; }
            public bool Equals(TimeRange other) { return Start == other.Start && End == other.End; }
            public override bool Equals(object obj) { return obj is TimeRange && Equals((TimeRange)obj); }
            public override int GetHashCode() { return Start.GetHashCode() * 397 ^ End.GetHashCode(); }
        }
    }
}
