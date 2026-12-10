using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class FacultyRequestChangeControl : UserControl
    {
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly ScheduleChangeRequestRepository requestRepository =
            new ScheduleChangeRequestRepository(DbConnectionFactory.Default);
        private readonly RoomRepository roomRepository = new RoomRepository(DbConnectionFactory.Default);
        private int? requestedScheduleId;
        private List<Schedule> facultySchedules = new List<Schedule>();

        public FacultyRequestChangeControl()
        {
            InitializeComponent();
            ConfigureControls();
            StyleControls();
            btnSubmit.Click += btnSubmit_Click;
            btnCancel.Click += (sender, e) => ClearForm();
            cboClass.SelectedIndexChanged += (sender, e) => LoadSelectedSchedule();
            cboChangeType.SelectedIndexChanged += (sender, e) => UpdateChangeInputs();
            Load += FacultyRequestChangeControl_Load;
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
        }

        public void SelectSchedule(int scheduleId)
        {
            requestedScheduleId = scheduleId;
            if (IsHandleCreated) SelectRequestedSchedule();
        }

        private void ConfigureControls()
        {
            cboClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChangeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChangeType.Items.AddRange(new object[] { "Room change", "Time/day change", "Room and time/day change" });
            cboChangeType.SelectedIndex = 0;
            cboPreferredRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPreferredDay.DropDownStyle = ComboBoxStyle.DropDown;
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "HH:mm";
            dtpStartTime.ShowUpDown = true;
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "HH:mm";
            dtpEndTime.ShowUpDown = true;
            txtReason.MaxLength = 1000;
            dgvRequests.AutoGenerateColumns = false;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("SubmittedText", "Submitted", 0.9F);
            AddColumn("ClassText", "Class", 1.0F);
            AddColumn("ChangeType", "Request", 0.9F);
            AddColumn("ProposedAssignment", "Proposed assignment", 1.6F);
            AddColumn("Reason", "Reason", 1.6F);
            AddColumn("Status", "Status", 0.8F);
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            });
        }

        private void FacultyRequestChangeControl_Load(object sender, EventArgs e)
        {
            try
            {
                User faculty = Session.CurrentUser;
                if (faculty == null || faculty.GetRole() != UserRole.Faculty)
                    throw new InvalidOperationException("A signed-in faculty account is required to submit schedule-change requests.");
                facultySchedules = scheduleRepository.GetAll().Where(schedule => schedule.FacultyId == faculty.UserId).ToList();
                cboClass.DisplayMember = "ClassDisplay";
                cboClass.DataSource = facultySchedules.Select(schedule => new ClassChoice(schedule)).ToList();
                List<RoomRecord> rooms = roomRepository.GetAll().Where(room => room.IsActive).ToList();
                cboPreferredRoom.DisplayMember = "Name";
                cboPreferredRoom.DataSource = rooms;
                if (rooms.Count == 0) cboPreferredRoom.SelectedIndex = -1;
                SelectRequestedSchedule();
                LoadRequests(faculty.UserId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load schedule-change requests.\n\n" + ex.Message,
                    "Schedule Change Requests", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectRequestedSchedule()
        {
            if (!requestedScheduleId.HasValue) return;
            foreach (ClassChoice choice in cboClass.Items)
            {
                if (choice.Schedule.ScheduleId != requestedScheduleId.Value) continue;
                cboClass.SelectedItem = choice;
                requestedScheduleId = null;
                return;
            }
        }

        private void LoadSelectedSchedule()
        {
            ClassChoice choice = cboClass.SelectedItem as ClassChoice;
            if (choice == null) return;
            cboPreferredDay.Text = choice.Schedule.Days;
            dtpStartTime.Value = DateTime.Today.Add(choice.Schedule.StartTime);
            dtpEndTime.Value = DateTime.Today.Add(choice.Schedule.EndTime);
            RoomRecord room = cboPreferredRoom.Items.Cast<RoomRecord>().FirstOrDefault(candidate =>
                string.Equals(candidate.Name, choice.Schedule.Room, StringComparison.OrdinalIgnoreCase));
            if (room != null) cboPreferredRoom.SelectedItem = room;
            UpdateChangeInputs();
        }

        private void UpdateChangeInputs()
        {
            string type = Convert.ToString(cboChangeType.SelectedItem);
            bool changesTime = type == "Time/day change" || type == "Room and time/day change";
            bool changesRoom = type == "Room change" || type == "Room and time/day change";
            cboPreferredDay.Enabled = changesTime;
            dtpStartTime.Enabled = changesTime;
            dtpEndTime.Enabled = changesTime;
            cboPreferredRoom.Enabled = changesRoom;
        }

        private void LoadRequests(int facultyId)
        {
            var rows = requestRepository.GetForFaculty(facultyId).Select(request => new RequestRow(request)).ToList();
            dgvRequests.DataSource = null;
            dgvRequests.DataSource = rows;
            lblSubtitle.Text = rows.Count + " schedule-change request(s) | Requests are reviewed by the Registrar";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            User faculty = Session.CurrentUser;
            ClassChoice choice = cboClass.SelectedItem as ClassChoice;
            if (faculty == null || choice == null || cboChangeType.SelectedItem == null || string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Select a class and request type, and enter a reason.", "Schedule Change Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Schedule current = choice.Schedule;
                string type = Convert.ToString(cboChangeType.SelectedItem);
                bool changesTime = type == "Time/day change" || type == "Room and time/day change";
                bool changesRoom = type == "Room change" || type == "Room and time/day change";
                string days = changesTime ? cboPreferredDay.Text.Trim() : current.Days;
                TimeSpan start = changesTime ? dtpStartTime.Value.TimeOfDay : current.StartTime;
                TimeSpan end = changesTime ? dtpEndTime.Value.TimeOfDay : current.EndTime;
                RoomRecord room = changesRoom ? cboPreferredRoom.SelectedItem as RoomRecord : null;
                string roomName = changesRoom ? (room == null ? "" : room.Name) : current.Room;
                if (string.IsNullOrWhiteSpace(days) || string.IsNullOrWhiteSpace(roomName) || end <= start)
                    throw new InvalidOperationException("Choose a valid proposed day, time, and room.");
                string settingsError = ValidateProposal(days, start, end);
                if (settingsError != null) throw new InvalidOperationException(settingsError);

                requestRepository.Create(new ScheduleChangeRequest
                {
                    ScheduleId = current.ScheduleId,
                    FacultyId = faculty.UserId,
                    ChangeType = type,
                    ProposedDays = days,
                    ProposedStartTime = start,
                    ProposedEndTime = end,
                    ProposedRoom = roomName,
                    Reason = txtReason.Text.Trim()
                });
                ClearForm();
                LoadRequests(faculty.UserId);
                MessageBox.Show("Your request has been sent to the Registrar.", "Schedule Change Requests",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to submit the request.\n\n" + ex.Message,
                    "Schedule Change Requests", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ValidateProposal(string days, TimeSpan start, TimeSpan end)
        {
            var settings = new SystemSettingsStore(DbConnectionFactory.Default);
            TimeSpan dayStart;
            TimeSpan dayEnd;
            if (!TimeSpan.TryParse(settings.Get("DayStart", "08:00"), out dayStart)) dayStart = TimeSpan.FromHours(8);
            if (!TimeSpan.TryParse(settings.Get("DayEnd", "17:00"), out dayEnd)) dayEnd = TimeSpan.FromHours(17);
            if (start < dayStart || end > dayEnd) return "Requested times must be within the Admin's configured school day.";
            int slotLength;
            if (!int.TryParse(settings.Get("SlotLength", "60"), out slotLength) || slotLength <= 0) slotLength = 60;
            if ((end - start).TotalMinutes % slotLength != 0) return "Requested duration must follow the configured class slot length.";
            string classDays = settings.Get("ClassDays", "Mon-Fri");
            var allowed = classDays == "Mon-Sun" ? new[] { "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" } :
                classDays == "Mon-Sat" ? new[] { "MON", "TUE", "WED", "THU", "FRI", "SAT" } :
                new[] { "MON", "TUE", "WED", "THU", "FRI" };
            string[] requested = days.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(day => day.Trim().ToUpperInvariant()).ToArray();
            if (requested.Length == 0 || requested.Any(day => !allowed.Contains(day)))
                return "Requested days must follow the Admin's configured " + classDays + " schedule.";
            return null;
        }

        private void ClearForm()
        {
            txtReason.Clear();
            if (cboClass.Items.Count > 0) cboClass.SelectedIndex = 0;
            if (cboChangeType.Items.Count > 0) cboChangeType.SelectedIndex = 0;
        }

        private void StyleControls()
        {
            DataGridView g = dgvRequests;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Color.FromArgb(229, 231, 235);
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

            // Status colors: green = Approved, red = Rejected, amber = Pending
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status") return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Approved" ? Color.FromArgb(22, 163, 74)
                        : status == "Rejected" ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(217, 119, 6);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };

            foreach (Control c in new Control[] { cboClass, cboChangeType, cboPreferredRoom,
        cboPreferredDay, dtpStartTime, dtpEndTime, txtReason })
                c.Font = new Font("Segoe UI", 9.5F);

            // Submit = main action (blue), Cancel = plain
            btnSubmit.AutoSize = false;
            btnSubmit.Size = new Size(130, 34);
            btnSubmit.Text = "Submit Request";
            btnSubmit.Font = new Font("Segoe UI", 9.5F);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.BackColor = Color.FromArgb(47, 111, 220);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Cursor = Cursors.Hand;

            btnCancel.AutoSize = false;
            btnCancel.Size = new Size(100, 34);
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.Cursor = Cursors.Hand;

            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;
            Control panel = btnSubmit.Parent;
            if (panel == null) return;

            // ---- Move the form panel in from the window edge; the grid shrinks to match ----
            if (panel.Parent == this && dgvRequests.Parent == this)
            {
                const int panelWidth = 380;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(ClientSize.Width - rightMargin - panelWidth, panel.Top, panelWidth, height);
                dgvRequests.SetBounds(dgvRequests.Left, dgvRequests.Top,
                    panel.Left - 16 - dgvRequests.Left, height);
            }

            // ---- Panel content ----
            const int px = 20;
            const int gap = 10;
            int width = Math.Max(240, panel.ClientSize.Width - px * 2);
            int half = (width - gap) / 2;
            int third = (width - gap * 2) / 3;

            Func<string, Label> cap = text =>
                panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith(text, StringComparison.OrdinalIgnoreCase));

            Action<Label> styleCap = l =>
            {
                if (l == null) return;
                l.AutoSize = true;
                l.Font = new Font("Segoe UI", 9F);
                l.ForeColor = Color.FromArgb(107, 114, 128);
            };

            int y = 16;

            Label title = cap("New request");
            if (title != null)
            {
                title.AutoSize = false;
                title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                title.ForeColor = Color.FromArgb(24, 39, 61);
                title.SetBounds(px, y, width, 28);
                y = title.Bottom + 2;
            }
            Label note = cap("Fields marked");
            if (note != null)
            {
                note.AutoSize = false;
                note.Font = new Font("Segoe UI", 9F);
                note.ForeColor = Color.FromArgb(107, 114, 128);
                note.SetBounds(px, y, width, 22);
                y = note.Bottom + 14;
            }

            // Class (full width)
            Label lc = cap("Class");
            styleCap(lc);
            if (lc != null) { lc.Location = new Point(px, y); y = lc.Bottom + 4; }
            cboClass.SetBounds(px, y, width, cboClass.Height);
            y = cboClass.Bottom + 14;

            // Change type | Preferred room
            Label lt = cap("Change type");
            Label lr = cap("Preferred room");
            styleCap(lt); styleCap(lr);
            if (lt != null) lt.Location = new Point(px, y);
            if (lr != null) lr.Location = new Point(px + half + gap, y);
            y = (lt != null ? lt.Bottom : y) + 4;
            cboChangeType.SetBounds(px, y, half, cboChangeType.Height);
            cboPreferredRoom.SetBounds(px + half + gap, y, half, cboPreferredRoom.Height);
            y = cboChangeType.Bottom + 14;

            // Preferred day | Start | End
            Label ld = cap("Preferred Day");
            Label ls = cap("Start");
            Label le = cap("End");
            styleCap(ld); styleCap(ls); styleCap(le);
            int x2 = px + third + gap;
            int x3 = px + (third + gap) * 2;
            if (ld != null) ld.Location = new Point(px, y);
            if (ls != null) ls.Location = new Point(x2, y);
            if (le != null) le.Location = new Point(x3, y);
            y = (ld != null ? ld.Bottom : y) + 4;
            cboPreferredDay.SetBounds(px, y, third, cboPreferredDay.Height);
            dtpStartTime.SetBounds(x2, y, third, dtpStartTime.Height);
            dtpEndTime.SetBounds(x3, y, third, dtpEndTime.Height);
            y = cboPreferredDay.Bottom + 14;

            // Reason (full width, taller)
            Label lreason = cap("Reason");
            styleCap(lreason);
            if (lreason != null) { lreason.Location = new Point(px, y); y = lreason.Bottom + 4; }
            txtReason.SetBounds(px, y, width, 110);
            y = txtReason.Bottom + 18;

            // Buttons
            btnSubmit.Location = new Point(px, y);
            btnCancel.Location = new Point(btnSubmit.Right + 8, y);
        }

        private sealed class ClassChoice
        {
            public Schedule Schedule { get; private set; }
            public string ClassDisplay { get { return Schedule.SubjectCode + " / " + Schedule.Section + " - " + Schedule.Days + " " + Schedule.TimeText + " / " + Schedule.Room; } }
            public ClassChoice(Schedule schedule) { Schedule = schedule; }
        }

        private sealed class RequestRow
        {
            private readonly ScheduleChangeRequest request;
            public string SubmittedText { get { return request.SubmittedAt.ToString("MMM d, yyyy HH:mm"); } }
            public string ClassText { get { return request.SubjectCode + " / " + request.Section; } }
            public string ChangeType { get { return request.ChangeType; } }
            public string ProposedAssignment { get { return request.ProposedAssignment; } }
            public string Reason { get { return request.Reason; } }
            public string Status { get { return request.Status; } }
            public RequestRow(ScheduleChangeRequest request) { this.request = request; }
        }
    }
}
