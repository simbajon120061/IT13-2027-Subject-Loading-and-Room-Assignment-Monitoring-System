using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class AdminReportsControl : UserControl
    {
        private UserRepository userRepository;
        private SubjectRepository subjectRepository;
        private ScheduleRepository scheduleRepository;
        private List<ReportRow> reportRows = new List<ReportRow>();
        private bool loading;
        private Label lblSummaryTitle;
        private Label lblFacultyCount;
        private Label lblTotalUnits;
        private Label lblWeekHours;
        private Label lblOverloads;
        private List<DepartmentSummaryRow> departmentRows = new List<DepartmentSummaryRow>();
        private List<RoomUtilizationRow> roomRows = new List<RoomUtilizationRow>();
        private List<MasterScheduleRow> scheduleRows = new List<MasterScheduleRow>();

        public AdminReportsControl()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                ConfigureControls();
                departmentRows.Add(new DepartmentSummaryRow { Department = "Computer Science", SubjectsOffered = 12, FacultyLoaded = "14 / 14", AverageUnits = "18.5 units", Overloads = "1" });
                departmentRows.Add(new DepartmentSummaryRow { Department = "Information Technology", SubjectsOffered = 9, FacultyLoaded = "11 / 12", AverageUnits = "16.0 units", Overloads = "0" });
                departmentRows.Add(new DepartmentSummaryRow { Department = "Computer Engineering", SubjectsOffered = 8, FacultyLoaded = "9 / 9", AverageUnits = "17.2 units", Overloads = "0" });
                metricLoadValue.Text = "92.9%"; metricLoadNote.Text = "34 of 35 faculty assigned";
                metricRoomValue.Text = "75.0%"; metricRoomNote.Text = "18 of 24 active rooms scheduled";
                metricScheduleValue.Text = "84%"; metricScheduleNote.Text = "42 published of 50 class schedules";
                ApplyReportView();
                return;
            }

            userRepository = new UserRepository(DbConnectionFactory.Default);
            subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
            scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
            ConfigureControls();
            Load += AdminReportsControl_Load;
        }

        private void ConfigureControls()
        {
            lblReportType.Text = "Report Summary";
            CreateSummaryLabels();
            cmbPerFaculty.Items.Add("Department Summary");
            cmbPerFaculty.Items.Add("Per Faculty");
            cmbPerFaculty.Items.Add("Room Utilization");
            cmbPerFaculty.Items.Add("Master Schedule");
            cmbPerFaculty.SelectedIndex = 0;
            cmbPerFaculty.SelectedIndexChanged += (sender, e) => { if (!loading && IsHandleCreated) ApplyReportView(); };
            cmbPerFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            btnGenerateReport.Click += (sender, e) => LoadReport();
            btnExportExcel.Click += (sender, e) => ExportExcel();
            btnExportPDF.Click += (sender, e) => ExportPdf();
            comboBox2.SelectedIndexChanged += (sender, e) =>
            {
                if (!loading && IsHandleCreated) LoadReport();
            };

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colFacullty.DataPropertyName = "Faculty";
            colDepartment.DataPropertyName = "Department";
            colSubjects.DataPropertyName = "Subjects";
            colUnits.DataPropertyName = "Units";
            colHours.DataPropertyName = "Hours";
            colMaxUnits.DataPropertyName = "MaxUnits";
            colStatus.DataPropertyName = "Status";

            StyleGrid();
            SizeChanged += (s, e) => LayoutReport();
        }

        private void UpdateReportMetrics(List<Schedule> schedules)
        {
            int loaded = reportRows.Count(row => row.Subjects > 0); int total = reportRows.Count;
            metricLoadValue.Text = total == 0 ? "0%" : (100.0 * loaded / total).ToString("0.0") + "%";
            metricLoadNote.Text = loaded + " of " + total + " faculty assigned";
            List<RoomRecord> rooms = new RoomRepository(DbConnectionFactory.Default).GetAll().Where(room => room.IsActive).ToList();
            int used = schedules.Select(item => item.Room).Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            metricRoomValue.Text = rooms.Count == 0 ? "0%" : (100.0 * Math.Min(used, rooms.Count) / rooms.Count).ToString("0.0") + "%";
            metricRoomNote.Text = used + " of " + rooms.Count + " active rooms scheduled";
            int published = schedules.Count(item => item.StatusText == "Published");
            metricScheduleValue.Text = schedules.Count == 0 ? "0%" : (100.0 * published / schedules.Count).ToString("0") + "%";
            metricScheduleNote.Text = published + " published of " + schedules.Count + " class schedules";
        }

        private List<DepartmentSummaryRow> BuildDepartmentRows(List<Subject> subjects)
        {
            List<Department> departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
            string selected = Convert.ToString(comboBox2.SelectedItem); bool all = string.IsNullOrWhiteSpace(selected) || selected == "All Departments";
            return departments.Where(d => all || string.Equals(d.Name, selected, StringComparison.OrdinalIgnoreCase)).Select(d =>
            {
                List<ReportRow> rows = reportRows.Where(r => string.Equals(r.Department, d.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                return new DepartmentSummaryRow { Department=d.Name, SubjectsOffered=subjects.Count(x => x.DepartmentId==d.DepartmentId),
                    FacultyLoaded=rows.Count(x => x.Subjects>0) + " / " + rows.Count,
                    AverageUnits=(rows.Count==0 ? 0 : rows.Average(x => x.UnitValue)).ToString("0.0") + " units",
                    Overloads=rows.Count(x => x.Status=="Conflict" || x.Status=="Overload").ToString() };
            }).ToList();
        }

        private bool IsDepartmentSummary() { return string.Equals(Convert.ToString(cmbPerFaculty.SelectedItem), "Department Summary", StringComparison.OrdinalIgnoreCase); }
        private bool IsRoomUtilization() { return string.Equals(Convert.ToString(cmbPerFaculty.SelectedItem), "Room Utilization", StringComparison.OrdinalIgnoreCase); }
        private bool IsMasterSchedule() { return string.Equals(Convert.ToString(cmbPerFaculty.SelectedItem), "Master Schedule", StringComparison.OrdinalIgnoreCase); }

        private void ApplyReportView()
        {
            dataGridView1.DataSource = null; dataGridView1.Columns.Clear();
            if (IsDepartmentSummary())
            {
                AddReportColumn("Department", "Department"); AddReportColumn("SubjectsOffered", "Subjects Offered");
                AddReportColumn("FacultyLoaded", "Faculty Loaded"); AddReportColumn("AverageUnits", "Avg. Units"); AddReportColumn("Overloads", "Overloads");
                dataGridView1.DataSource = departmentRows; lblFacultyLoadingReport.Text = "Departmental Faculty Loading & Room Summary";
            }
            else if (IsRoomUtilization())
            {
                AddReportColumn("Room", "Room"); AddReportColumn("Type", "Room Type"); AddReportColumn("Capacity", "Capacity");
                AddReportColumn("ScheduledClasses", "Scheduled Classes"); AddReportColumn("WeeklyHours", "Weekly Hours"); AddReportColumn("Utilization", "Utilization");
                dataGridView1.DataSource = roomRows; lblFacultyLoadingReport.Text = "Room Utilization Report";
            }
            else if (IsMasterSchedule())
            {
                AddReportColumn("Subject", "Subject"); AddReportColumn("Section", "Section"); AddReportColumn("Faculty", "Faculty");
                AddReportColumn("Schedule", "Days & Time"); AddReportColumn("Room", "Room"); AddReportColumn("Status", "Status");
                dataGridView1.DataSource = scheduleRows; lblFacultyLoadingReport.Text = "Master Class Schedule";
            }
            else
            {
                AddReportColumn("Faculty", "Faculty"); AddReportColumn("Department", "Department"); AddReportColumn("Subjects", "Subjects");
                AddReportColumn("Units", "Units"); AddReportColumn("Hours", "Hours/week"); AddReportColumn("MaxUnits", "Max Units"); AddReportColumn("Status", "Status");
                dataGridView1.DataSource = reportRows; lblFacultyLoadingReport.Text = "Faculty Loading Report";
            }
            StyleGrid(); LayoutReport();
        }

        private void AddReportColumn(string property, string header)
        { dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { Name=property, DataPropertyName=property, HeaderText=header, SortMode=DataGridViewColumnSortMode.Automatic }); }

        private sealed class DepartmentSummaryRow
        { public string Department { get; set; } public int SubjectsOffered { get; set; } public string FacultyLoaded { get; set; } public string AverageUnits { get; set; } public string Overloads { get; set; } }

        private void CreateSummaryLabels()
        {
            lblSummaryTitle = CreateSummaryLabel("Faculty Loading Summary", true, 52);
            lblFacultyCount = CreateSummaryLabel("Faculty: 0", false, 105);
            lblTotalUnits = CreateSummaryLabel("Total Units: 0.0", false, 145);
            lblWeekHours = CreateSummaryLabel("Week Hours: 0.0", false, 185);
            lblOverloads = CreateSummaryLabel("Overloads: 0", false, 225);
        }

        private Label CreateSummaryLabel(string text, bool title, int top)
        {
            var label = new Label
            {
                AutoSize = true,
                Text = text,
                Location = new System.Drawing.Point(20, top),
                Font = new System.Drawing.Font("Microsoft Sans Serif", title ? 12F : 10F,
                    title ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular)
            };
            panel1.Controls.Add(label);
            return label;
        }

        private void AdminReportsControl_Load(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
                comboBox2.Items.Clear();
                comboBox2.Items.Add("All Departments");
                foreach (string department in faculty.Select(user => user.DepartmentName)
                    .Where(department => !string.IsNullOrWhiteSpace(department))
                    .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(department => department))
                    comboBox2.Items.Add(department);
                comboBox2.SelectedIndex = 0;
                loading = false;
                LoadReport();
            }
            catch (Exception ex)
            {
                loading = false;
                ShowReportError(ex);
            }
        }

        private void LoadReport()
        {
            try
            {
                List<User> faculty = userRepository.Search("", UserRole.Faculty, null);
                List<Subject> subjects = subjectRepository.Search("", "", "", "");
                List<Schedule> schedules = scheduleRepository.GetAll();
                Dictionary<int, Subject> subjectById = subjects.ToDictionary(subject => subject.SubjectId);
                var loadLimits = new FacultyLoadRepository(DbConnectionFactory.Default);
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                int defaultMaxUnits;
                if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMaxUnits)) defaultMaxUnits = 24;
                string department = Convert.ToString(comboBox2.SelectedItem);
                if (string.IsNullOrWhiteSpace(department) || department == "All Departments") department = "";

                reportRows = faculty
                    .Where(user => string.IsNullOrEmpty(department) ||
                                   string.Equals(user.DepartmentName, department, StringComparison.OrdinalIgnoreCase))
                    .Select(user => CreateReportRow(user, schedules, subjectById,
                        loadLimits.GetMaxUnits(user.UserId, defaultMaxUnits)))
                    .OrderBy(row => row.Faculty)
                    .ToList();

                int totalClasses = schedules.Count(schedule => reportRows.Any(row => row.FacultyId == schedule.FacultyId));
                decimal totalUnits = reportRows.Sum(row => row.UnitValue);
                double totalHours = reportRows.Sum(row => Convert.ToDouble(row.Hours));
                int overloads = reportRows.Count(row => row.Status == "Conflict" || row.Status == "Overload");
                lblSummaryTitle.Text = string.IsNullOrEmpty(department)
                    ? "All Departments" : department + " Summary";
                lblFacultyCount.Text = "Faculty: " + reportRows.Count;
                lblTotalUnits.Text = "Total Units: " + totalUnits.ToString("0.0");
                lblWeekHours.Text = "Week Hours: " + totalHours.ToString("0.0");
                lblOverloads.Text = "Overloads: " + overloads;
                departmentRows = BuildDepartmentRows(subjects);
                List<RoomRecord> rooms = new RoomRepository(DbConnectionFactory.Default).GetAll().Where(room => room.IsActive).ToList();
                roomRows = rooms.Select(room =>
                {
                    List<Schedule> assigned = schedules.Where(schedule => string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    double weeklyHours = assigned.Sum(schedule => Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) * Math.Max(1, schedule.DayTokens().Count()));
                    return new RoomUtilizationRow { Room = room.Name, Type = room.RoomType, Capacity = room.Capacity == 0 ? "Not set" : room.Capacity.ToString(), ScheduledClasses = assigned.Count, WeeklyHours = weeklyHours.ToString("0.0"), Utilization = (weeklyHours / 40.0 * 100).ToString("0") + "%" };
                }).OrderBy(row => row.Room).ToList();
                scheduleRows = schedules.Where(schedule => string.IsNullOrEmpty(department) ||
                    (subjectById.ContainsKey(schedule.SubjectId) && string.Equals(subjectById[schedule.SubjectId].DepartmentName, department, StringComparison.OrdinalIgnoreCase)))
                    .OrderBy(schedule => schedule.SubjectCode).ThenBy(schedule => schedule.Section).Select(schedule => new MasterScheduleRow
                    {
                        Subject = schedule.SubjectCode + " — " + schedule.SubjectTitle, Section = schedule.Section, Faculty = schedule.FacultyName,
                        Schedule = schedule.Days + " " + schedule.TimeText, Room = schedule.RoomText, Status = schedule.StatusText
                    }).ToList();
                UpdateReportMetrics(schedules);
                ApplyReportView();

                lblFacultyLoadingReportResult.Text = string.Format(
                    "Generated {0:G} | Faculty: {1} | Classes: {2} | Total units: {3:0.0} | Filter: {4}",
                    DateTime.Now, reportRows.Count, totalClasses, totalUnits,
                    string.IsNullOrEmpty(department) ? "All Departments" : department);

                LayoutReport();
            }
            catch (Exception ex)
            {
                ShowReportError(ex);
            }
        }

        private static ReportRow CreateReportRow(User user, List<Schedule> schedules,
            Dictionary<int, Subject> subjectById, int maxUnits)
        {
            List<Schedule> facultySchedules = schedules.Where(schedule => schedule.FacultyId == user.UserId).ToList();
            decimal units = facultySchedules.Sum(schedule =>
                subjectById.ContainsKey(schedule.SubjectId) ? subjectById[schedule.SubjectId].Units : 0);
            double hours = facultySchedules.Sum(schedule =>
                Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) *
                Math.Max(1, schedule.DayTokens().Count()));
            bool hasConflict = facultySchedules.Any(schedule => schedule.StatusText == "Conflict");
            return new ReportRow
            {
                FacultyId = user.UserId,
                Faculty = user.FullName,
                Department = string.IsNullOrWhiteSpace(user.DepartmentName) ? "Unassigned" : user.DepartmentName,
                Subjects = facultySchedules.Select(schedule => schedule.SubjectId).Distinct().Count(),
                UnitValue = units,
                Units = units.ToString("0.0"),
                Hours = hours.ToString("0.0"),
                MaxUnits = maxUnits.ToString(),
                Status = hasConflict ? "Conflict" : units > maxUnits ? "Overload" : facultySchedules.Count == 0 ? "No Classes" : "Active"
            };
        }

        private void ExportExcel()
        {
            if (!EnsureRowsForExport()) return;
            using (var dialog = new SaveFileDialog { Filter = "Excel Workbook (*.xls)|*.xls", FileName = "FacultyLoadingReport.xls" })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                var html = new StringBuilder();
                html.Append("<html><head><meta charset='utf-8'></head><body>");
                html.Append("<h2>").Append(HtmlEncode(lblFacultyLoadingReport.Text)).Append("</h2>");
                html.Append("<p>").Append(HtmlEncode(lblFacultyLoadingReportResult.Text)).Append("</p>");
                html.Append("<table border='1'><tr>");
                foreach (string header in ExportHeaders()) html.Append("<th>").Append(HtmlEncode(header)).Append("</th>");
                html.Append("</tr>");
                foreach (string[] row in ExportRows()) { html.Append("<tr>"); foreach (string cell in row) html.Append("<td>").Append(HtmlEncode(cell)).Append("</td>"); html.Append("</tr>"); }

                html.Append("</table></body></html>");
                File.WriteAllText(dialog.FileName, html.ToString(), Encoding.UTF8);
                MessageBox.Show("Excel report exported successfully.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ExportPdf()
        {
            if (!EnsureRowsForExport()) return;
            using (var dialog = new SaveFileDialog { Filter = "PDF document (*.pdf)|*.pdf", FileName = "FacultyLoadingReport.pdf" })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                List<string> lines = new List<string>
                {
                    lblFacultyLoadingReport.Text,
                    lblFacultyLoadingReportResult.Text,
                    "",
                    string.Join(" | ", ExportHeaders())
                };
                lines.AddRange(ExportRows().Select(row => string.Join(" | ", row)));
                File.WriteAllBytes(dialog.FileName, CreatePdf(lines));
                MessageBox.Show("PDF report exported successfully.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool EnsureRowsForExport()
        {
            if (ExportRows().Count > 0) return true;
            MessageBox.Show("Generate a report before exporting.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private string[] ExportHeaders()
        {
            if (IsDepartmentSummary()) return new[] { "Department", "Subjects Offered", "Faculty Loaded", "Avg. Units", "Overloads" };
            if (IsRoomUtilization()) return new[] { "Room", "Room Type", "Capacity", "Scheduled Classes", "Weekly Hours", "Utilization" };
            if (IsMasterSchedule()) return new[] { "Subject", "Section", "Faculty", "Days & Time", "Room", "Status" };
            return new[] { "Faculty", "Department", "Subjects", "Units", "Hours/week", "Max Units", "Status" };
        }

        private List<string[]> ExportRows()
        {
            if (IsDepartmentSummary()) return departmentRows.Select(row => new[] { row.Department, row.SubjectsOffered.ToString(), row.FacultyLoaded, row.AverageUnits, row.Overloads }).ToList();
            if (IsRoomUtilization()) return roomRows.Select(row => new[] { row.Room, row.Type, row.Capacity, row.ScheduledClasses.ToString(), row.WeeklyHours, row.Utilization }).ToList();
            if (IsMasterSchedule()) return scheduleRows.Select(row => new[] { row.Subject, row.Section, row.Faculty, row.Schedule, row.Room, row.Status }).ToList();
            return reportRows.Select(row => new[] { row.Faculty, row.Department, row.Subjects.ToString(), row.Units, row.Hours, row.MaxUnits, row.Status }).ToList();
        }

        private static string HtmlEncode(string value)
        {
            return (value ?? "").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
                .Replace("\"", "&quot;");
        }

        private static byte[] CreatePdf(List<string> lines)
        {
            var content = new StringBuilder("BT /F1 11 Tf 40 760 Td ");
            int line = 0;
            foreach (string value in lines.Take(48))
            {
                if (line > 0) content.Append("0 -15 Td ");
                content.Append("(").Append(EscapePdf(value)).Append(") Tj ");
                line++;
            }
            content.Append("ET");
            string stream = content.ToString();
            string[] objects =
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
                "<< /Length " + Encoding.ASCII.GetByteCount(stream) + " >>\nstream\n" + stream + "\nendstream"
            };
            var pdf = new StringBuilder("%PDF-1.4\n");
            var offsets = new List<int> { 0 };
            foreach (string obj in objects)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.Append(offsets.Count - 1).Append(" 0 obj\n").Append(obj).Append("\nendobj\n");
            }
            int xref = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.Append("xref\n0 6\n0000000000 65535 f \n");
            for (int i = 1; i < offsets.Count; i++) pdf.Append(offsets[i].ToString("D10")).Append(" 00000 n \n");
            pdf.Append("trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscapePdf(string value)
        {
            return new string((value ?? "").Where(character => character >= 32 && character <= 126).ToArray())
                .Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        }

        private void StyleGrid()
        {
            DataGridView g = dataGridView1;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = AdminPageStyle.Line;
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

            // Status colors: green = Active, red = Conflict/Overload, gray = No Classes
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index || e.Value == null) return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Active" ? Color.FromArgb(22, 163, 74)
                        : (status == "Conflict" || status == "Overload") ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };

            foreach (Button b in new[] { btnGenerateReport, btnExportPDF, btnExportExcel })
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }

            lblFacultyLoadingReportResult.AutoSize = true;
            lblFacultyLoadingReportResult.BackColor = Color.Transparent;
            lblFacultyLoadingReportResult.Font = new Font("Segoe UI", 9F);
            lblFacultyLoadingReportResult.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void LayoutReport()
        {
            if (metricCards == null || panel2 == null || pnlFacultyLoadingReport == null) return;
            int width = Math.Max(700, ClientSize.Width); int height = Math.Max(420, ClientSize.Height);
            metricCards.SetBounds(0, 0, width, 120); panel2.SetBounds(0, 136, width, 56);
            pnlFacultyLoadingReport.SetBounds(0, 208, width, height - 208);
            btnExportExcel.SetBounds(width - 126, 10, 108, 34); btnExportPDF.SetBounds(width - 244, 10, 108, 34);
            btnGenerateReport.SetBounds(width - 370, 10, 116, 34);
            cmbPerFaculty.SetBounds(14, 12, 170, 30); comboBox2.SetBounds(194, 12, Math.Max(140, width - 582), 30);
            lblFacultyLoadingReport.SetBounds(20, 8, width - 40, 28);
            dataGridView1.SetBounds(12, 42, width - 24, Math.Max(120, pnlFacultyLoadingReport.ClientSize.Height - 82));
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            lblFacultyLoadingReportResult.Location = new Point(20, Math.Max(0, pnlFacultyLoadingReport.ClientSize.Height - 30));
            lblFacultyLoadingReportResult.Anchor = AnchorStyles.Left | AnchorStyles.Bottom; lblFacultyLoadingReportResult.BringToFront();
        }
        private void ShowReportError(Exception ex)
        {
            lblFacultyLoadingReportResult.Text = "Unable to generate report: " + ex.Message;
            dataGridView1.DataSource = null;
            reportRows.Clear();
        }

        private sealed class ReportRow
        {
            public int FacultyId { get; set; }
            public string Faculty { get; set; }
            public string Department { get; set; }
            public int Subjects { get; set; }
            public decimal UnitValue { get; set; }
            public string Units { get; set; }
            public string Hours { get; set; }
            public string MaxUnits { get; set; }
            public string Status { get; set; }
        }

        private sealed class RoomUtilizationRow
        {
            public string Room { get; set; }
            public string Type { get; set; }
            public string Capacity { get; set; }
            public int ScheduledClasses { get; set; }
            public string WeeklyHours { get; set; }
            public string Utilization { get; set; }
        }

        private sealed class MasterScheduleRow
        {
            public string Subject { get; set; }
            public string Section { get; set; }
            public string Faculty { get; set; }
            public string Schedule { get; set; }
            public string Room { get; set; }
            public string Status { get; set; }
        }
    }
}
