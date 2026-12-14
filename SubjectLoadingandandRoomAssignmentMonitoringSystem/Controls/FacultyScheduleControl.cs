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
            btnWeekView.Click += (sender, e) =>
            {
                weekView = true;
                BindSchedules();
            };
            btnListView.Click += (sender, e) =>
            {
                weekView = false;
                BindSchedules();
            };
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
                MessageBox.Show("Unable to load your schedule.\n\n" + ex.Message, "My Schedule", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindSchedules()
        {
            if (loading)
                return;
            loading = true;
            try
            {
                string dayFilter = Convert.ToString(cboWeek.SelectedItem);
                var rows = schedules.SelectMany(schedule => schedule.DayTokens().Select(day => new ScheduleRow(schedule, day))).Where(row => dayFilter == "All days" || row.Day == dayFilter).OrderBy(row => DayOrder(row.Day)).ThenBy(row => row.Schedule.StartTime).ToList();
                if (!weekView)
                    rows = schedules.Where(schedule => dayFilter == "All days" || schedule.DayTokens().Contains(dayFilter)).OrderBy(schedule => schedule.StartTime).Select(schedule => new ScheduleRow(schedule, string.Join(", ", schedule.DayTokens()))).ToList();
                dgvTimetable.DataSource = null;
                dgvTimetable.DataSource = rows;
                UpdateViewButtons();
            }
            finally
            {
                loading = false;
            }
        }

        private void UpdateTodaySummary(int facultyId)
        {
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            Dictionary<int, int> units = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            int totalUnits = schedules.GroupBy(item => item.LoadKey).Select(group => group.First()).Sum(schedule => units.ContainsKey(schedule.SubjectId) ? units[schedule.SubjectId] : 0);
            lblTotalLoad.Text = "Assigned load: " + totalUnits + " unit(s) | " + schedules.Count + " class(es)";
            string today = DateTime.Today.DayOfWeek.ToString().Substring(0, 3).ToUpperInvariant();
            Schedule current = schedules.Where(schedule => schedule.DayTokens().Contains(today) && schedule.StartTime <= DateTime.Now.TimeOfDay && schedule.EndTime > DateTime.Now.TimeOfDay).OrderBy(schedule => schedule.StartTime).FirstOrDefault();
            Schedule next = schedules.Where(schedule => schedule.DayTokens().Contains(today) && schedule.StartTime > DateTime.Now.TimeOfDay).OrderBy(schedule => schedule.StartTime).FirstOrDefault();
            lblCurrentClass.Text = current == null ? "Current class: None" : "Current: " + current.SubjectCode + " - " + current.Section + " in " + current.Room;
            lblNextClass.Text = next == null ? "Next class: None" : "Next: " + next.SubjectCode + " at " + next.StartTime.ToString(@"hh\:mm") + " in " + next.Room;
            lblTodayTitle.Text = "Today";
        }

        private static int DayOrder(string day)
        {
            string[] days =
            {
                "MON",
                "TUE",
                "WED",
                "THU",
                "FRI",
                "SAT",
                "SUN"
            };
            int index = Array.IndexOf(days, day);
            return index < 0 ? days.Length : index;
        }

        private sealed class ScheduleRow
        {
            public Schedule Schedule { get; private set; }
            public string Day { get; private set; }

            public string Subject
            {
                get
                {
                    return Schedule.SubjectCode + " - " + Schedule.SubjectTitle;
                }
            }

            public string Section
            {
                get
                {
                    return Schedule.Section;
                }
            }

            public string Time
            {
                get
                {
                    return Schedule.TimeText;
                }
            }

            public string Room
            {
                get
                {
                    return Schedule.Room;
                }
            }

            public string Status
            {
                get
                {
                    return Schedule.StatusText;
                }
            }

            public ScheduleRow(Schedule schedule, string day)
            {
                Schedule = schedule;
                Day = day;
            }
        }
    }
}
