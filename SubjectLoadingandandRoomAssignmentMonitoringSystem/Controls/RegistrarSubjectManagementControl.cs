using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarSubjectManagementControl : UserControl
    {
        private readonly SubjectRepository repository;
        private readonly BindingSource subjectBindingSource = new BindingSource();
        private List<Subject> subjects = new List<Subject>();
        private bool loading;
        private List<AcademicProgram> programs = new List<AcademicProgram>();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;
        public RegistrarSubjectManagementControl()
        {
            InitializeComponent();
            repository = new SubjectRepository(DbConnectionFactory.Default);
            ConfigureControls();
            ConfigureProgramFilter();
            btnAdd.Click += btnAdd_Click;
            txtSearch.TextChanged += FilterChanged;
            cboDepartmentFilter.SelectedIndexChanged += FilterChanged;
            cboProgramFilter.SelectedIndexChanged += FilterChanged;
            dgvSubjects.CellContentClick += dgvSubjects_CellContentClick;
            txtSearch.HandleCreated += (sender, args) => SetSearchHint();
            Load += RegistrarSubjectManagementControl_Load;
        }

        private void RegistrarSubjectManagementControl_Load(object sender, EventArgs e)
        {
            loading = true;
            try
            {
                LoadDepartments();
                programs = new DepartmentRepository(DbConnectionFactory.Default).GetAll().SelectMany(item => new AcademicProgramRepository(DbConnectionFactory.Default).GetByDepartment(item.DepartmentId)).Where(item => item.IsActive).ToList();
                cboProgramFilter.DisplayMember = "Name";
                cboProgramFilter.DataSource = new[]
                {
                    new AcademicProgram
                    {
                        Name = "All Programs"
                    }
                }.Concat(programs).ToList();
                LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load subjects.\n\n" + ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                loading = false;
            }
        }

        private void ConfigureControls()
        {
            ConfigureSubjectGrid();
            dgvSubjects.AutoGenerateColumns = false;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.ReadOnly = true;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.MultiSelect = false;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.CellPainting += dgvSubjects_CellPainting;
            dgvSubjects.DataSource = subjectBindingSource;
            dgvSubjects.Columns["colCode"].DataPropertyName = "Code";
            dgvSubjects.Columns["colTitle"].DataPropertyName = "Title";
            dgvSubjects.Columns["colDepartment"].DataPropertyName = "DepartmentName";
            dgvSubjects.Columns["colUnits"].DataPropertyName = "UnitsDisplay";
            cboDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadDepartments()
        {
            cboDepartmentFilter.BeginUpdate();
            cboDepartmentFilter.Items.Clear();
            cboDepartmentFilter.Items.Add("All departments");
            foreach (Department department in new DepartmentRepository(DbConnectionFactory.Default).GetAll())
                cboDepartmentFilter.Items.Add(department.Name);
            cboDepartmentFilter.SelectedIndex = cboDepartmentFilter.Items.Count > 1 ? 1 : 0;
            cboDepartmentFilter.EndUpdate();
        }

        private void LoadSubjects(int? focusSubjectId = null)
        {
            string department = cboDepartmentFilter.SelectedIndex <= 0 ? "" : Convert.ToString(cboDepartmentFilter.SelectedItem);
            subjects = repository.Search(txtSearch.Text.Trim(), department, "", "");
            AcademicProgram selectedProgram = cboProgramFilter.SelectedItem as AcademicProgram;
            if (selectedProgram != null && selectedProgram.ProgramId > 0)
                subjects = subjects.Where(item => item.ProgramId == selectedProgram.ProgramId || (!item.ProgramId.HasValue && (!item.DepartmentId.HasValue || item.DepartmentId == selectedProgram.DepartmentId))).ToList();
            lblCatalogCount.Text = subjects.Count.ToString("N0") + " subjects in catalog";
            subjectBindingSource.DataSource = null;
            subjectBindingSource.DataSource = subjects;
            subjectBindingSource.ResetBindings(false);
            if (!focusSubjectId.HasValue)
                return;
            foreach (DataGridViewRow row in dgvSubjects.Rows)
            {
                Subject subject = row.DataBoundItem as Subject;
                if (subject == null || subject.SubjectId != focusSubjectId.Value)
                    continue;
                dgvSubjects.ClearSelection();
                row.Selected = true;
                if (row.Cells.Count > 0)
                    dgvSubjects.CurrentCell = row.Cells[0];
                if (row.Index >= 0)
                    dgvSubjects.FirstDisplayedScrollingRowIndex = row.Index;
                break;
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (loading || !IsHandleCreated)
                return;
            try
            {
                LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Subject Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            OpenSubjectForm(null);
        }

        private void dgvSubjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvSubjects.Columns[e.ColumnIndex].Name != "colEdit")
                return;
            OpenSubjectForm(dgvSubjects.Rows[e.RowIndex].DataBoundItem as Subject);
        }

        private void OpenSubjectForm(Subject existingSubject)
        {
            using (var dialog = new SubjectForm(existingSubject))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    LoadSubjects(dialog.WasDeleted ? (int? )null : dialog.AffectedSubjectId);
            }
        }

        private void SetSearchHint()
        {
            if (txtSearch.IsHandleCreated)
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 1, "Search code or title...");
        }

        private void ConfigureSubjectGrid()
        {
            dgvSubjects.BackgroundColor = Color.White;
            dgvSubjects.BorderStyle = BorderStyle.None;
            dgvSubjects.GridColor = Color.FromArgb(193, 207, 204);
            dgvSubjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSubjects.EnableHeadersVisualStyles = false;
            dgvSubjects.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSubjects.ColumnHeadersHeight = 40;
            dgvSubjects.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvSubjects.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 243);
            dgvSubjects.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(61, 72, 70);
            dgvSubjects.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 244, 243);
            dgvSubjects.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(61, 72, 70);
            dgvSubjects.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvSubjects.RowTemplate.Height = 50;
            dgvSubjects.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvSubjects.DefaultCellStyle.BackColor = Color.White;
            dgvSubjects.DefaultCellStyle.ForeColor = Color.FromArgb(34, 43, 42);
            dgvSubjects.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            dgvSubjects.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 244, 242);
            dgvSubjects.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 43, 42);
            dgvSubjects.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 250);
            dgvSubjects.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        private void dgvSubjects_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvSubjects.Columns[e.ColumnIndex].Name != "colEdit")
                return;
            e.PaintBackground(e.CellBounds, true);
            int buttonWidth = Math.Min(72, Math.Max(48, e.CellBounds.Width - 16));
            int buttonHeight = Math.Min(30, Math.Max(22, e.CellBounds.Height - 12));
            Rectangle buttonBounds = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - buttonWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - buttonHeight) / 2, buttonWidth, buttonHeight);
            GraphicsState state = e.Graphics.Save();
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundedRectangle(buttonBounds, 7))
            using (SolidBrush brush = new SolidBrush(Color.White))
            using (Pen pen = new Pen(Color.FromArgb(193, 207, 204)))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }

            e.Graphics.Restore(state);
            using (Font buttonFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, "Edit", buttonFont, buttonBounds, Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
