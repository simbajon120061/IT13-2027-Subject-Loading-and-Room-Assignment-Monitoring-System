using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
public sealed partial class DepartmentsProgramsControl : UserControl
    {
        private readonly Action<string> navigate;
        private List<Department> departmentData = new List<Department>();
        private List<Subject> subjectData = new List<Subject>();
        private List<AcademicProgram> programData = new List<AcademicProgram>();

        public DepartmentsProgramsControl() : this(null) { }

        public DepartmentsProgramsControl(Action<string> navigate)
        {
            this.navigate = navigate;
            InitializeComponent();
            statusMessage.Visible = false;
            programGrid.Dock = DockStyle.Fill;
            addDepartment.Click += (s, e) => ShowDepartmentEditor(null);
            editDepartment.Click += (s, e) => ShowSelectedDepartmentEditor();
            refresh.Click += (s, e) => LoadData();
            manageCatalog.Click += (s, e) => ShowProgramEditor(null);
            departmentList.DrawItem += DrawDepartmentItem;
            departmentList.SelectedIndexChanged += (s, e) => BindSelectedDepartment();
            departmentList.DoubleClick += (s, e) => ShowSelectedDepartmentEditor();
            departmentList.MouseDown += DepartmentList_MouseDown;
            programGrid.CellContentClick += ProgramGrid_CellContentClick;
            programGrid.CellPainting += ProgramGrid_CellPainting;
            programGrid.RowTemplate.Height = 62;
            programGrid.ColumnHeadersHeight = 40;
            programGrid.DefaultCellStyle.Padding = new Padding(6, 5, 6, 5);
            programGrid.Columns[0].FillWeight = 70;
            programGrid.Columns[1].FillWeight = 190;
            programGrid.Columns[2].FillWeight = 80;
            programGrid.Columns[3].FillWeight = 80;
            programGrid.Columns[4].FillWeight = 65;
            programGrid.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            programGrid.Columns[4].DefaultCellStyle.SelectionBackColor = Color.White;
            Resize += (s, e) => LayoutDepartmentPage();
            departmentsHeader.Resize += (s, e) => LayoutHeaders();
            programsHeader.Resize += (s, e) => LayoutHeaders();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();
            LayoutDepartmentPage();
            Load += (s, e) => LoadData();
        }

        private void DrawDepartmentItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= departmentList.Items.Count) return;
            DepartmentListItem item = departmentList.Items[e.Index] as DepartmentListItem;
            if (item == null) return;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var background = new SolidBrush(selected ? Color.FromArgb(238, 246, 244) : Color.White))
                e.Graphics.FillRectangle(background, e.Bounds);
            using (var codeFont = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var nameFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (var detailFont = new Font("Segoe UI", 8F))
            using (var linePen = new Pen(AdminPageStyle.Line))
            using (var buttonPen = new Pen(AdminPageStyle.Line))
            using (var buttonBrush = new SolidBrush(Color.White))
            {
                int actionLeft = e.Bounds.Right - 48;
                TextRenderer.DrawText(e.Graphics, item.Department.Code, codeFont, new Rectangle(e.Bounds.X + 12, e.Bounds.Y + 9, 42, 18), AdminPageStyle.Teal, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, item.Department.Name, nameFont, new Rectangle(e.Bounds.X + 58, e.Bounds.Y + 7, Math.Max(55, actionLeft - e.Bounds.X - 66), 20), AdminPageStyle.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, item.FacultyCount + " Faculty · " + item.SubjectCount + " Subjects", detailFont, new Rectangle(e.Bounds.X + 12, e.Bounds.Y + 33, Math.Max(80, actionLeft - e.Bounds.X - 18), 18), AdminPageStyle.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                Rectangle editButton = new Rectangle(actionLeft, e.Bounds.Y + (e.Bounds.Height - 32) / 2, 32, 32);
                using (var path = RoundedPath(editButton, 7))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(buttonBrush, path);
                    e.Graphics.DrawPath(buttonPen, path);
                }
                using (var editFont = new Font("Segoe MDL2 Assets", 11F))
                    TextRenderer.DrawText(e.Graphics, "\uE70F", editFont, editButton, AdminPageStyle.Teal,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Graphics.DrawLine(linePen, e.Bounds.Left + 10, e.Bounds.Bottom - 1, e.Bounds.Right - 10, e.Bounds.Bottom - 1);
            }
            e.DrawFocusRectangle();
        }

        private void DepartmentList_MouseDown(object sender, MouseEventArgs e)
        {
            int index = departmentList.IndexFromPoint(e.Location);
            if (index < 0) return;
            departmentList.SelectedIndex = index;
            if (e.X >= departmentList.ClientSize.Width - 52) ShowSelectedDepartmentEditor();
        }

        private void ProgramGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                programGrid.Columns[e.ColumnIndex].Name == "colActions" && e.RowIndex < programData.Count)
                ShowProgramEditor(programData[e.RowIndex]);
        }

        private void ProgramGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = programGrid.Columns[e.ColumnIndex].Name;
            if (column != "colActions" && column != "Status") return;
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(text)) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Rectangle shape;
            Color fill;
            Color ink;
            if (column == "Status")
            {
                shape = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - Math.Min(72, e.CellBounds.Width - 10)) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 23) / 2, Math.Min(72, e.CellBounds.Width - 10), 23);
                fill = string.Equals(text, "Active", StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(220, 252, 231) : Color.FromArgb(229, 231, 235);
                ink = string.Equals(text, "Active", StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(22, 101, 52) : AdminPageStyle.Muted;
            }
            else
            {
                shape = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 30) / 2,
                    Math.Max(40, e.CellBounds.Width - 16), 30);
                fill = Color.White;
                ink = AdminPageStyle.Ink;
            }
            using (var path = RoundedPath(shape, column == "Status" ? 12 : 7))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(column == "Status" ? fill : AdminPageStyle.Line))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                if (column != "Status") e.Graphics.DrawPath(pen, path);
            }
            TextRenderer.DrawText(e.Graphics, text, new Font("Segoe UI", 8F, FontStyle.Bold), shape, ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private void LayoutDepartmentPage()
        {
            if (cardsLayout == null || departmentsCard == null || programsCard == null) return;
            int availableWidth = bodyLayout.ClientSize.Width;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime && availableWidth <= 0)
                availableWidth = ClientSize.Width - Padding.Horizontal;
            int width = Math.Max(620, availableWidth);
            bool stacked = width < 850;
            int departmentHeight = Math.Max(150, 22 + 74 + departmentData.Count * 68);
            int programCount = programData.Count;
            int programHeight = Math.Max(210, 22 + 74 + 40 + programCount * 62);

            cardsLayout.SuspendLayout();
            cardsLayout.Dock = DockStyle.Top;
            cardsLayout.Width = width;
            cardsLayout.ColumnCount = stacked ? 1 : 2;
            cardsLayout.RowCount = stacked ? 2 : 1;
            cardsLayout.ColumnStyles.Clear();
            cardsLayout.RowStyles.Clear();
            if (stacked)
            {
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, departmentHeight));
                cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, programHeight));
                cardsLayout.SetCellPosition(departmentsCard, new TableLayoutPanelCellPosition(0, 0));
                cardsLayout.SetCellPosition(programsCard, new TableLayoutPanelCellPosition(0, 1));
                cardsLayout.Height = departmentHeight + programHeight + 16;
                departmentsCard.Margin = new Padding(0, 0, 0, 16);
            }
            else
            {
                int leftColumnWidth = (int)Math.Round((width - 16) * 0.40);
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, leftColumnWidth));
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(departmentHeight, programHeight)));
                cardsLayout.SetCellPosition(departmentsCard, new TableLayoutPanelCellPosition(0, 0));
                cardsLayout.SetCellPosition(programsCard, new TableLayoutPanelCellPosition(1, 0));
                cardsLayout.Height = Math.Max(departmentHeight, programHeight);
                departmentsCard.Margin = new Padding(0, 0, 16, 0);
            }
            departmentsCard.Dock = DockStyle.Top;
            programsCard.Dock = DockStyle.Top;
            departmentsCard.Height = departmentHeight;
            programsCard.Height = programHeight;
            departmentsCard.Padding = new Padding(16, 14, 16, 8);
            programsCard.Padding = new Padding(16, 14, 16, 8);
            departmentList.ItemHeight = 68;
            cardsLayout.ResumeLayout(true);
            LayoutHeaders();
        }

        private void PopulateDesignerPreview()
        {
            departmentData = new List<Department>
            {
                new Department { DepartmentId = 1, Code = "DCS", Name = "Computer Science" },
                new Department { DepartmentId = 2, Code = "DIT", Name = "Information Technology" },
                new Department { DepartmentId = 3, Code = "DCE", Name = "Computer Engineering" },
                new Department { DepartmentId = 4, Code = "DBA", Name = "Business Administration" },
                new Department { DepartmentId = 5, Code = "DGE", Name = "General Education" }
            };
            departmentList.BeginUpdate();
            foreach (Department department in departmentData)
                departmentList.Items.Add(new DepartmentListItem(department, 4, 3));
            departmentList.EndUpdate();
        }

        private void LayoutHeaders()
        {
            if (departmentsHeader == null || programsHeader == null) return;
            int leftWidth = departmentsHeader.ClientSize.Width;
            editDepartment.Visible = false;
            addDepartment.Text = "+   Add Dept";
            addDepartment.SetBounds(Math.Max(0, leftWidth - 100), 8, 84, 38);
            deptHeading.SetBounds(0, 0, Math.Max(120, leftWidth - 110), 26);
            departmentSub.SetBounds(0, 29, Math.Max(140, leftWidth - 110), 38);

            int rightWidth = programsHeader.ClientSize.Width;
            rightTitle.SetBounds(0, 0, Math.Max(150, rightWidth - 145), 26);
            programsSub.SetBounds(0, 29, Math.Max(160, rightWidth - 145), 38);
            manageCatalog.Text = "+   Add Program";
            manageCatalog.SetBounds(Math.Max(0, rightWidth - 136), 6, 128, 36);
            refresh.Visible = false;
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void ShowSelectedDepartmentEditor()
        {
            DepartmentListItem selected = departmentList.SelectedItem as DepartmentListItem;
            if (selected == null) { MessageBox.Show("Select a department first.", "Departments", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            ShowDepartmentEditor(selected.Department);
        }

        private void ShowDepartmentEditor(Department existing)
        {
            using (var dialog = new Form())
            {
                dialog.Text = existing == null ? "Add Department" : "Edit Department"; dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent; dialog.MinimizeBox = false; dialog.MaximizeBox = false; dialog.ClientSize = new Size(360, 220);
                var codeLabel = AdminPageStyle.Label("Department Code", 9, true); codeLabel.Location = new Point(20, 18);
                var code = new TextBox { Bounds = new Rectangle(20, 42, 320, 30), MaxLength = 20, Font = new Font("Segoe UI", 9F) };
                var nameLabel = AdminPageStyle.Label("Department Name", 9, true); nameLabel.Location = new Point(20, 82);
                var name = new TextBox { Bounds = new Rectangle(20, 106, 320, 30), MaxLength = 120, Font = new Font("Segoe UI", 9F) };
                if (existing != null) { code.Text = existing.Code; name.Text = existing.Name; }
                var save = AdminPageStyle.Button("Save Department", true); save.SetBounds(180, 160, 160, 36);
                var cancel = AdminPageStyle.Button("Cancel"); cancel.SetBounds(82, 160, 88, 36); cancel.DialogResult = DialogResult.Cancel;
                save.Click += (sender, e) => { if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show("Enter both a department code and name.", "Departments", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } dialog.DialogResult = DialogResult.OK; dialog.Close(); };
                dialog.AcceptButton = save; dialog.CancelButton = cancel;
                dialog.Controls.Add(codeLabel); dialog.Controls.Add(code); dialog.Controls.Add(nameLabel); dialog.Controls.Add(name); dialog.Controls.Add(save); dialog.Controls.Add(cancel);
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try { new DepartmentRepository(DbConnectionFactory.Default).Save(new Department { DepartmentId = existing == null ? 0 : existing.DepartmentId, Code = code.Text.Trim(), Name = name.Text.Trim() }); LoadData(); }
                catch (Exception ex) { MessageBox.Show("Unable to save department." + Environment.NewLine + Environment.NewLine + ex.Message, "Departments", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void LoadData()
        {
            try
            {
                var departments = new DepartmentRepository(DbConnectionFactory.Default);
                var users = new UserRepository(DbConnectionFactory.Default);
                var subjects = new SubjectRepository(DbConnectionFactory.Default);
                int selectedId = (departmentList.SelectedItem as DepartmentListItem)?.Department.DepartmentId ?? -1;
                departmentData = departments.GetAll();
                deptHeading.Text = "Departments (" + departmentData.Count + ")";
                subjectData = subjects.Search("", "", "", "");
                List<User> faculty = users.Search("", UserRole.Faculty, null);
                departmentList.BeginUpdate(); departmentList.Items.Clear();
                foreach (Department department in departmentData)
                {
                    int facultyCount = faculty.Count(u => u.DepartmentId == department.DepartmentId);
                    int subjectCount = subjectData.Count(s => s.DepartmentId == department.DepartmentId);
                    departmentList.Items.Add(new DepartmentListItem(department, facultyCount, subjectCount));
                }
                departmentList.EndUpdate();
                int newIndex = departmentData.FindIndex(d => d.DepartmentId == selectedId);
                departmentList.SelectedIndex = departmentData.Count == 0 ? -1 : (newIndex < 0 ? 0 : newIndex);
                statusMessage.Visible = false;
                LayoutDepartmentPage();
                if (departmentList.SelectedIndex < 0)
                {
                    rightTitle.Text = "Academic Programs";
                    programGrid.Rows.Clear();
                }
            }
            catch (Exception ex) { statusMessage.Text = "Unable to load departments: " + ex.Message; statusMessage.Visible = true; }
        }

        private void BindSelectedDepartment()
        {
            DepartmentListItem selected = departmentList.SelectedItem as DepartmentListItem;
            if (selected == null) return;
            Department department = selected.Department;
            rightTitle.Text = "Academic Programs — " + department.Name;
            programGrid.Rows.Clear();
            programGrid.RowTemplate.Height = 62;
            programData = new AcademicProgramRepository(DbConnectionFactory.Default).GetByDepartment(department.DepartmentId);
            foreach (AcademicProgram program in programData)
                programGrid.Rows.Add(program.Code, program.Name, "—", program.StatusText, "Edit");
            LayoutDepartmentPage();
        }

        private void ShowProgramEditor(AcademicProgram existing)
        {
            DepartmentListItem selected = departmentList.SelectedItem as DepartmentListItem;
            if (selected == null) { MessageBox.Show("Select a department first.", "Programs", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using (var dialog = new Form { Text = existing == null ? "Add Program" : "Edit Program", FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(360, 250), MaximizeBox = false, MinimizeBox = false })
            {
                var code = new TextBox { Bounds = new Rectangle(20, 42, 320, 28), MaxLength = 20, Text = existing == null ? "" : existing.Code };
                var name = new TextBox { Bounds = new Rectangle(20, 106, 320, 28), MaxLength = 120, Text = existing == null ? "" : existing.Name };
                var active = new CheckBox { Text = "Active", Bounds = new Rectangle(20, 148, 100, 26), Checked = existing == null || existing.IsActive };
                dialog.Controls.Add(new Label { Text = "Program code", Location = new Point(20, 20), AutoSize = true }); dialog.Controls.Add(code);
                dialog.Controls.Add(new Label { Text = "Program name", Location = new Point(20, 84), AutoSize = true }); dialog.Controls.Add(name); dialog.Controls.Add(active);
                var save = new Button { Text = "Save", Bounds = new Rectangle(172, 196, 80, 32) }; var cancel = new Button { Text = "Cancel", Bounds = new Rectangle(260, 196, 80, 32), DialogResult = DialogResult.Cancel };
                save.Click += (s, e) => { if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show("Enter a program code and name.", "Programs"); return; } dialog.DialogResult = DialogResult.OK; };
                dialog.Controls.Add(save); dialog.Controls.Add(cancel); dialog.AcceptButton = save; dialog.CancelButton = cancel;
                if (existing != null)
                {
                    var majors = new Button { Text = "Manage Majors / Specializations", Bounds = new Rectangle(20, 196, 145, 32) };
                    majors.Click += (s, e) => { using (var majorDialog = new MajorManagementDialog(existing)) majorDialog.ShowDialog(dialog); };
                    dialog.Controls.Add(majors);
                }
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try { new AcademicProgramRepository(DbConnectionFactory.Default).Save(new AcademicProgram { ProgramId = existing == null ? 0 : existing.ProgramId, DepartmentId = selected.Department.DepartmentId, Code = code.Text, Name = name.Text, IsActive = active.Checked }); BindSelectedDepartment(); }
                catch (Exception ex) { MessageBox.Show("Unable to save the program.\n\n" + ex.Message, "Programs", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private sealed class MajorManagementDialog : Form
        {
            private readonly AcademicProgram program;
            private readonly AcademicMajorRepository repository = new AcademicMajorRepository(DbConnectionFactory.Default);
            private readonly DataGridView grid = new DataGridView();

            public MajorManagementDialog(AcademicProgram program)
            {
                this.program = program;
                Text = "Majors / Specializations — " + program.Code;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(640, 390);
                MinimizeBox = false; MaximizeBox = false; FormBorderStyle = FormBorderStyle.FixedDialog;
                var explanation = new Label { Text = "Majors are optional. Archive a major instead of deleting it when it may be referenced by student records.", Dock = DockStyle.Top, Height = 42, Padding = new Padding(14, 12, 14, 0), AutoEllipsis = true };
                var add = new Button { Text = "+ Add Major", Dock = DockStyle.Top, Height = 38 };
                add.Click += (s, e) => EditMajor(null);
                grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.RowHeadersVisible = false; grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.Columns.Add("Code", "Code"); grid.Columns.Add("Name", "Major / Specialization"); grid.Columns.Add("Status", "Status");
                grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditMajor(grid.Rows[e.RowIndex].Tag as AcademicMajor); };
                Controls.Add(grid); Controls.Add(add); Controls.Add(explanation);
                LoadMajors();
            }

            private void LoadMajors()
            {
                grid.Rows.Clear();
                foreach (AcademicMajor major in repository.GetByProgram(program.ProgramId))
                { int row = grid.Rows.Add(major.Code, major.Name, major.StatusText); grid.Rows[row].Tag = major; }
            }

            private void EditMajor(AcademicMajor existing)
            {
                using (var dialog = new Form { Text = existing == null ? "Add Major / Specialization" : "Edit Major / Specialization", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, ClientSize = new Size(360, 220), MinimizeBox = false, MaximizeBox = false })
                {
                    var code = new TextBox { Bounds = new Rectangle(145, 24, 195, 28), MaxLength = 20, Text = existing == null ? "" : existing.Code };
                    var parent = new ComboBox { Bounds = new Rectangle(145, 70, 195, 28), DropDownStyle = ComboBoxStyle.DropDownList };
                    var name = new TextBox { Bounds = new Rectangle(145, 116, 195, 28), MaxLength = 120, Text = existing == null ? "" : existing.Name };
                    var active = new CheckBox { Text = "Active", Bounds = new Rectangle(145, 150, 100, 24), Checked = existing == null || existing.IsActive };
                    List<AcademicProgram> allPrograms = new AcademicProgramRepository(DbConnectionFactory.Default).GetAll();
                    parent.DataSource = allPrograms; parent.DisplayMember = "Name"; parent.ValueMember = "ProgramId"; parent.SelectedValue = existing == null ? program.ProgramId : existing.ProgramId;
                    dialog.Controls.Add(new Label { Text = "Major code", Location = new Point(18, 30), AutoSize = true }); dialog.Controls.Add(code);
                    dialog.Controls.Add(new Label { Text = "Parent program", Location = new Point(18, 76), AutoSize = true }); dialog.Controls.Add(parent);
                    dialog.Controls.Add(new Label { Text = "Major name", Location = new Point(18, 122), AutoSize = true }); dialog.Controls.Add(name); dialog.Controls.Add(active);
                    var save = new Button { Text = "Save", Bounds = new Rectangle(172, 182, 80, 32) }; var cancel = new Button { Text = "Cancel", Bounds = new Rectangle(260, 182, 80, 32), DialogResult = DialogResult.Cancel };
                    save.Click += (s, e) => { if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(name.Text)) { MessageBox.Show("Enter both a major code and name.", "Majors"); return; } dialog.DialogResult = DialogResult.OK; };
                    dialog.Controls.Add(save); dialog.Controls.Add(cancel); dialog.AcceptButton = save; dialog.CancelButton = cancel;
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    try { repository.Save(new AcademicMajor { MajorId = existing == null ? 0 : existing.MajorId, ProgramId = Convert.ToInt32(parent.SelectedValue), Code = code.Text, Name = name.Text, IsActive = active.Checked }); LoadMajors(); }
                    catch (Exception ex) { MessageBox.Show("Unable to save major.\n\n" + ex.Message, "Majors", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private sealed class DepartmentListItem
        {
            public Department Department { get; private set; }
            public int FacultyCount { get; private set; }
            public int SubjectCount { get; private set; }
            public DepartmentListItem(Department department, int faculty, int subjects) { Department = department; FacultyCount = faculty; SubjectCount = subjects; }
            public override string ToString() { return Department.Code + "    " + Department.Name; }
        }
    }
}
