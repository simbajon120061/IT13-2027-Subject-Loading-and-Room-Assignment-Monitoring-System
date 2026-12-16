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
            if (subjects.Count == 0 || !programs.Any(item => item.IsActive) || terms.Count == 0)
            {
                MessageBox.Show("Create at least one active subject, program, and academic term first.", "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new OfferingEditorDialog(existing, subjects, programs.Where(item => item.IsActive).ToList(), terms, SaveOfferingAndRefresh))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (dialog.DeleteRequested)
                    {
                        repository.Delete(existing.SubjectOfferingId);
                        RefreshOfferings();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save the subject offering.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveOfferingAndRefresh(SubjectOffering offering)
        {
            repository.Save(offering);
            RefreshOfferings();
            MessageBox.Show(FindForm(), "The subject offering was saved successfully.", "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshOfferings()
        {
            offerings = repository.GetAll();
            BindOfferings();
        }

        private void CopyFromPreviousTerm(object sender, EventArgs e)
        {
            try
            {
                List<AcademicTerm> terms = new AcademicTermRepository(DbConnectionFactory.Default).GetAll();
                AcademicTerm current = terms.FirstOrDefault(term => term.IsCurrent);
                if (current == null)
                {
                    MessageBox.Show(this, "Set the current academic term before copying offerings.", "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                List<AcademicTerm> previousTerms = terms.Where(term => term.AcademicTermId != current.AcademicTermId)
                    .OrderByDescending(term => term.EndDate).ToList();
                if (previousTerms.Count == 0)
                {
                    MessageBox.Show(this, "There is no previous academic term to copy from.", "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new CopyOfferingsDialog(repository, previousTerms, current))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                        return;
                    RefreshOfferings();
                    MessageBox.Show(this, dialog.CopiedCount + " offering(s) copied. " + dialog.SkippedCount + " already existed and were skipped.",
                        "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Unable to copy subject offerings.\n\n" + ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            private readonly Action<SubjectOffering> saveOffering;
            private readonly List<SubjectChoice> allSubjectChoices;
            private List<SubjectChoice> programSubjectChoices = new List<SubjectChoice>();
            private bool updatingSubjectList;
            private Button saveButton;
            private Button saveAndAddButton;
            public SubjectOffering Offering { get; private set; }
            public bool DeleteRequested { get; private set; }

            public OfferingEditorDialog(SubjectOffering existing, List<Subject> subjects, List<AcademicProgram> programs, List<AcademicTerm> terms, Action<SubjectOffering> saveOffering)
            {
                editing = existing;
                this.saveOffering = saveOffering;
                allSubjectChoices = (subjects ?? new List<Subject>()).Select(item => new SubjectChoice(item)).ToList();
                InitializeOfferingEditorAppearance(existing);
                term.DataSource = terms;
                term.DisplayMember = "Name";
                term.ValueMember = "AcademicTermId";
                program.DataSource = programs.Where(item => item.IsActive).ToList();
                program.DisplayMember = "Name";
                program.ValueMember = "ProgramId";
                year.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
                InitializeOfferingStatusAppearance();
                if (existing != null)
                {
                    term.SelectedValue = existing.AcademicTermId;
                    program.SelectedValue = existing.ProgramId;
                    year.SelectedItem = existing.YearLevel;
                    active.Checked = existing.StatusText == "Active";
                }
                else
                {
                    term.SelectedItem = terms.FirstOrDefault(item => item.IsCurrent) ?? terms[0];
                    year.SelectedIndex = 0;
                    active.Checked = true;
                }

                PopulateSubjectsForSelectedProgram(existing == null ? (int?)null : existing.SubjectId);
                if (existing != null)
                    termSubjectCode.Text = existing.TermSubjectCode;

                program.SelectedIndexChanged += (sender, args) =>
                {
                    PopulateSubjectsForSelectedProgram(null);
                    ReloadSections(null);
                    UpdateSaveButtons();
                };
                year.SelectedIndexChanged += (sender, args) => ReloadSections(null);
                term.SelectedIndexChanged += (sender, args) => ReloadSections(null);
                subject.TextUpdate += Subject_TextUpdate;
                subject.SelectedIndexChanged += (sender, args) =>
                {
                    if (updatingSubjectList)
                        return;
                    Subject selected = SelectedSubject;
                    termSubjectCode.Text = selected == null ? string.Empty : selected.Code;
                    if (selected != null && !string.IsNullOrWhiteSpace(selected.YearLevel))
                    {
                        int yearIndex = year.FindStringExact(selected.YearLevel);
                        int numericYear;
                        if (yearIndex < 0 && int.TryParse(selected.YearLevel.Trim(), out numericYear) && numericYear >= 1 && numericYear <= year.Items.Count)
                            yearIndex = numericYear - 1;
                        if (yearIndex >= 0)
                            year.SelectedIndex = yearIndex;
                    }
                    UpdateSubjectDetailsAndSaveState();
                };
                termSubjectCode.TextChanged += (sender, args) => UpdateSaveButtons();
                sections.SelectionChanged += (sender, args) => UpdateSaveButtons();
                term.SelectedIndexChanged += (sender, args) => UpdateSaveButtons();
                program.SelectedIndexChanged += (sender, args) => UpdateSaveButtons();
                year.SelectedIndexChanged += (sender, args) => UpdateSaveButtons();
                ReloadSections(existing == null ? null : existing.Sections);

                InitializeOfferingEditorButtons(existing);
                UpdateSubjectDetailsAndSaveState();
            }

            private void Subject_TextUpdate(object sender, EventArgs e)
            {
                if (updatingSubjectList)
                    return;

                string query = subject.Text;
                int selectionStart = subject.SelectionStart;
                List<SubjectChoice> matches = FindSubjectMatches(query);
                updatingSubjectList = true;
                subject.BeginUpdate();
                subject.Items.Clear();
                if (matches.Count == 0)
                    subject.Items.Add(SubjectChoice.NoResults());
                else
                    subject.Items.AddRange(matches.Cast<object>().ToArray());
                subject.SelectedIndex = -1;
                subject.Text = query;
                subject.SelectionStart = Math.Min(selectionStart, subject.Text.Length);
                subject.DroppedDown = true;
                subject.EndUpdate();
                updatingSubjectList = false;
                termSubjectCode.Clear();
                UpdateSubjectDetailsAndSaveState();
            }

            private List<SubjectChoice> FindSubjectMatches(string query)
            {
                if (string.IsNullOrWhiteSpace(query))
                    return programSubjectChoices.ToList();
                return programSubjectChoices.Where(item =>
                    (item.Subject.Code ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (item.Subject.Title ?? string.Empty).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }

            private void PopulateSubjectsForSelectedProgram(int? selectedSubjectId)
            {
                AcademicProgram selectedProgram = program.SelectedItem as AcademicProgram;
                programSubjectChoices = selectedProgram == null
                    ? new List<SubjectChoice>()
                    : allSubjectChoices.Where(item => item.Subject.DepartmentId == selectedProgram.DepartmentId).ToList();

                updatingSubjectList = true;
                subject.BeginUpdate();
                subject.Items.Clear();
                if (programSubjectChoices.Count == 0)
                    subject.Items.Add(SubjectChoice.NoResults());
                else
                    subject.Items.AddRange(programSubjectChoices.Cast<object>().ToArray());

                SubjectChoice preselected = selectedSubjectId.HasValue
                    ? programSubjectChoices.FirstOrDefault(item => item.Subject.SubjectId == selectedSubjectId.Value)
                    : null;
                subject.SelectedItem = preselected;
                if (preselected == null)
                    subject.Text = string.Empty;
                subject.EndUpdate();
                updatingSubjectList = false;

                Subject selected = SelectedSubject;
                termSubjectCode.Text = selected == null ? string.Empty : selected.Code;
                UpdateSubjectDetailsAndSaveState();
            }

            private Subject SelectedSubject
            {
                get
                {
                    SubjectChoice choice = subject.SelectedItem as SubjectChoice;
                    return choice == null ? null : choice.Subject;
                }
            }

            private void UpdateSubjectDetailsAndSaveState()
            {
                Subject selected = SelectedSubject;
                subjectDetails.Text = selected == null
                    ? string.Empty
                    : "Units: " + selected.TotalUnits.ToString("0.##") + "  ·  Lec: " + selected.LectureHours.ToString("0.##") +
                      " hrs  ·  Lab: " + selected.LabHours.ToString("0.##") + " hrs  ·  " + selected.DepartmentName;
                UpdateSaveButtons();
            }

            private bool IsValidForSave()
            {
                return SelectedSubject != null && term.SelectedItem is AcademicTerm && program.SelectedItem is AcademicProgram &&
                    !string.IsNullOrWhiteSpace(Convert.ToString(year.SelectedItem)) && sections.SelectedSectionIds.Count > 0 &&
                    !string.IsNullOrWhiteSpace(termSubjectCode.Text) && termSubjectCode.Text.Trim().Length <= 30;
            }

            private void UpdateSaveButtons()
            {
                bool valid = IsValidForSave();
                if (saveButton != null)
                    saveButton.Enabled = valid;
                if (saveAndAddButton != null)
                    saveAndAddButton.Enabled = valid;
            }

            private void ReloadSections(string selectedCodes)
            {
                AcademicProgram selectedProgram = program.SelectedItem as AcademicProgram;
                string selectedYear = Convert.ToString(year.SelectedItem);
                if (selectedProgram == null || string.IsNullOrWhiteSpace(selectedYear))
                {
                    sections.SetAvailableSections(null, selectedCodes);
                    return;
                }

                List<AcademicSection> available = new AcademicSectionRepository(DbConnectionFactory.Default)
                    .GetActive(selectedProgram.Code, selectedYear);
                sections.SetAvailableSections(available, selectedCodes);
            }

            private void Save(object sender, EventArgs e)
            {
                if (!TryBuildOffering())
                {
                    return;
                }

                try
                {
                    saveOffering(Offering);
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void SaveAndAddAnother(object sender, EventArgs e)
            {
                if (!TryBuildOffering())
                    return;
                try
                {
                    saveOffering(Offering);
                    ClearSubjectSelection();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private bool TryBuildOffering()
            {
                if (!IsValidForSave())
                {
                    MessageBox.Show(this, "Select a subject, enter its term code, choose the academic term, program, year level, and at least one section.", "Subject Offerings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                Offering = new SubjectOffering
                {
                    SubjectOfferingId = editing == null ? 0 : editing.SubjectOfferingId,
                    SubjectId = SelectedSubject.SubjectId,
                    TermSubjectCode = termSubjectCode.Text.Trim(),
                    AcademicTermId = ((AcademicTerm)term.SelectedItem).AcademicTermId,
                    ProgramId = ((AcademicProgram)program.SelectedItem).ProgramId,
                    YearLevel = Convert.ToString(year.SelectedItem),
                    Sections = sections.SelectedSectionCodes,
                    Status = active.Checked ? "Active" : "Inactive"
                };
                return true;
            }

            private void ClearSubjectSelection()
            {
                updatingSubjectList = true;
                subject.BeginUpdate();
                subject.Items.Clear();
                if (programSubjectChoices.Count == 0)
                    subject.Items.Add(SubjectChoice.NoResults());
                else
                    subject.Items.AddRange(programSubjectChoices.Cast<object>().ToArray());
                subject.SelectedIndex = -1;
                subject.Text = string.Empty;
                subject.EndUpdate();
                updatingSubjectList = false;
                termSubjectCode.Clear();
                Offering = null;
                UpdateSubjectDetailsAndSaveState();
            }

            private void DeleteOffering_Click(object s, EventArgs e)
            {
                if (MessageBox.Show("Delete this subject offering?", "Subject Offerings", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    DeleteRequested = true;
                    DialogResult = DialogResult.OK;
                }
            }

            private sealed class SubjectChoice
            {
                public Subject Subject { get; private set; }
                private readonly string text;
                private SubjectChoice(Subject subject, string text)
                {
                    Subject = subject;
                    this.text = text;
                }
                public SubjectChoice(Subject subject) : this(subject, subject.ScheduleDisplay) { }
                public static SubjectChoice NoResults() { return new SubjectChoice(null, "No subjects found"); }
                public override string ToString() { return text; }
            }
        }

        private sealed class CopyOfferingsDialog : Form
        {
            private readonly SubjectOfferingRepository repository;
            private readonly AcademicTerm targetTerm;
            private readonly ComboBox sourceTerm = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly DataGridView grid = new DataGridView();
            private readonly Label countLabel = new Label();
            private readonly Button copyButton = new Button();
            private List<SubjectOffering> sourceOfferings = new List<SubjectOffering>();
            public int CopiedCount { get; private set; }
            public int SkippedCount { get; private set; }

            public CopyOfferingsDialog(SubjectOfferingRepository repository, List<AcademicTerm> previousTerms, AcademicTerm currentTerm)
            {
                this.repository = repository;
                targetTerm = currentTerm;
                Text = "Copy Offerings from Previous Term";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                BackColor = Color.White;
                Font = new Font("Segoe UI", 9F);
                ClientSize = new Size(900, 540);

                Controls.Add(new Label { Text = "Copy offerings into " + currentTerm.Name, Location = new Point(20, 16), AutoSize = true, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 39, 37) });
                Controls.Add(new Label { Text = "Previous term", Location = new Point(20, 58), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
                sourceTerm.Location = new Point(120, 54);
                sourceTerm.Size = new Size(360, 28);
                sourceTerm.DisplayMember = "Name";
                sourceTerm.ValueMember = "AcademicTermId";
                sourceTerm.DataSource = previousTerms;
                Controls.Add(sourceTerm);

                countLabel.Location = new Point(20, 91);
                countLabel.Size = new Size(850, 22);
                countLabel.ForeColor = Color.FromArgb(78, 89, 87);
                Controls.Add(countLabel);

                grid.Location = new Point(20, 118);
                grid.Size = new Size(860, 350);
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                grid.AllowUserToAddRows = false;
                grid.AllowUserToDeleteRows = false;
                grid.AllowUserToResizeRows = false;
                grid.RowHeadersVisible = false;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
                grid.MultiSelect = false;
                grid.BackgroundColor = Color.White;
                grid.BorderStyle = BorderStyle.FixedSingle;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 243);
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                grid.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
                grid.RowTemplate.Height = 30;
                grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "colSelect", HeaderText = "Copy", FillWeight = 48, FalseValue = false, TrueValue = true });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOldCode", HeaderText = "Previous Code", FillWeight = 92, ReadOnly = true });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSubject", HeaderText = "Subject", FillWeight = 180, ReadOnly = true });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSections", HeaderText = "Sections", FillWeight = 115, ReadOnly = true });
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNewCode", HeaderText = "New Term Code", FillWeight = 95 });
                grid.CellValueChanged += (sender, args) => UpdateCopyButton();
                grid.CurrentCellDirtyStateChanged += (sender, args) =>
                {
                    if (grid.IsCurrentCellDirty)
                        grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
                };
                grid.DataError += (sender, args) => { args.ThrowException = false; };
                Controls.Add(grid);

                copyButton.Text = "Copy Selected";
                copyButton.Location = new Point(680, 490);
                copyButton.Size = new Size(120, 34);
                copyButton.BackColor = Color.FromArgb(0, 75, 69);
                copyButton.ForeColor = Color.White;
                copyButton.FlatStyle = FlatStyle.Flat;
                copyButton.FlatAppearance.BorderSize = 0;
                copyButton.Click += CopySelected;
                Controls.Add(copyButton);
                var cancel = new Button { Text = "Cancel", Location = new Point(810, 490), Size = new Size(70, 34), DialogResult = DialogResult.Cancel };
                Controls.Add(cancel);
                AcceptButton = copyButton;
                CancelButton = cancel;

                sourceTerm.SelectedValueChanged += (sender, args) => LoadSourceOfferings();
                LoadSourceOfferings();
            }

            private void LoadSourceOfferings()
            {
                if (!(sourceTerm.SelectedItem is AcademicTerm selectedTerm))
                    return;
                sourceOfferings = repository.GetForTerm(selectedTerm.AcademicTermId);
                grid.Rows.Clear();
                foreach (SubjectOffering offering in sourceOfferings)
                {
                    int row = grid.Rows.Add(false, offering.TermSubjectCode, offering.SubjectTitle, offering.Sections, offering.CatalogSubjectCode);
                    grid.Rows[row].Tag = offering;
                }
                countLabel.Text = sourceOfferings.Count == 0
                    ? "No offerings were found in this term."
                    : sourceOfferings.Count + " offering(s). Select rows and enter the code for " + targetTerm.Name + ".";
                UpdateCopyButton();
            }

            private void UpdateCopyButton()
            {
                copyButton.Enabled = grid.Rows.Cast<DataGridViewRow>().Any(row => Convert.ToBoolean(row.Cells["colSelect"].Value ?? false));
            }

            private void CopySelected(object sender, EventArgs e)
            {
                try
                {
                    grid.EndEdit();
                    List<SubjectOffering> selected = new List<SubjectOffering>();
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (!Convert.ToBoolean(row.Cells["colSelect"].Value ?? false))
                            continue;
                        SubjectOffering source = row.Tag as SubjectOffering;
                        string code = Convert.ToString(row.Cells["colNewCode"].Value).Trim();
                        if (source == null || string.IsNullOrWhiteSpace(code) || code.Length > 30)
                            throw new InvalidOperationException("Enter a term code of 1 to 30 characters for every selected offering.");
                        source.TermSubjectCode = code;
                        selected.Add(source);
                    }
                    if (selected.Count == 0)
                        throw new InvalidOperationException("Select at least one offering to copy.");

                    AcademicTerm selectedSource = sourceTerm.SelectedItem as AcademicTerm;
                    CopiedCount = repository.CopySelectedFromTerm(selectedSource.AcademicTermId, targetTerm.AcademicTermId, selected, out int skipped);
                    SkippedCount = skipped;
                    DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Copy Offerings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private sealed class SectionPickerControl : UserControl
        {
            private readonly ComboBox summary = new ComboBox();
            private readonly CheckedListBox choices = new CheckedListBox();
            private readonly ToolStripDropDown popup = new ToolStripDropDown();
            private readonly ToolStripControlHost popupHost;

            public SectionPickerControl()
            {
                Height = 28;
                MinimumSize = new Size(120, 28);
                Margin = Padding.Empty;

                summary.Dock = DockStyle.Fill;
                summary.DropDownStyle = ComboBoxStyle.DropDownList;
                summary.Items.Add("Select section");
                summary.SelectedIndex = 0;
                Controls.Add(summary);

                choices.CheckOnClick = true;
                choices.BorderStyle = BorderStyle.None;
                choices.IntegralHeight = false;
                choices.DisplayMember = "SectionCode";
                choices.ValueMember = "SectionId";
                choices.Dock = DockStyle.Fill;

                popup.Padding = Padding.Empty;
                popup.AutoClose = true;
                popupHost = new ToolStripControlHost(choices)
                {
                    AutoSize = false,
                    Margin = Padding.Empty,
                    Padding = Padding.Empty
                };
                popup.Items.Add(popupHost);

                summary.DropDown += (sender, args) =>
                {
                    summary.DroppedDown = false;
                    if (IsHandleCreated && !IsDisposed)
                        BeginInvoke((MethodInvoker)ShowChoices);
                };
                choices.ItemCheck += (sender, args) =>
                {
                    if (IsHandleCreated && !IsDisposed)
                        BeginInvoke((MethodInvoker)UpdateSummary);
                };
                Resize += (sender, args) => ResizePopup();
                ResizePopup();
            }

            public List<int> SelectedSectionIds
            {
                get { return choices.CheckedItems.Cast<AcademicSection>().Select(item => item.SectionId).ToList(); }
            }

            public event EventHandler SelectionChanged;

            public string SelectedSectionCodes
            {
                get { return string.Join(", ", choices.CheckedItems.Cast<AcademicSection>().Select(item => item.SectionCode)); }
            }

            public void SetAvailableSections(IEnumerable<AcademicSection> available, string selectedCodes)
            {
                HashSet<string> selected = new HashSet<string>(
                    (selectedCodes ?? string.Empty).Split(',').Select(value => value.Trim()).Where(value => value.Length > 0),
                    StringComparer.OrdinalIgnoreCase);
                List<AcademicSection> items = (available ?? Enumerable.Empty<AcademicSection>()).ToList();

                choices.BeginUpdate();
                choices.Items.Clear();
                foreach (AcademicSection section in items)
                    choices.Items.Add(section, selected.Contains(section.SectionCode));
                choices.EndUpdate();

                Enabled = items.Count > 0;
                summary.Enabled = items.Count > 0;
                if (items.Count == 0)
                    SetSummaryText("No sections available");
                else
                    UpdateSummary();
                ResizePopup();
            }

            private void ShowChoices()
            {
                if (choices.Items.Count == 0 || IsDisposed)
                    return;
                ResizePopup();
                popup.Show(summary, new Point(0, summary.Height));
                choices.Focus();
            }

            private void ResizePopup()
            {
                int rowHeight = Math.Max(choices.ItemHeight, 20);
                int height = Math.Max(rowHeight + 4, Math.Min(180, choices.Items.Count * rowHeight + 4));
                popupHost.Size = new Size(Math.Max(Width, 160), height);
                choices.Height = height;
            }

            private void UpdateSummary()
            {
                if (choices.Items.Count == 0)
                {
                    SetSummaryText("No sections available");
                    return;
                }
                string text = SelectedSectionCodes;
                SetSummaryText(string.IsNullOrWhiteSpace(text) ? "Select section" : text);
                EventHandler handler = SelectionChanged;
                if (handler != null)
                    handler(this, EventArgs.Empty);
            }

            private void SetSummaryText(string text)
            {
                summary.BeginUpdate();
                summary.Items.Clear();
                summary.Items.Add(text);
                summary.SelectedIndex = 0;
                summary.EndUpdate();
            }
        }
    }
}
