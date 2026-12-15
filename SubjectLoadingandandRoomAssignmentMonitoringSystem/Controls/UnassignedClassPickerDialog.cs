using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal sealed partial class UnassignedClassPickerDialog : Form
    {
        private readonly List<ClassChoice> choices;
        public Schedule SelectedSchedule { get; private set; }

        public UnassignedClassPickerDialog(IEnumerable<Schedule> schedules, string facultyName)
        {
            choices = (schedules ?? Enumerable.Empty<Schedule>())
                .GroupBy(s => new { s.SubjectId, s.Section })
                .Select(group => new ClassChoice(group.ToList())).OrderBy(choice => choice.Schedule.SubjectCode).ThenBy(choice => choice.Section).ToList();
            InitializeComponent();
            lblFaculty.Text = "Faculty: " + facultyName;
            txtSearch.TextChanged += (s, e) => BindChoices();
            classGrid.SelectionChanged += (s, e) => UpdateSelection();
            classGrid.CurrentCellChanged += (s, e) => UpdateSelection();
            classGrid.Sorted += (s, e) => UpdateSelection();
            btnAssign.Click += (s, e) =>
            {
                UpdateSelection();
                if (SelectedSchedule == null) return;
                DialogResult = DialogResult.OK;
                Close();
            };
            BindChoices();
        }

        private void BindChoices()
        {
            int selectedId = SelectedSchedule == null ? 0 : SelectedSchedule.ScheduleId;
            string[] words = txtSearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var matches = choices.Where(choice => words.All(word => choice.SearchText.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            classGrid.Rows.Clear();
            int selectedRow = 0;
            foreach (var choice in matches)
            {
                int row = classGrid.Rows.Add(choice.Subject, choice.Section, choice.Meetings, choice.Rooms);
                classGrid.Rows[row].Tag = choice;
                foreach (DataGridViewCell cell in classGrid.Rows[row].Cells) cell.ToolTipText = choice.Subject + "\n" + choice.Section + "\n" + choice.Meetings + "\n" + choice.Rooms;
                if (choice.Schedule.ScheduleId == selectedId) selectedRow = row;
            }
            lblCount.Text = matches.Count + (matches.Count == 1 ? " class" : " classes");
            classGrid.Visible = matches.Count > 0;
            emptyMessage.Visible = matches.Count == 0;
            if (matches.Count > 0)
            {
                classGrid.ClearSelection();
                classGrid.CurrentCell = classGrid.Rows[selectedRow].Cells[0];
                classGrid.Rows[selectedRow].Selected = true;
            }
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            ClassChoice choice = classGrid.Rows.Count > 0 && classGrid.CurrentRow != null ? classGrid.CurrentRow.Tag as ClassChoice : null;
            SelectedSchedule = choice == null ? null : choice.Schedule;
            btnAssign.Enabled = choice != null;
            lblSelectedSubject.Text = choice == null ? "No class selected" : choice.Subject.Replace("\n", " — ");
            lblSelectedSection.Text = choice == null ? "Select a class from the list above." : "Section: " + choice.Section + "  ·  " + choice.Enrollment;
            lblSelectedMeetings.Text = choice == null ? "" : choice.Meetings;
            lblSelectedRoom.Text = choice == null ? "" : "Room: " + choice.Rooms;
        }

        private sealed class ClassChoice
        {
            public Schedule Schedule { get; private set; }
            public string Subject { get; private set; }
            public string Section { get; private set; }
            public string Meetings { get; private set; }
            public string Rooms { get; private set; }
            public string Enrollment { get; private set; }
            public string SearchText { get; private set; }

            public ClassChoice(List<Schedule> meetings)
            {
                Schedule = meetings.OrderBy(s => s.StartTime).First();
                Subject = Schedule.SubjectCode + (string.IsNullOrWhiteSpace(Schedule.SubjectTitle) ? "" : "\n" + Schedule.SubjectTitle);
                Section = Schedule.Section;
                Meetings = string.Join("\n", meetings.OrderBy(s => s.StartTime).Select(s => FormatDays(s) + " · " + FormatTime(s.StartTime) + "–" + FormatTime(s.EndTime)).Distinct());
                Rooms = string.Join(", ", meetings.Select(s => string.IsNullOrWhiteSpace(s.Room) ? "Not assigned" : s.Room).Distinct(StringComparer.OrdinalIgnoreCase));
                int enrollment = meetings.Max(s => s.ExpectedEnrollment);
                Enrollment = enrollment > 0 ? enrollment + " students" : "Enrollment not set";
                SearchText = Subject + " " + Section + " " + Meetings + " " + Rooms + " " + string.Join(" ", meetings.Select(s => s.DisplayId + " " + s.Days));
            }

            private static string FormatDays(Schedule schedule)
            {
                string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
                string text = string.Join(", ", days.Where(day => schedule.DayTokens().Any(token => token.StartsWith(day, StringComparison.OrdinalIgnoreCase))));
                return string.IsNullOrEmpty(text) ? schedule.Days : text;
            }

            private static string FormatTime(TimeSpan time)
            {
                return DateTime.Today.Add(time).ToString("h:mm tt");
            }
        }
    }
}
