using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        private int hoveredActionRow = -1;
        public RegistrarSubjectOfferingsControl()
        {
            InitializeComponent();
            InitializeOfferingFiltersAppearance();
            btnCreateOffering.Click += (sender, args) => EditOffering(null);
            programFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            yearFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            grid.CellContentClick += Grid_CellContentClick;
            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseEnter += Grid_CellMouseEnter;
            grid.CellMouseLeave += Grid_CellMouseLeave;
            Load += (sender, args) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                programs = LoadPrograms();
                programFilter.BeginUpdate();
                programFilter.Items.Clear();
                programFilter.Items.Add(new ProgramChoice { ProgramId = 0, Text = "All Programs" });
                foreach (AcademicProgram program in programs.Where(item => item.IsActive))
                    programFilter.Items.Add(new ProgramChoice { ProgramId = program.ProgramId, Text = program.Code + " — " + program.Name });
                programFilter.EndUpdate();
                programFilter.SelectedIndex = 0;
                offerings = repository.GetAll();
                BindOfferings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load subject offerings.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            if (programFilter.SelectedItem == null || yearFilter.SelectedItem == null)
                return;
            int programId = ((ProgramChoice)programFilter.SelectedItem).ProgramId;
            string year = Convert.ToString(yearFilter.SelectedItem);
            IEnumerable<SubjectOffering> rows = offerings.Where(item => (programId == 0 || item.ProgramId == programId) && (year == "All Year Levels" || item.YearLevel == year));
            grid.Rows.Clear();
            foreach (SubjectOffering item in rows)
            {
                int row = grid.Rows.Add(item.DisplayId, item.SubjectText, item.ProgramYearText, item.Sections, item.StatusText, "Manage");
                grid.Rows[row].Tag = item;
            }
        }

        private void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colAction")
                return;
            EditOffering(grid.Rows[e.RowIndex].Tag as SubjectOffering);
        }

        private void Grid_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colAction")
                return;
            hoveredActionRow = e.RowIndex;
            grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private void Grid_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colAction")
                return;
            hoveredActionRow = -1;
            grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Columns[e.ColumnIndex].Name != "colAction")
                return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Rectangle buttonBounds = Rectangle.Inflate(e.CellBounds, -8, -8);
            if (buttonBounds.Width <= 0 || buttonBounds.Height <= 0)
            {
                e.Handled = true;
                return;
            }

            bool hovered = e.RowIndex == hoveredActionRow;
            Color fill = hovered ? Color.FromArgb(222, 239, 234) : Color.FromArgb(242, 248, 246);
            Color border = hovered ? Color.FromArgb(119, 163, 153) : Color.FromArgb(190, 212, 205);
            using (GraphicsPath path = CreateRoundedPath(buttonBounds, 7))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border, 1F))
            {
                SmoothingMode previousSmoothingMode = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
                e.Graphics.SmoothingMode = previousSmoothingMode;
            }

            TextRenderer.DrawText(e.Graphics, Convert.ToString(e.FormattedValue), e.CellStyle.Font ?? grid.Font,
                buttonBounds, Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            e.Handled = true;
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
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
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (dialog.DeleteRequested)
                        repository.Delete(existing.SubjectOfferingId);
                    else
                        repository.Save(dialog.Offering);
                    offerings = repository.GetAll();
                    BindOfferings();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save the subject offering.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private sealed class ProgramChoice
        {
            public int ProgramId;
            public string Text;
            public override string ToString()
            {
                return Text;
            }
        }

        private sealed partial class OfferingEditorDialog : Form
        {
            private readonly SubjectOffering editing;
            public SubjectOffering Offering { get; private set; }
            public bool DeleteRequested { get; private set; }

            public OfferingEditorDialog(SubjectOffering existing, List<Subject> subjects, List<AcademicProgram> programs, List<AcademicTerm> terms)
            {
                editing = existing;
                InitializeOfferingEditorAppearance(existing);
                subject.DataSource = subjects;
                subject.DisplayMember = "ScheduleDisplay";
                subject.ValueMember = "SubjectId";
                term.DataSource = terms;
                term.DisplayMember = "Name";
                term.ValueMember = "AcademicTermId";
                program.DataSource = programs;
                program.DisplayMember = "Name";
                program.ValueMember = "ProgramId";
                year.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
                InitializeOfferingStatusAppearance();
                if (existing != null)
                {
                    subject.SelectedValue = existing.SubjectId;
                    term.SelectedValue = existing.AcademicTermId;
                    program.SelectedValue = existing.ProgramId;
                    year.SelectedItem = existing.YearLevel;
                    sections.Text = existing.Sections;
                    active.Checked = existing.StatusText == "Active";
                }
                else
                {
                    term.SelectedItem = terms.FirstOrDefault(item => item.IsCurrent) ?? terms[0];
                    year.SelectedIndex = 0;
                    active.Checked = true;
                }

                InitializeOfferingEditorButtons(existing);
            }

            private void Save(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(sections.Text))
                {
                    MessageBox.Show("Enter the section or sections included in this offering.", "Subject Offerings");
                    return;
                }

                Offering = new SubjectOffering
                {
                    SubjectOfferingId = editing == null ? 0 : editing.SubjectOfferingId,
                    SubjectId = Convert.ToInt32(subject.SelectedValue),
                    AcademicTermId = Convert.ToInt32(term.SelectedValue),
                    ProgramId = Convert.ToInt32(program.SelectedValue),
                    YearLevel = Convert.ToString(year.SelectedItem),
                    Sections = sections.Text.Trim(),
                    Status = active.Checked ? "Active" : "Inactive"
                };
                DialogResult = DialogResult.OK;
            }

            private void DeleteOffering_Click(object s, EventArgs e)
            {
                if (MessageBox.Show("Delete this subject offering?", "Subject Offerings", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    DeleteRequested = true;
                    DialogResult = DialogResult.OK;
                }
            }
        }
    }
}
