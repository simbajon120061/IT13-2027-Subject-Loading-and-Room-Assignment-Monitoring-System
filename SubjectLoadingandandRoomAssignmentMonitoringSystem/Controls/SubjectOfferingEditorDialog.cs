using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal partial class SubjectOfferingEditorDialog : Form
    {
        private readonly SubjectOffering original;
        private readonly List<Subject> subjects;
        private readonly List<AcademicProgram> programs;
        private readonly List<Schedule> existing;
        private readonly List<RoomRecord> rooms;
        public SubjectOffering Offering { get; private set; }
        public List<Schedule> Meetings { get; private set; }
        public bool CancelRequested { get; private set; }

        private DataGridViewRow editingBlock;
        public SubjectOfferingEditorDialog(SubjectOffering offering, List<Subject> subjects, List<AcademicProgram> programs, List<Department> departments, List<AcademicTerm> terms, AcademicTerm selectedTerm)
        {
            original = offering;
            this.subjects = subjects;
            this.programs = programs;
            existing = new ScheduleRepository(DbConnectionFactory.Default).GetAll(0);
            rooms = new RoomRepository(DbConnectionFactory.Default).GetAll().Where(item => item.IsActive).ToList();
            InitializeComponent();
            Text = offering == null ? "Create Subject Offering" : "Manage Subject Offering";
            department.SetChoices(departments, item => item.Code + " - " + item.Name);
            term.DataSource = terms;
            term.DisplayMember = "Name";
            term.SelectedItem = terms.FirstOrDefault(item => item.AcademicTermId == (offering == null ? selectedTerm.AcademicTermId : offering.AcademicTermId));
            department.SelectionChangeCommitted += (s, e) => BindPrograms();
            program.SelectionChangeCommitted += (s, e) => BindSubjects();
            term.SelectedIndexChanged += (s, e) => BindRooms();
            section.TextChanged += (s, e) => BindSections();
            foreach (Control input in new Control[]
            {
                days,
                start,
                end,
                enrollment
            }

            )
            {
                if (input is DateTimePicker)
                    ((DateTimePicker)input).ValueChanged += (s, e) => BindRooms();
                else
                    input.TextChanged += (s, e) => BindRooms();
            }

            addBlock.Click += AddBlock;
            editBlock.Click += EditBlock;
            removeBlock.Click += (s, e) =>
            {
                if (blocks.CurrentRow != null)
                    blocks.Rows.Remove(blocks.CurrentRow);
                editingBlock = null;
                addBlock.Text = "+ Add Block";
                BindRooms();
            };
            save.Click += SaveOffering;
            cancelOffering.Visible = offering != null;
            cancelOffering.Click += (s, e) =>
            {
                if (MessageBox.Show("Cancel this offering and release its schedule slots? Existing records will be retained.", "Cancel Offering", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    CancelRequested = true;
                    DialogResult = DialogResult.OK;
                }
            };
            AcademicProgram selectedProgram = programs.FirstOrDefault(item => offering != null && item.ProgramId == offering.ProgramId);
            Department selectedDepartment = departments.FirstOrDefault(item => selectedProgram != null && item.DepartmentId == selectedProgram.DepartmentId) ?? departments.FirstOrDefault();
            department.Choose(selectedDepartment);
            BindPrograms();
            if (selectedProgram != null)
            {
                program.Choose(selectedProgram);
                BindSubjects();
            }

            if (offering != null)
            {
                subject.Choose(subjects.FirstOrDefault(item => item.SubjectId == offering.SubjectId));
                year.SelectedItem = offering.YearLevel;
                section.Text = offering.Sections;
                foreach (Schedule meeting in existing.Where(item => item.SubjectOfferingId == offering.SubjectOfferingId))
                    AddMeetingRow(meeting);
            }
            else
                year.SelectedIndex = 0;
            BindSections();
            BindRooms();
        }

        private void BindPrograms()
        {
            Department selected = department.SelectedObject<Department>();
            program.SetChoices(programs.Where(item => selected != null && item.DepartmentId == selected.DepartmentId), item => item.Code + " - " + item.Name);
            BindSubjects();
        }

        private void BindSubjects()
        {
            AcademicProgram selected = program.SelectedObject<AcademicProgram>();
            subject.SetChoices(subjects.Where(item => selected != null && (!item.DepartmentId.HasValue || item.DepartmentId == selected.DepartmentId) && (!item.ProgramId.HasValue || item.ProgramId == selected.ProgramId)), item => item.ScheduleDisplay);
        }

        private void BindSections()
        {
            string selected = Convert.ToString(blockSection.SelectedItem);
            blockSection.Items.Clear();
            blockSection.Items.AddRange(section.Text.Split(',').Select(value => value.Trim()).Where(value => value.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Cast<object>().ToArray());
            if (blockSection.Items.Contains(selected))
                blockSection.SelectedItem = selected;
            else if (blockSection.Items.Count > 0)
                blockSection.SelectedIndex = 0;
        }

        private void BindRooms()
        {
            RoomRecord previous = room.SelectedObject<RoomRecord>();
            var candidate = new Schedule
            {
                Days = days.Text,
                StartTime = start.Value.TimeOfDay,
                EndTime = end.Value.TimeOfDay,
                AcademicTermId = (term.SelectedItem as AcademicTerm)?.AcademicTermId,
                ExpectedEnrollment = (int)enrollment.Value
            };
            var pending = blocks.Rows.Cast<DataGridViewRow>().Where(row => row != editingBlock).Select(row => row.Tag as Schedule).Where(item => item != null).ToList();
            room.SetChoices(rooms.Where(item => (item.Capacity == 0 || item.Capacity >= candidate.ExpectedEnrollment) && !existing.Where(meeting => original == null || meeting.SubjectOfferingId != original.SubjectOfferingId).Concat(pending).Any(meeting => string.Equals(meeting.Room, item.Name, StringComparison.OrdinalIgnoreCase) && candidate.Overlaps(meeting))), item => item.DisplayName + " (" + item.Capacity + " seats)");
            if (previous != null && room.Items.Count > 0)
                room.Choose(previous);
        }

        private void AddBlock(object sender, EventArgs e)
        {
            if (blockSection.SelectedItem == null || !new TimeSlot
            {
                Days = days.Text,
                StartTime = start.Value.TimeOfDay,
                EndTime = end.Value.TimeOfDay
            }.IsValid)
            {
                MessageBox.Show("Enter a section, valid class days (for example MWF or Tue,Thu), and a valid time range.");
                return;
            }

            RoomRecord selectedRoom = room.SelectedObject<RoomRecord>();
            if (!string.IsNullOrWhiteSpace(room.Text) && selectedRoom == null)
            {
                MessageBox.Show("Choose an available room from the list, or clear the field to assign a room later.");
                return;
            }

            Schedule previous = editingBlock == null ? null : editingBlock.Tag as Schedule;
            if (editingBlock != null)
                blocks.Rows.Remove(editingBlock);
            AddMeetingRow(new Schedule { ScheduleId = previous == null ? 0 : previous.ScheduleId, FacultyId = previous == null ? 0 : previous.FacultyId, Section = Convert.ToString(blockSection.SelectedItem), Days = days.Text, StartTime = start.Value.TimeOfDay, EndTime = end.Value.TimeOfDay, Room = selectedRoom == null ? null : selectedRoom.Name, ExpectedEnrollment = (int)enrollment.Value });
            editingBlock = null;
            addBlock.Text = "+ Add Block";
            BindRooms();
        }

        private void EditBlock(object sender, EventArgs e)
        {
            if (blocks.CurrentRow == null)
                return;
            editingBlock = blocks.CurrentRow;
            Schedule meeting = (Schedule)editingBlock.Tag;
            blockSection.SelectedItem = meeting.Section;
            days.Text = meeting.Days;
            start.Value = DateTime.Today.Add(meeting.StartTime);
            end.Value = DateTime.Today.Add(meeting.EndTime);
            enrollment.Value = Math.Min(enrollment.Maximum, meeting.ExpectedEnrollment);
            BindRooms();
            room.Choose(rooms.FirstOrDefault(item => item.Name == meeting.Room));
            addBlock.Text = "Update Block";
        }

        private void AddMeetingRow(Schedule meeting)
        {
            // Copy the persisted record so cancelling this editor cannot mutate loaded data.
            var copy = new Schedule
            {
                ScheduleId = meeting.ScheduleId,
                SubjectId = meeting.SubjectId,
                SubjectOfferingId = meeting.SubjectOfferingId,
                FacultyId = meeting.FacultyId,
                AcademicTermId = meeting.AcademicTermId,
                Section = meeting.Section,
                Days = meeting.Days,
                StartTime = meeting.StartTime,
                EndTime = meeting.EndTime,
                Room = meeting.Room,
                ExpectedEnrollment = meeting.ExpectedEnrollment
            };
            int row = blocks.Rows.Add(copy.Section, copy.Days, copy.TimeText, string.IsNullOrWhiteSpace(copy.Room) ? "Assign later" : copy.Room, copy.ExpectedEnrollment);
            blocks.Rows[row].Tag = copy;
        }

        private void SaveOffering(object sender, EventArgs e)
        {
            AcademicTerm selectedTerm = term.SelectedItem as AcademicTerm;
            AcademicProgram selectedProgram = program.SelectedObject<AcademicProgram>();
            Subject selectedSubject = subject.SelectedObject<Subject>();
            if (selectedTerm == null || !selectedTerm.IsCurrent || selectedProgram == null || selectedSubject == null || year.SelectedItem == null || string.IsNullOrWhiteSpace(section.Text))
            {
                MessageBox.Show("Select the active academic term, department, program, subject, year, and section(s).");
                return;
            }

            Offering = new SubjectOffering
            {
                SubjectOfferingId = original == null ? 0 : original.SubjectOfferingId,
                SubjectId = selectedSubject.SubjectId,
                AcademicTermId = selectedTerm.AcademicTermId,
                ProgramId = selectedProgram.ProgramId,
                YearLevel = Convert.ToString(year.SelectedItem),
                Sections = section.Text.Trim(),
                Status = "Active"
            };
            Meetings = blocks.Rows.Cast<DataGridViewRow>().Select(row => (Schedule)row.Tag).ToList();
            if (Meetings.Count == 0 && original == null)
            {
                MessageBox.Show("Add at least one schedule block. Use separate blocks for a 2+1-hour subject.");
                return;
            }

            try
            {
                new SubjectOfferingRepository(DbConnectionFactory.Default).SaveWithSchedules(Offering, Meetings);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Offering", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
