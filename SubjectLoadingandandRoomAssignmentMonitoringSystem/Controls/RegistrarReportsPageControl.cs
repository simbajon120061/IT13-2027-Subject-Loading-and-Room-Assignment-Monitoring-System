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
        private TableLayoutPanel reportCardsLayout;
        public RegistrarReportsPageControl()
        {
            InitializeComponent();
            InitializeReportAppearance();
            InitializeReportCards();
            Load += RegistrarReportsPageControl_Load;
            departmentFilter.SelectedIndexChanged += (sender, args) =>
            {
                if (!loading && loaded)
                    RefreshPreview();
            };
            tabFacultyLoading.Click += (sender, args) => SelectReport("Faculty Loading");
            tabRoomUtilization.Click += (sender, args) => SelectReport("Room Utilization");
            tabMasterSchedule.Click += (sender, args) => SelectReport("Master Schedule");
            tabConflictReport.Click += (sender, args) => SelectReport("Conflict Report");
            btnExportPdf.Click += (sender, args) => ExportReport(true);
            btnExportExcel.Click += (sender, args) => ExportReport(false);
            LayoutContent();
        }

        private void InitializeReportCards()
        {
            reportCardsLayout = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            for (int column = 0; column < 4; column++)
                reportCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            reportCardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            reportCardsLayout.Controls.Add(CreateReportCard("Faculty Loading Report", "Units, contact hours, and overload breakdown per faculty."), 0, 0);
            reportCardsLayout.Controls.Add(CreateReportCard("Room Utilization Report", "Hourly occupancy across classrooms and laboratories."), 1, 0);
            reportCardsLayout.Controls.Add(CreateReportCard("Master Class Schedule", "Complete published timetable by program and section."), 2, 0);
            reportCardsLayout.Controls.Add(CreateReportCard("Conflict Audit Report", "Verification log of resolved faculty, room, and section overlaps."), 3, 0);
            pageCanvas.Controls.Add(reportCardsLayout);
            reportCardsLayout.BringToFront();
        }

        private RoundedPanel CreateReportCard(string title, string description)
        {
            var card = new RoundedPanel
            {
                BackColor = Color.White,
                BorderColor = Color.FromArgb(193, 207, 204),
                CornerRadius = 8,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 10),
                Padding = new Padding(17, 14, 17, 12),
                Tag = title
            };
            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 40, 39),
                Location = new Point(17, 13),
                Size = new Size(250, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            var descriptionLabel = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Location = new Point(17, 43),
                Size = new Size(250, 45),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            var exportButton = new Button
            {
                Text = "Export PDF / CSV",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 79, 73),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(17, 104),
                Size = new Size(250, 34),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                Tag = title
            };
            exportButton.FlatAppearance.BorderSize = 0;
            exportButton.Click += ExportCardButton_Click;
            ApplyRoundedRegion(exportButton, 7);
            card.Controls.Add(exportButton);
            card.Controls.Add(descriptionLabel);
            card.Controls.Add(titleLabel);
            card.SizeChanged += (sender, args) =>
            {
                int contentWidth = Math.Max(100, card.ClientSize.Width - 34);
                titleLabel.Width = contentWidth;
                descriptionLabel.Width = contentWidth;
                exportButton.SetBounds(17, Math.Max(88, card.ClientSize.Height - 48), contentWidth, 34);
                ApplyRoundedRegion(exportButton, 7);
            };
            return card;
        }

        private void ExportCardButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
                return;
            string report = Convert.ToString(button.Tag);
            var menu = new ContextMenuStrip();
            menu.Items.Add("Export as PDF", null, (menuSender, args) => ExportCardReport(report, true));
            menu.Items.Add("Export as CSV", null, (menuSender, args) => ExportCardReport(report, false));
            menu.Show(button, new Point(0, button.Height));
        }

        private void ExportCardReport(string title, bool pdf)
        {
            try
            {
                CardReportData data = BuildCardReport(title);
                string safeName = string.Concat(title.Where(character => !Path.GetInvalidFileNameChars().Contains(character))).Replace(' ', '_');
                using (var dialog = new SaveFileDialog
                {
                    Filter = pdf ? "PDF document (*.pdf)|*.pdf" : "CSV file (*.csv)|*.csv",
                    FileName = safeName + (pdf ? ".pdf" : ".csv")
                }

                )
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                        return;
                    if (pdf)
                    {
                        var lines = new List<string>
                        {
                            title,
                            "Generated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                            "",
                            string.Join(" | ", data.Headers)
                        };
                        lines.AddRange(data.Rows.Select(row => string.Join(" | ", row)));
                        File.WriteAllBytes(dialog.FileName, CreatePdf(lines));
                    }
                    else
                    {
                        var csv = new StringBuilder();
                        csv.AppendLine(string.Join(",", data.Headers.Select(EscapeCsv)));
                        foreach (string[] row in data.Rows)
                            csv.AppendLine(string.Join(",", row.Select(EscapeCsv)));
                        File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
                    }
                }

                MessageBox.Show("Report exported successfully.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The report could not be exported.\n\n" + ex.Message, "Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private CardReportData BuildCardReport(string title)
        {
            if (title == "Faculty Loading Report")
            {
                var data = new CardReportData("Faculty", "Department", "Classes", "Assigned Units", "Maximum Units", "Load Status");
                foreach (User member in faculty.OrderBy(item => item.FullName))
                {
                    List<Schedule> assigned = schedules.Where(item => item.FacultyId == member.UserId).ToList();
                    int units = assigned.GroupBy(item => item.LoadKey).Select(group => group.First()).Sum(item => subjectsById.ContainsKey(item.SubjectId) ? subjectsById[item.SubjectId].Units : 0);
                    int maximum = facultyLoadRepository.GetMaxUnits(member.UserId, defaultMaxUnits);
                    data.Rows.Add(new[] { member.FullName, member.DepartmentName ?? "", assigned.Count.ToString(), units.ToString(), maximum.ToString(), units > maximum ? "Over Limit" : "Within Limit" });
                }

                return data;
            }

            if (title == "Room Utilization Report")
            {
                var data = new CardReportData("Room", "Type", "Capacity", "Scheduled Classes", "Availability");
                foreach (RoomRecord room in rooms.OrderBy(item => item.Name))
                {
                    int assigned = schedules.Count(item => string.Equals(item.Room, room.Name, StringComparison.OrdinalIgnoreCase));
                    data.Rows.Add(new[] { room.Name, room.RoomType, room.Capacity.ToString(), assigned.ToString(), assigned == 0 ? "No scheduled classes" : "In use by scheduled classes" });
                }

                return data;
            }

            if (title == "Master Class Schedule")
            {
                var data = new CardReportData("Subject", "Title", "Section", "Faculty", "Days", "Time", "Room", "Status");
                foreach (Schedule item in schedules.OrderBy(item => item.Section).ThenBy(item => item.StartTime))
                    data.Rows.Add(new[] { item.SubjectCode, item.SubjectTitle, item.Section, item.FacultyName, item.Days, item.TimeText, item.Room, item.StatusText });
                return data;
            }

            var audit = new CardReportData("Issue", "Class 1", "Class 2", "Overlapping Time", "Schedule Status");
            for (int i = 0; i < schedules.Count; i++)
            {
                for (int j = i + 1; j < schedules.Count; j++)
                {
                    Schedule first = schedules[i];
                    Schedule second = schedules[j];
                    if (!first.Overlaps(second))
                        continue;
                    var issues = new List<string>();
                    if (!string.IsNullOrWhiteSpace(first.Room) && string.Equals(first.Room, second.Room, StringComparison.OrdinalIgnoreCase))
                        issues.Add("Room collision");
                    if (first.FacultyId > 0 && first.FacultyId == second.FacultyId)
                        issues.Add("Faculty overlap");
                    if (string.Equals(first.Section, second.Section, StringComparison.OrdinalIgnoreCase))
                        issues.Add("Section overlap");
                    if (issues.Count == 0)
                        continue;
                    audit.Rows.Add(new[] { string.Join("; ", issues), first.SubjectCode + " / " + first.Section + " / " + first.Room, second.SubjectCode + " / " + second.Section + " / " + second.Room, string.Join(", ", first.DayTokens().Intersect(second.DayTokens(), StringComparer.OrdinalIgnoreCase)) + " " + first.StartTime.ToString(@"hh\:mm") + "–" + first.EndTime.ToString(@"hh\:mm"), first.StatusText + " / " + second.StatusText });
                }
            }

            if (audit.Rows.Count == 0)
                audit.Rows.Add(new[] { "No overlaps found", "", "", "", "" });
            return audit;
        }

        private static string EscapeCsv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        private sealed class CardReportData
        {
            public string[] Headers { get; private set; }
            public List<string[]> Rows { get; private set; }

            public CardReportData(params string[] headers)
            {
                Headers = headers;
                Rows = new List<string[]>();
            }
        }

        private void RegistrarReportsPageControl_Load(object sender, EventArgs e)
        {
            if (loaded)
                return;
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
                if (defaultMaxUnits <= 0)
                    defaultMaxUnits = 24;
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
                MessageBox.Show("Registrar reports could not be loaded.\n\n" + ex.Message, "Registrar Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectReport(string kind)
        {
            reportKind = kind;
            SetTabState(tabFacultyLoading, kind == "Faculty Loading");
            SetTabState(tabRoomUtilization, kind == "Room Utilization");
            SetTabState(tabMasterSchedule, kind == "Master Schedule");
            SetTabState(tabConflictReport, kind == "Conflict Report");
            if (loaded)
                RefreshPreview();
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
            if (userRepository == null)
                return;
            faculty = userRepository.GetAll().Where(user => user.GetRole() == UserRole.Faculty && user.IsActive).OrderBy(user => user.FullName).ToList();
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
            if (semester.Equals("1st Sem", StringComparison.OrdinalIgnoreCase))
                semester = "1st Semester";
            if (semester.Equals("2nd Sem", StringComparison.OrdinalIgnoreCase))
                semester = "2nd Semester";
            return "AY " + year.Replace('-', '–') + " (" + semester + ")";
        }

        private ReportSnapshot BuildReport(string kind, string department)
        {
            List<Schedule> scopedSchedules = schedules.Where(schedule => string.IsNullOrWhiteSpace(department) || (facultyById.ContainsKey(schedule.FacultyId) && string.Equals(facultyById[schedule.FacultyId].DepartmentName, department, StringComparison.OrdinalIgnoreCase))).ToList();
            if (kind == "Faculty Loading")
            {
                var report = new ReportSnapshot("Faculty ID", "Faculty Name", "Department", "Assigned Subjects", "Total Units", "Weekly Hours", "Overload");
                List<User> scopedFaculty = faculty.Where(user => string.IsNullOrWhiteSpace(department) || string.Equals(user.DepartmentName, department, StringComparison.OrdinalIgnoreCase)).ToList();
                int loadedFaculty = 0;
                foreach (User member in scopedFaculty)
                {
                    List<Schedule> assigned = schedules.Where(schedule => schedule.FacultyId == member.UserId).ToList();
                    int assignedSubjects = assigned.Select(schedule => schedule.SubjectId).Distinct().Count();
                    if (assignedSubjects > 0)
                        loadedFaculty++;
                    decimal units = assigned.GroupBy(item => item.LoadKey).Select(group => group.First()).Sum(schedule => subjectsById.ContainsKey(schedule.SubjectId) ? subjectsById[schedule.SubjectId].Units : 0);
                    double hours = assigned.Sum(schedule => Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) * Math.Max(1, schedule.DayTokens().Count()));
                    int maxUnits = facultyLoadRepository.GetMaxUnits(member.UserId, defaultMaxUnits);
                    string overload = "None";
                    if (units > maxUnits)
                    {
                        string state = facultyLoadRepository.GetOverloadStatus(member.UserId);
                        overload = "+" + (units - maxUnits).ToString("0.#") + "u " + state;
                    }

                    report.Rows.Add(new ReportRow("FAC-" + member.UserId.ToString("0000"), member.FullName, string.IsNullOrWhiteSpace(member.DepartmentName) ? "Unassigned" : member.DepartmentName, assignedSubjects.ToString(), units.ToString("0.0", CultureInfo.CurrentCulture), hours.ToString("0.#", CultureInfo.CurrentCulture) + " hrs", overload));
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
                    report.Rows.Add(new ReportRow(room.Name, room.RoomType, room.Capacity + " seats", assigned.Count.ToString(), assigned.Count == 0 ? "—" : string.Join(", ", assigned.Select(schedule => schedule.SubjectCode).Distinct().OrderBy(code => code))));
                }

                report.Summary = rooms.Count + " active rooms · " + scopedSchedules.Count + " scheduled classes";
                return report;
            }

            if (kind == "Master Schedule")
            {
                var report = new ReportSnapshot("Subject", "Subject Title", "Section", "Faculty", "Days", "Time", "Room", "Status");
                foreach (Schedule schedule in scopedSchedules.OrderBy(item => item.Section).ThenBy(item => item.StartTime))
                    report.Rows.Add(new ReportRow(schedule.SubjectCode, schedule.SubjectTitle, schedule.Section, schedule.FacultyName, schedule.Days, schedule.TimeText, schedule.Room, schedule.StatusText));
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
                    if (!first.Overlaps(second))
                        continue;
                    var issueTypes = new List<string>();
                    if (!string.IsNullOrWhiteSpace(first.Room) && string.Equals(first.Room, second.Room, StringComparison.OrdinalIgnoreCase))
                        issueTypes.Add("Room Collision");
                    if (first.FacultyId > 0 && first.FacultyId == second.FacultyId)
                        issueTypes.Add("Faculty Overlap");
                    if (string.Equals(first.Section, second.Section, StringComparison.OrdinalIgnoreCase))
                        issueTypes.Add("Section Overlap");
                    if (issueTypes.Count == 0)
                        continue;
                    string days = string.Join(", ", first.DayTokens().Intersect(second.DayTokens(), StringComparer.OrdinalIgnoreCase));
                    conflicts.Rows.Add(new ReportRow(string.Join("; ", issueTypes), first.SubjectCode + " / " + first.Section + " ↔ " + second.SubjectCode + " / " + second.Section, first.FacultyName + " / " + second.FacultyName, first.Room + " / " + second.Room, days + " " + first.StartTime.ToString(@"hh\:mm") + "–" + first.EndTime.ToString(@"hh\:mm"), first.StatusText + " / " + second.StatusText));
                }
            }

            if (conflicts.Rows.Count == 0)
                conflicts.Rows.Add(new ReportRow("No overlaps found", "—", "—", "—", "—", "Clear"));
            conflicts.Summary = conflicts.Rows.Count == 1 && conflicts.Rows[0].Values[0] == "No overlaps found" ? "No schedule overlaps detected" : conflicts.Rows.Count + " schedule overlaps detected";
            return conflicts;
        }

        private void ExportReport(bool pdf)
        {
            if (!loaded)
                return;
            RefreshPreview();
            ReportSnapshot report = BuildReport(reportKind, SelectedDepartment());
            string safeName = reportKind.Replace(" ", "") + "Report";
            using (var dialog = new SaveFileDialog
            {
                Filter = pdf ? "PDF document (*.pdf)|*.pdf" : "Excel Workbook (*.xls)|*.xls",
                FileName = safeName + (pdf ? ".pdf" : ".xls")
            }

            )
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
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
            foreach (string header in report.Headers)
                html.Append("<th>").Append(HtmlEncode(header)).Append("</th>");
            html.Append("</tr></thead><tbody>");
            foreach (ReportRow row in report.Rows)
            {
                html.Append("<tr>");
                foreach (string value in row.Values)
                    html.Append("<td>").Append(HtmlEncode(value)).Append("</td>");
                html.Append("</tr>");
            }

            html.Append("</tbody></table></body></html>");
            return html.ToString();
        }

        private static string HtmlEncode(string value)
        {
            return (value ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&#39;");
        }

        private static byte[] CreatePdf(List<string> lines)
        {
            const int linesPerPage = 48;
            int pageCount = Math.Max(1, (int)Math.Ceiling(lines.Count / (double)linesPerPage));
            const int fontObject = 3;
            const int firstPageObject = 4;
            var objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>"
            };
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
                    if (index > 0)
                        content.Append("0 -15 Td ");
                    string text = pageLines[index] ?? "";
                    if (text.Length > 100)
                        text = text.Substring(0, 100);
                    content.Append("(").Append(EscapePdf(text)).Append(") Tj ");
                }

                content.Append("ET");
                string stream = content.ToString();
                objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 " + fontObject + " 0 R >> >> /Contents " + streamObject + " 0 R >>");
                objects.Add("<< /Length " + Encoding.ASCII.GetByteCount(stream) + ">>\nstream\n" + stream + "\nendstream");
            }

            objects[1] = "<< /Type /Pages /Kids [" + string.Join(" ", pageReferences) + "] /Count " + pageCount + " >>";
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int>
            {
                0
            };
            foreach (string item in objects)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append(offsets.Count - 1).Append(" 0 obj\n").Append(item).Append("\nendobj\n");
            }

            int xref = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.Append("xref\n0 ").Append(offsets.Count).Append("\n0000000000 65535 f \n");
            for (int index = 1; index < offsets.Count; index++)
                pdf.Append(offsets[index].ToString("D10")).Append(" 00000 n \n");
            pdf.Append("trailer\n<< /Size ").Append(offsets.Count).Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscapePdf(string value)
        {
            return new string ((value ?? "").Where(character => character >= 32 && character <= 126).ToArray()).Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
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

            public ReportRow(params string[] values)
            {
                Values = values;
            }
        }
    }
}
