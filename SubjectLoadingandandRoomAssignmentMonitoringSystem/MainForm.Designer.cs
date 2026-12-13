using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAdminSystem = new System.Windows.Forms.Label();
            this.btnAdminDashboard = new System.Windows.Forms.Button();
            this.btnAdminUsers = new System.Windows.Forms.Button();
            this.btnAdminDepartments = new System.Windows.Forms.Button();
            this.btnAdminTerms = new System.Windows.Forms.Button();
            this.btnAdminAudit = new System.Windows.Forms.Button();
            this.btnAdminReports = new System.Windows.Forms.Button();
            this.pnlUser = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnAdminConfiguration = new System.Windows.Forms.Button();
            this.lblAdminAvatar = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.adminShellTable = new System.Windows.Forms.TableLayoutPanel();
            this.adminHeader = new System.Windows.Forms.Panel();
            this.adminPageTitle = new System.Windows.Forms.Label();
            this.adminAccessBadge = new System.Windows.Forms.Label();
            this.adminTermButton = new System.Windows.Forms.Button();
            this.adminNotificationButton = new System.Windows.Forms.Button();
            this.facultyHeaderAction = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.adminShellTable.SuspendLayout();
            this.adminHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.Location = new System.Drawing.Point(3, 4);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.adminShellTable.SetRowSpan(this.pnlSidebar, 2);
            this.pnlSidebar.Size = new System.Drawing.Size(300, 1042);
            this.pnlSidebar.TabIndex = 0;
            // 
            // flpMenu
            // 
            this.flpMenu.AutoScroll = true;
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.flpMenu.Controls.Add(this.lblAdminSystem);
            this.flpMenu.Controls.Add(this.btnAdminDashboard);
            this.flpMenu.Controls.Add(this.btnAdminUsers);
            this.flpMenu.Controls.Add(this.btnAdminDepartments);
            this.flpMenu.Controls.Add(this.btnAdminTerms);
            this.flpMenu.Controls.Add(this.btnAdminAudit);
            this.flpMenu.Controls.Add(this.btnAdminReports);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 0);
            this.flpMenu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(14, 90, 14, 10);
            this.flpMenu.Size = new System.Drawing.Size(300, 847);
            this.flpMenu.TabIndex = 2;
            this.flpMenu.WrapContents = false;
            // 
            // lblAdminSystem
            // 
            this.lblAdminSystem.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAdminSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(195)))), ((int)(((byte)(189)))));
            this.lblAdminSystem.Location = new System.Drawing.Point(14, 95);
            this.lblAdminSystem.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblAdminSystem.Name = "lblAdminSystem";
            this.lblAdminSystem.Padding = new System.Windows.Forms.Padding(11, 8, 0, 0);
            this.lblAdminSystem.Size = new System.Drawing.Size(248, 32);
            this.lblAdminSystem.TabIndex = 0;
            this.lblAdminSystem.Text = "SYSTEM ADMIN · FULL ACCESS";
            // 
            // btnAdminDashboard
            // 
            this.btnAdminDashboard.AccessibleName = "Dashboard";
            this.btnAdminDashboard.BackColor = System.Drawing.Color.White;
            this.btnAdminDashboard.FlatAppearance.BorderSize = 0;
            this.btnAdminDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminDashboard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(68)))), ((int)(((byte)(63)))));
            this.btnAdminDashboard.Location = new System.Drawing.Point(14, 127);
            this.btnAdminDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminDashboard.Name = "btnAdminDashboard";
            this.btnAdminDashboard.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminDashboard.Size = new System.Drawing.Size(248, 45);
            this.btnAdminDashboard.TabIndex = 1;
            this.btnAdminDashboard.Text = "▦   Dashboard";
            this.btnAdminDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminDashboard.UseVisualStyleBackColor = false;
            // 
            // btnAdminUsers
            // 
            this.btnAdminUsers.AccessibleName = "User Management";
            this.btnAdminUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminUsers.FlatAppearance.BorderSize = 0;
            this.btnAdminUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminUsers.ForeColor = System.Drawing.Color.White;
            this.btnAdminUsers.Location = new System.Drawing.Point(14, 174);
            this.btnAdminUsers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminUsers.Name = "btnAdminUsers";
            this.btnAdminUsers.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminUsers.Size = new System.Drawing.Size(248, 45);
            this.btnAdminUsers.TabIndex = 2;
            this.btnAdminUsers.Text = "♙   User Management";
            this.btnAdminUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminUsers.UseVisualStyleBackColor = false;
            // 
            // btnAdminDepartments
            // 
            this.btnAdminDepartments.AccessibleName = "Department Program";
            this.btnAdminDepartments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminDepartments.FlatAppearance.BorderSize = 0;
            this.btnAdminDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminDepartments.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminDepartments.ForeColor = System.Drawing.Color.White;
            this.btnAdminDepartments.Location = new System.Drawing.Point(14, 221);
            this.btnAdminDepartments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminDepartments.Name = "btnAdminDepartments";
            this.btnAdminDepartments.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminDepartments.Size = new System.Drawing.Size(248, 45);
            this.btnAdminDepartments.TabIndex = 3;
            this.btnAdminDepartments.Text = "▦   Department Program";
            this.btnAdminDepartments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminDepartments.UseVisualStyleBackColor = false;
            // 
            // btnAdminTerms
            // 
            this.btnAdminTerms.AccessibleName = "Academic Term";
            this.btnAdminTerms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminTerms.FlatAppearance.BorderSize = 0;
            this.btnAdminTerms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminTerms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminTerms.ForeColor = System.Drawing.Color.White;
            this.btnAdminTerms.Location = new System.Drawing.Point(14, 268);
            this.btnAdminTerms.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminTerms.Name = "btnAdminTerms";
            this.btnAdminTerms.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminTerms.Size = new System.Drawing.Size(248, 45);
            this.btnAdminTerms.TabIndex = 4;
            this.btnAdminTerms.Text = "▣   Academic Term";
            this.btnAdminTerms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminTerms.UseVisualStyleBackColor = false;
            // 
            // btnAdminAudit
            // 
            this.btnAdminAudit.AccessibleName = "Audit Logs";
            this.btnAdminAudit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminAudit.FlatAppearance.BorderSize = 0;
            this.btnAdminAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminAudit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminAudit.ForeColor = System.Drawing.Color.White;
            this.btnAdminAudit.Location = new System.Drawing.Point(14, 315);
            this.btnAdminAudit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminAudit.Name = "btnAdminAudit";
            this.btnAdminAudit.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminAudit.Size = new System.Drawing.Size(248, 45);
            this.btnAdminAudit.TabIndex = 5;
            this.btnAdminAudit.Text = "◴   Audit Logs";
            this.btnAdminAudit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminAudit.UseVisualStyleBackColor = false;
            // 
            // btnAdminReports
            // 
            this.btnAdminReports.AccessibleName = "Reports";
            this.btnAdminReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminReports.FlatAppearance.BorderSize = 0;
            this.btnAdminReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminReports.ForeColor = System.Drawing.Color.White;
            this.btnAdminReports.Location = new System.Drawing.Point(14, 362);
            this.btnAdminReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminReports.Name = "btnAdminReports";
            this.btnAdminReports.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminReports.Size = new System.Drawing.Size(248, 45);
            this.btnAdminReports.TabIndex = 6;
            this.btnAdminReports.Text = "▤   Reports";
            this.btnAdminReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminReports.UseVisualStyleBackColor = false;
            // 
            // pnlUser
            // 
            this.pnlUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.pnlUser.Controls.Add(this.btnLogout);
            this.pnlUser.Controls.Add(this.lblUserRole);
            this.pnlUser.Controls.Add(this.lblUserName);
            this.pnlUser.Controls.Add(this.btnAdminConfiguration);
            this.pnlUser.Controls.Add(this.lblAdminAvatar);
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUser.Location = new System.Drawing.Point(0, 847);
            this.pnlUser.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(300, 195);
            this.pnlUser.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(83)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(22, 136);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(207, 35);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblUserRole
            // 
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(195)))), ((int)(((byte)(189)))));
            this.lblUserRole.Location = new System.Drawing.Point(22, 102);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(207, 25);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "lblUserRole";
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(22, 75);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(207, 28);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "lblUserName";
            // 
            // btnAdminConfiguration
            // 
            this.btnAdminConfiguration.AccessibleName = "System Configuration";
            this.btnAdminConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdminConfiguration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminConfiguration.FlatAppearance.BorderSize = 0;
            this.btnAdminConfiguration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminConfiguration.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminConfiguration.ForeColor = System.Drawing.Color.White;
            this.btnAdminConfiguration.Location = new System.Drawing.Point(14, 5);
            this.btnAdminConfiguration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminConfiguration.Name = "btnAdminConfiguration";
            this.btnAdminConfiguration.Padding = new System.Windows.Forms.Padding(11, 0, 2, 0);
            this.btnAdminConfiguration.Size = new System.Drawing.Size(316, 45);
            this.btnAdminConfiguration.TabIndex = 0;
            this.btnAdminConfiguration.Text = "☷   System Configuration";
            this.btnAdminConfiguration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdminConfiguration.UseVisualStyleBackColor = false;
            // 
            // lblAdminAvatar
            // 
            this.lblAdminAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(103)))), ((int)(((byte)(95)))));
            this.lblAdminAvatar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAdminAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAdminAvatar.Location = new System.Drawing.Point(18, 22);
            this.lblAdminAvatar.Name = "lblAdminAvatar";
            this.lblAdminAvatar.Size = new System.Drawing.Size(38, 42);
            this.lblAdminAvatar.TabIndex = 3;
            this.lblAdminAvatar.Text = "AD";
            this.lblAdminAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAppName
            // 
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(20, 15);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(250, 65);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "▣  Academic Pulse\r\n     Admin Control";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 1018);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1440, 32);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1243, 25);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Text = "Ready";
            this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(180, 25);
            this.toolStripStatusLabel2.Text = "Database: Connected";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(309, 84);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlContent.Size = new System.Drawing.Size(1128, 962);
            this.pnlContent.TabIndex = 2;
            // 
            // adminShellTable
            // 
            this.adminShellTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.adminShellTable.ColumnCount = 2;
            this.adminShellTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 306F));
            this.adminShellTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adminShellTable.Controls.Add(this.pnlSidebar, 0, 0);
            this.adminShellTable.Controls.Add(this.adminHeader, 1, 0);
            this.adminShellTable.Controls.Add(this.pnlContent, 1, 1);
            this.adminShellTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adminShellTable.Location = new System.Drawing.Point(0, 0);
            this.adminShellTable.Margin = new System.Windows.Forms.Padding(0);
            this.adminShellTable.Name = "adminShellTable";
            this.adminShellTable.RowCount = 2;
            this.adminShellTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.adminShellTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adminShellTable.Size = new System.Drawing.Size(1440, 1050);
            this.adminShellTable.TabIndex = 2;
            // 
            // adminHeader
            // 
            this.adminHeader.BackColor = System.Drawing.Color.White;
            this.adminHeader.Controls.Add(this.adminPageTitle);
            this.adminHeader.Controls.Add(this.adminAccessBadge);
            this.adminHeader.Controls.Add(this.adminTermButton);
            this.adminHeader.Controls.Add(this.adminNotificationButton);
            this.adminHeader.Controls.Add(this.facultyHeaderAction);
            this.adminHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adminHeader.Location = new System.Drawing.Point(309, 4);
            this.adminHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.adminHeader.Name = "adminHeader";
            this.adminHeader.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.adminHeader.Size = new System.Drawing.Size(1128, 72);
            this.adminHeader.TabIndex = 1;
            // 
            // adminPageTitle
            // 
            this.adminPageTitle.AutoSize = true;
            this.adminPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.adminPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.adminPageTitle.Location = new System.Drawing.Point(27, 21);
            this.adminPageTitle.Name = "adminPageTitle";
            this.adminPageTitle.Size = new System.Drawing.Size(293, 45);
            this.adminPageTitle.TabIndex = 0;
            this.adminPageTitle.Text = "Admin Dashboard";
            this.adminPageTitle.UseMnemonic = false;
            // 
            // adminAccessBadge
            // 
            this.adminAccessBadge.AutoSize = true;
            this.adminAccessBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.adminAccessBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.adminAccessBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.adminAccessBadge.Location = new System.Drawing.Point(326, 35);
            this.adminAccessBadge.Name = "adminAccessBadge";
            this.adminAccessBadge.Padding = new System.Windows.Forms.Padding(9, 5, 9, 5);
            this.adminAccessBadge.Size = new System.Drawing.Size(110, 31);
            this.adminAccessBadge.TabIndex = 1;
            this.adminAccessBadge.Text = "Full Access";
            // 
            // adminTermButton
            // 
            this.adminTermButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.adminTermButton.AutoSize = true;
            this.adminTermButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.adminTermButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.adminTermButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminTermButton.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.adminTermButton.Location = new System.Drawing.Point(1673, 18);
            this.adminTermButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.adminTermButton.Name = "adminTermButton";
            this.adminTermButton.Size = new System.Drawing.Size(316, 45);
            this.adminTermButton.TabIndex = 2;
            this.adminTermButton.Text = "▣  AY 2026–2027 · 1st Semester";
            this.adminTermButton.UseVisualStyleBackColor = false;
            // 
            // adminNotificationButton
            // 
            this.adminNotificationButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.adminNotificationButton.BackColor = System.Drawing.Color.White;
            this.adminNotificationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminNotificationButton.Location = new System.Drawing.Point(2214, 18);
            this.adminNotificationButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.adminNotificationButton.Name = "adminNotificationButton";
            this.adminNotificationButton.Size = new System.Drawing.Size(40, 45);
            this.adminNotificationButton.TabIndex = 3;
            this.adminNotificationButton.Text = "♧";
            this.adminNotificationButton.UseVisualStyleBackColor = false;
            // 
            // facultyHeaderAction
            // 
            this.facultyHeaderAction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.facultyHeaderAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.facultyHeaderAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.facultyHeaderAction.FlatAppearance.BorderSize = 0;
            this.facultyHeaderAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.facultyHeaderAction.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.facultyHeaderAction.ForeColor = System.Drawing.Color.White;
            this.facultyHeaderAction.Location = new System.Drawing.Point(903, 0);
            this.facultyHeaderAction.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.facultyHeaderAction.Name = "facultyHeaderAction";
            this.facultyHeaderAction.Size = new System.Drawing.Size(194, 45);
            this.facultyHeaderAction.TabIndex = 4;
            this.facultyHeaderAction.Text = "Request Change";
            this.facultyHeaderAction.UseVisualStyleBackColor = false;
            this.facultyHeaderAction.Visible = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1440, 1050);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.adminShellTable);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.adminShellTable.ResumeLayout(false);
            this.adminHeader.ResumeLayout(false);
            this.adminHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Panel pnlUser;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TableLayoutPanel adminShellTable;
        private System.Windows.Forms.Panel adminHeader;
        private System.Windows.Forms.Label adminPageTitle;
        private System.Windows.Forms.Label adminAccessBadge;
        private System.Windows.Forms.Button adminTermButton;
        private System.Windows.Forms.Button adminNotificationButton;
        private System.Windows.Forms.Button facultyHeaderAction;
        private System.Windows.Forms.Label lblAdminAvatar;
        private System.Windows.Forms.Button btnAdminDashboard, btnAdminUsers, btnAdminDepartments, btnAdminTerms, btnAdminConfiguration, btnAdminAudit, btnAdminReports;
        private System.Windows.Forms.Label lblAdminSystem;

    }
}
