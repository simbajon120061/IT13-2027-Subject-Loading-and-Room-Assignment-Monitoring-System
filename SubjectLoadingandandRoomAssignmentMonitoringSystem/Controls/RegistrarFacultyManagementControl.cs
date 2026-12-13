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

        public RegistrarFacultyManagementControl() : this(null) { }

        public RegistrarFacultyManagementControl(Action<string> navigateToPage)
        {
            this.navigateToPage = navigateToPage;
            InitializeComponent();

            grid.AutoGenerateColumns = false;
            grid.CellPainting += Grid_CellPainting;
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
            toolbarCard.SizeChanged += (sender, args) => LayoutToolbar();
            detailCard.SizeChanged += (sender, args) => LayoutDetailCard();
            SizeChanged += (sender, args) => LayoutPage();
            Load += (sender, args) => LoadFaculty();

            search.Text = SearchHint;
            search.ForeColor = Color.FromArgb(108, 119, 117);
            if (filter.Items.Count > 0) filter.SelectedIndex = 0;
            LayoutPage();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();
        }

        private void LayoutPage()
        {
            if (splitLayout == null || listCard == null || detailCard == null) return;
            int width = ClientSize.Width;
            if (width <= 0) return;

            bool stacked = width < 880;
            splitLayout.SuspendLayout();
            splitLayout.Dock = stacked ? DockStyle.Top : DockStyle.Fill;
            splitLayout.Margin = Padding.Empty;
            splitLayout.Width = width;
            splitLayout.ColumnStyles.Clear();
            splitLayout.RowStyles.Clear();

            if (stacked)
            {
                splitLayout.ColumnCount = 1;
                splitLayout.RowCount = 2;
                splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                int tableHeight = Math.Max(316, ClientSize.Height - 254);
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, tableHeight));
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 254F));
                splitLayout.SetCellPosition(listCard, new TableLayoutPanelCellPosition(0, 0));
                splitLayout.SetCellPosition(detailCard, new TableLayoutPanelCellPosition(0, 1));
                splitLayout.Height = tableHeight + 254;
                listCard.Margin = new Padding(0, 0, 0, 16);
            }
            else
            {
                splitLayout.ColumnCount = 2;
                splitLayout.RowCount = 1;
                splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
                splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                splitLayout.SetCellPosition(listCard, new TableLayoutPanelCellPosition(0, 0));
                splitLayout.SetCellPosition(detailCard, new TableLayoutPanelCellPosition(1, 0));
                listCard.Margin = new Padding(0, 0, 24, 0);
            }

            listCard.Dock = DockStyle.Fill;
            listCard.Padding = new Padding(12);
            detailCard.Dock = DockStyle.Top;
            detailCard.Height = 254;
            splitLayout.ResumeLayout(true);
            LayoutToolbar();
            LayoutDetailCard();
        }

        private void LayoutToolbar()
        {
            if (toolbarCard == null || search == null || filter == null || count == null) return;
            int width = toolbarCard.ClientSize.Width;
            if (width <= 0) return;

            int searchWidth = Math.Min(240, Math.Max(150, width - 360));
            search.SetBounds(16, 12, searchWidth, 32);
            int filterLeft = search.Right + 12;
            int filterWidth = Math.Min(180, Math.Max(132, width - filterLeft - 150));
            filter.SetBounds(filterLeft, 12, filterWidth, 32);
            count.AutoSize = false;
            count.TextAlign = ContentAlignment.MiddleRight;
            count.SetBounds(Math.Max(filter.Right + 12, width - 142), 12, 126, 32);
        }

        private void LayoutDetailCard()
        {
            if (detailCard == null || avatar == null || actionButton == null) return;
            int width = detailCard.ClientSize.Width;
            if (width <= 0) return;
            int contentWidth = Math.Max(150, width - 40);
            const int left = 20;

            avatar.SetBounds(left, 16, 40, 40);
            detailTitle.SetBounds(left + 54, 14, Math.Max(80, contentWidth - 54), 22);
            detailSubtitle.SetBounds(left + 54, 36, Math.Max(80, contentWidth - 54), 20);
            separator.SetBounds(left, 68, contentWidth, 1);
            loadLabel.SetBounds(left, 78, Math.Min(145, contentWidth / 2), 18);
            loadValue.SetBounds(left + Math.Min(148, contentWidth / 2), 78,
                Math.Max(70, contentWidth - Math.Min(148, contentWidth / 2)), 18);
            loadTrack.SetBounds(left, 102, contentWidth, 8);
            availabilityCard.SetBounds(left, 120, contentWidth, 80);
            int innerWidth = Math.Max(100, contentWidth - 24);
            availabilityTitle.SetBounds(12, 8, innerWidth, 18);
            availabilityBody.SetBounds(12, 28, innerWidth, 44);
            actionButton.SetBounds(left, Math.Max(210, detailCard.ClientSize.Height - 44), contentWidth, 32);
            ShowSelectedFaculty(GetSelectedRow());
        }

        private void LoadFaculty()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || IsDisposed) return;
            try
            {
                loading = true;
                DbConnectionFactory factory = DbConnectionFactory.Default;
                List<User> faculty = new UserRepository(factory).Search("", UserRole.Faculty, null)
                    .Where(user => user.Status == UserStatus.Active).ToList();
                List<Schedule> schedules = new ScheduleRepository(factory).GetAll();
                Dictionary<int, Subject> subjects = new SubjectRepository(factory).Search("", "", "", "")
                    .GroupBy(item => item.SubjectId).ToDictionary(group => group.Key, group => group.First());
                Dictionary<int, int> savedLimits = new FacultyLoadRepository(factory).GetAllMaxUnits();
                var settings = new SystemSettingsStore(factory);
                int fullTimeLimit = ReadPositiveSetting(settings.Get("FullTimeMaxUnits", "24"), 24);
                int partTimeLimit = ReadPositiveSetting(settings.Get("PartTimeMaxUnits", "18"), 18);
                double employmentThreshold = (fullTimeLimit + partTimeLimit) / 2.0;

                allRows.Clear();
                foreach (User user in faculty)
                {
                    List<Schedule> assigned = schedules.Where(item => item.FacultyId == user.UserId).ToList();
                    int units = assigned.Sum(item =>
                    {
                        Subject subject;
                        return subjects.TryGetValue(item.SubjectId, out subject) ? subject.Units : 0;
                    });
                    int limit;
                    if (!savedLimits.TryGetValue(user.UserId, out limit)) limit = fullTimeLimit;
                    double weeklyHours = assigned.Sum(item =>
                        Math.Max(0, (item.EndTime - item.StartTime).TotalHours) * Math.Max(1, item.DayTokens().Count()));
                    bool fullTime = limit >= employmentThreshold;
                    allRows.Add(new FacultyManagementRow
                    {
                        User = user,
                        Name = string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName,
                        FacultyCode = "FAC-" + user.UserId.ToString("0000"),
                        Department = string.IsNullOrWhiteSpace(user.DepartmentName) ? "Unassigned" : user.DepartmentName,
                        Type = fullTime ? "Full-Time" : "Part-Time",
                        CurrentUnits = units,
                        MaxUnits = limit,
                        WeeklyHours = weeklyHours,
                        ScheduleSummary = BuildScheduleSummary(assigned),
                        SubjectSummary = BuildSubjectSummary(assigned, subjects),
                        Availability = units > limit ? "Over Limit" : units == limit ? "At Limit" : "Open (+" + (limit - units) + "u)"
                    });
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
                MessageBox.Show(this, "Faculty management could not be loaded.\n\n" + ex.Message,
                    "Faculty Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int ReadPositiveSetting(string value, int fallback)
        {
            int result;
            return int.TryParse(value, out result) && result > 0 ? result : fallback;
        }

        private static string BuildScheduleSummary(List<Schedule> assigned)
        {
            if (assigned.Count == 0) return "No classes scheduled";
            Schedule first = assigned[0];
            string summary = FormatDays(first.DayTokens()) + " · " + FormatTimeRange(first.StartTime, first.EndTime);
            return assigned.Count > 1 ? summary + " +" + (assigned.Count - 1) + " more" : summary;
        }

        private static string BuildSubjectSummary(List<Schedule> assigned, Dictionary<int, Subject> subjects)
        {
            List<string> titles = assigned.Select(item =>
            {
                Subject subject;
                return subjects.TryGetValue(item.SubjectId, out subject)
                    ? (string.IsNullOrWhiteSpace(subject.Code) ? subject.Title : subject.Code)
                    : item.SubjectCode;
            }).Where(value => !string.IsNullOrWhiteSpace(value))
              .Distinct(StringComparer.OrdinalIgnoreCase).Take(3).ToList();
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
            return startTime.ToString("tt") == endTime.ToString("tt")
                ? startTime.ToString("hh:mm") + "–" + endTime.ToString("hh:mm tt")
                : startTime.ToString("hh:mm tt") + "–" + endTime.ToString("hh:mm tt");
        }

        private void PopulateDepartmentFilter()
        {
            string selected = Convert.ToString(filter.SelectedItem);
            List<string> departments = allRows.Select(item => item.Department)
                .Where(value => !string.IsNullOrWhiteSpace(value) && value != "Unassigned")
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList();

            filter.BeginUpdate();
            filter.Items.Clear();
            filter.Items.Add("All Departments");
            foreach (string department in departments) filter.Items.Add(department);
            int index = filter.Items.IndexOf(selected);
            filter.SelectedIndex = index >= 0 ? index : 0;
            filter.EndUpdate();
        }

        private void ApplyFilters()
        {
            if (loading || grid == null) return;
            string keyword = string.Equals(search.Text, SearchHint, StringComparison.Ordinal)
                ? "" : (search.Text ?? "").Trim();
            string department = Convert.ToString(filter.SelectedItem);
            int selectedId = GetSelectedRow() == null || GetSelectedRow().User == null
                ? -1 : GetSelectedRow().User.UserId;

            visibleRows = allRows.Where(item =>
                (string.IsNullOrWhiteSpace(keyword) || item.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    item.FacultyCode.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) &&
                (string.IsNullOrWhiteSpace(department) || department == "All Departments" ||
                    item.Department.Equals(department, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            grid.DataSource = null;
            grid.DataSource = visibleRows;
            count.Text = visibleRows.Count + " active faculty";
            grid.ClearSelection();
            grid.CurrentCell = null;
            FacultyManagementRow selected = visibleRows.FirstOrDefault(item => item.User != null && item.User.UserId == selectedId)
                ?? visibleRows.FirstOrDefault();
            if (selected != null)
            {
                int rowIndex = visibleRows.IndexOf(selected);
                grid.Rows[rowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[rowIndex].Cells[0];
                ShowSelectedFaculty(selected);
            }
            else ShowSelectedFaculty(null);
        }

        private FacultyManagementRow GetSelectedRow()
        {
            return grid == null || grid.CurrentRow == null
                ? null : grid.CurrentRow.DataBoundItem as FacultyManagementRow;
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
            loadProgress.BackColor = row.CurrentUnits >= row.MaxUnits
                ? Color.FromArgb(154, 83, 0) : Color.FromArgb(0, 105, 96);
        }

        private static string Initials(string name)
        {
            string[] parts = (name ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "F";
            return parts.Length == 1 ? parts[0].Substring(0, 1).ToUpperInvariant()
                : (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        private void Search_Enter(object sender, EventArgs e)
        {
            if (search.Text != SearchHint) return;
            search.Text = "";
            search.ForeColor = Color.FromArgb(31, 40, 39);
        }

        private void Search_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(search.Text)) return;
            search.Text = SearchHint;
            search.ForeColor = Color.FromArgb(108, 119, 117);
        }

        private void PopulateDesignerPreview()
        {
            allRows.Clear();
            allRows.AddRange(new[]
            {
                new FacultyManagementRow { Name = "Dr. Elena Reyes", FacultyCode = "FAC-2019", Department = "Computer Science", Type = "Full-Time", CurrentUnits = 21, MaxUnits = 21, WeeklyHours = 24, Availability = "At Limit", ScheduleSummary = "Mon/Wed · 02:30 PM–04:00 PM", SubjectSummary = "AI, Operating Systems, Data Structures" },
                new FacultyManagementRow { Name = "Prof. Marco Villanueva", FacultyCode = "FAC-2042", Department = "Information Tech", Type = "Full-Time", CurrentUnits = 18, MaxUnits = 21, WeeklyHours = 20, Availability = "Open (+3u)", ScheduleSummary = "Tue/Thu · 08:30 AM–11:30 AM", SubjectSummary = "Web Development, Networks" },
                new FacultyManagementRow { Name = "Engr. Sofia Bautista", FacultyCode = "FAC-2065", Department = "Computer Eng", Type = "Full-Time", CurrentUnits = 16, MaxUnits = 21, WeeklyHours = 18, Availability = "Open (+5u)", ScheduleSummary = "Mon/Wed/Fri · 01:00 PM–04:00 PM", SubjectSummary = "Embedded Systems, Electronics" },
                new FacultyManagementRow { Name = "Dr. Mateo Santos", FacultyCode = "FAC-1988", Department = "General Education", Type = "Part-Time", CurrentUnits = 9, MaxUnits = 12, WeeklyHours = 12, Availability = "Open (+3u)", ScheduleSummary = "Tue/Thu · 10:00 AM–01:00 PM", SubjectSummary = "Technical Writing, Ethics" }
            });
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

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = grid.Columns[e.ColumnIndex].Name;
            if (column == "Faculty")
            {
                e.PaintBackground(e.CellBounds, true);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                string[] lines = (Convert.ToString(e.Value) ?? "").Split(new[] { '\n' }, 2);
                Rectangle textBounds = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + 5,
                    Math.Max(0, e.CellBounds.Width - 20), 19);
                using (Font nameFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (Font idFont = new Font("Consolas", 7F))
                {
                    TextRenderer.DrawText(e.Graphics, lines.Length > 0 ? lines[0] : "", nameFont,
                        textBounds, Color.FromArgb(31, 40, 39), TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                    textBounds.Y += 19;
                    textBounds.Height = 17;
                    TextRenderer.DrawText(e.Graphics, lines.Length > 1 ? lines[1] : "", idFont,
                        textBounds, Color.FromArgb(0, 75, 69), TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                }
                e.Handled = true;
                return;
            }

            if (column != "Availability") return;
            string status = Convert.ToString(e.Value) ?? "";
            Color fill = status == "At Limit" ? Color.FromArgb(255, 242, 193) :
                status == "Over Limit" ? Color.FromArgb(255, 218, 218) : Color.FromArgb(220, 250, 231);
            Color text = status == "At Limit" ? Color.FromArgb(133, 70, 0) :
                status == "Over Limit" ? Color.FromArgb(158, 28, 28) : Color.FromArgb(22, 100, 55);
            e.PaintBackground(e.CellBounds, true);
            using (Font pillFont = new Font("Segoe UI", 7F, FontStyle.Bold))
            {
                int pillHeight = 20;
                int pillWidth = Math.Min(e.CellBounds.Width - 12, Math.Max(62, TextRenderer.MeasureText(status, pillFont).Width + 18));
                Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2, pillWidth, pillHeight);
                GraphicsState state = e.Graphics.Save();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundedRectangle(pill, 10))
                using (SolidBrush brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
                e.Graphics.Restore(state);
                TextRenderer.DrawText(e.Graphics, status, pillFont, pill, text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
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
            public string Faculty { get { return Name + "\n" + FacultyCode; } }
            public string UnitsLimit { get { return CurrentUnits + " / " + MaxUnits + " u"; } }
        }
    }
}
