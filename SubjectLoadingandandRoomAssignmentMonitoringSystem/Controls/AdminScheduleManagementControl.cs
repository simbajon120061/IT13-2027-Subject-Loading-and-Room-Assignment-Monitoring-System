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
        private readonly ScheduleRepository repository =
            new ScheduleRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository =
            new SubjectRepository(DbConnectionFactory.Default);
        private readonly UserRepository userRepository =
            new UserRepository(DbConnectionFactory.Default);
        private List<Schedule> schedules = new List<Schedule>();
        private List<Subject> subjects = new List<Subject>();
        private List<User> faculty = new List<User>();
        private bool loading;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated) SendMessage(box.Handle, 0x1501, 1, text);
            else box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private void StyleGrid()
        {
            DataGridView g = dataGridView1;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Color.FromArgb(229, 231, 235);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            g.RowTemplate.Height = 44;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);

            // Color the Status text: green = Published, red = Conflict, gray = Draft
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index || e.Value == null) return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Published" ? Color.FromArgb(22, 163, 74)
                        : status == "Conflict" ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
        }

        private void StyleButtons()
        {
            foreach (Button b in new[] { btnAddClass, btnPublish, btnRerunCheck, btnResolve })
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }
            // Remove: red text, white background, red border
            btnResolve.BackColor = Color.White;
            btnResolve.ForeColor = Color.Firebrick;
            btnResolve.FlatStyle = FlatStyle.Flat;
            btnResolve.FlatAppearance.BorderSize = 1;
            btnResolve.FlatAppearance.BorderColor = Color.IndianRed;
            btnResolve.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);

            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(107, 114, 128);
            lblFormTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFormId.Font = new Font("Segoe UI", 9.5F);
            lblFormId.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void LayoutPage()
        {
            const int margin = 24;

            // "0 classes" in the top-right corner
            Control header = lblCount.Parent;
            if (header != null)
            {
                lblCount.AutoSize = false;
                lblCount.TextAlign = ContentAlignment.MiddleRight;
                lblCount.Size = new Size(160, 24);
                lblCount.Location = new Point(header.ClientSize.Width - margin - lblCount.Width, 30);
                lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                lblCount.BringToFront();
            }

            // Add Class and Publish in the right corner of the toolbar
            Control bar = btnAddClass.Parent;
            if (bar != null)
            {
                int top = (bar.ClientSize.Height - btnAddClass.Height) / 2;
                btnPublish.Location = new Point(bar.ClientSize.Width - 14 - btnPublish.Width, top);
                btnAddClass.Location = new Point(btnPublish.Left - 8 - btnAddClass.Width, top);
                btnPublish.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnAddClass.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // Conflict panel: title, text, then the two buttons side by side
            Control panel = lblFormTitle.Parent;
            if (panel != null)
            {
                const int x = 20;
                lblFormTitle.AutoSize = true;
                lblFormTitle.Location = new Point(x, 16);
                lblFormId.AutoSize = false;
                lblFormId.SetBounds(x, lblFormTitle.Bottom + 6, Math.Max(150, panel.ClientSize.Width - x * 2), 40);
                int y = lblFormId.Bottom + 16;
                btnResolve.Location = new Point(x, y);
                btnRerunCheck.Location = new Point(btnResolve.Right + 8, y);
            }
        }

        public AdminScheduleManagementControl()
        {
            InitializeComponent();
            ConfigureControls();
            WireEvents();
            Load += AdminScheduleManagementControl_Load;
        }

        private void ConfigureControls()
        {
            cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Draft", "Conflict", "Published" });
            cboStatusFilter.SelectedIndex = 0;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colCode.DataPropertyName = "SubjectCode";
            colSubject.DataPropertyName = "SubjectTitle";
            colSection.DataPropertyName = "Section";
            colFaculty.DataPropertyName = "FacultyName";
            colDays.DataPropertyName = "Days";
            colTime.DataPropertyName = "TimeText";
            colRoom.DataPropertyName = "Room";
            colStatus.DataPropertyName = "StatusText";
            btnResolve.Text = "Remove Selected";

            StyleGrid();
            StyleButtons();
            SetHint(txtSearch, "Search code, subject or section...");
            SizeChanged += (s, e) => LayoutPage();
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
                MessageBox.Show("Unable to load schedules.\n\n" + ex.Message,
                    "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadScheduleChoices()
        {
            subjects = subjectRepository.Search("", "", "", "Active")
                .Where(subject => subject.ActiveThisTerm)
                .ToList();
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
            if (string.IsNullOrEmpty(value)) return null;
            int id;
            return int.TryParse(value.Split('|')[0], out id) ? (int?)id : null;
        }

        private static string SelectedFilter(ComboBox combo, string allText)
        {
            string value = Convert.ToString(combo.SelectedItem);
            if (string.IsNullOrEmpty(value) || value == allText) return "";
            return value;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (loading || !IsHandleCreated) return;
            try { LoadSchedules(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnAddClass_Click(object sender, EventArgs e)
        {
            try
            {
                LoadScheduleChoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to refresh available subjects.\n\n" + ex.Message,
                    "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (subjects.Count == 0)
            {
                MessageBox.Show("There are no active subjects for the current term. Activate a subject in Subjects first.",
                    "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dialog = new ScheduleDialog(subjects, faculty))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    if (!IsFacultyLoadAllowed(dialog.Schedule, FindForm())) return;
                    repository.Add(dialog.Schedule);
                    ReloadAfterChange();
                    MessageBox.Show("Class added successfully. Conflict status was checked automatically.",
                        "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Schedules", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            Schedule selected = SelectedSchedule();
            if (selected == null) { MessageBox.Show("Select a class first.", "Schedules"); return; }
            if (repository.FindConflicts(selected, selected.ScheduleId).Count > 0)
            {
                MessageBox.Show("This class has a conflict and cannot be published. Resolve it first.", "Schedules",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show(count + (count == 1 ? " conflict found." : " conflicts found."),
                    "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Conflict Check", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnResolve_Click(object sender, EventArgs e)
        {
            Schedule selected = SelectedSchedule();
            if (selected == null) { MessageBox.Show("Select a class first.", "Schedules"); return; }
            if (MessageBox.Show("Remove the selected class to resolve this conflict?", "Resolve Conflict",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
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
            lblFormId.Text = conflicts + (conflicts == 1 ? " conflict" : " conflicts") +
                " for " + selected.SubjectCode + " / " + selected.Section;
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
            if (selectedFaculty == null) throw new ArgumentNullException("selectedFaculty");
            var scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
            List<Subject> activeSubjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "Active");
            if (activeSubjects.Count == 0)
            {
                MessageBox.Show("Add an active subject before assigning a faculty load.", "Faculty Loading",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (var dialog = new ScheduleDialog(activeSubjects, new List<User> { selectedFaculty }, selectedFaculty, preselectedSubject))
            {
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
                if (!IsFacultyLoadAllowed(dialog.Schedule, owner)) return false;
                scheduleRepository.Add(dialog.Schedule);
                return true;
            }
        }

        private static bool IsFacultyLoadAllowed(Schedule candidate, IWin32Window owner)
        {
            var scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
            List<Subject> subjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "");
            Dictionary<int, int> unitsBySubject = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            if (!unitsBySubject.ContainsKey(candidate.SubjectId))
                throw new InvalidOperationException("The selected subject is no longer available.");
            int currentUnits = scheduleRepository.GetAll()
                .Where(schedule => schedule.FacultyId == candidate.FacultyId)
                .Sum(schedule => unitsBySubject.ContainsKey(schedule.SubjectId) ? unitsBySubject[schedule.SubjectId] : 0);
            int addedUnits = unitsBySubject[candidate.SubjectId];
            var settings = new SystemSettingsStore(DbConnectionFactory.Default);
            int defaultMax;
            if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMax)) defaultMax = 24;
            int maxUnits = new FacultyLoadRepository(DbConnectionFactory.Default).GetMaxUnits(candidate.FacultyId, defaultMax);
            int overloadCap;
            if (!int.TryParse(settings.Get("OverloadCapUnits", "6"), out overloadCap)) overloadCap = 6;
            int proposedUnits = currentUnits + addedUnits;
            if (proposedUnits > maxUnits + overloadCap)
            {
                MessageBox.Show("This assignment would exceed the faculty member's maximum load and overload cap (" +
                    maxUnits + " + " + overloadCap + " units).", "Faculty Loading",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (proposedUnits > maxUnits && settings.Get("OverloadApproval", "Required") == "Required")
            {
                FacultyLoadRepository loadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
                if (!loadRepository.IsOverloadApproved(candidate.FacultyId) &&
                    MessageBox.Show("This assignment brings the load to " + proposedUnits + " units, above the " + maxUnits +
                        " unit limit. Approve this faculty member for overload?", "Approve Overload",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return false;
                loadRepository.SetOverloadApproval(candidate.FacultyId, true);
            }
            return true;
        }

        private sealed class ScheduleDialog : Form
        {
            private readonly ComboBox subject = new ComboBox();
            private readonly ComboBox faculty = new ComboBox();
            private readonly TextBox section = new TextBox();
            private readonly TextBox days = new TextBox();
            private readonly NumericUpDown enrollment = new NumericUpDown();
            private readonly ComboBox room = new ComboBox();
            private readonly DateTimePicker start = CreateTimePicker();
            private readonly DateTimePicker end = CreateTimePicker();
            public Schedule Schedule { get; private set; }

            public ScheduleDialog(List<Subject> subjects, List<User> facultyList, User preselectedFaculty = null, Subject preselectedSubject = null)
            {
                Text = "Add Class";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(420, 400);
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
                room.DataSource = new RoomRepository(DbConnectionFactory.Default).GetAll()
                    .Where(availableRoom => availableRoom.IsActive).ToList();
                AddRow("Subject", subject, 12);
                AddRow("Faculty", faculty, 48);
                AddRow("Section", section, 84);
                AddRow("Days (Mon,Wed)", days, 120);
                AddRow("Start time", start, 156);
                AddRow("End time", end, 192);
                AddRow("Room", room, 228);
                enrollment.Minimum = 0;
                enrollment.Maximum = 10000;
                AddRow("Expected enrollment", enrollment, 264);
                var save = new Button { Text = "Add Class", DialogResult = DialogResult.None, Location = new Point(214, 320), Size = new Size( ninety(), 36), BackColor = Color.RoyalBlue, ForeColor = Color.White };
                save.Click += Save_Click;
                Controls.Add(save);
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(315, 320), Size = new Size(90, 36) };
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }

            private static int ninety() { return 90; }

            private static DateTimePicker CreateTimePicker()
            {
                return new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "HH:mm", ShowUpDown = true };
            }

            private void AddRow(string labelText, Control control, int y)
            {
                Controls.Add(new Label { Text = labelText, Location = new Point(18, y + 5), AutoSize = true });
                control.Location = new Point(150, y);
                control.Size = new Size(250, 26);
                Controls.Add(control);
            }

            private static string ValidateScheduleSettings(Schedule candidate)
            {
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                TimeSpan dayStart;
                TimeSpan dayEnd;
                if (!TimeSpan.TryParse(settings.Get("DayStart", "08:00"), out dayStart)) dayStart = TimeSpan.FromHours(8);
                if (!TimeSpan.TryParse(settings.Get("DayEnd", "17:00"), out dayEnd)) dayEnd = TimeSpan.FromHours(17);
                if (candidate.StartTime < dayStart || candidate.EndTime > dayEnd)
                    return "Class times must be within the configured day (" + dayStart.ToString(@"hh\:mm") + "-" + dayEnd.ToString(@"hh\:mm") + ").";
                int slotLength;
                if (!int.TryParse(settings.Get("SlotLength", "60"), out slotLength) || slotLength <= 0) slotLength = 60;
                if ((candidate.EndTime - candidate.StartTime).TotalMinutes % slotLength != 0)
                    return "Class duration must be a multiple of the configured " + slotLength + " minute slot length.";
                string classDays = settings.Get("ClassDays", "Mon-Fri");
                var allowedDays = classDays == "Mon-Sun" ? new[] { "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" } :
                    classDays == "Mon-Sat" ? new[] { "MON", "TUE", "WED", "THU", "FRI", "SAT" } :
                    new[] { "MON", "TUE", "WED", "THU", "FRI" };
                string[] tokens = candidate.DayTokens().ToArray();
                if (tokens.Length == 0 || tokens.Any(day => !allowedDays.Contains(day)))
                    return "Enter valid class days within the configured " + classDays + " schedule.";
                return null;
            }

            private void Save_Click(object sender, EventArgs e)
            {
                if (subject.SelectedItem == null || faculty.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(section.Text) || string.IsNullOrWhiteSpace(days.Text) ||
                    string.IsNullOrWhiteSpace(room.Text))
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
                    Section = section.Text.Trim(),
                    Days = days.Text.Trim(),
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
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        }
}
