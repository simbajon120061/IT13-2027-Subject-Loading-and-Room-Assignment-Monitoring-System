using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarSubjectLoadingControl : UserControl
    {
        private readonly UserRepository userRepository = new UserRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
        private readonly FacultyLoadRepository loadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
        private List<FacultyLoadRow> facultyRows = new List<FacultyLoadRow>();
        private List<Department> departments = new List<Department>();
        private bool loading;
        public RegistrarSubjectLoadingControl()
        {
            InitializeComponent();
            ConfigureControls();
            txtSearch.TextChanged += (sender, e) => BindRows();
            cboDepartmentFilter.SelectedIndexChanged += (sender, e) => BindRows();
            cboStatusFilter.SelectedIndexChanged += (sender, e) => BindRows();
            btnClear.Click += (sender, e) => ClearFilters();
            btnAssignSubject.Click += (sender, e) => AssignLoad();
            btnSetMaxLoad.Click += (sender, e) => SetMaxLoad();
            cboSubject.SelectedIndexChanged += (sender, e) => UpdateLoadPreview();
            Load += (sender, e) => LoadData();
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
            dgvFacultyLoad.SelectionChanged += (sender, e) => SyncFaculty();
        }

        private void LoadData()
        {
            try
            {
                loading = true;
                departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
                cboDepartmentFilter.Items.Clear();
                cboDepartmentFilter.Items.Add("All departments");
                foreach (Department department in departments)
                    cboDepartmentFilter.Items.Add(department.Name);
                cboDepartmentFilter.SelectedIndex = 0;
                cboStatusFilter.Items.Clear();
                cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Available", "Full Load", "Overload", "Conflict", "No classes" });
                cboStatusFilter.SelectedIndex = 0;
                List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
                cboFaculty.DisplayMember = "FullName";
                cboFaculty.DataSource = faculty.Where(user => user.Status == UserStatus.Active).ToList();
                cboSubject.DisplayMember = "SubjectText";
                cboSubject.Format += (sender, e) =>
                {
                    Schedule schedule = e.ListItem as Schedule;
                    if (schedule != null)
                        e.Value = schedule.SubjectCode + " - " + schedule.Section + " | " + schedule.Days + " " + schedule.TimeText;
                };
                loading = false;
                RefreshRows();
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Unable to load faculty loading data.\n\n" + ex.Message, "Subject Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshRows()
        {
            List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
            List<Schedule> schedules = scheduleRepository.GetAll();
            availableSchedules = schedules;
            availableOfferings = new SubjectOfferingRepository(DbConnectionFactory.Default).GetAll();
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            Dictionary<int, int> units = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            subjectUnits = units;
            var settings = new SystemSettingsStore(DbConnectionFactory.Default);
            int defaultMax;
            if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMax))
                defaultMax = 24;
            facultyRows = faculty.Where(user => user.Status == UserStatus.Active).Select(user =>
            {
                List<Schedule> assigned = schedules.Where(schedule => schedule.FacultyId == user.UserId).ToList();
                int currentUnits = assigned.GroupBy(item => item.LoadKey).Sum(group => units.ContainsKey(group.First().SubjectId) ? units[group.First().SubjectId] : 0);
                int max = loadRepository.GetMaxUnits(user.UserId, defaultMax);
                return new FacultyLoadRow(user, assigned, currentUnits, max, units);
            }).OrderBy(row => row.Faculty).ToList();
            BindRows();
        }

        private void BindRows()
        {
            if (loading)
                return;
            string search = txtSearch.Text.Trim();
            string department = Convert.ToString(cboDepartmentFilter.SelectedItem);
            string status = Convert.ToString(cboStatusFilter.SelectedItem);
            var filtered = facultyRows.Where(row => (string.IsNullOrEmpty(search) || row.Faculty.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || row.ClassDetails.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) && (department == "All departments" || row.Department == department) && (status == "All statuses" || row.Status == status)).ToList();
            dgvFacultyLoad.DataSource = null;
            dgvFacultyLoad.DataSource = filtered;
            lblFacultyCount.Text = facultyRows.Count(row => row.Units > 0) + " / " + facultyRows.Count + " loaded";
            lblFormTitle.Text = "Assign Subject Load";
            SyncFaculty();
        }

        private void AssignLoad()
        {
            User faculty = cboFaculty.SelectedItem as User;
            if (faculty == null)
            {
                MessageBox.Show("Select an active faculty member first.", "Subject Loading");
                return;
            }

            try
            {
                Schedule offering = cboSubject.SelectedItem as Schedule;
                if (offering == null)
                {
                    MessageBox.Show("No compatible unassigned offering is selected. Create a scheduled offering first.", "Faculty Loading");
                    return;
                }

                scheduleRepository.AssignFaculty(offering.ScheduleId, faculty.UserId);
                RefreshRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign the class.\n\n" + ex.Message, "Subject Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetMaxLoad()
        {
            FacultyLoadRow row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            if (row == null)
            {
                MessageBox.Show("Select a faculty member first.", "Subject Loading");
                return;
            }

            try
            {
                NumericUpDown units;
                using (var dialog = CreateMaximumLoadEditor(row.Faculty, row.MaxUnits, out units))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                        return;
                    loadRepository.SetMaxUnits(row.User.UserId, (int)units.Value);
                }

                RefreshRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update the faculty load limit.\n\n" + ex.Message, "Subject Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFilters()
        {
            loading = true;
            txtSearch.Clear();
            cboDepartmentFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndex = 0;
            loading = false;
            BindRows();
        }

        private void SyncFaculty()
        {
            var row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            var list = cboFaculty.DataSource as List<User>;
            if (row == null || list == null)
                return;
            User match = list.FirstOrDefault(u => u.UserId == row.User.UserId);
            if (match != null && cboFaculty.SelectedItem != match)
                cboFaculty.SelectedItem = match;
            lblFormSubtitle.Text = row.Faculty + " · " + row.Units + " / " + row.MaxUnits + " units assigned";
            lblRemaining.Text = "+" + Math.Max(0, row.MaxUnits - row.Units) + "u Left";
            lblAssignedTitle.Text = "Current Assigned Subjects (" + row.Units + " units)";
            lblAssignedCourses.Text = string.IsNullOrWhiteSpace(row.AssignedCourseLines) ? "No subjects assigned yet." : row.AssignedCourseLines;
            cboSubject.DataSource = new FacultyLoadingService().AvailableOfferings(row.User.UserId, availableSchedules, availableOfferings).ToList();
            UpdateLoadPreview();
        }

        private void UpdateLoadPreview()
        {
            var row = dgvFacultyLoad.CurrentRow == null ? null : dgvFacultyLoad.CurrentRow.DataBoundItem as FacultyLoadRow;
            Schedule offering = cboSubject.SelectedItem as Schedule;
            btnAssignSubject.Enabled = row != null && offering != null;
            if (row == null || offering == null)
            {
                lblLoadResult.Text = "No unassigned offerings fit this faculty member's schedule. Create or adjust an offering first.";
                return;
            }

            int next = row.Units + (subjectUnits.ContainsKey(offering.SubjectId) ? subjectUnits[offering.SubjectId] : 0);
            bool withinLimit = next <= row.MaxUnits;
            lblLoadResult.BackColor = withinLimit ? Color.FromArgb(220, 250, 231) : Color.FromArgb(255, 242, 193);
            lblLoadResult.ForeColor = withinLimit ? Color.FromArgb(22, 100, 55) : Color.FromArgb(133, 70, 0);
            lblLoadResult.Text = withinLimit ? "Within " + row.MaxUnits + "-unit limit (New total: " + next + " / " + row.MaxUnits + " units). Schedule conflicts checked before saving." : "New total: " + next + " units exceeds the " + row.MaxUnits + "-unit limit. Overload approval may be required.";
        }

        private sealed class FacultyLoadRow
        {
            public User User { get; private set; }

            public string Faculty
            {
                get
                {
                    return User.FullName;
                }
            }

            public string Department
            {
                get
                {
                    return string.IsNullOrWhiteSpace(User.DepartmentName) ? "Unassigned" : User.DepartmentName;
                }
            }

            public string ClassDetails { get; private set; }
            public string AssignedCourseLines { get; private set; }
            public int AssignedSubjectCount { get; private set; }

            public string AssignedSubjectCountText
            {
                get
                {
                    return AssignedSubjectCount + (AssignedSubjectCount == 1 ? " subject" : " subjects");
                }
            }

            public string WeeklyHoursText { get; private set; }
            public int Units { get; private set; }
            public int MaxUnits { get; private set; }

            public string UnitsText
            {
                get
                {
                    return Units + " / " + MaxUnits + " u";
                }
            }

            public string Status { get; private set; }

            public FacultyLoadRow(User user, List<Schedule> schedules, int units, int maxUnits, Dictionary<int, int> unitsBySubject)
            {
                User = user;
                Units = units;
                MaxUnits = maxUnits;
                ClassDetails = schedules.Count == 0 ? "No assigned classes" : string.Join("; ", schedules.Select(schedule => schedule.SubjectCode + "/" + schedule.Section + " " + schedule.Days + " " + schedule.TimeText + " " + schedule.Room));
                AssignedSubjectCount = schedules.Select(schedule => schedule.SubjectId).Distinct().Count();
                AssignedCourseLines = string.Join(Environment.NewLine, schedules.Select(schedule => schedule.SubjectCode + " - " + schedule.Section + "\n" + schedule.Days + " " + schedule.TimeText));
                double weeklyHours = schedules.Sum(schedule => (schedule.EndTime - schedule.StartTime).TotalHours * Math.Max(1, schedule.DayTokens().Count()));
                WeeklyHoursText = weeklyHours.ToString("0") + " hrs";
                Status = schedules.Any(schedule => schedule.StatusText == "Conflict") ? "Conflict" : schedules.Count == 0 ? "No classes" : units > maxUnits ? "Overload" : units == maxUnits ? "Full Load" : "Available";
            }
        }

        private List<Schedule> availableSchedules = new List<Schedule>();
        private List<SubjectOffering> availableOfferings = new List<SubjectOffering>();
        private Dictionary<int, int> subjectUnits = new Dictionary<int, int>();
    }
}
