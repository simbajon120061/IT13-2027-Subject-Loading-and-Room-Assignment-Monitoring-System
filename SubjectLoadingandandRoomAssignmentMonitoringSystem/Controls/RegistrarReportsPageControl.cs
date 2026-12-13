using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarReportsPageControl : UserControl
    {
        private UserRepository userRepository;
        private SubjectRepository subjectRepository;
        private ScheduleRepository scheduleRepository;
        private RoomRepository roomRepository;
        private FacultyLoadRepository facultyLoadRepository;
        private SystemSettingsStore settingsStore;
        private List<User> faculty = new List<User>();
        private List<Subject> subjects = new List<Subject>();
        private List<Schedule> schedules = new List<Schedule>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private Dictionary<int, Subject> subjectsById = new Dictionary<int, Subject>();
        private Dictionary<int, User> facultyById = new Dictionary<int, User>();
        private string reportKind = "Faculty Loading";
        private int defaultMaxUnits = 24;
        private bool loading;
        private bool loaded;

        public RegistrarReportsPageControl()
        {
            InitializeComponent();
            ApplyRoundedRegion(readyBadge, 11);
            SizeChanged += (sender, args) => LayoutContent();
            Load += RegistrarReportsPageControl_Load;
            departmentFilter.SelectedIndexChanged += (sender, args) =>
            {
                if (!loading && loaded) RefreshPreview();
            };
            tabFacultyLoading.Click += (sender, args) => SelectReport("Faculty Loading");
            tabRoomUtilization.Click += (sender, args) => SelectReport("Room Utilization");
            tabMasterSchedule.Click += (sender, args) => SelectReport("Master Schedule");
            tabConflictReport.Click += (sender, args) => SelectReport("Conflict Report");
            btnExportPdf.Click += (sender, args) => ExportReport(true);
            btnExportExcel.Click += (sender, args) => ExportReport(false);
            LayoutContent();
        }

        private void LayoutContent()
        {
            if (pageCanvas == null) return;
            int width = Math.Max(0, pageCanvas.ClientSize.Width);
            toolbarCard.SetBounds(0, 0, width, 70);
            int previewHeight = Math.Max(180, pageCanvas.ClientSize.Height - 94);
            previewCard.SetBounds(0, 94, width, previewHeight);

            int pdfX = Math.Max(690, width - 268);
            int excelX = Math.Max(pdfX + 119 + 8, width - 140);
            int excelWidth = Math.Max(96, Math.Min(124, width - excelX - 16));
            int pdfWidth = Math.Max(96, Math.Min(119, excelX - pdfX - 8));
            btnExportPdf.SetBounds(pdfX, 17, pdfWidth, 36);
            btnExportExcel.SetBounds(excelX, 17, excelWidth, 36);
            departmentFilter.SetBounds(493, 17, Math.Max(130, Math.Min(180, pdfX - 508)), 36);
            tabsCard.SetBounds(16, 17, 462, 36);

            previewHeader.SetBounds(12, 1, Math.Max(0, width - 24), 71);
            previewGrid.SetBounds(12, 72, Math.Max(0, width - 24), Math.Max(0, previewHeight - 84));
            readyBadge.Location = new Point(Math.Max(12, previewHeader.ClientSize.Width - readyBadge.Width - 12), 20);
            previewTitle.Width = Math.Max(250, previewHeader.ClientSize.Width - 170);
            previewSummary.Width = Math.Max(250, previewHeader.ClientSize.Width - 35);
        }

        private void RegistrarReportsPageControl_Load(object sender, EventArgs e)
        {
            if (loaded) return;
            loaded = true;
            try
            {
                DbConnectionFactory factory = DbConnectionFactory.Default;
                userRepository = new UserRepository(factory);
                subjectRepository = new SubjectRepository(factory);
                scheduleRepository = new ScheduleRepository(factory);
                roomRepository = new RoomRepository(factory);
                facultyLoadRepository = new FacultyLoadRepository(factory);
                settingsStore = new SystemSettingsStore(factory);
                int.TryParse(settingsStore.Get("FullTimeMaxUnits", "24"), out defaultMaxUnits);
                if (defaultMaxUnits <= 0) defaultMaxUnits = 24;

                loading = true;
                departmentFilter.Items.Clear();
                departmentFilter.Items.Add("All Departments");
                foreach (Department department in new DepartmentRepository(factory).GetAll().OrderBy(item => item.Name))
                    departmentFilter.Items.Add(department.Name);
                departmentFilter.SelectedIndex = 0;

                ReloadReportData();
                loading = false;
                SelectReport("Faculty Loading");
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Registrar reports could not be loaded.\n\n" + ex.Message,
                    "Registrar Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectReport(string kind)
        {
            reportKind = kind;
            SetTabState(tabFacultyLoading, kind == "Faculty Loading");
            SetTabState(tabRoomUtilization, kind == "Room Utilization");
            SetTabState(tabMasterSchedule, kind == "Master Schedule");
            SetTabState(tabConflictReport, kind == "Conflict Report");
            if (loaded) RefreshPreview();
        }

        private static void SetTabState(Button button, bool selected)
        {
            button.BackColor = selected ? Color.FromArgb(0, 79, 73) : Color.FromArgb(241, 244, 243);
            button.ForeColor = selected ? Color.White : Color.FromArgb(62, 73, 71);
            button.FlatAppearance.MouseOverBackColor = selected ? Color.FromArgb(0, 79, 73) : Color.FromArgb(227, 235, 232);
            ApplyRoundedRegion(button, 14);
        }

        private void RefreshPreview()
        {
            ReloadReportData();
            ReportSnapshot report = BuildReport(reportKind, SelectedDepartment());
            previewTitle.Text = reportKind + " Report Preview — " + AcademicTermText();
            previewSummary.Text = "Generated " + DateTime.Today.ToString("MMM d, yyyy", CultureInfo.CurrentCulture) + " · " + report.Summary;
            readyBadge.Text = "Ready to Export";
            BindGrid(report);
            LayoutContent();
        }

        // Reports deliberately reload their source records so a schedule, room, or
        // faculty-load change made elsewhere in the registrar workspace is reflected
        // immediately in the preview and in each export.
        private void ReloadReportData()
        {
            if (userRepository == null) return;
            faculty = userRepository.GetAll()
                .Where(user => user.GetRole() == UserRole.Faculty && user.IsActive)
                .OrderBy(user => user.FullName).ToList();
            facultyById = faculty.ToDictionary(user => user.UserId);
            subjects = subjectRepository.Search("", "", "", "");
            subjectsById = subjects.ToDictionary(subject => subject.SubjectId);
            schedules = scheduleRepository.GetAll();
            rooms = roomRepository.GetAll().Where(room => room.IsActive).OrderBy(room => room.Name).ToList();
        }

        private string SelectedDepartment()
        {
            string department = Convert.ToString(departmentFilter.SelectedItem);
            return string.Equals(department, "All Departments", StringComparison.OrdinalIgnoreCase) ? "" : department;
        }

        private string AcademicTermText()
        {
            string term = settingsStore == null ? "1st Sem 2026-2027" : settingsStore.Get("CurrentTerm", "1st Sem 2026-2027");
            string[] parts = (term ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string year = parts.LastOrDefault() ?? "2026-2027";
            string semester = parts.Length > 1 ? parts[0] + " " + parts[1] : "1st Semester";
            if (semester.Equals("1st Sem", StringComparison.OrdinalIgnoreCase)) semester = "1st Semester";
            if (semester.Equals("2nd Sem", StringComparison.OrdinalIgnoreCase)) semester = "2nd Semester";
            return "AY " + year.Replace('-', '–') + " (" + semester + ")";
        }

        private ReportSnapshot BuildReport(string kind, string department)
        {
            List<Schedule> scopedSchedules = schedules.Where(schedule =>
                string.IsNullOrWhiteSpace(department) ||
                (facultyById.ContainsKey(schedule.FacultyId) && string.Equals(facultyById[schedule.FacultyId].DepartmentName, department, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (kind == "Faculty Loading")
            {
                var report = new ReportSnapshot("Faculty ID", "Faculty Name", "Department", "Assigned Subjects", "Total Units", "Weekly Hours", "Overload");
                List<User> scopedFaculty = faculty.Where(user => string.IsNullOrWhiteSpace(department) ||
                    string.Equals(user.DepartmentName, department, StringComparison.OrdinalIgnoreCase)).ToList();
                int loadedFaculty = 0;
                foreach (User member in scopedFaculty)
                {
                    List<Schedule> assigned = schedules.Where(schedule => schedule.FacultyId == member.UserId).ToList();
                    int assignedSubjects = assigned.Select(schedule => schedule.SubjectId).Distinct().Count();
                    if (assignedSubjects > 0) loadedFaculty++;
                    decimal units = assigned.Sum(schedule => subjectsById.ContainsKey(schedule.SubjectId) ? subjectsById[schedule.SubjectId].Units : 0);
                    double hours = assigned.Sum(schedule => Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) * Math.Max(1, schedule.DayTokens().Count()));
                    int maxUnits = facultyLoadRepository.GetMaxUnits(member.UserId, defaultMaxUnits);
                    string overload = "None";
                    if (units > maxUnits)
                    {
                        string state = facultyLoadRepository.GetOverloadStatus(member.UserId);
                        overload = "+" + (units - maxUnits).ToString("0.#") + "u " + state;
                    }
                    report.Rows.Add(new ReportRow(
                        "FAC-" + member.UserId.ToString("0000"),
                        member.FullName,
                        string.IsNullOrWhiteSpace(member.DepartmentName) ? "Unassigned" : member.DepartmentName,
                        assignedSubjects.ToString(),
                        units.ToString("0.0", CultureInfo.CurrentCulture),
                        hours.ToString("0.#", CultureInfo.CurrentCulture) + " hrs",
                        overload));
                }
                int departmentCount = scopedFaculty.Select(user => user.DepartmentName).Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                report.Summary = loadedFaculty + " loaded faculty members across " + departmentCount + " departments";
                report.BadgeColumn = 6;
                return report;
            }

            if (kind == "Room Utilization")
            {
                var report = new ReportSnapshot("Room", "Room Type", "Capacity", "Scheduled Classes", "Assigned Subjects");
                foreach (RoomRecord room in rooms)
                {
                    List<Schedule> assigned = scopedSchedules.Where(schedule => string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    report.Rows.Add(new ReportRow(room.Name, room.RoomType, room.Capacity + " seats", assigned.Count.ToString(),
                        assigned.Count == 0 ? "—" : string.Join(", ", assigned.Select(schedule => schedule.SubjectCode).Distinct().OrderBy(code => code))));
                }
                report.Summary = rooms.Count + " active rooms · " + scopedSchedules.Count + " scheduled classes";
                return report;
            }

            if (kind == "Master Schedule")
            {
                var report = new ReportSnapshot("Subject", "Subject Title", "Section", "Faculty", "Days", "Time", "Room", "Status");
                foreach (Schedule schedule in scopedSchedules.OrderBy(item => item.Section).ThenBy(item => item.StartTime))
                    report.Rows.Add(new ReportRow(schedule.SubjectCode, schedule.SubjectTitle, schedule.Section,
                        schedule.FacultyName, schedule.Days, schedule.TimeText, schedule.Room, schedule.StatusText));
                report.Summary = scopedSchedules.Count + " class schedules";
                return report;
            }

            var conflicts = new ReportSnapshot("Issue Type", "Class & Section", "Faculty", "Room", "Day & Time", "Schedule Status");
            for (int i = 0; i < scopedSchedules.Count; i++)
            {
                for (int j = i + 1; j < scopedSchedules.Count; j++)
                {
                    Schedule first = scopedSchedules[i];
                    Schedule second = scopedSchedules[j];
                    if (!first.Overlaps(second)) continue;
                    var issueTypes = new List<string>();
                    if (string.Equals(first.Room, second.Room, StringComparison.OrdinalIgnoreCase)) issueTypes.Add("Room Collision");
                    if (first.FacultyId == second.FacultyId) issueTypes.Add("Faculty Overlap");
                    if (string.Equals(first.Section, second.Section, StringComparison.OrdinalIgnoreCase)) issueTypes.Add("Section Overlap");
                    if (issueTypes.Count == 0) continue;
                    string days = string.Join(", ", first.DayTokens().Intersect(second.DayTokens(), StringComparer.OrdinalIgnoreCase));
                    conflicts.Rows.Add(new ReportRow(string.Join("; ", issueTypes),
                        first.SubjectCode + " / " + first.Section + " ↔ " + second.SubjectCode + " / " + second.Section,
                        first.FacultyName + " / " + second.FacultyName,
                        first.Room + " / " + second.Room,
                        days + " " + first.StartTime.ToString(@"hh\:mm") + "–" + first.EndTime.ToString(@"hh\:mm"),
                        first.StatusText + " / " + second.StatusText));
                }
            }
            if (conflicts.Rows.Count == 0) conflicts.Rows.Add(new ReportRow("No overlaps found", "—", "—", "—", "—", "Clear"));
            conflicts.Summary = conflicts.Rows.Count == 1 && conflicts.Rows[0].Values[0] == "No overlaps found"
                ? "No schedule overlaps detected" : conflicts.Rows.Count + " schedule overlaps detected";
            return conflicts;
        }

        private void BindGrid(ReportSnapshot report)
        {
            previewGrid.SuspendLayout();
            previewGrid.Rows.Clear();
            previewGrid.Columns.Clear();
            float[] facultyWeights = { 10F, 18F, 26F, 12F, 10F, 12F, 12F };
            bool facultyReport = report.Headers.Length == facultyWeights.Length && report.Headers[0] == "Faculty ID";
            for (int columnIndex = 0; columnIndex < report.Headers.Length; columnIndex++)
            {
                string header = report.Headers[columnIndex];
                previewGrid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = header.Replace(" ", ""),
                    HeaderText = header,
                    FillWeight = facultyReport ? facultyWeights[columnIndex] : 100F / report.Headers.Length,
                    MinimumWidth = 62,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    ReadOnly = true
                });
                if (header == "Department")
                    previewGrid.Columns[columnIndex].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            foreach (ReportRow row in report.Rows)
            {
                int rowIndex = previewGrid.Rows.Add(row.Values);
                if (report.BadgeColumn >= 0)
                {
                    DataGridViewCell cell = previewGrid.Rows[rowIndex].Cells[report.BadgeColumn];
                    string value = Convert.ToString(cell.Value);
                    bool overload = value.StartsWith("+", StringComparison.Ordinal);
                    cell.Style.BackColor = overload ? Color.FromArgb(255, 242, 199) : Color.FromArgb(219, 252, 231);
                    cell.Style.ForeColor = overload ? Color.FromArgb(143, 70, 12) : Color.FromArgb(19, 101, 56);
                    cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    cell.Style.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
                }
            }
            previewGrid.ClearSelection();
            previewGrid.ResumeLayout(true);
        }

        private void ExportReport(bool pdf)
        {
            if (!loaded) return;
            RefreshPreview();
            ReportSnapshot report = BuildReport(reportKind, SelectedDepartment());
            string safeName = reportKind.Replace(" ", "") + "Report";
            using (var dialog = new SaveFileDialog
            {
                Filter = pdf ? "PDF document (*.pdf)|*.pdf" : "Excel Workbook (*.xls)|*.xls",
                FileName = safeName + (pdf ? ".pdf" : ".xls")
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                if (pdf)
                {
                    var lines = new List<string>
                    {
                        previewTitle.Text,
                        previewSummary.Text,
                        "Department: " + (string.IsNullOrEmpty(SelectedDepartment()) ? "All Departments" : SelectedDepartment()),
                        "",
                        string.Join(" | ", report.Headers)
                    };
                    lines.AddRange(report.Rows.Select(row => string.Join(" | ", row.Values)));
                    File.WriteAllBytes(dialog.FileName, CreatePdf(lines));
                }
                else
                {
                    File.WriteAllText(dialog.FileName, CreateExcelHtml(report), new UTF8Encoding(true));
                }
            }
            MessageBox.Show("Report exported successfully.", "Registrar Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string CreateExcelHtml(ReportSnapshot report)
        {
            var html = new StringBuilder();
            html.Append("<html><head><meta charset='utf-8'><style>body{font-family:Segoe UI,Arial;color:#1f2827}h2{color:#004f49}table{border-collapse:collapse}th,td{border:1px solid #c1cfcc;padding:8px;text-align:left}th{background:#f1f4f3}</style></head><body>");
            html.Append("<h2>").Append(HtmlEncode(previewTitle.Text)).Append("</h2><p>").Append(HtmlEncode(previewSummary.Text)).Append("</p>");
            html.Append("<table><thead><tr>");
            foreach (string header in report.Headers) html.Append("<th>").Append(HtmlEncode(header)).Append("</th>");
            html.Append("</tr></thead><tbody>");
            foreach (ReportRow row in report.Rows)
            {
                html.Append("<tr>");
                foreach (string value in row.Values) html.Append("<td>").Append(HtmlEncode(value)).Append("</td>");
                html.Append("</tr>");
            }
            html.Append("</tbody></table></body></html>");
            return html.ToString();
        }

        private static string HtmlEncode(string value)
        {
            return (value ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
                .Replace("\"", "&quot;").Replace("'", "&#39;");
        }

        private static byte[] CreatePdf(List<string> lines)
        {
            const int linesPerPage = 48;
            int pageCount = Math.Max(1, (int)Math.Ceiling(lines.Count / (double)linesPerPage));
            const int fontObject = 3;
            const int firstPageObject = 4;
            var objects = new List<string> { "<< /Type /Catalog /Pages 2 0 R >>", "", "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>" };
            var pageReferences = new List<string>();
            for (int page = 0; page < pageCount; page++)
            {
                int pageObject = firstPageObject + page * 2;
                int streamObject = pageObject + 1;
                pageReferences.Add(pageObject + " 0 R");
                List<string> pageLines = lines.Skip(page * linesPerPage).Take(linesPerPage).ToList();
                var content = new StringBuilder("BT /F1 10 Tf 40 760 Td ");
                for (int index = 0; index < pageLines.Count; index++)
                {
                    if (index > 0) content.Append("0 -15 Td ");
                    string text = pageLines[index] ?? "";
                    if (text.Length > 100) text = text.Substring(0, 100);
                    content.Append("(").Append(EscapePdf(text)).Append(") Tj ");
                }
                content.Append("ET");
                string stream = content.ToString();
                objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 " + fontObject + " 0 R >> >> /Contents " + streamObject + " 0 R >>");
                objects.Add("<< /Length " + Encoding.ASCII.GetByteCount(stream) + ">>\nstream\n" + stream + "\nendstream");
            }
            objects[1] = "<< /Type /Pages /Kids [" + string.Join(" ", pageReferences) + "] /Count " + pageCount + " >>";
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int> { 0 };
            foreach (string item in objects)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append(offsets.Count - 1).Append(" 0 obj\n").Append(item).Append("\nendobj\n");
            }
            int xref = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.Append("xref\n0 ").Append(offsets.Count).Append("\n0000000000 65535 f \n");
            for (int index = 1; index < offsets.Count; index++) pdf.Append(offsets[index].ToString("D10")).Append(" 00000 n \n");
            pdf.Append("trailer\n<< /Size ").Append(offsets.Count).Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscapePdf(string value)
        {
            return new string((value ?? "").Where(character => character >= 32 && character <= 126).ToArray())
                .Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control.Width < 2 || control.Height < 2) return;
            using (var path = new GraphicsPath())
            {
                int diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
                Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
        }

        private sealed class ReportSnapshot
        {
            public string[] Headers { get; private set; }
            public List<ReportRow> Rows { get; private set; }
            public string Summary { get; set; }
            public int BadgeColumn { get; set; }

            public ReportSnapshot(params string[] headers)
            {
                Headers = headers;
                Rows = new List<ReportRow>();
                BadgeColumn = -1;
            }
        }

        private sealed class ReportRow
        {
            public string[] Values { get; private set; }
            public ReportRow(params string[] values) { Values = values; }
        }
    }
}
