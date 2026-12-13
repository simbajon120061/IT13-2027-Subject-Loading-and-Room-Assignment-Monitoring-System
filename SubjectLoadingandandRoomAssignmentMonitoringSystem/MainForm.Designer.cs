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
            this.pnlUser = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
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
            this.lblAdminAvatar = new System.Windows.Forms.Label();
            this.btnAdminDashboard = new System.Windows.Forms.Button(); this.btnAdminUsers = new System.Windows.Forms.Button();
            this.btnAdminDepartments = new System.Windows.Forms.Button(); this.btnAdminTerms = new System.Windows.Forms.Button();
            this.btnAdminConfiguration = new System.Windows.Forms.Button(); this.btnAdminAudit = new System.Windows.Forms.Button(); this.btnAdminReports = new System.Windows.Forms.Button();
            this.lblAdminSystem = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.adminShellTable.SuspendLayout(); this.adminHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlUser);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(204, 715);
            this.pnlSidebar.TabIndex = 0;
            // 
            // flpMenu
            // 
            this.flpMenu.Location = new System.Drawing.Point(2, 80);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Size = new System.Drawing.Size(205, 507);
            this.flpMenu.TabIndex = 2;
            // 
            // pnlUser
            // 
            this.pnlUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlUser.Controls.Add(this.btnLogout);
            this.pnlUser.Controls.Add(this.lblUserRole);
            this.pnlUser.Controls.Add(this.lblUserName);
            this.pnlUser.Location = new System.Drawing.Point(2, 593);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(205, 120);
            this.pnlUser.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(220)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(24, 75);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 36);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.ForeColor = System.Drawing.Color.White;
            this.lblUserRole.Location = new System.Drawing.Point(28, 45);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(79, 16);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "lblUserRole";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(26, 24);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(98, 16);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "lblUserName";
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(23, 29);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(156, 22);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "Class Scheduler";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(204, 689);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1282, 26);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1117, 20);
            this.toolStripStatusLabel1.Spring = true;
            this.toolStripStatusLabel1.Text = "Ready";
            this.toolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(150, 20);
            this.toolStripStatusLabel2.Text = "Database: Connected";
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(210, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1272, 686);
            this.pnlContent.TabIndex = 2;
            // Admin shell is the design-time MainForm layout. Role-specific code-behind
            // shows this shell only for Admin sessions and restores the legacy shell otherwise.
            this.adminShellTable.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.adminShellTable.ColumnCount = 2; this.adminShellTable.RowCount = 2;
            this.adminShellTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 272F));
            this.adminShellTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adminShellTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.adminShellTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adminShellTable.Dock = System.Windows.Forms.DockStyle.Fill; this.adminShellTable.Margin = System.Windows.Forms.Padding.Empty;
            this.adminShellTable.Name = "adminShellTable";
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.Controls.SetChildIndex(this.lblAppName, 0); this.pnlSidebar.Controls.SetChildIndex(this.flpMenu, 1); this.pnlSidebar.Controls.SetChildIndex(this.pnlUser, 2);
            this.lblAppName.AutoSize = false; this.lblAppName.Location = new System.Drawing.Point(18, 12); this.lblAppName.Size = new System.Drawing.Size(222, 52);
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAppName.Text = "▣  Academic Pulse\r\n     Admin Control";
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill; this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.WrapContents = false; this.flpMenu.AutoScroll = true; this.flpMenu.BackColor = System.Drawing.Color.FromArgb(0, 69, 65);
            this.flpMenu.Padding = new System.Windows.Forms.Padding(12, 72, 12, 8);
            this.lblAdminSystem.Text = "SYSTEM ADMIN · FULL ACCESS";
            this.lblAdminSystem.AutoSize = false; this.lblAdminSystem.Width = 220; this.lblAdminSystem.Height = 26; this.lblAdminSystem.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0); this.lblAdminSystem.Padding = new System.Windows.Forms.Padding(10, 6, 0, 0); this.lblAdminSystem.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold); this.lblAdminSystem.ForeColor = System.Drawing.Color.FromArgb(145, 195, 189);
            this.btnAdminDashboard.AccessibleName = "Dashboard"; this.btnAdminDashboard.Text = "▦   Dashboard"; this.btnAdminDashboard.Width = 220; this.btnAdminDashboard.Height = 36; this.btnAdminDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminDashboard.FlatAppearance.BorderSize = 0; this.btnAdminDashboard.BackColor = System.Drawing.Color.White; this.btnAdminDashboard.ForeColor = System.Drawing.Color.FromArgb(0, 68, 63); this.btnAdminDashboard.UseVisualStyleBackColor = false; this.btnAdminDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminDashboard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminUsers.AccessibleName = "User Management"; this.btnAdminUsers.Text = "♙   User Management"; this.btnAdminUsers.Width = 220; this.btnAdminUsers.Height = 36; this.btnAdminUsers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminUsers.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminUsers.FlatAppearance.BorderSize = 0; this.btnAdminUsers.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.btnAdminUsers.ForeColor = System.Drawing.Color.White; this.btnAdminUsers.UseVisualStyleBackColor = false; this.btnAdminUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminDepartments.AccessibleName = "Department Program"; this.btnAdminDepartments.Text = "▦   Department Program"; this.btnAdminDepartments.Width = 220; this.btnAdminDepartments.Height = 36; this.btnAdminDepartments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminDepartments.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminDepartments.FlatAppearance.BorderSize = 0; this.btnAdminDepartments.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.btnAdminDepartments.ForeColor = System.Drawing.Color.White; this.btnAdminDepartments.UseVisualStyleBackColor = false; this.btnAdminDepartments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminDepartments.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminTerms.AccessibleName = "Academic Term"; this.btnAdminTerms.Text = "▣   Academic Term"; this.btnAdminTerms.Width = 220; this.btnAdminTerms.Height = 36; this.btnAdminTerms.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminTerms.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminTerms.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminTerms.FlatAppearance.BorderSize = 0; this.btnAdminTerms.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.btnAdminTerms.ForeColor = System.Drawing.Color.White; this.btnAdminTerms.UseVisualStyleBackColor = false; this.btnAdminTerms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminTerms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminConfiguration.AccessibleName = "System Configuration"; this.btnAdminConfiguration.Text = "☷   System Configuration"; this.btnAdminConfiguration.Width = 220; this.btnAdminConfiguration.Height = 36; this.btnAdminConfiguration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminConfiguration.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminConfiguration.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminConfiguration.FlatAppearance.BorderSize = 0; this.btnAdminConfiguration.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.btnAdminConfiguration.ForeColor = System.Drawing.Color.White; this.btnAdminConfiguration.UseVisualStyleBackColor = false; this.btnAdminConfiguration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminConfiguration.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminAudit.AccessibleName = "Audit Logs"; this.btnAdminAudit.Text = "◴   Audit Logs"; this.btnAdminAudit.Width = 220; this.btnAdminAudit.Height = 36; this.btnAdminAudit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminAudit.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminAudit.FlatAppearance.BorderSize = 0; this.btnAdminAudit.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.btnAdminAudit.ForeColor = System.Drawing.Color.White; this.btnAdminAudit.UseVisualStyleBackColor = false; this.btnAdminAudit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminAudit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminReports.AccessibleName = "Reports"; this.btnAdminReports.Text = "▤   Reports"; this.btnAdminReports.Width = 220; this.btnAdminReports.Height = 36; this.btnAdminReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2); this.btnAdminReports.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0); this.btnAdminReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnAdminReports.FlatAppearance.BorderSize = 0; this.btnAdminReports.BackColor = System.Drawing.Color.FromArgb(0, 69, 65); this.btnAdminReports.ForeColor = System.Drawing.Color.White; this.btnAdminReports.UseVisualStyleBackColor = false; this.btnAdminReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft; this.btnAdminReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.flpMenu.Controls.Add(this.lblAdminSystem); this.flpMenu.Controls.Add(this.btnAdminDashboard);
            this.flpMenu.Controls.Add(this.btnAdminUsers); this.flpMenu.Controls.Add(this.btnAdminDepartments); this.flpMenu.Controls.Add(this.btnAdminTerms);
            this.flpMenu.Controls.Add(this.btnAdminAudit); this.flpMenu.Controls.Add(this.btnAdminReports);
            this.pnlUser.Controls.Add(this.btnAdminConfiguration);
            this.btnAdminConfiguration.SetBounds(12, 4, 220, 36);
            this.btnAdminConfiguration.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnAdminConfiguration.TabIndex = 0;
            this.btnLogout.TabIndex = 1;
            this.pnlUser.Dock = System.Windows.Forms.DockStyle.Bottom; this.pnlUser.Height = 156; this.pnlUser.BackColor = System.Drawing.Color.FromArgb(0, 69, 65);
            this.lblAdminAvatar.AutoSize = false; this.lblAdminAvatar.Text = "AD"; this.lblAdminAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAdminAvatar.BackColor = System.Drawing.Color.FromArgb(14, 103, 95); this.lblAdminAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAdminAvatar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold); this.lblAdminAvatar.SetBounds(16, 18, 34, 34);
            this.pnlUser.Controls.Add(this.lblAdminAvatar);
            this.lblUserName.SetBounds(20, 60, 184, 22); this.lblUserName.AutoSize = false; this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White; this.lblUserRole.SetBounds(20, 82, 184, 20); this.lblUserRole.AutoSize = false;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F); this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(145, 195, 189);
            this.btnLogout.Text = "Log out"; this.btnLogout.SetBounds(20, 109, 184, 28); this.btnLogout.BackColor = System.Drawing.Color.FromArgb(0, 90, 83);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnLogout.UseVisualStyleBackColor = false; this.btnLogout.FlatAppearance.BorderSize = 0;
            this.adminHeader.Dock = System.Windows.Forms.DockStyle.Fill; this.adminHeader.BackColor = System.Drawing.Color.White; this.adminHeader.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.adminPageTitle.AutoSize = true; this.adminPageTitle.UseMnemonic = false; this.adminPageTitle.Text = "Admin Dashboard";
            this.adminPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold); this.adminPageTitle.ForeColor = System.Drawing.Color.FromArgb(30, 38, 37);
            this.adminPageTitle.Location = new System.Drawing.Point(24, 17);
            this.adminAccessBadge.AutoSize = true; this.adminAccessBadge.Text = "Full Access"; this.adminAccessBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.adminAccessBadge.BackColor = System.Drawing.Color.FromArgb(222, 235, 232); this.adminAccessBadge.ForeColor = System.Drawing.Color.FromArgb(0, 79, 72);
            this.adminAccessBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4); this.adminAccessBadge.Location = new System.Drawing.Point(210, 23);
            this.adminTermButton.Text = "▣  AY 2026–2027 · 1st Semester"; this.adminTermButton.AutoSize = true; this.adminTermButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.adminTermButton.Location = new System.Drawing.Point(890, 14); this.adminTermButton.Height = 36; this.adminTermButton.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.adminTermButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.adminTermButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 204, 201); this.adminTermButton.BackColor = System.Drawing.Color.FromArgb(244, 247, 246); this.adminTermButton.UseVisualStyleBackColor = false;
            this.adminNotificationButton.Text = "♧"; this.adminNotificationButton.Size = new System.Drawing.Size(36, 36); this.adminNotificationButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.adminNotificationButton.Location = new System.Drawing.Point(1165, 14); this.adminNotificationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.adminNotificationButton.BackColor = System.Drawing.Color.White; this.adminNotificationButton.UseVisualStyleBackColor = false;
            this.adminHeader.Controls.Add(this.adminPageTitle); this.adminHeader.Controls.Add(this.adminAccessBadge); this.adminHeader.Controls.Add(this.adminTermButton); this.adminHeader.Controls.Add(this.adminNotificationButton); this.adminHeader.Controls.Add(this.facultyHeaderAction);
            this.facultyHeaderAction.Text = "Request Change"; this.facultyHeaderAction.Visible = false; this.facultyHeaderAction.Size = new System.Drawing.Size(172, 36);
            this.facultyHeaderAction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.facultyHeaderAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.facultyHeaderAction.FlatAppearance.BorderSize = 0;
            this.facultyHeaderAction.BackColor = System.Drawing.Color.FromArgb(0, 75, 69); this.facultyHeaderAction.ForeColor = System.Drawing.Color.White;
            this.facultyHeaderAction.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold); this.facultyHeaderAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill; this.pnlContent.BackColor = System.Drawing.Color.FromArgb(247, 249, 247); this.pnlContent.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.adminShellTable.Controls.Add(this.pnlSidebar, 0, 0); this.adminShellTable.SetRowSpan(this.pnlSidebar, 2);
            this.adminShellTable.Controls.Add(this.adminHeader, 1, 0); this.adminShellTable.Controls.Add(this.pnlContent, 1, 1);
            this.adminShellTable.Visible = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 960);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.adminShellTable);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.adminHeader.ResumeLayout(false); this.adminHeader.PerformLayout(); this.adminShellTable.ResumeLayout(false);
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
