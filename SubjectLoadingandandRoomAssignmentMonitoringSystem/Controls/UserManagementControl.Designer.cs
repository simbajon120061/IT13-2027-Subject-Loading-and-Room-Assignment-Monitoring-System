using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class UserManagementControl
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private RoundedPanel cardTotalUsers;
        private RoundedPanel cardFacultyMembers;
        private RoundedPanel cardDepartments;
        private RoundedPanel cardActiveTerms;
        private Label lblTotalUsersTitle;
        private Label lblFacultyMembersTitle;
        private Label lblDepartmentsTitle;
        private Label lblActiveTermsTitle;
        private Label lblTotalUsersValue;
        private Label lblFacultyMembersValue;
        private Label lblDepartmentsValue;
        private Label lblActiveTermsValue;
        private Label lblTotalUsersIcon;
        private Label lblFacultyMembersIcon;
        private Label lblDepartmentsIcon;
        private Label lblActiveTermsIcon;
        private Label lblCount;
        private TextBox txtSearch;
        private ComboBox cboRoleFilter;
        private ComboBox cboStatusFilter;
        private Button btnClear;
        private Button btnAdd;
        private RoundedPanel pnlToolbar;
        private DataGridView dgvUsers;
        private ContextMenuStrip userActionsMenu;
        private ToolStripMenuItem menuEdit;
        private ToolStripMenuItem menuResetPassword;
        private ToolStripMenuItem menuDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            cardTotalUsers = CreateMetricCard("Total Users", "—", "♙", out lblTotalUsersTitle, out lblTotalUsersValue, out lblTotalUsersIcon);
            cardFacultyMembers = CreateMetricCard("Faculty Members", "—", "◇", out lblFacultyMembersTitle, out lblFacultyMembersValue, out lblFacultyMembersIcon);
            cardDepartments = CreateMetricCard("Departments", "—", "▥", out lblDepartmentsTitle, out lblDepartmentsValue, out lblDepartmentsIcon);
            cardActiveTerms = CreateMetricCard("Active Terms", "—", "▣", out lblActiveTermsTitle, out lblActiveTermsValue, out lblActiveTermsIcon);
            lblCount = new Label();
            txtSearch = new TextBox();
            cboRoleFilter = new ComboBox();
            cboStatusFilter = new ComboBox();
            btnClear = new Button();
            btnAdd = new Button();
            pnlToolbar = new RoundedPanel();
            dgvUsers = new DataGridView();
            userActionsMenu = new ContextMenuStrip(components);
            menuEdit = new ToolStripMenuItem();
            menuResetPassword = new ToolStripMenuItem();
            menuDelete = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            pnlToolbar.SuspendLayout();
            userActionsMenu.SuspendLayout();
            SuspendLayout();

            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            Name = "UserManagementControl";
            Size = new Size(1282, 862);

            lblTitle.Visible = false;
            lblTitle.Text = "Admin Dashboard & User Management";
            lblTotalUsersTitle.Text = "Total Users";
            lblFacultyMembersTitle.Text = "Faculty Members";
            lblDepartmentsTitle.Text = "Departments";
            lblActiveTermsTitle.Text = "Active Terms";

            pnlToolbar.BackColor = Color.White;
            pnlToolbar.BorderColor = Color.FromArgb(190, 204, 201);
            pnlToolbar.CornerRadius = 9;
            pnlToolbar.Padding = new Padding(12);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(cboRoleFilter);
            pnlToolbar.Controls.Add(cboStatusFilter);
            pnlToolbar.Controls.Add(btnClear);
            pnlToolbar.Controls.Add(btnAdd);

            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Name = "txtSearch";

            cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoleFilter.Font = new Font("Segoe UI", 9F);
            cboRoleFilter.Name = "cboRoleFilter";

            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Font = new Font("Segoe UI", 9F);
            cboStatusFilter.Name = "cboStatusFilter";

            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(190, 204, 201);
            btnClear.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;

            btnAdd.BackColor = Color.FromArgb(0, 79, 73);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Text = "+ Add User Account";
            btnAdd.UseVisualStyleBackColor = false;

            lblCount.AutoSize = true;
            lblCount.ForeColor = Color.FromArgb(77, 91, 89);
            lblCount.Visible = false;

            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 241, 245);
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(62, 73, 71);
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(28, 36, 35);
            dgvUsers.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 240, 237);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(28, 36, 35);
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(190, 204, 201);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 60;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.ContextMenuStrip = userActionsMenu;

            menuEdit.Text = "Edit user";
            menuResetPassword.Text = "Reset password";
            menuDelete.Text = "Delete user";
            userActionsMenu.Items.AddRange(new ToolStripItem[] { menuEdit, menuResetPassword, menuDelete });

            Controls.Add(dgvUsers);
            Controls.Add(pnlToolbar);
            Controls.Add(lblCount);
            Controls.Add(lblTitle);
            Controls.Add(cardTotalUsers);
            Controls.Add(cardFacultyMembers);
            Controls.Add(cardDepartments);
            Controls.Add(cardActiveTerms);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            userActionsMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private static RoundedPanel CreateMetricCard(string title, string value, string iconText,
            out Label titleLabel, out Label valueLabel, out Label iconLabel)
        {
            var card = new RoundedPanel
            {
                BackColor = Color.White,
                BorderColor = Color.FromArgb(190, 204, 201),
                CornerRadius = 9,
                Padding = new Padding(16)
            };
            titleLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(77, 91, 89),
                Location = new Point(16, 16),
                Text = title
            };
            valueLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = Color.FromArgb(28, 36, 35),
                Location = new Point(16, 52),
                Text = value
            };
            iconLabel = new Label
            {
                BackColor = Color.FromArgb(222, 235, 232),
                Font = new Font("Segoe UI Symbol", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 79, 72),
                Location = new Point(164, 14),
                Size = new Size(40, 40),
                Text = iconText,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            card.Controls.Add(iconLabel);
            return card;
        }
    }
}
