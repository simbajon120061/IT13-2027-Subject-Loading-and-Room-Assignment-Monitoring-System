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
            ConfigureOfferingFilters();
            btnCreateOffering.Click += (sender, args) => EditOffering(null);
            programFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            yearFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            termFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            departmentFilter.SelectedIndexChanged += (sender, args) => BindPrograms();
            searchFilter.TextChanged += (sender, args) => BindOfferings();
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
                loading = true;
                departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
                programs = departments.SelectMany(item => new AcademicProgramRepository(DbConnectionFactory.Default).GetByDepartment(item.DepartmentId)).ToList();
                terms = new AcademicTermRepository(DbConnectionFactory.Default).GetAll();
                termFilter.DisplayMember = "Name";
                termFilter.DataSource = terms;
                termFilter.SelectedItem = terms.FirstOrDefault(item => item.IsCurrent);
                departmentFilter.Items.Clear();
                departmentFilter.Items.Add("All Departments");
                departmentFilter.Items.AddRange(departments.Select(item => item.Name).Cast<object>().ToArray());
                departmentFilter.SelectedIndex = 0;
                offerings = repository.GetAll();
                var schedules = new ScheduleRepository(DbConnectionFactory.Default).GetAll(0);
                foreach (SubjectOffering offering in offerings)
                    offering.ScheduleSummary = string.Join("; ", schedules.Where(item => item.SubjectOfferingId == offering.SubjectOfferingId).Select(item => item.Section + ": " + item.Days + " " + item.TimeText + " / " + (string.IsNullOrWhiteSpace(item.Room) ? "Room pending" : item.Room)));
                loading = false;
                BindPrograms();
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Unable to load subject offerings.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindOfferings()
        {
            if (loading)
                return;
            AcademicTerm term = termFilter.SelectedItem as AcademicTerm;
            ProgramChoice program = programFilter.SelectedItem as ProgramChoice;
            btnCreateOffering.Enabled = term != null && term.IsCurrent;
            string year = Convert.ToString(yearFilter.SelectedItem), keyword = searchFilter.Text.Trim();
            var rows = offerings.Where(item => term != null && item.AcademicTermId == term.AcademicTermId && (program == null || program.ProgramId == 0 || item.ProgramId == program.ProgramId) && (departmentFilter.SelectedIndex <= 0 || item.DepartmentName == Convert.ToString(departmentFilter.SelectedItem)) && (year == "All Year Levels" || item.YearLevel == year) && (item.SubjectCode + " " + item.SubjectTitle + " " + item.Sections).IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            grid.Rows.Clear();
            foreach (SubjectOffering item in rows)
            {
                int row = grid.Rows.Add(item.DisplayId, item.SubjectText, item.ProgramYearText, item.Sections, item.ScheduleSummary, item.StatusText, "Manage");
                grid.Rows[row].Tag = item;
            }
        }

        private void Grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "colAction")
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

            TextRenderer.DrawText(e.Graphics, Convert.ToString(e.FormattedValue), e.CellStyle.Font ?? grid.Font, buttonBounds, Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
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
            AcademicTerm selectedTerm = termFilter.SelectedItem as AcademicTerm;
            if (selectedTerm == null || (existing == null && !selectedTerm.IsCurrent))
            {
                MessageBox.Show("Select the active academic term before configuring offerings. Configure it in Academic Terms if none exists.", "Subject Offerings");
                return;
            }

            var subjects = new SubjectRepository(DbConnectionFactory.Default).Search("", "", "", "Active");
            if (subjects.Count == 0 || !programs.Any(item => item.IsActive))
            {
                MessageBox.Show("Create an active subject and program first.", "Subject Offerings");
                return;
            }

            using (var dialog = new SubjectOfferingEditorDialog(existing, subjects, programs.Where(item => item.IsActive).ToList(), departments, terms, selectedTerm))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (dialog.CancelRequested && existing != null)
                        repository.Delete(existing.SubjectOfferingId);
                    int selectedTermId = selectedTerm.AcademicTermId;
                    LoadData();
                    termFilter.SelectedItem = terms.FirstOrDefault(item => item.AcademicTermId == selectedTermId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private List<Department> departments = new List<Department>();
        private List<AcademicTerm> terms = new List<AcademicTerm>();
        private bool loading;
        private void BindPrograms()
        {
            if (loading)
                return;
            loading = true;
            programFilter.Items.Clear();
            programFilter.Items.Add(new ProgramChoice { Text = "All Programs" });
            foreach (AcademicProgram item in programs.Where(item => item.IsActive && (departmentFilter.SelectedIndex <= 0 || departments.Any(department => department.DepartmentId == item.DepartmentId && department.Name == Convert.ToString(departmentFilter.SelectedItem)))))
                programFilter.Items.Add(new ProgramChoice { ProgramId = item.ProgramId, Text = item.Code + " - " + item.Name });
            programFilter.SelectedIndex = 0;
            loading = false;
            BindOfferings();
        }
    }
}
