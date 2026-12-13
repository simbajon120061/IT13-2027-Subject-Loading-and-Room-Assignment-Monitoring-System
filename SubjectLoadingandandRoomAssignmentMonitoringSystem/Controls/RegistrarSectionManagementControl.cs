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
    public partial class RegistrarSectionManagementControl : UserControl
    {
        private const string SearchHint = "Search section code...";
        private const string SectionHint = "e.g., BSCS-1C";
        private readonly List<AcademicSection> savedSections = new List<AcademicSection>();
        private readonly List<Schedule> schedules = new List<Schedule>();
        private readonly Dictionary<int, Subject> subjectsById = new Dictionary<int, Subject>();
        private List<SectionGridRow> allRows = new List<SectionGridRow>();
        private AcademicSectionRepository sectionRepository;
        private ScheduleRepository scheduleRepository;
        private SubjectRepository subjectRepository;
        private bool loading;

        public RegistrarSectionManagementControl()
        {
            InitializeComponent();

            search.Enter += Search_Enter;
            search.Leave += Search_Leave;
            search.TextChanged += (sender, args) => ApplyFilters();
            filter.SelectedIndexChanged += (sender, args) => ApplyFilters();
            sectionCodeInput.Enter += SectionCodeInput_Enter;
            sectionCodeInput.Leave += SectionCodeInput_Leave;
            actionButton.Click += (sender, args) => CreateSection();
            grid.CellPainting += Grid_CellPainting;
            toolbarCard.SizeChanged += (sender, args) => LayoutToolbar();
            detailCard.SizeChanged += (sender, args) => LayoutDetailCard();
            SizeChanged += (sender, args) => LayoutPage();

            search.Text = SearchHint;
            sectionCodeInput.Text = SectionHint;
            search.ForeColor = Color.FromArgb(108, 119, 117);
            sectionCodeInput.ForeColor = Color.FromArgb(108, 119, 117);
            if (filter.Items.Count > 0) filter.SelectedIndex = 0;
            if (programInput.Items.Count > 0) programInput.SelectedIndex = 0;
            if (yearInput.Items.Count > 0) yearInput.SelectedIndex = 0;
            detailTitle.AutoSize = false;
            LayoutPage();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();

            Load += (sender, args) => LoadData();
        }

        private void LayoutPage()
        {
            if (pageLayout == null || splitLayout == null || listCard == null || detailCard == null) return;
            int width = Math.Max(0, ClientSize.Width);
            if (width == 0) return;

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
                int tableHeight = Math.Max(320, ClientSize.Height - 399);
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, tableHeight));
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 399F));
                splitLayout.SetCellPosition(listCard, new TableLayoutPanelCellPosition(0, 0));
                splitLayout.SetCellPosition(detailCard, new TableLayoutPanelCellPosition(0, 1));
                splitLayout.Height = tableHeight + 399;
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
            detailCard.Dock = DockStyle.Top;
            detailCard.Height = 399;
            splitLayout.ResumeLayout(true);
            LayoutToolbar();
            LayoutDetailCard();
        }

        private void LayoutToolbar()
        {
            if (toolbarCard == null || search == null || filter == null || count == null) return;
            int width = toolbarCard.ClientSize.Width;
            if (width <= 0) return;
            search.SetBounds(16, 17, 224, 32);
            filter.SetBounds(252, 17, 110, 32);
            const int countWidth = 142;
            count.SetBounds(Math.Max(370, width - countWidth - 16), 17, countWidth, 32);
            count.TextAlign = ContentAlignment.MiddleRight;
            count.AutoSize = false;
        }

        private void LayoutDetailCard()
        {
            if (detailCard == null || detailTitle == null || actionButton == null) return;
            int contentWidth = Math.Max(0, detailCard.ClientSize.Width - 40);
            if (contentWidth <= 0) return;
            const int left = 20;
            detailTitle.SetBounds(left, 18, contentWidth, 26);
            detailBody.SetBounds(left, 43, contentWidth, 36);
            separator.SetBounds(left, 88, contentWidth, 1);
            sectionCodeLabel.SetBounds(left, 104, contentWidth, 18);
            sectionCodeInput.SetBounds(left, 125, contentWidth, 34);
            programLabel.SetBounds(left, 176, contentWidth, 18);
            programInput.SetBounds(left, 197, contentWidth, 34);

            int yearWidth = Math.Max(92, (contentWidth - 12) / 2);
            int capacityLeft = left + yearWidth + 12;
            int capacityWidth = Math.Max(88, contentWidth - yearWidth - 12);
            yearLabel.SetBounds(left, 249, yearWidth, 18);
            yearInput.SetBounds(left, 270, yearWidth, 34);
            capacityLabel.SetBounds(capacityLeft, 249, capacityWidth, 18);
            capacityInput.SetBounds(capacityLeft, 270, capacityWidth, 34);
            actionButton.SetBounds(left, Math.Max(333, detailCard.ClientSize.Height - 58), contentWidth, 38);
        }

        private void LoadData()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || IsDisposed) return;
            try
            {
                loading = true;
                DbConnectionFactory factory = DbConnectionFactory.Default;
                sectionRepository = new AcademicSectionRepository(factory);
                scheduleRepository = new ScheduleRepository(factory);
                subjectRepository = new SubjectRepository(factory);

                savedSections.Clear();
                savedSections.AddRange(sectionRepository.GetActive());
                schedules.Clear();
                schedules.AddRange(scheduleRepository.GetAll());
                subjectsById.Clear();
                foreach (Subject subject in subjectRepository.Search("", "", "", ""))
                    subjectsById[subject.SubjectId] = subject;

                allRows = BuildRows();
                PopulateProgramFilter();
                loading = false;
                ApplyFilters();
            }
            catch (Exception ex)
            {
                loading = false;
                allRows = new List<SectionGridRow>();
                grid.DataSource = null;
                count.Text = "0 active sections";
                MessageBox.Show("Section management could not be loaded.\n\n" + ex.Message,
                    "Section Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<SectionGridRow> BuildRows()
        {
            var schedulesBySection = schedules
                .Where(item => !string.IsNullOrWhiteSpace(item.Section))
                .GroupBy(item => item.Section.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);
            var sectionsByCode = savedSections.ToDictionary(item => item.SectionCode,
                StringComparer.OrdinalIgnoreCase);
            var sectionCodes = new HashSet<string>(sectionsByCode.Keys, StringComparer.OrdinalIgnoreCase);
            foreach (string code in schedulesBySection.Keys) sectionCodes.Add(code);

            var rows = new List<SectionGridRow>();
            foreach (string code in sectionCodes.OrderBy(value => value, StringComparer.OrdinalIgnoreCase))
            {
                List<Schedule> assigned;
                if (!schedulesBySection.TryGetValue(code, out assigned)) assigned = new List<Schedule>();
                AcademicSection saved;
                sectionsByCode.TryGetValue(code, out saved);
                int enrollment = assigned.Select(item => item.ExpectedEnrollment).DefaultIfEmpty(0).Max();
                int capacity = saved != null ? saved.MaxCapacity : Math.Max(40, enrollment);
                int subjectCount = assigned.Select(item => item.SubjectId).Distinct().Count();
                string programCode = saved != null && !string.IsNullOrWhiteSpace(saved.ProgramCode)
                    ? saved.ProgramCode : ProgramCodeFromSection(code);
                string yearLevel = saved != null && !string.IsNullOrWhiteSpace(saved.YearLevel)
                    ? saved.YearLevel : YearLevelFromSchedules(assigned, code);
                int overlapCount = CountSectionOverlaps(assigned);

                rows.Add(new SectionGridRow
                {
                    SectionCode = code,
                    ProgramYear = programCode + " · " + yearLevel,
                    Students = enrollment + " / " + capacity,
                    EnrolledSubjects = subjectCount + (subjectCount == 1 ? " subject" : " subjects"),
                    OverlapCheck = overlapCount == 0 ? "Conflict-Free" :
                        overlapCount + (overlapCount == 1 ? " Overlap" : " Overlaps")
                });
            }
            return rows;
        }

        private string YearLevelFromSchedules(List<Schedule> assigned, string sectionCode)
        {
            string subjectYear = assigned.Select(item =>
            {
                Subject subject;
                return subjectsById.TryGetValue(item.SubjectId, out subject) ? subject.YearLevel : null;
            }).FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
            if (!string.IsNullOrWhiteSpace(subjectYear)) return NormalizeYearLevel(subjectYear);

            string suffix = (sectionCode ?? "").Split('-').LastOrDefault() ?? "";
            char digit = suffix.FirstOrDefault(char.IsDigit);
            return digit == '\0' ? "Year Not Set" : YearLevelName(digit - '0');
        }

        private static string NormalizeYearLevel(string value)
        {
            string text = (value ?? "").Trim();
            if (text == "1") return "1st Year";
            if (text == "2") return "2nd Year";
            if (text == "3") return "3rd Year";
            if (text == "4") return "4th Year";
            return text;
        }

        private static string YearLevelName(int year)
        {
            switch (year)
            {
                case 1: return "1st Year";
                case 2: return "2nd Year";
                case 3: return "3rd Year";
                case 4: return "4th Year";
                default: return "Year Not Set";
            }
        }

        private static string ProgramCodeFromSection(string sectionCode)
        {
            string value = (sectionCode ?? "").Trim();
            int separator = value.IndexOf('-');
            return (separator > 0 ? value.Substring(0, separator) : value).Trim().ToUpperInvariant();
        }

        private static int CountSectionOverlaps(List<Schedule> assigned)
        {
            int count = 0;
            for (int i = 0; i < assigned.Count; i++)
                for (int j = i + 1; j < assigned.Count; j++)
                    if (assigned[i].Overlaps(assigned[j])) count++;
            return count;
        }

        private void PopulateProgramFilter()
        {
            string selected = Convert.ToString(filter.SelectedItem);
            var programs = allRows.Select(item => ProgramCodeFromSection(item.SectionCode))
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList();
            filter.BeginUpdate();
            filter.Items.Clear();
            filter.Items.Add("All Programs");
            foreach (string program in programs) filter.Items.Add(program);
            int index = filter.Items.IndexOf(selected);
            filter.SelectedIndex = index >= 0 ? index : 0;
            filter.EndUpdate();
        }

        private void ApplyFilters()
        {
            if (loading || grid == null) return;
            string keyword = string.Equals(search.Text, SearchHint, StringComparison.Ordinal) ? "" : (search.Text ?? "").Trim();
            string program = Convert.ToString(filter.SelectedItem);
            List<SectionGridRow> rows = allRows.Where(item =>
                (string.IsNullOrWhiteSpace(keyword) || item.SectionCode.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) &&
                (string.IsNullOrWhiteSpace(program) || program == "All Programs" ||
                    ProgramCodeFromSection(item.SectionCode).Equals(program, StringComparison.OrdinalIgnoreCase)))
                .ToList();
            grid.DataSource = null;
            grid.DataSource = rows;
            count.Text = rows.Count + " active sections";
            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        private void PopulateDesignerPreview()
        {
            allRows = new List<SectionGridRow>
            {
                new SectionGridRow { SectionCode = "BSCS-3A", ProgramYear = "BSCS · 3rd Year", Students = "38 / 40", EnrolledSubjects = "7 subjects", OverlapCheck = "1 Overlap" },
                new SectionGridRow { SectionCode = "BSCS-4A", ProgramYear = "BSCS · 4th Year", Students = "36 / 40", EnrolledSubjects = "5 subjects", OverlapCheck = "Conflict-Free" },
                new SectionGridRow { SectionCode = "BSIT-2B", ProgramYear = "BSIT · 2nd Year", Students = "42 / 45", EnrolledSubjects = "8 subjects", OverlapCheck = "Conflict-Free" },
                new SectionGridRow { SectionCode = "BSCPE-3A", ProgramYear = "BSCPE · 3rd Year", Students = "34 / 40", EnrolledSubjects = "6 subjects", OverlapCheck = "Conflict-Free" }
            };
            grid.DataSource = allRows.ToList();
            count.Text = "24 active sections";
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

        private void SectionCodeInput_Enter(object sender, EventArgs e)
        {
            if (sectionCodeInput.Text != SectionHint) return;
            sectionCodeInput.Text = "";
            sectionCodeInput.ForeColor = Color.FromArgb(31, 40, 39);
        }

        private void SectionCodeInput_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(sectionCodeInput.Text)) return;
            sectionCodeInput.Text = SectionHint;
            sectionCodeInput.ForeColor = Color.FromArgb(108, 119, 117);
        }

        private void CreateSection()
        {
            string code = string.Equals(sectionCodeInput.Text, SectionHint, StringComparison.Ordinal)
                ? "" : (sectionCodeInput.Text ?? "").Trim().ToUpperInvariant();
            string programName = Convert.ToString(programInput.SelectedItem);
            string yearLevel = Convert.ToString(yearInput.SelectedItem);
            string programCode = ProgramCodeFromName(programName);
            string yearNumber = yearLevel == null ? "" : yearLevel.Substring(0, 1);

            if (string.IsNullOrWhiteSpace(code))
            {
                ShowValidation("Enter a section code.", sectionCodeInput);
                return;
            }
            if (!code.StartsWith(programCode + "-", StringComparison.OrdinalIgnoreCase) ||
                code.Length <= programCode.Length + 1 || code[programCode.Length + 1].ToString() != yearNumber)
            {
                ShowValidation("Use a section code that matches the selected program and year, such as " +
                    programCode + "-" + yearNumber + "A.", sectionCodeInput);
                return;
            }
            if (allRows.Any(item => item.SectionCode.Equals(code, StringComparison.OrdinalIgnoreCase)))
            {
                ShowValidation("That section code already exists.", sectionCodeInput);
                return;
            }

            try
            {
                if (sectionRepository == null)
                    sectionRepository = new AcademicSectionRepository(DbConnectionFactory.Default);
                sectionRepository.Add(new AcademicSection
                {
                    SectionCode = code,
                    ProgramCode = programCode,
                    ProgramName = programName,
                    YearLevel = yearLevel,
                    MaxCapacity = (int)capacityInput.Value,
                    IsActive = true
                });
                LoadData();
                sectionCodeInput.Text = SectionHint;
                sectionCodeInput.ForeColor = Color.FromArgb(108, 119, 117);
                MessageBox.Show(this, "Section " + code + " was created.", "Section Management",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The section could not be created.\n\n" + ex.Message,
                    "Section Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ProgramCodeFromName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";
            int open = name.LastIndexOf('(');
            int close = name.LastIndexOf(')');
            return open >= 0 && close > open
                ? name.Substring(open + 1, close - open - 1).Trim().ToUpperInvariant()
                : name.Trim().ToUpperInvariant();
        }

        private void ShowValidation(string message, Control target)
        {
            MessageBox.Show(this, message, "Check Section Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (target != null && target.CanFocus) target.Focus();
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= grid.Rows.Count) return;
            string columnName = grid.Columns[e.ColumnIndex].Name;
            string text = Convert.ToString(e.FormattedValue) ?? "";

            if (columnName == "SectionCode")
            {
                e.PaintBackground(e.CellBounds, true);
                using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, text, font,
                        new Rectangle(e.CellBounds.Left + 12, e.CellBounds.Top, e.CellBounds.Width - 20, e.CellBounds.Height),
                        Color.FromArgb(0, 75, 69), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                PaintRowDivider(e);
                e.Handled = true;
                return;
            }

            if (columnName != "OverlapCheck") return;
            e.PaintBackground(e.CellBounds, true);
            bool conflict = text.IndexOf("Overlap", StringComparison.OrdinalIgnoreCase) >= 0;
            Color fill = conflict ? Color.FromArgb(255, 218, 216) : Color.FromArgb(220, 252, 231);
            Color ink = conflict ? Color.FromArgb(160, 25, 25) : Color.FromArgb(22, 101, 52);
            using (var font = new Font("Segoe UI", 7F, FontStyle.Bold))
            using (var brush = new SolidBrush(fill))
            {
                int width = Math.Min(e.CellBounds.Width - 12, Math.Max(72, TextRenderer.MeasureText(text, font).Width + 18));
                var badge = new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - width) / 2,
                    e.CellBounds.Top + (e.CellBounds.Height - 23) / 2, width, 23);
                using (GraphicsPath path = RoundedPath(badge, 12)) e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, text, font, badge, ink,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
            PaintRowDivider(e);
            e.Handled = true;
        }

        private static void PaintRowDivider(DataGridViewCellPaintingEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(193, 207, 204)))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                    e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed class SectionGridRow
        {
            public string SectionCode { get; set; }
            public string ProgramYear { get; set; }
            public string Students { get; set; }
            public string EnrolledSubjects { get; set; }
            public string OverlapCheck { get; set; }
        }
    }
}
