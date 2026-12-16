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
            programInput.SelectedIndexChanged += (sender, args) => RefreshGeneratedSectionCode();
            yearInput.SelectedIndexChanged += (sender, args) => RefreshGeneratedSectionCode();
            actionButton.Click += (sender, args) => CreateSection();
            InitializeSectionLayoutEvents();
            InitializeSectionInputsAppearance();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();
            Load += (sender, args) => LoadData();
        }

        private void LoadData()
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || IsDisposed)
                return;
            try
            {
                loading = true;
                DbConnectionFactory factory = DbConnectionFactory.Default;
                sectionRepository = new AcademicSectionRepository(factory);
                scheduleRepository = new ScheduleRepository(factory);
                subjectRepository = new SubjectRepository(factory);
                string selectedProgram = Convert.ToString(programInput.SelectedItem);
                var activePrograms = new AcademicProgramRepository(factory).GetAll()
                    .Where(program => program.IsActive).OrderBy(program => program.Name).ToList();
                programInput.BeginUpdate();
                programInput.Items.Clear();
                foreach (var program in activePrograms)
                    programInput.Items.Add(program.Name + " (" + program.Code + ")");
                int selectedIndex = programInput.Items.IndexOf(selectedProgram);
                programInput.SelectedIndex = selectedIndex >= 0 ? selectedIndex : (programInput.Items.Count > 0 ? 0 : -1);
                programInput.EndUpdate();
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
                RefreshGeneratedSectionCode();
            }
            catch (Exception ex)
            {
                loading = false;
                allRows = new List<SectionGridRow>();
                grid.DataSource = null;
                count.Text = "0 active sections";
                MessageBox.Show("Section management could not be loaded.\n\n" + ex.Message, "Section Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<SectionGridRow> BuildRows()
        {
            var schedulesBySection = schedules.Where(item => !string.IsNullOrWhiteSpace(item.Section)).GroupBy(item => item.Section.Trim(), StringComparer.OrdinalIgnoreCase).ToDictionary(group => group.Key, group => group.ToList(), StringComparer.OrdinalIgnoreCase);
            var sectionsByCode = savedSections.ToDictionary(item => item.SectionCode, StringComparer.OrdinalIgnoreCase);
            var sectionCodes = new HashSet<string>(sectionsByCode.Keys, StringComparer.OrdinalIgnoreCase);
            foreach (string code in schedulesBySection.Keys)
                sectionCodes.Add(code);
            var rows = new List<SectionGridRow>();
            foreach (string code in sectionCodes.OrderBy(value => value, StringComparer.OrdinalIgnoreCase))
            {
                List<Schedule> assigned;
                if (!schedulesBySection.TryGetValue(code, out assigned))
                    assigned = new List<Schedule>();
                AcademicSection saved;
                sectionsByCode.TryGetValue(code, out saved);
                int enrollment = assigned.Select(item => item.ExpectedEnrollment).DefaultIfEmpty(0).Max();
                int capacity = saved != null ? saved.MaxCapacity : Math.Max(40, enrollment);
                int subjectCount = assigned.Select(item => item.SubjectId).Distinct().Count();
                string programCode = saved != null && !string.IsNullOrWhiteSpace(saved.ProgramCode) ? saved.ProgramCode : ProgramCodeFromSection(code);
                string yearLevel = saved != null && !string.IsNullOrWhiteSpace(saved.YearLevel) ? saved.YearLevel : YearLevelFromSchedules(assigned, code);
                int overlapCount = CountSectionOverlaps(assigned);
                rows.Add(new SectionGridRow { SectionCode = code, ProgramYear = programCode + " · " + yearLevel, Students = enrollment + " / " + capacity, EnrolledSubjects = subjectCount + (subjectCount == 1 ? " subject" : " subjects"), OverlapCheck = overlapCount == 0 ? "Conflict-Free" : overlapCount + (overlapCount == 1 ? " Overlap" : " Overlaps") });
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
            if (!string.IsNullOrWhiteSpace(subjectYear))
                return NormalizeYearLevel(subjectYear);
            string suffix = (sectionCode ?? "").Split('-').LastOrDefault() ?? "";
            char digit = suffix.FirstOrDefault(char.IsDigit);
            return digit == '\0' ? "Year Not Set" : YearLevelName(digit - '0');
        }

        private static string NormalizeYearLevel(string value)
        {
            string text = (value ?? "").Trim();
            if (text == "1")
                return "1st Year";
            if (text == "2")
                return "2nd Year";
            if (text == "3")
                return "3rd Year";
            if (text == "4")
                return "4th Year";
            return text;
        }

        private static string YearLevelName(int year)
        {
            switch (year)
            {
                case 1:
                    return "1st Year";
                case 2:
                    return "2nd Year";
                case 3:
                    return "3rd Year";
                case 4:
                    return "4th Year";
                default:
                    return "Year Not Set";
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
                    if (assigned[i].Overlaps(assigned[j]))
                        count++;
            return count;
        }

        private void PopulateProgramFilter()
        {
            string selected = Convert.ToString(filter.SelectedItem);
            var programs = allRows.Select(item => ProgramCodeFromSection(item.SectionCode)).Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToList();
            filter.BeginUpdate();
            filter.Items.Clear();
            filter.Items.Add("All Programs");
            foreach (string program in programs)
                filter.Items.Add(program);
            int index = filter.Items.IndexOf(selected);
            filter.SelectedIndex = index >= 0 ? index : 0;
            filter.EndUpdate();
        }

        private void ApplyFilters()
        {
            if (loading || grid == null)
                return;
            string keyword = string.Equals(search.Text, SearchHint, StringComparison.Ordinal) ? "" : (search.Text ?? "").Trim();
            string program = Convert.ToString(filter.SelectedItem);
            List<SectionGridRow> rows = allRows.Where(item => (string.IsNullOrWhiteSpace(keyword) || item.SectionCode.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) && (string.IsNullOrWhiteSpace(program) || program == "All Programs" || ProgramCodeFromSection(item.SectionCode).Equals(program, StringComparison.OrdinalIgnoreCase))).ToList();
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
                new SectionGridRow
                {
                    SectionCode = "BSCS-3A",
                    ProgramYear = "BSCS · 3rd Year",
                    Students = "38 / 40",
                    EnrolledSubjects = "7 subjects",
                    OverlapCheck = "1 Overlap"
                },
                new SectionGridRow
                {
                    SectionCode = "BSCS-4A",
                    ProgramYear = "BSCS · 4th Year",
                    Students = "36 / 40",
                    EnrolledSubjects = "5 subjects",
                    OverlapCheck = "Conflict-Free"
                },
                new SectionGridRow
                {
                    SectionCode = "BSIT-2B",
                    ProgramYear = "BSIT · 2nd Year",
                    Students = "42 / 45",
                    EnrolledSubjects = "8 subjects",
                    OverlapCheck = "Conflict-Free"
                },
                new SectionGridRow
                {
                    SectionCode = "BSCPE-3A",
                    ProgramYear = "BSCPE · 3rd Year",
                    Students = "34 / 40",
                    EnrolledSubjects = "6 subjects",
                    OverlapCheck = "Conflict-Free"
                }
            };
            grid.DataSource = allRows.ToList();
            count.Text = "24 active sections";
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

        private void RefreshGeneratedSectionCode()
        {
            if (loading) return;
            string programCode = ProgramCodeFromName(Convert.ToString(programInput.SelectedItem));
            string yearLevel = Convert.ToString(yearInput.SelectedItem);
            if (sectionRepository == null || string.IsNullOrWhiteSpace(programCode) || string.IsNullOrWhiteSpace(yearLevel))
            {
                sectionCodeInput.Clear();
                return;
            }

            try
            {
                int yearNumber = yearLevel[0] - '0';
                sectionCodeInput.Text = sectionRepository.GetNextSectionCode(programCode, yearNumber);
            }
            catch (Exception ex)
            {
                sectionCodeInput.Clear();
                MessageBox.Show(this, "The next section code could not be generated.\n\n" + ex.Message, "Section Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateSection()
        {
            string programName = Convert.ToString(programInput.SelectedItem);
            string yearLevel = Convert.ToString(yearInput.SelectedItem);
            string programCode = ProgramCodeFromName(programName);
            string yearNumber = yearLevel == null ? "" : yearLevel.Substring(0, 1);
            if (string.IsNullOrWhiteSpace(programCode) || string.IsNullOrWhiteSpace(yearNumber))
            {
                ShowValidation("Select an academic program and year level.", null);
                return;
            }

            try
            {
                if (sectionRepository == null)
                    sectionRepository = new AcademicSectionRepository(DbConnectionFactory.Default);
                AcademicSection created = sectionRepository.AddNext(new AcademicSection { ProgramCode = programCode, ProgramName = programName, YearLevel = yearLevel, MaxCapacity = (int)capacityInput.Value, IsActive = true }, int.Parse(yearNumber));
                LoadData();
                MessageBox.Show(this, "Section " + created.SectionCode + " was created.", "Section Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The section could not be created.\n\n" + ex.Message, "Section Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ProgramCodeFromName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";
            int open = name.LastIndexOf('(');
            int close = name.LastIndexOf(')');
            return open >= 0 && close > open ? name.Substring(open + 1, close - open - 1).Trim().ToUpperInvariant() : name.Trim().ToUpperInvariant();
        }

        private void ShowValidation(string message, Control target)
        {
            MessageBox.Show(this, message, "Check Section Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (target != null && target.CanFocus)
                target.Focus();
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
