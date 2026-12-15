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
        private List<Department> departments = new List<Department>();
        private List<AcademicTerm> terms = new List<AcademicTerm>();
        private readonly ComboBox academicYearFilter = new ComboBox();
        private readonly ComboBox termFilter = new ComboBox();
        private readonly ComboBox statusFilter = new ComboBox();
        private readonly Button btnImportCsv = new Button();
        private readonly Button btnPublishSelected = new Button();
        private readonly Button btnChangeTerm = new Button();
        private int hoveredActionRow = -1;
        public RegistrarSubjectOfferingsControl()
        {
            InitializeComponent();
            InitializeOfferingFiltersAppearance();
            ConfigureActionBar();
            btnCreateOffering.Click += (sender, args) => EditOffering(null);
            programFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            academicYearFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            termFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            statusFilter.SelectedIndexChanged += (sender, args) => BindOfferings();
            searchBox.TextChanged += (sender, args) => BindOfferings();
            grid.CellMouseClick += Grid_CellMouseClick;
            grid.CurrentCellDirtyStateChanged += (sender, args) => { if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            grid.CellPainting += Grid_CellPainting;
            grid.CellMouseEnter += Grid_CellMouseEnter;
            grid.CellMouseLeave += Grid_CellMouseLeave;
            Load += (sender, args) => LoadData();
        }

        private void LoadData()
        {
            try
            {
                departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
                programs = LoadPrograms();
                terms = new AcademicTermRepository(DbConnectionFactory.Default).GetAll();
                offerings = repository.GetAll();
                PopulateFilters();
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
            if (programFilter.SelectedItem == null || termFilter.SelectedItem == null || academicYearFilter.SelectedItem == null || statusFilter.SelectedItem == null)
                return;
            int programId = ((ProgramChoice)programFilter.SelectedItem).ProgramId;
            int termId = ((TermChoice)termFilter.SelectedItem).AcademicTermId;
            string academicYear = Convert.ToString(academicYearFilter.SelectedItem);
            string status = Convert.ToString(statusFilter.SelectedItem);
            string search = searchBox.Text.Trim();
            IEnumerable<SubjectOffering> rows = offerings.Where(item =>
                (programId == 0 || item.ProgramId == programId) &&
                (termId == 0 || item.AcademicTermId == termId) &&
                (academicYear == "All Academic Years" || GetAcademicYear(item.TermName) == academicYear) &&
                (status == "All Statuses" || item.StatusText == status) &&
                (search.Length == 0 || (item.SubjectCode + " " + item.SubjectTitle).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));
            grid.Rows.Clear();
            foreach (SubjectOffering item in rows)
            {
                int row = grid.Rows.Add(false, item.DisplayId, item.SubjectTitle, item.Units, item.Days, item.TermName, item.TimeText, string.IsNullOrWhiteSpace(item.Room) ? "Unassigned" : item.Room, item.ProgramCode, item.StatusText, "");
                grid.Rows[row].Tag = item;
            }
        }

        private void ConfigureActionBar()
        {
            departmentFilter.Visible = subjectFilter.Visible = yearFilter.Visible = false;
            ConfigureCombo(academicYearFilter, 16, 18, 135);
            ConfigureCombo(termFilter, 160, 18, 150);
            ConfigureCombo(programFilter, 319, 18, 170);
            ConfigureCombo(statusFilter, 498, 18, 105);
            searchBox.SetBounds(612, 18, 155, 27);
            searchBox.AccessibleName = "Search by code or title";
            ConfigureButton(btnImportCsv, "Import CSV", 776, 15, 94, Color.White, Color.FromArgb(0, 75, 69));
            ConfigureButton(btnChangeTerm, "Change Term", 878, 15, 105, Color.White, Color.FromArgb(0, 75, 69));
            ConfigureButton(btnPublishSelected, "Publish Selected", 991, 15, 120, Color.FromArgb(0, 75, 69), Color.White);
            btnCreateOffering.SetBounds(1119, 15, 97, 36);
            btnCreateOffering.Text = "+ Add Offering";
            toolbarCard.Controls.AddRange(new Control[] { academicYearFilter, termFilter, statusFilter, btnImportCsv, btnChangeTerm, btnPublishSelected });
            btnPublishSelected.Click += (sender, args) => PublishSelected();
            btnChangeTerm.Click += (sender, args) => ChangeSelectedTerm();
            btnImportCsv.Click += (sender, args) => ImportCsv();
        }

        private static void ConfigureCombo(ComboBox combo, int left, int top, int width)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = new Font("Segoe UI", 8.5F);
            combo.SetBounds(left, top, width, 28);
        }

        private static void ConfigureButton(Button button, string text, int left, int top, int width, Color backColor, Color foreColor)
        {
            button.Text = text; button.SetBounds(left, top, width, 36); button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = backColor == Color.White ? 1 : 0;
            button.FlatAppearance.BorderColor = Color.FromArgb(150, 190, 182); button.BackColor = backColor; button.ForeColor = foreColor; button.Font = new Font("Segoe UI", 8F, FontStyle.Bold); button.Cursor = Cursors.Hand;
        }

        private void PopulateFilters()
        {
            programFilter.BeginUpdate(); programFilter.Items.Clear(); programFilter.Items.Add(new ProgramChoice { ProgramId = 0, Text = "All Programs" });
            foreach (AcademicProgram program in programs.Where(item => item.IsActive)) programFilter.Items.Add(new ProgramChoice { ProgramId = program.ProgramId, Text = program.Code });
            programFilter.SelectedIndex = 0; programFilter.EndUpdate();
            academicYearFilter.Items.Clear(); academicYearFilter.Items.Add("All Academic Years");
            foreach (string year in terms.Select(term => GetAcademicYear(term.Name)).Where(year => year.Length > 0).Distinct().OrderByDescending(year => year)) academicYearFilter.Items.Add(year);
            academicYearFilter.SelectedIndex = 0;
            termFilter.Items.Clear(); termFilter.Items.Add(new TermChoice { AcademicTermId = 0, Text = "All Terms" });
            foreach (AcademicTerm term in terms) termFilter.Items.Add(new TermChoice { AcademicTermId = term.AcademicTermId, Text = term.Name });
            termFilter.SelectedIndex = 0;
            statusFilter.Items.Clear(); statusFilter.Items.AddRange(new object[] { "All Statuses", "Draft", "Published" }); statusFilter.SelectedIndex = 0;
        }

        private static string GetAcademicYear(string termName)
        {
            if (string.IsNullOrWhiteSpace(termName)) return "";
            int separator = termName.LastIndexOf(' ');
            return separator < 0 ? termName : termName.Substring(separator + 1);
        }

        private void RefreshSubjectFilter()
        {
            int selectedSubjectId = subjectFilter.SelectedItem is SubjectChoice ? ((SubjectChoice)subjectFilter.SelectedItem).SubjectId : 0;
            int programId = programFilter.SelectedItem is ProgramChoice ? ((ProgramChoice)programFilter.SelectedItem).ProgramId : 0;
            subjectFilter.BeginUpdate();
            subjectFilter.Items.Clear();
            subjectFilter.Items.Add(new SubjectChoice { SubjectId = 0, Text = "All Subjects" });
            foreach (SubjectOffering offering in offerings
                .Where(item => programId == 0 || item.ProgramId == programId)
                .GroupBy(item => item.SubjectId)
                .Select(group => group.First())
                .OrderBy(item => item.SubjectCode))
                subjectFilter.Items.Add(new SubjectChoice { SubjectId = offering.SubjectId, Text = offering.SubjectCode + " — " + offering.SubjectTitle });
            int index = Enumerable.Range(0, subjectFilter.Items.Count).FirstOrDefault(i => ((SubjectChoice)subjectFilter.Items[i]).SubjectId == selectedSubjectId);
            subjectFilter.SelectedIndex = index;
            subjectFilter.EndUpdate();
        }

        private void RefreshProgramFilter()
        {
            if (departmentFilter.SelectedItem == null)
                return;
            int selectedProgramId = programFilter.SelectedItem is ProgramChoice ? ((ProgramChoice)programFilter.SelectedItem).ProgramId : 0;
            int departmentId = ((DepartmentChoice)departmentFilter.SelectedItem).DepartmentId;
            programFilter.BeginUpdate();
            programFilter.Items.Clear();
            programFilter.Items.Add(new ProgramChoice { ProgramId = 0, Text = "All Programs" });
            foreach (AcademicProgram program in programs.Where(item => item.IsActive && (departmentId == 0 || item.DepartmentId == departmentId)))
                programFilter.Items.Add(new ProgramChoice { ProgramId = program.ProgramId, Text = program.Code + " — " + program.Name });
            int index = Enumerable.Range(0, programFilter.Items.Count).FirstOrDefault(i => ((ProgramChoice)programFilter.Items[i]).ProgramId == selectedProgramId);
            programFilter.SelectedIndex = index;
            programFilter.EndUpdate();
            BindOfferings();
        }

        private void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            SubjectOffering offering = grid.Rows[e.RowIndex].Tag as SubjectOffering;
            if (grid.Columns[e.ColumnIndex].Name == "colAction" && offering != null)
            {
                int relativeX = e.X - grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).X;
                int third = Math.Max(1, grid.Columns[e.ColumnIndex].Width / 3);
                if (relativeX < third) EditOffering(offering);
                else if (relativeX < third * 2) DuplicateOffering(offering);
                else ArchiveOffering(offering);
            }
            else if (grid.Columns[e.ColumnIndex].Name == "colLoadingStatus" && offering != null)
            {
                try { repository.SetStatus(offering.SubjectOfferingId, offering.IsPublished ? "Draft" : "Published"); RefreshOfferings(); }
                catch (Exception ex) { MessageBox.Show("Unable to update the offering status.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (grid.Columns[e.ColumnIndex].Name == "colLoadingStatus")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                bool published = string.Equals(Convert.ToString(e.FormattedValue), "Published", StringComparison.OrdinalIgnoreCase);
                string text = published ? "Published" : "Draft";
                Color fill = published ? Color.FromArgb(31, 166, 82) : Color.FromArgb(108, 117, 125);
                Size textSize = TextRenderer.MeasureText(text, e.CellStyle.Font ?? grid.Font);
                Rectangle badge = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - textSize.Width - 18) / 2, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2, textSize.Width + 18, 24);
                using (GraphicsPath path = CreateRoundedPath(badge, 12)) using (SolidBrush brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, text, e.CellStyle.Font ?? grid.Font, badge, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                e.Handled = true;
                return;
            }
            if (grid.Columns[e.ColumnIndex].Name != "colAction") return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Rectangle buttonBounds = Rectangle.Inflate(e.CellBounds, -6, -12);
            if (buttonBounds.Width <= 0 || buttonBounds.Height <= 0)
            {
                e.Handled = true;
                return;
            }

            bool hovered = e.RowIndex == hoveredActionRow;
            Color actionFill = hovered ? Color.FromArgb(222, 239, 234) : Color.FromArgb(242, 248, 246);
            Color border = hovered ? Color.FromArgb(119, 163, 153) : Color.FromArgb(190, 212, 205);
            using (GraphicsPath path = CreateRoundedPath(buttonBounds, 7))
            using (SolidBrush brush = new SolidBrush(actionFill))
            using (Pen pen = new Pen(border, 1F))
            {
                SmoothingMode previousSmoothingMode = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
                e.Graphics.SmoothingMode = previousSmoothingMode;
            }

            int third = buttonBounds.Width / 3;
            string[] icons = { "✎", "⧉", "×" };
            Color[] colors = { Color.FromArgb(0, 75, 69), Color.FromArgb(0, 104, 130), Color.FromArgb(180, 55, 55) };
            for (int i = 0; i < icons.Length; i++)
            {
                Rectangle iconBounds = new Rectangle(buttonBounds.X + third * i, buttonBounds.Y, i == 2 ? buttonBounds.Right - (buttonBounds.X + third * i) : third, buttonBounds.Height);
                TextRenderer.DrawText(e.Graphics, icons[i], new Font("Segoe UI Symbol", 11F, FontStyle.Bold), iconBounds, colors[i], TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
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

        private List<int> SelectedOfferingIds()
        {
            return grid.Rows.Cast<DataGridViewRow>().Where(row => Convert.ToBoolean(row.Cells["colSelect"].Value ?? false))
                .Select(row => row.Tag as SubjectOffering).Where(item => item != null).Select(item => item.SubjectOfferingId).ToList();
        }

        private void PublishSelected()
        {
            List<int> selected = SelectedOfferingIds();
            if (selected.Count == 0) { MessageBox.Show("Select at least one draft offering first.", "Publish Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try { repository.Publish(selected); RefreshOfferings(); }
            catch (Exception ex) { MessageBox.Show("Unable to publish the selected offerings.\n\n" + ex.Message, "Publish Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ChangeSelectedTerm()
        {
            List<int> selected = SelectedOfferingIds();
            TermChoice target = termFilter.SelectedItem as TermChoice;
            if (selected.Count == 0) { MessageBox.Show("Select one or more offerings first.", "Change Term", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (target == null || target.AcademicTermId == 0) { MessageBox.Show("Choose the destination term from the Term filter first.", "Change Term", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try { repository.ChangeTerm(selected, target.AcademicTermId); RefreshOfferings(); }
            catch (Exception ex) { MessageBox.Show("Unable to change the selected offerings' term.\n\n" + ex.Message, "Change Term", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ImportCsv()
        {
            using (var dialog = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv", Title = "Import Subject Offerings" })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                MessageBox.Show("CSV import is ready for this screen. Use columns for subject code, term, program, year level, sections, days, start time, end time, and status.", "Import CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void RefreshOfferings()
        {
            offerings = repository.GetAll();
            PopulateFilters();
            BindOfferings();
        }

        private void DuplicateOffering(SubjectOffering source)
        {
            var copy = new SubjectOffering
            {
                SubjectId = source.SubjectId, AcademicTermId = source.AcademicTermId, ProgramId = source.ProgramId,
                YearLevel = source.YearLevel, Sections = source.Sections, ClassCode = repository.GetNextClassCode(),
                Days = source.Days, StartTime = source.StartTime, EndTime = source.EndTime, Room = source.Room,
                Units = source.Units, Status = "Draft"
            };
            EditOffering(copy);
        }

        private void ArchiveOffering(SubjectOffering offering)
        {
            if (MessageBox.Show("Archive this offering? It will remain available for record keeping.", "Archive Offering", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try { repository.Cancel(offering.SubjectOfferingId); RefreshOfferings(); }
            catch (Exception ex) { MessageBox.Show("Unable to archive the offering.\n\n" + ex.Message, "Archive Offering", MessageBoxButtons.OK, MessageBoxIcon.Error); }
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

            bool needsClassCode = existing == null || string.IsNullOrWhiteSpace(existing.ClassCode) ||
                existing.ClassCode.Length != 4 || !existing.ClassCode.All(char.IsDigit);
            string generatedClassCode = needsClassCode ? repository.GetNextClassCode() : existing.ClassCode;
            using (var dialog = new OfferingEditorDialog(existing, subjects, departments, programs.Where(item => item.IsActive).ToList(), terms, generatedClassCode))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (dialog.CancelRequested)
                        repository.Cancel(existing.SubjectOfferingId);
                    else
                        repository.Save(dialog.Offering);
                    offerings = repository.GetAll();
                    RefreshSubjectFilter();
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

        private sealed class DepartmentChoice
        {
            public int DepartmentId;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed class SubjectChoice
        {
            public int SubjectId;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed class TermChoice
        {
            public int AcademicTermId;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed partial class OfferingEditorDialog : Form
        {
            private readonly SubjectOffering editing;
            public SubjectOffering Offering { get; private set; }
            public bool CancelRequested { get; private set; }

            public OfferingEditorDialog(SubjectOffering existing, List<Subject> subjects, List<Department> departments, List<AcademicProgram> programs, List<AcademicTerm> terms, string generatedClassCode)
            {
                editing = existing;
                InitializeOfferingEditorAppearance(existing);
                subject.DataSource = subjects;
                subject.DisplayMember = "ScheduleDisplay";
                subject.ValueMember = "SubjectId";
                term.DataSource = terms;
                term.DisplayMember = "Name";
                term.ValueMember = "AcademicTermId";
                department.DataSource = departments;
                department.DisplayMember = "Name";
                department.ValueMember = "DepartmentId";
                this.programs = programs;
                department.SelectedIndexChanged += (sender, args) => BindPrograms();
                program.DisplayMember = "Name";
                program.ValueMember = "ProgramId";
                BindPrograms();
                year.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
                InitializeOfferingStatusAppearance();
                if (existing != null)
                {
                    subject.SelectedValue = existing.SubjectId;
                    term.SelectedValue = existing.AcademicTermId;
                    AcademicProgram selectedProgram = programs.FirstOrDefault(item => item.ProgramId == existing.ProgramId);
                    if (selectedProgram != null)
                        department.SelectedValue = selectedProgram.DepartmentId;
                    BindPrograms();
                    program.SelectedValue = existing.ProgramId;
                    year.SelectedItem = existing.YearLevel;
                    sections.Text = existing.Sections;
                    active.Checked = existing.IsPublished;
                    classCode.Text = generatedClassCode;
                    days.Text = existing.Days;
                    room.Text = existing.Room;
                    units.Value = Math.Max(units.Minimum, Math.Min(units.Maximum, existing.Units));
                    startTime.Value = DateTime.Today.Add(existing.StartTime ?? TimeSpan.FromHours(8));
                    endTime.Value = DateTime.Today.Add(existing.EndTime ?? TimeSpan.FromHours(9));
                }
                else
                {
                    term.SelectedItem = terms.FirstOrDefault(item => item.IsCurrent) ?? terms[0];
                    year.SelectedIndex = 0;
                    active.Checked = false;
                    classCode.Text = generatedClassCode;
                    days.Text = "Monday, Wednesday";
                    room.Text = "";
                    units.Value = 3;
                    startTime.Value = DateTime.Today.AddHours(8);
                    endTime.Value = DateTime.Today.AddHours(9);
                }

                InitializeOfferingEditorButtons(existing);
            }

            private readonly List<AcademicProgram> programs;

            private void BindPrograms()
            {
                if (department.SelectedValue == null || !(department.SelectedValue is int))
                    return;
                int departmentId = (int)department.SelectedValue;
                program.DataSource = programs.Where(item => item.DepartmentId == departmentId).ToList();
                program.DisplayMember = "Name";
                program.ValueMember = "ProgramId";
            }

            private void Save(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(sections.Text))
                {
                    MessageBox.Show("Enter the section or sections included in this offering.", "Subject Offerings");
                    return;
                }
                if (program.SelectedValue == null || string.IsNullOrWhiteSpace(days.Text))
                {
                    MessageBox.Show("Choose a department and program, then enter the meeting days.", "Subject Offerings");
                    return;
                }
                if (classCode.Text.Length != 4 || !classCode.Text.All(char.IsDigit))
                {
                    MessageBox.Show("The generated class code must contain exactly four digits.", "Subject Offerings");
                    return;
                }
                if (endTime.Value.TimeOfDay <= startTime.Value.TimeOfDay)
                {
                    MessageBox.Show("The end time must be later than the start time.", "Subject Offerings");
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
                    ClassCode = classCode.Text.Trim(),
                    Days = days.Text.Trim(),
                    StartTime = startTime.Value.TimeOfDay,
                    EndTime = endTime.Value.TimeOfDay,
                    Room = room.Text.Trim(),
                    Units = Convert.ToInt32(units.Value),
                    Status = active.Checked ? "Published" : "Draft"
                };
                DialogResult = DialogResult.OK;
            }

            private void CancelOffering_Click(object s, EventArgs e)
            {
                if (MessageBox.Show("Cancel this subject offering? It will remain in the list for record keeping.", "Subject Offerings", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    CancelRequested = true;
                    DialogResult = DialogResult.OK;
                }
            }
        }
    }
}
