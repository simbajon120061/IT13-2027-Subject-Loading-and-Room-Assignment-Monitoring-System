using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>Creates curriculum offerings for a specific term, program, and year level.</summary>
    public partial class RegistrarSubjectOfferingsControl : UserControl
    {
        private readonly SubjectOfferingRepository repository = new SubjectOfferingRepository(DbConnectionFactory.Default);
        private List<SubjectOffering> offerings = new List<SubjectOffering>();
        private List<AcademicProgram> programs = new List<AcademicProgram>();

        public RegistrarSubjectOfferingsControl()
        {
            InitializeComponent();
            programFilter.Items.Clear(); yearFilter.Items.Clear();
            yearFilter.Items.Add("All Year Levels");
            yearFilter.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            yearFilter.SelectedIndex = 0;
            btnCreateOffering.Text = "+   Create Subject Offering";
            btnCreateOffering.Click += (sender, args) => EditOffering(null);
            programFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            yearFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            grid.CellContentClick += Grid_CellContentClick;
            Load += (sender, args) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                programs = LoadPrograms();
                programFilter.BeginUpdate(); programFilter.Items.Clear();
                programFilter.Items.Add(new ProgramChoice { ProgramId = 0, Text = "All Programs" });
                foreach (AcademicProgram program in programs.Where(item => item.IsActive))
                    programFilter.Items.Add(new ProgramChoice { ProgramId = program.ProgramId, Text = program.Code + " — " + program.Name });
                programFilter.EndUpdate(); programFilter.SelectedIndex = 0;
                offerings = repository.GetAll();
                BindOfferings();
            }
            catch (Exception ex) { MessageBox.Show("Unable to load subject offerings.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private List<AcademicProgram> LoadPrograms()
        {
            var result = new List<AcademicProgram>();
            foreach (Department department in new DepartmentRepository(DbConnectionFactory.Default).GetAll())
                result.AddRange(new AcademicProgramRepository(DbConnectionFactory.Default).GetByDepartment(department.DepartmentId));
            return result;
        }

        private void BindOfferings()
        {
            if (programFilter.SelectedItem == null || yearFilter.SelectedItem == null) return;
            int programId = ((ProgramChoice)programFilter.SelectedItem).ProgramId;
            string year = Convert.ToString(yearFilter.SelectedItem);
            IEnumerable<SubjectOffering> rows = offerings.Where(item => (programId == 0 || item.ProgramId == programId) &&
                (year == "All Year Levels" || item.YearLevel == year));
            grid.Rows.Clear();
            foreach (SubjectOffering item in rows)
            {
                int row = grid.Rows.Add(item.DisplayId, item.SubjectText, item.ProgramYearText, item.Sections, item.StatusText, "Manage");
                grid.Rows[row].Tag = item;
            }
        }

        private void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colAction") return;
            EditOffering(grid.Rows[e.RowIndex].Tag as SubjectOffering);
        }

        private void EditOffering(SubjectOffering existing)
        {
            List<Subject> subjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "Active");
            List<AcademicTerm> terms = new AcademicTermRepository(DbConnectionFactory.Default).GetAll();
            if (subjects.Count == 0 || programs.Count == 0 || terms.Count == 0)
            {
                MessageBox.Show("Create at least one active subject, program, and academic term first.", "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dialog = new OfferingEditorDialog(existing, subjects, programs.Where(item => item.IsActive).ToList(), terms))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    if (dialog.DeleteRequested) repository.Delete(existing.SubjectOfferingId);
                    else repository.Save(dialog.Offering);
                    offerings = repository.GetAll(); BindOfferings();
                }
                catch (Exception ex) { MessageBox.Show("Unable to save the subject offering.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private sealed class ProgramChoice { public int ProgramId; public string Text; public override string ToString() { return Text; } }

        private sealed class OfferingEditorDialog : Form
        {
            private readonly ComboBox subject = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly ComboBox term = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly ComboBox program = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly ComboBox year = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly TextBox sections = new TextBox();
            private readonly CheckBox active = new CheckBox { Text = "Active offering" };
            private readonly SubjectOffering editing;
            public SubjectOffering Offering { get; private set; }
            public bool DeleteRequested { get; private set; }

            public OfferingEditorDialog(SubjectOffering existing, List<Subject> subjects, List<AcademicProgram> programs, List<AcademicTerm> terms)
            {
                editing = existing; Text = existing == null ? "Create Subject Offering" : "Manage Subject Offering"; StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog; ClientSize = new System.Drawing.Size(430, 360); MaximizeBox = false; MinimizeBox = false;
                AddRow("Subject", subject, 18); AddRow("Academic term", term, 72); AddRow("Program", program, 126); AddRow("Year level", year, 180); AddRow("Sections", sections, 234);
                subject.DataSource = subjects; subject.DisplayMember = "ScheduleDisplay"; subject.ValueMember = "SubjectId";
                term.DataSource = terms; term.DisplayMember = "Name"; term.ValueMember = "AcademicTermId";
                program.DataSource = programs; program.DisplayMember = "Name"; program.ValueMember = "ProgramId";
                year.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
                active.Location = new System.Drawing.Point(165, 272); active.AutoSize = true; Controls.Add(active);
                if (existing != null) { subject.SelectedValue = existing.SubjectId; term.SelectedValue = existing.AcademicTermId; program.SelectedValue = existing.ProgramId; year.SelectedItem = existing.YearLevel; sections.Text = existing.Sections; active.Checked = existing.StatusText == "Active"; }
                else { term.SelectedItem = terms.FirstOrDefault(item => item.IsCurrent) ?? terms[0]; year.SelectedIndex = 0; active.Checked = true; }
                var save = new Button { Text = "Save", Location = new System.Drawing.Point(248, 310), Size = new System.Drawing.Size(78, 32) }; save.Click += Save;
                var cancel = new Button { Text = "Cancel", Location = new System.Drawing.Point(336, 310), Size = new System.Drawing.Size(78, 32), DialogResult = DialogResult.Cancel }; Controls.Add(save); Controls.Add(cancel);
                if (existing != null) { var delete = new Button { Text = "Delete", Location = new System.Drawing.Point(18, 310), Size = new System.Drawing.Size(78, 32) }; delete.Click += (s,e) => { if (MessageBox.Show("Delete this subject offering?", "Subject Offerings", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes) { DeleteRequested=true; DialogResult=DialogResult.OK; } }; Controls.Add(delete); }
                AcceptButton = save; CancelButton = cancel;
            }
            private void AddRow(string label, Control input, int top) { Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(18, top + 5), AutoSize = true }); input.SetBounds(165, top, 249, 28); Controls.Add(input); }
            private void Save(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(sections.Text)) { MessageBox.Show("Enter the section or sections included in this offering.", "Subject Offerings"); return; }
                Offering = new SubjectOffering { SubjectOfferingId = editing == null ? 0 : editing.SubjectOfferingId, SubjectId = Convert.ToInt32(subject.SelectedValue), AcademicTermId = Convert.ToInt32(term.SelectedValue), ProgramId = Convert.ToInt32(program.SelectedValue), YearLevel = Convert.ToString(year.SelectedItem), Sections = sections.Text.Trim(), Status = active.Checked ? "Active" : "Inactive" }; DialogResult = DialogResult.OK;
            }
        }
    }
}
