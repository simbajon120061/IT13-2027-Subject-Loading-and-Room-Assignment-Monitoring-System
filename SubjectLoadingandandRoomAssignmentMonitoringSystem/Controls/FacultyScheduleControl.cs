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
    public partial class FacultyScheduleControl : UserControl
    {
        private readonly ScheduleRepository repository = new ScheduleRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository = new SubjectRepository(DbConnectionFactory.Default);
        private List<Schedule> schedules = new List<Schedule>();
        private bool weekView = true;
        private bool loading;

        public FacultyScheduleControl()
        {
            InitializeComponent();
            ConfigureGrid();
            ConfigureFilters();
            StyleControls();
            UpdateViewButtons();
            cboWeek.SelectedIndexChanged += (sender, e) => BindSchedules();
            btnWeekView.Click += (sender, e) => { weekView = true; BindSchedules(); };
            btnListView.Click += (sender, e) => { weekView = false; BindSchedules(); };
            Load += FacultyScheduleControl_Load;
            Load += (sender, e) => LayoutPage();
            SizeChanged += (sender, e) => LayoutPage();
        }

        private void ConfigureGrid()
        {
            dgvTimetable.AutoGenerateColumns = false;
            dgvTimetable.AllowUserToAddRows = false;
            dgvTimetable.ReadOnly = true;
            dgvTimetable.RowHeadersVisible = false;
            dgvTimetable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTimetable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Day", "Day", 0.7F);
            AddColumn("Subject", "Subject", 1.5F);
            AddColumn("Section", "Section", 0.9F);
            AddColumn("Time", "Time", 1.0F);
            AddColumn("Room", "Room", 0.8F);
            AddColumn("Status", "Status", 0.8F);
        }

        private void ConfigureFilters()
        {
            cboWeek.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWeek.Items.AddRange(new object[] { "All days", "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" });
            cboWeek.SelectedIndex = 0;
            cboTerm.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void FacultyScheduleControl_Load(object sender, EventArgs e)
        {
            try
            {
                User faculty = Session.CurrentUser;
                if (faculty == null || faculty.GetRole() != UserRole.Faculty)
                    throw new InvalidOperationException("A signed-in faculty account is required to view this schedule.");
                string term = new SystemSettingsStore(DbConnectionFactory.Default).Get("CurrentTerm", "1st Sem 2026-2027");
                cboTerm.Items.Clear();
                cboTerm.Items.Add(term);
                cboTerm.SelectedIndex = 0;
                cboTerm.Enabled = false;
                lblTodayDate.Text = DateTime.Today.ToString("dddd, MMMM d, yyyy");
                schedules = repository.GetAll().Where(schedule => schedule.FacultyId == faculty.UserId).ToList();
                UpdateTodaySummary(faculty.UserId);
                BindSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load your schedule.\n\n" + ex.Message,
                    "My Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvTimetable.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight
            });
        }

        private void BindSchedules()
        {
            if (loading) return;
            loading = true;
            try
            {
                string dayFilter = Convert.ToString(cboWeek.SelectedItem);
                var rows = schedules
                    .SelectMany(schedule => schedule.DayTokens().Select(day => new ScheduleRow(schedule, day)))
                    .Where(row => dayFilter == "All days" || row.Day == dayFilter)
                    .OrderBy(row => DayOrder(row.Day))
                    .ThenBy(row => row.Schedule.StartTime)
                    .ToList();
                if (!weekView)
                    rows = schedules.Where(schedule => dayFilter == "All days" || schedule.DayTokens().Contains(dayFilter))
                        .OrderBy(schedule => schedule.StartTime).Select(schedule => new ScheduleRow(schedule, string.Join(", ", schedule.DayTokens()))).ToList();
                dgvTimetable.DataSource = null;
                dgvTimetable.DataSource = rows;
                UpdateViewButtons();
            }
            finally { loading = false; }
        }

        private void UpdateTodaySummary(int facultyId)
        {
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            Dictionary<int, int> units = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            int totalUnits = schedules.Sum(schedule => units.ContainsKey(schedule.SubjectId) ? units[schedule.SubjectId] : 0);
            lblTotalLoad.Text = "Assigned load: " + totalUnits + " unit(s) | " + schedules.Count + " class(es)";
            string today = DateTime.Today.DayOfWeek.ToString().Substring(0, 3).ToUpperInvariant();
            Schedule current = schedules.Where(schedule => schedule.DayTokens().Contains(today) &&
                    schedule.StartTime <= DateTime.Now.TimeOfDay && schedule.EndTime > DateTime.Now.TimeOfDay)
                .OrderBy(schedule => schedule.StartTime).FirstOrDefault();
            Schedule next = schedules.Where(schedule => schedule.DayTokens().Contains(today) && schedule.StartTime > DateTime.Now.TimeOfDay)
                .OrderBy(schedule => schedule.StartTime).FirstOrDefault();
            lblCurrentClass.Text = current == null ? "Current class: None" :
                "Current: " + current.SubjectCode + " - " + current.Section + " in " + current.Room;
            lblNextClass.Text = next == null ? "Next class: None" :
                "Next: " + next.SubjectCode + " at " + next.StartTime.ToString(@"hh\:mm") + " in " + next.Room;
            lblTodayTitle.Text = "Today";
        }

        private void StyleControls()
        {
            DataGridView g = dgvTimetable;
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

            // Status colors: green = Published, red = Conflict, gray = Draft
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status") return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Published" ? Color.FromArgb(22, 163, 74)
                        : status == "Conflict" ? Color.FromArgb(220, 38, 38)
                        : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };

            foreach (ComboBox c in new[] { cboWeek, cboTerm })
                c.Font = new Font("Segoe UI", 9.5F);

            foreach (Button b in new[] { btnWeekView, btnListView })
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.FlatStyle = FlatStyle.Flat;
                b.Cursor = Cursors.Hand;
            }

            lblTodayTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTodayTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblTodayDate.Font = new Font("Segoe UI", 9F);
            lblTodayDate.ForeColor = Color.FromArgb(107, 114, 128);
            foreach (Label l in new[] { lblCurrentClass, lblNextClass, lblTotalLoad })
            {
                l.Font = new Font("Segoe UI Semibold", 10F);
                l.ForeColor = Color.FromArgb(24, 39, 61);
            }
        }

        // The selected view is blue; the other one is white with a gray border
        private void UpdateViewButtons()
        {
            Button active = weekView ? btnWeekView : btnListView;
            Button other = weekView ? btnListView : btnWeekView;

            active.Enabled = true;
            active.BackColor = Color.FromArgb(47, 111, 220);
            active.ForeColor = Color.White;
            active.FlatAppearance.BorderSize = 0;

            other.Enabled = true;
            other.BackColor = Color.White;
            other.ForeColor = Color.FromArgb(31, 41, 55);
            other.FlatAppearance.BorderSize = 1;
            other.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;
            int rightEdge = ClientSize.Width - rightMargin;

            // ---- Toolbar: filters on the left, view buttons on the right ----
            Control bar = cboWeek.Parent;
            if (bar != null)
            {
                if (bar.Parent == this) bar.Width = rightEdge - bar.Left;

                cboWeek.Width = 150;
                cboTerm.Width = 170;
                int x = 16;
                foreach (Control c in new Control[] { cboWeek, cboTerm })
                {
                    c.Location = new Point(x, (bar.ClientSize.Height - c.Height) / 2);
                    x = c.Right + 10;
                }

                int top = (bar.ClientSize.Height - btnListView.Height) / 2;
                btnListView.Location = new Point(bar.ClientSize.Width - 14 - btnListView.Width, top);
                btnWeekView.Location = new Point(btnListView.Left - 8 - btnWeekView.Width, top);
                btnListView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnWeekView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // ---- "Today" panel on the right ----
            Control panel = lblTodayTitle.Parent;
            if (panel == null) return;
            if (panel.Parent == this && dgvTimetable.Parent == this)
            {
                const int panelWidth = 320;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(rightEdge - panelWidth, panel.Top, panelWidth, height);
                dgvTimetable.SetBounds(dgvTimetable.Left, dgvTimetable.Top,
                    panel.Left - 16 - dgvTimetable.Left, height);
            }

            const int px = 20;
            int width = Math.Max(150, panel.ClientSize.Width - px * 2);
            int y = 16;

            lblTodayTitle.AutoSize = false;
            lblTodayTitle.SetBounds(px, y, width, 28);
            y = lblTodayTitle.Bottom + 2;

            lblTodayDate.AutoSize = false;
            lblTodayDate.SetBounds(px, y, width, 22);
            y = lblTodayDate.Bottom + 20;

            foreach (Label l in new[] { lblCurrentClass, lblNextClass, lblTotalLoad })
            {
                l.AutoSize = false;
                l.SetBounds(px, y, width, 44);       // wraps to 2 lines for long text
                y = l.Bottom + 10;
            }
        }

        private static int DayOrder(string day)
        {
            string[] days = { "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" };
            int index = Array.IndexOf(days, day);
            return index < 0 ? days.Length : index;
        }

        private sealed class ScheduleRow
        {
            public Schedule Schedule { get; private set; }
            public string Day { get; private set; }
            public string Subject { get { return Schedule.SubjectCode + " - " + Schedule.SubjectTitle; } }
            public string Section { get { return Schedule.Section; } }
            public string Time { get { return Schedule.TimeText; } }
            public string Room { get { return Schedule.Room; } }
            public string Status { get { return Schedule.StatusText; } }

            public ScheduleRow(Schedule schedule, string day)
            {
                Schedule = schedule;
                Day = day;
            }
        }
    }
}
