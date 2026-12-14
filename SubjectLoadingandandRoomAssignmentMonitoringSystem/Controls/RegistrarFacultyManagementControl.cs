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
    public partial class RegistrarFacultyManagementControl : UserControl
    {
        private const string SearchHint = "Search faculty name or ID...";
        private readonly Action<string> navigateToPage;
        private readonly List<FacultyManagementRow> allRows = new List<FacultyManagementRow>();
        private List<FacultyManagementRow> visibleRows = new List<FacultyManagementRow>();
        private bool loading;
        public RegistrarFacultyManagementControl() : this(null)
        {
        }

        public RegistrarFacultyManagementControl(Action<string> navigateToPage)
        {
            this.navigateToPage = navigateToPage;
            InitializeComponent();
            InitializeFacultyGridAppearance();
            grid.SelectionChanged += (sender, args) => ShowSelectedFaculty(GetSelectedRow());
            search.Enter += Search_Enter;
            search.Leave += Search_Leave;
            search.TextChanged += (sender, args) => ApplyFilters();
            filter.SelectedIndexChanged += (sender, args) => ApplyFilters();
            actionButton.Click += (sender, args) =>
            {
                if (GetSelectedRow() != null && this.navigateToPage != null)
                    this.navigateToPage("Faculty Loading");
            };
            InitializeFacultyLayoutEvents();
            Load += (sender, args) => LoadFaculty();
            InitializeFacultySearchAppearance();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();
        }

        private void LoadFaculty()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || IsDisposed)
                return;
            try
            {
                loading = true;
                DbConnectionFactory factory = DbConnectionFactory.Default;
                List<User> faculty = new UserRepository(factory).Search("", UserRole.Faculty, null).Where(user => user.Status == UserStatus.Active).ToList();
                List<Schedule> schedules = new ScheduleRepository(factory).GetAll();
                Dictionary<int, Subject> subjects = new SubjectRepository(factory).Search("", "", "", "").GroupBy(item => item.SubjectId).ToDictionary(group => group.Key, group => group.First());
                Dictionary<int, int> savedLimits = new FacultyLoadRepository(factory).GetAllMaxUnits();
                var settings = new SystemSettingsStore(factory);
                int fullTimeLimit = ReadPositiveSetting(settings.Get("FullTimeMaxUnits", "24"), 24);
                int partTimeLimit = ReadPositiveSetting(settings.Get("PartTimeMaxUnits", "18"), 18);
                double employmentThreshold = (fullTimeLimit + partTimeLimit) / 2.0;
                allRows.Clear();
                foreach (User user in faculty)
                {
                    List<Schedule> assigned = schedules.Where(item => item.FacultyId == user.UserId).ToList();
                    int units = assigned.GroupBy(item => item.LoadKey).Select(group => group.First()).Sum(item =>
                    {
                        Subject subject;
                        return subjects.TryGetValue(item.SubjectId, out subject) ? subject.Units : 0;
                    });
                    int limit;
                    if (!savedLimits.TryGetValue(user.UserId, out limit))
                        limit = fullTimeLimit;
                    double weeklyHours = assigned.Sum(item => Math.Max(0, (item.EndTime - item.StartTime).TotalHours) * Math.Max(1, item.DayTokens().Count()));
                    bool fullTime = limit >= employmentThreshold;
                    allRows.Add(new FacultyManagementRow { User = user, Name = string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName, FacultyCode = "FAC-" + user.UserId.ToString("0000"), Department = string.IsNullOrWhiteSpace(user.DepartmentName) ? "Unassigned" : user.DepartmentName, Type = fullTime ? "Full-Time" : "Part-Time", CurrentUnits = units, MaxUnits = limit, WeeklyHours = weeklyHours, ScheduleSummary = BuildScheduleSummary(assigned), SubjectSummary = BuildSubjectSummary(assigned, subjects), Availability = units > limit ? "Over Limit" : units == limit ? "At Limit" : "Open (+" + (limit - units) + "u)" });
                }

                PopulateDepartmentFilter();
                loading = false;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                loading = false;
                allRows.Clear();
                visibleRows.Clear();
                grid.DataSource = null;
                count.Text = "0 active faculty";
                ShowSelectedFaculty(null);
                MessageBox.Show(this, "Faculty management could not be loaded.\n\n" + ex.Message, "Faculty Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int ReadPositiveSetting(string value, int fallback)
        {
            int result;
            return int.TryParse(value, out result) && result > 0 ? result : fallback;
        }

        private static string BuildScheduleSummary(List<Schedule> assigned)
        {
            if (assigned.Count == 0)
                return "No classes scheduled";
            Schedule first = assigned[0];
            string summary = FormatDays(first.DayTokens()) + " · " + FormatTimeRange(first.StartTime, first.EndTime);
            return assigned.Count > 1 ? summary + " +" + (assigned.Count - 1) + " more" : summary;
        }

        private static string BuildSubjectSummary(List<Schedule> assigned, Dictionary<int, Subject> subjects)
        {
            List<string> titles = assigned.Select(item =>
            {
                Subject subject;
                return subjects.TryGetValue(item.SubjectId, out subject) ? (string.IsNullOrWhiteSpace(subject.Code) ? subject.Title : subject.Code) : item.SubjectCode;
            }).Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase).Take(3).ToList();
            return titles.Count == 0 ? "No subjects assigned" : string.Join(", ", titles);
        }

        private static string FormatDays(IEnumerable<string> days)
        {
            var shortDays = days.Select(day => day.Length > 3 ? day.Substring(0, 3) : day).ToList();
            return shortDays.Count == 0 ? "Days not set" : string.Join("/", shortDays);
        }

        private static string FormatTimeRange(TimeSpan start, TimeSpan end)
        {
            DateTime startTime = DateTime.Today.Add(start);
            DateTime endTime = DateTime.Today.Add(end);
            return startTime.ToString("tt") == endTime.ToString("tt") ? startTime.ToString("hh:mm") + "–" + endTime.ToString("hh:mm tt") : startTime.ToString("hh:mm tt") + "–" + endTime.ToString("hh:mm tt");
        }

        private void PopulateDepartmentFilter()
        {
            string selected = Convert.ToString(filter.SelectedItem);
            List<string> departments = allRows.Select(item => item.Department).Where(value => !string.IsNullOrWhiteSpace(value) && value != "Unassigned").Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList();
            filter.BeginUpdate();
            filter.Items.Clear();
            filter.Items.Add("All Departments");
            foreach (string department in departments)
                filter.Items.Add(department);
            int index = filter.Items.IndexOf(selected);
            filter.SelectedIndex = index >= 0 ? index : 0;
            filter.EndUpdate();
        }

        private void ApplyFilters()
        {
            if (loading || grid == null)
                return;
            string keyword = string.Equals(search.Text, SearchHint, StringComparison.Ordinal) ? "" : (search.Text ?? "").Trim();
            string department = Convert.ToString(filter.SelectedItem);
            int selectedId = GetSelectedRow() == null || GetSelectedRow().User == null ? -1 : GetSelectedRow().User.UserId;
            visibleRows = allRows.Where(item => (string.IsNullOrWhiteSpace(keyword) || item.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || item.FacultyCode.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) && (string.IsNullOrWhiteSpace(department) || department == "All Departments" || item.Department.Equals(department, StringComparison.OrdinalIgnoreCase))).ToList();
            grid.DataSource = null;
            grid.DataSource = visibleRows;
            count.Text = visibleRows.Count + " active faculty";
            grid.ClearSelection();
            grid.CurrentCell = null;
            FacultyManagementRow selected = visibleRows.FirstOrDefault(item => item.User != null && item.User.UserId == selectedId) ?? visibleRows.FirstOrDefault();
            if (selected != null)
            {
                int rowIndex = visibleRows.IndexOf(selected);
                grid.Rows[rowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[rowIndex].Cells[0];
                ShowSelectedFaculty(selected);
            }
            else
                ShowSelectedFaculty(null);
        }

        private FacultyManagementRow GetSelectedRow()
        {
            return grid == null || grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as FacultyManagementRow;
        }

        private void ShowSelectedFaculty(FacultyManagementRow row)
        {
            actionButton.Enabled = row != null;
            if (row == null)
            {
                avatarText.Text = "—";
                detailTitle.Text = "No faculty selected";
                detailSubtitle.Text = "Select a faculty member to view their summary";
                loadLabel.Text = "Current Teaching Load";
                loadValue.Text = "—";
                availabilityTitle.Text = "Teaching Schedule & Assigned Subjects";
                availabilityBody.Text = "Select a faculty member to view details.";
                loadProgress.Width = 0;
                return;
            }

            avatarText.Text = Initials(row.Name);
            detailTitle.Text = row.Name;
            detailSubtitle.Text = row.Department + " · " + row.Type;
            loadLabel.Text = "Current Teaching Load";
            loadValue.Text = row.CurrentUnits + " / " + row.MaxUnits + " Units (" + row.WeeklyHours.ToString("0.#") + " hrs)";
            availabilityTitle.Text = "Teaching Schedule & Assigned Subjects";
            availabilityBody.Text = "Classes: " + row.ScheduleSummary + Environment.NewLine + "Subjects: " + row.SubjectSummary;
            int trackWidth = loadTrack.ClientSize.Width;
            double progress = row.MaxUnits <= 0 ? 0 : Math.Min(1.0, (double)row.CurrentUnits / row.MaxUnits);
            loadProgress.Width = (int)Math.Round(trackWidth * progress);
            loadProgress.BackColor = row.CurrentUnits >= row.MaxUnits ? Color.FromArgb(154, 83, 0) : Color.FromArgb(0, 105, 96);
        }

        private static string Initials(string name)
        {
            string[] parts = (name ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return "F";
            return parts.Length == 1 ? parts[0].Substring(0, 1).ToUpperInvariant() : (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        private void Search_Enter(object sender, EventArgs e)
        {
            if (search.Text != SearchHint)
                return;
            search.Text = "";
            search.ForeColor = Color.FromArgb(31, 40, 39);
        }

        private void Search_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(search.Text))
                return;
            search.Text = SearchHint;
            search.ForeColor = Color.FromArgb(108, 119, 117);
        }

        private void PopulateDesignerPreview()
        {
            allRows.Clear();
            allRows.AddRange(new[] { new FacultyManagementRow { Name = "Dr. Elena Reyes", FacultyCode = "FAC-2019", Department = "Computer Science", Type = "Full-Time", CurrentUnits = 21, MaxUnits = 21, WeeklyHours = 24, Availability = "At Limit", ScheduleSummary = "Mon/Wed · 02:30 PM–04:00 PM", SubjectSummary = "AI, Operating Systems, Data Structures" }, new FacultyManagementRow { Name = "Prof. Marco Villanueva", FacultyCode = "FAC-2042", Department = "Information Tech", Type = "Full-Time", CurrentUnits = 18, MaxUnits = 21, WeeklyHours = 20, Availability = "Open (+3u)", ScheduleSummary = "Tue/Thu · 08:30 AM–11:30 AM", SubjectSummary = "Web Development, Networks" }, new FacultyManagementRow { Name = "Engr. Sofia Bautista", FacultyCode = "FAC-2065", Department = "Computer Eng", Type = "Full-Time", CurrentUnits = 16, MaxUnits = 21, WeeklyHours = 18, Availability = "Open (+5u)", ScheduleSummary = "Mon/Wed/Fri · 01:00 PM–04:00 PM", SubjectSummary = "Embedded Systems, Electronics" }, new FacultyManagementRow { Name = "Dr. Mateo Santos", FacultyCode = "FAC-1988", Department = "General Education", Type = "Part-Time", CurrentUnits = 9, MaxUnits = 12, WeeklyHours = 12, Availability = "Open (+3u)", ScheduleSummary = "Tue/Thu · 10:00 AM–01:00 PM", SubjectSummary = "Technical Writing, Ethics" } });
            loading = true;
            filter.Items.Clear();
            filter.Items.AddRange(new object[] { "All Departments", "Computer Science", "Information Tech", "Computer Eng", "General Education" });
            filter.SelectedIndex = 0;
            loading = false;
            visibleRows = allRows.ToList();
            grid.DataSource = visibleRows;
            count.Text = "45 active faculty";
            grid.ClearSelection();
            if (grid.Rows.Count > 0)
            {
                grid.Rows[0].Selected = true;
                grid.CurrentCell = grid.Rows[0].Cells[0];
            }

            ShowSelectedFaculty(visibleRows.FirstOrDefault());
        }

        private sealed class FacultyManagementRow
        {
            public User User { get; set; }
            public string Name { get; set; }
            public string FacultyCode { get; set; }
            public string Department { get; set; }
            public string Type { get; set; }
            public int CurrentUnits { get; set; }
            public int MaxUnits { get; set; }
            public double WeeklyHours { get; set; }
            public string ScheduleSummary { get; set; }
            public string SubjectSummary { get; set; }
            public string Availability { get; set; }

            public string Faculty
            {
                get
                {
                    return Name + "\n" + FacultyCode;
                }
            }

            public string UnitsLimit
            {
                get
                {
                    return CurrentUnits + " / " + MaxUnits + " u";
                }
            }
        }
    }
}
