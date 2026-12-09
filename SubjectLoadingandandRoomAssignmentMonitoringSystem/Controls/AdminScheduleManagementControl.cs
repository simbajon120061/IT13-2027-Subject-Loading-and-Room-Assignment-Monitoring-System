using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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
                subjects = subjectRepository.Search("", "", "", "Active");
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
            using (var dialog = new ScheduleDialog(subjects, faculty))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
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

        private sealed class ScheduleDialog : Form
        {
            private readonly ComboBox subject = new ComboBox();
            private readonly ComboBox faculty = new ComboBox();
            private readonly TextBox section = new TextBox();
            private readonly TextBox days = new TextBox();
            private readonly TextBox room = new TextBox();
            private readonly DateTimePicker start = CreateTimePicker();
            private readonly DateTimePicker end = CreateTimePicker();
            public Schedule Schedule { get; private set; }

            public ScheduleDialog(List<Subject> subjects, List<User> facultyList)
            {
                Text = "Add Class";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(420, 355);
                subject.DataSource = subjects;
                subject.DisplayMember = "Code";
                faculty.DataSource = facultyList;
                faculty.DisplayMember = "FullName";
                AddRow("Subject", subject, 12);
                AddRow("Faculty", faculty, 48);
                AddRow("Section", section, 84);
                AddRow("Days (Mon,Wed)", days, 120);
                AddRow("Start time", start, 156);
                AddRow("End time", end, 192);
                AddRow("Room", room, 228);
                var save = new Button { Text = "Add Class", DialogResult = DialogResult.None, Location = new Point(214, 280), Size = new Size( ninety(), 36), BackColor = Color.RoyalBlue, ForeColor = Color.White };
                save.Click += Save_Click;
                Controls.Add(save);
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(315, 280), Size = new Size(90, 36) };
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
                var selectedSubject = (Subject)subject.SelectedItem;
                var selectedFaculty = (User)faculty.SelectedItem;
                Schedule = new Schedule
                {
                    SubjectId = selectedSubject.SubjectId,
                    FacultyId = selectedFaculty.UserId,
                    Section = section.Text.Trim(),
                    Days = days.Text.Trim(),
                    StartTime = start.Value.TimeOfDay,
                    EndTime = end.Value.TimeOfDay,
                    Room = room.Text.Trim()
                };
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        }
}
