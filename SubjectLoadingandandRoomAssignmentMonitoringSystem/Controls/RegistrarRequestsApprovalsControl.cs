using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarRequestsApprovalsControl : UserControl
    {
        private ScheduleRepository scheduleRepository;
        private ScheduleChangeRequestRepository requestRepository;
        private FacultyOverloadRequestRepository overloadRequestRepository;
        private FacultyLoadRepository facultyLoadRepository;
        private SubjectRepository subjectRepository;
        private RoomRepository roomRepository;
        private UserRepository userRepository;
        private SystemSettingsStore settingsStore;
        private readonly ToolTip tooltip = new ToolTip();
        private Dictionary<int, Subject> subjectsById = new Dictionary<int, Subject>();
        private List<User> faculty = new List<User>();
        private List<Schedule> schedules = new List<Schedule>();
        private List<ScheduleChangeRequest> changeRequests = new List<ScheduleChangeRequest>();
        private List<FacultyOverloadRequest> overloadRequests = new List<FacultyOverloadRequest>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private int defaultMaxUnits = 24;
        private bool loaded;

        public RegistrarRequestsApprovalsControl()
        {
            InitializeComponent();
            ApplyRoundedRegion(pendingCount, 11);
            columnHeader.Controls.Add(CreateHeaderLabel("Faculty"), 0, 0);
            columnHeader.Controls.Add(CreateHeaderLabel("Request Type"), 1, 0);
            columnHeader.Controls.Add(CreateHeaderLabel("Details & Reason"), 2, 0);
            columnHeader.Controls.Add(CreateHeaderLabel("Decision", ContentAlignment.MiddleCenter), 3, 0);
            columnHeader.ColumnStyles[3].SizeType = SizeType.Absolute;
            columnHeader.ColumnStyles[3].Width = 164F;
            reportLayout.Controls.Add(CreateReportCard("Faculty Loading Report",
                "Units, contact hours, and overload breakdown per faculty."), 0, 0);
            reportLayout.Controls.Add(CreateReportCard("Room Utilization Report",
                "Hourly occupancy across classrooms and laboratories."), 1, 0);
            reportLayout.Controls.Add(CreateReportCard("Master Class Schedule",
                "Complete published timetable by program and section."), 2, 0);
            reportLayout.Controls.Add(CreateReportCard("Conflict Audit Report",
                "Verification log of resolved faculty, room, and section overlaps."), 3, 0);
            Load += RegistrarRequestsApprovalsControl_Load;
            pageLayout.SizeChanged += (sender, args) => ResizeContentCards();
            requestRows.SizeChanged += (sender, args) => SetRequestRowWidths();
            queueHeader.SizeChanged += (sender, args) => PositionPendingCount();
            foreach (Control card in reportLayout.Controls)
            {
                foreach (Control child in card.Controls)
                {
                    var button = child as Button;
                    if (button != null) button.Click += ExportButton_Click;
                }
            }
            ResizeContentCards();
        }

        private void ResizeContentCards()
        {
            int width = Math.Max(0, pageLayout.ClientSize.Width);
            int queueHeight = Math.Max(216, pageLayout.ClientSize.Height - 184);
            queueCard.SetBounds(0, 0, width, queueHeight);
            reportLayout.SetBounds(0, queueHeight + 24, width, 160);
        }

        private void RegistrarRequestsApprovalsControl_Load(object sender, EventArgs e)
        {
            if (loaded) return;
            loaded = true;
            try
            {
                DbConnectionFactory factory = DbConnectionFactory.Default;
                scheduleRepository = new ScheduleRepository(factory);
                requestRepository = new ScheduleChangeRequestRepository(factory);
                overloadRequestRepository = new FacultyOverloadRequestRepository(factory);
                facultyLoadRepository = new FacultyLoadRepository(factory);
                subjectRepository = new SubjectRepository(factory);
                roomRepository = new RoomRepository(factory);
                userRepository = new UserRepository(factory);
                settingsStore = new SystemSettingsStore(factory);
                int.TryParse(settingsStore.Get("FullTimeMaxUnits", "24"), out defaultMaxUnits);
                if (defaultMaxUnits <= 0) defaultMaxUnits = 24;
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The requests and reports could not be loaded.\n\n" + ex.Message,
                    "Requests & Approvals", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshData()
        {
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            subjectsById = subjects.ToDictionary(subject => subject.SubjectId);
            faculty = userRepository.GetAll().Where(user => user.GetRole() == UserRole.Faculty && user.IsActive).ToList();
            schedules = scheduleRepository.GetAll();
            changeRequests = requestRepository.GetAll();
            overloadRequests = overloadRequestRepository.GetAll();
            rooms = roomRepository.GetAll().Where(room => room.IsActive).ToList();
            RenderRequestRows();
        }

        private void RenderRequestRows()
        {
            requestRows.SuspendLayout();
            requestRows.Controls.Clear();

            var rows = new List<RequestRowData>();
            rows.AddRange(changeRequests
                .Where(request => string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                .Select(request => new RequestRowData
                {
                    FacultyId = request.FacultyId,
                    Faculty = request.FacultyName,
                    RequestType = request.ChangeType,
                    Details = request.SubjectCode + " (" + request.Section + ")  ·  " + request.ProposedAssignment +
                        (string.IsNullOrWhiteSpace(request.Reason) ? "" : "  ·  " + request.Reason),
                    IsOverload = false,
                    RequestId = request.RequestId
                }));

            rows.AddRange(overloadRequests
                .Where(request => string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                .Select(request => new RequestRowData
                {
                    FacultyId = request.FacultyId,
                    Faculty = request.FacultyName,
                    RequestType = "Overload (+" + request.RequestedUnits + "u)",
                    Details = request.SubjectCode + " · " + request.SubjectTitle + " | Current load " +
                        request.CurrentUnits + " / " + request.MaximumUnits + " units · " + request.Reason,
                    IsOverload = true,
                    OverloadRequestId = request.RequestId
                }));

            Dictionary<int, int> unitsByFaculty = schedules
                .GroupBy(schedule => schedule.FacultyId)
                .ToDictionary(group => group.Key, group => group.Sum(schedule =>
                    subjectsById.ContainsKey(schedule.SubjectId) ? subjectsById[schedule.SubjectId].Units : 0));
            foreach (User member in faculty)
            {
                int currentUnits;
                if (!unitsByFaculty.TryGetValue(member.UserId, out currentUnits)) continue;
                int maximum = facultyLoadRepository.GetMaxUnits(member.UserId, defaultMaxUnits);
                if (overloadRequests.Any(request => request.FacultyId == member.UserId && string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase)) ||
                    currentUnits <= maximum || !string.Equals(facultyLoadRepository.GetOverloadStatus(member.UserId), "Pending", StringComparison.OrdinalIgnoreCase))
                    continue;
                rows.Add(new RequestRowData
                {
                    FacultyId = member.UserId,
                    Faculty = member.FullName,
                    RequestType = "Overload (+" + (currentUnits - maximum) + "u)",
                    Details = "Current load: " + currentUnits + " / " + maximum + " units · Review overload authorization.",
                    IsOverload = true
                });
            }

            rows = rows.OrderBy(row => row.Faculty, StringComparer.CurrentCultureIgnoreCase).ToList();
            pendingCount.Text = rows.Count + " Pending";
            PositionPendingCount();

            if (rows.Count == 0)
            {
                var empty = new Label
                {
                    Text = "No pending requests or overload approvals.",
                    Dock = DockStyle.Top,
                    Height = 56,
                    Padding = new Padding(16, 0, 0, 0),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(91, 105, 102),
                    BackColor = Color.White
                };
                requestRows.Controls.Add(empty);
            }
            else
            {
                foreach (RequestRowData row in rows)
                    requestRows.Controls.Add(CreateRequestRow(row));
                SetRequestRowWidths();
            }
            requestRows.ResumeLayout(true);
        }

        private Control CreateRequestRow(RequestRowData row)
        {
            var wrapper = new Panel
            {
                Height = 50,
                Width = Math.Max(250, requestRows.ClientSize.Width - SystemInformation.VerticalScrollBarWidth),
                Margin = Padding.Empty,
                BackColor = Color.White,
                Tag = row
            };
            wrapper.Paint += (sender, args) =>
            {
                using (var pen = new Pen(Color.FromArgb(208, 219, 216)))
                    args.Graphics.DrawLine(pen, 0, wrapper.Height - 1, wrapper.Width, wrapper.Height - 1);
            };

            var cells = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent
            };
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 164F));
            cells.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var facultyLabel = new Label
            {
                Text = row.Faculty,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 40, 39),
                Padding = new Padding(12, 0, 5, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            cells.Controls.Add(facultyLabel, 0, 0);

            Color pillColor = row.IsOverload ? Color.FromArgb(255, 242, 199) : Color.FromArgb(219, 235, 231);
            Color pillText = row.IsOverload ? Color.FromArgb(143, 70, 12) : Color.FromArgb(0, 79, 73);
            var typeLabel = CreatePillLabel(row.RequestType, pillColor, pillText);
            var typeHolder = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5, 0, 5, 0) };
            typeHolder.Controls.Add(typeLabel);
            typeHolder.Resize += (sender, args) => typeLabel.Location = new Point(0, Math.Max(0, (typeHolder.Height - typeLabel.Height) / 2));
            cells.Controls.Add(typeHolder, 1, 0);

            var details = new Label
            {
                Text = row.Details,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Padding = new Padding(5, 0, 8, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            cells.Controls.Add(details, 2, 0);
            tooltip.SetToolTip(facultyLabel, row.Faculty);
            tooltip.SetToolTip(typeLabel, row.RequestType);
            tooltip.SetToolTip(details, row.Details);

            var decision = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 10, 7, 0),
                Margin = Padding.Empty,
                BackColor = Color.Transparent
            };
            var approve = CreateDecisionButton("Approve", true);
            var reject = CreateDecisionButton(row.IsOverload ? "Reject" : "Decline", false);
            approve.Click += (sender, args) => SetRequestStatus(row, true);
            reject.Click += (sender, args) => SetRequestStatus(row, false);
            // Right-to-left placement keeps Approve at the far right, as in the reference.
            decision.Controls.Add(approve);
            decision.Controls.Add(reject);
            cells.Controls.Add(decision, 3, 0);
            wrapper.Controls.Add(cells);
            return wrapper;
        }

        private void SetRequestStatus(RequestRowData row, bool approve)
        {
            try
            {
                string status = approve ? "Approved" : "Rejected";
                if (row.IsOverload && row.OverloadRequestId > 0)
                {
                    overloadRequestRepository.SetStatus(row.OverloadRequestId, status);
                    if (approve) facultyLoadRepository.SetOverloadApproval(row.FacultyId, true);
                    else facultyLoadRepository.SetOverloadStatus(row.FacultyId, "Rejected");
                }
                else if (row.IsOverload) facultyLoadRepository.SetOverloadStatus(row.FacultyId, status);
                else requestRepository.SetStatus(row.RequestId, status);
                if (row.IsOverload)
                {
                    User user = Session.CurrentUser;
                    new AuditLogRepository(DbConnectionFactory.Default).Write(user == null ? (int?)null : user.UserId,
                        user == null ? "System" : user.FullName + " (" + user.RoleName + ")", "Overload Management",
                        status + " overload authorization for " + row.Faculty + ".", "Success");
                }
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The request could not be updated.\n\n" + ex.Message,
                    "Requests & Approvals", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static Label CreatePillLabel(string text, Color background, Color foreground)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = false,
                Size = new Size(105, 22),
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                BackColor = background,
                ForeColor = foreground,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };
            ApplyRoundedRegion(label, 10);
            return label;
        }

        private static Button CreateDecisionButton(string text, bool primary)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(text == "Approve" ? 57 : 59, 28),
                Margin = new Padding(4, 0, 0, 0),
                Padding = new Padding(1),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                BackColor = primary ? Color.FromArgb(0, 79, 73) : Color.White,
                ForeColor = primary ? Color.White : Color.FromArgb(38, 49, 47),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(193, 207, 204);
            ApplyRoundedRegion(button, 6);
            return button;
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

        private void PositionPendingCount()
        {
            pendingCount.Location = new Point(Math.Max(12, queueHeader.ClientSize.Width - pendingCount.Width - 19), 17);
        }

        private void SetRequestRowWidths()
        {
            int width = Math.Max(250, requestRows.ClientSize.Width - (requestRows.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0));
            foreach (Control control in requestRows.Controls)
                control.Width = width;
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            string report = Convert.ToString(button.Tag);
            var menu = new ContextMenuStrip();
            menu.Items.Add("Export as PDF", null, (s, args) => ExportReport(report, true));
            menu.Items.Add("Export as CSV", null, (s, args) => ExportReport(report, false));
            menu.Show(button, new Point(0, button.Height));
        }

        private void ExportReport(string title, bool pdf)
        {
            try
            {
                ReportData data = BuildReport(title);
                string safeName = string.Concat(title.Where(character => !Path.GetInvalidFileNameChars().Contains(character))).Replace(' ', '_');
                using (var dialog = new SaveFileDialog
                {
                    Filter = pdf ? "PDF document (*.pdf)|*.pdf" : "CSV file (*.csv)|*.csv",
                    FileName = safeName + (pdf ? ".pdf" : ".csv")
                })
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    if (pdf)
                    {
                        var lines = new List<string> { title, "Generated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), "" };
                        lines.Add(string.Join(" | ", data.Headers));
                        lines.AddRange(data.Rows.Select(row => string.Join(" | ", row)));
                        File.WriteAllBytes(dialog.FileName, CreatePdf(lines));
                    }
                    else
                    {
                        var csv = new StringBuilder();
                        csv.AppendLine(string.Join(",", data.Headers.Select(EscapeCsv)));
                        foreach (string[] row in data.Rows) csv.AppendLine(string.Join(",", row.Select(EscapeCsv)));
                        File.WriteAllText(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
                    }
                }
                MessageBox.Show("Report exported successfully.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The report could not be exported.\n\n" + ex.Message,
                    "Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ReportData BuildReport(string title)
        {
            if (title == "Faculty Loading Report")
            {
                var data = new ReportData("Faculty", "Department", "Classes", "Assigned Units", "Maximum Units", "Load Status");
                foreach (User member in faculty.OrderBy(item => item.FullName))
                {
                    List<Schedule> assigned = schedules.Where(item => item.FacultyId == member.UserId).ToList();
                    int units = assigned.Sum(item => subjectsById.ContainsKey(item.SubjectId) ? subjectsById[item.SubjectId].Units : 0);
                    int maximum = facultyLoadRepository.GetMaxUnits(member.UserId, defaultMaxUnits);
                    data.Rows.Add(new[] { member.FullName, member.DepartmentName ?? "", assigned.Count.ToString(), units.ToString(), maximum.ToString(), units > maximum ? "Over Limit" : "Within Limit" });
                }
                return data;
            }
            if (title == "Room Utilization Report")
            {
                var data = new ReportData("Room", "Type", "Capacity", "Scheduled Classes", "Availability");
                foreach (RoomRecord room in rooms.OrderBy(item => item.Name))
                {
                    int assigned = schedules.Count(item => string.Equals(item.Room, room.Name, StringComparison.OrdinalIgnoreCase));
                    data.Rows.Add(new[] { room.Name, room.RoomType, room.Capacity.ToString(), assigned.ToString(), assigned == 0 ? "No scheduled classes" : "In use by scheduled classes" });
                }
                return data;
            }
            if (title == "Master Class Schedule")
            {
                var data = new ReportData("Subject", "Title", "Section", "Faculty", "Days", "Time", "Room", "Status");
                foreach (Schedule item in schedules.OrderBy(item => item.Section).ThenBy(item => item.StartTime))
                    data.Rows.Add(new[] { item.SubjectCode, item.SubjectTitle, item.Section, item.FacultyName, item.Days, item.TimeText, item.Room, item.StatusText });
                return data;
            }

            var audit = new ReportData("Issue", "Class 1", "Class 2", "Overlapping Time", "Schedule Status");
            for (int i = 0; i < schedules.Count; i++)
            {
                for (int j = i + 1; j < schedules.Count; j++)
                {
                    Schedule first = schedules[i];
                    Schedule second = schedules[j];
                    if (!first.Overlaps(second)) continue;
                    var issues = new List<string>();
                    if (string.Equals(first.Room, second.Room, StringComparison.OrdinalIgnoreCase)) issues.Add("Room collision");
                    if (first.FacultyId == second.FacultyId) issues.Add("Faculty overlap");
                    if (string.Equals(first.Section, second.Section, StringComparison.OrdinalIgnoreCase)) issues.Add("Section overlap");
                    if (issues.Count == 0) continue;
                    audit.Rows.Add(new[]
                    {
                        string.Join("; ", issues),
                        first.SubjectCode + " / " + first.Section + " / " + first.Room,
                        second.SubjectCode + " / " + second.Section + " / " + second.Room,
                        string.Join(", ", first.DayTokens().Intersect(second.DayTokens(), StringComparer.OrdinalIgnoreCase)) + " " +
                            first.StartTime.ToString(@"hh\:mm") + "–" + first.EndTime.ToString(@"hh\:mm"),
                        first.StatusText + " / " + second.StatusText
                    });
                }
            }
            if (audit.Rows.Count == 0) audit.Rows.Add(new[] { "No overlaps found", "", "", "", "" });
            return audit;
        }

        private static string EscapeCsv(string value)
        {
            string text = value ?? "";
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private static byte[] CreatePdf(List<string> lines)
        {
            const int linesPerPage = 48;
            int pageCount = Math.Max(1, (int)Math.Ceiling(lines.Count / (double)linesPerPage));
            int fontObject = 3;
            int firstPageObject = 4;
            var objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                ""
            };
            objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
            var pageReferences = new List<string>();
            for (int page = 0; page < pageCount; page++)
            {
                int pageObject = firstPageObject + page * 2;
                int streamObject = pageObject + 1;
                pageReferences.Add(pageObject + " 0 R");
                List<string> pageLines = lines.Skip(page * linesPerPage).Take(linesPerPage).ToList();
                var content = new StringBuilder("BT /F1 10 Tf 40 760 Td ");
                for (int line = 0; line < pageLines.Count; line++)
                {
                    if (line > 0) content.Append("0 -15 Td ");
                    string value = pageLines[line] ?? "";
                    if (value.Length > 100) value = value.Substring(0, 100);
                    content.Append("(").Append(EscapePdf(value)).Append(") Tj ");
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
            for (int i = 1; i < offsets.Count; i++) pdf.Append(offsets[i].ToString("D10")).Append(" 00000 n \n");
            pdf.Append("trailer\n<< /Size ").Append(offsets.Count).Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string EscapePdf(string value)
        {
            return new string((value ?? "").Where(character => character >= 32 && character <= 126).ToArray())
                .Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
        }

        private sealed class RequestRowData
        {
            public int FacultyId;
            public int RequestId;
            public int OverloadRequestId;
            public string Faculty;
            public string RequestType;
            public string Details;
            public bool IsOverload;
        }

        private sealed class ReportData
        {
            public string[] Headers { get; private set; }
            public List<string[]> Rows { get; private set; }
            public ReportData(params string[] headers)
            {
                Headers = headers;
                Rows = new List<string[]>();
            }
        }
    }
}
