using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarSubjectManagementControl
    {
        private ComboBox cboProgramFilter;
        private void ConfigureProgramFilter()
        {
            cboProgramFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownWidth = 360,
                Margin = new Padding(0, 0, 12, 0),
                Font = new Font("Segoe UI", 9F),
                Name = "cboProgramFilter"
            };
            pnlToolbar.SuspendLayout();
            pnlToolbar.ColumnCount = 5;
            pnlToolbar.ColumnStyles.Clear();
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            pnlToolbar.SetColumn(btnAdd, 3);
            pnlToolbar.SetColumn(lblCatalogCount, 4);
            pnlToolbar.Controls.Add(cboProgramFilter, 2, 0);
            pnlToolbar.ResumeLayout(true);
        }

        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel contentLayout;
        private RoundedPanel subjectListCard;
        private TableLayoutPanel pnlToolbar;
        private TextBox txtSearch;
        private ComboBox cboDepartmentFilter;
        private Label lblCatalogCount;
        private DataGridView dgvSubjects;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colDepartment;
        private DataGridViewTextBoxColumn colUnits;
        private DataGridViewButtonColumn colEdit;
        private Button btnAdd;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            contentLayout = new TableLayoutPanel();
            subjectListCard = new RoundedPanel();
            pnlToolbar = new TableLayoutPanel();
            txtSearch = new TextBox();
            cboDepartmentFilter = new ComboBox();
            lblCatalogCount = new Label();
            btnAdd = new Button();
            dgvSubjects = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colDepartment = new DataGridViewTextBoxColumn();
            colUnits = new DataGridViewTextBoxColumn();
            colEdit = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).BeginInit();
            contentLayout.SuspendLayout();
            subjectListCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            SuspendLayout();
            contentLayout.BackColor = Color.FromArgb(247, 249, 247);
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Padding = new Padding(24);
            contentLayout.RowCount = 1;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(subjectListCard, 0, 0);
            subjectListCard.BackColor = Color.White;
            subjectListCard.BorderColor = Color.FromArgb(193, 207, 204);
            subjectListCard.CornerRadius = 10;
            subjectListCard.Dock = DockStyle.Fill;
            subjectListCard.Margin = Padding.Empty;
            subjectListCard.Padding = new Padding(12);
            subjectListCard.Controls.Add(dgvSubjects);
            subjectListCard.Controls.Add(pnlToolbar);
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.ColumnCount = 4;
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 54;
            pnlToolbar.Margin = Padding.Empty;
            pnlToolbar.Padding = new Padding(0, 0, 0, 12);
            pnlToolbar.RowCount = 1;
            pnlToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlToolbar.Controls.Add(txtSearch, 0, 0);
            pnlToolbar.Controls.Add(cboDepartmentFilter, 1, 0);
            pnlToolbar.Controls.Add(btnAdd, 2, 0);
            pnlToolbar.Controls.Add(lblCatalogCount, 3, 0);
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Margin = new Padding(0, 0, 12, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.TabIndex = 0;
            cboDepartmentFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartmentFilter.DropDownWidth = 360;
            cboDepartmentFilter.Font = new Font("Segoe UI", 9F);
            cboDepartmentFilter.Margin = new Padding(0, 0, 12, 0);
            cboDepartmentFilter.Name = "cboDepartmentFilter";
            cboDepartmentFilter.TabIndex = 1;
            btnAdd.BackColor = Color.FromArgb(0, 75, 69);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Margin = new Padding(0, 3, 0, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+ Add";
            btnAdd.UseVisualStyleBackColor = false;
            lblCatalogCount.AutoEllipsis = true;
            lblCatalogCount.AutoSize = false;
            lblCatalogCount.Dock = DockStyle.Fill;
            lblCatalogCount.Font = new Font("Segoe UI", 8F);
            lblCatalogCount.ForeColor = Color.FromArgb(78, 89, 87);
            lblCatalogCount.Margin = new Padding(12, 0, 0, 0);
            lblCatalogCount.Name = "lblCatalogCount";
            lblCatalogCount.TabIndex = 3;
            lblCatalogCount.Text = "Subjects in catalog";
            lblCatalogCount.TextAlign = ContentAlignment.MiddleRight;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.AllowUserToResizeRows = false;
            dgvSubjects.AutoGenerateColumns = false;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSubjects.BackgroundColor = Color.White;
            dgvSubjects.BorderStyle = BorderStyle.None;
            dgvSubjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSubjects.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvSubjects.ColumnHeadersHeight = 40;
            dgvSubjects.Columns.AddRange(new DataGridViewColumn[] { colCode, colTitle, colDepartment, colUnits, colEdit });
            dgvSubjects.Dock = DockStyle.Fill;
            dgvSubjects.EnableHeadersVisualStyles = false;
            dgvSubjects.GridColor = Color.FromArgb(193, 207, 204);
            dgvSubjects.MultiSelect = false;
            dgvSubjects.Name = "dgvSubjects";
            dgvSubjects.ReadOnly = true;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.RowTemplate.Height = 50;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            colCode.FillWeight = 82F;
            colCode.HeaderText = "Code";
            colCode.Name = "colCode";
            colCode.ReadOnly = true;
            colTitle.FillWeight = 190F;
            colTitle.HeaderText = "Subject Title";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            colDepartment.FillWeight = 132F;
            colDepartment.HeaderText = "Department";
            colDepartment.Name = "colDepartment";
            colDepartment.ReadOnly = true;
            colUnits.FillWeight = 125F;
            colUnits.HeaderText = "Units (Lec/Lab)";
            colUnits.Name = "colUnits";
            colUnits.ReadOnly = true;
            colEdit.FillWeight = 65F;
            colEdit.FlatStyle = FlatStyle.Flat;
            colEdit.HeaderText = "Actions";
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 247);
            Controls.Add(contentLayout);
            Font = new Font("Segoe UI", 9F);
            Name = "RegistrarSubjectManagementControl";
            Size = new Size(1280, 860);
            ((System.ComponentModel.ISupportInitialize)dgvSubjects).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            subjectListCard.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
