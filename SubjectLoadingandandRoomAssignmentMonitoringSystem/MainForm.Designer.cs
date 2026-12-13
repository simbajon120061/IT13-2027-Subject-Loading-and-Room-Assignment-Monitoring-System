using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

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
        /// <param name = "disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.lblAppName = new System.Windows.Forms.Label();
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.adminShellTable = new System.Windows.Forms.TableLayoutPanel();
            this.adminHeader = new System.Windows.Forms.Panel();
            this.adminPageTitle = new System.Windows.Forms.Label();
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
            this.pnlSidebar.Location = new System.Drawing.Point(3, 3);
            this.pnlSidebar.Name = "pnlSidebar";
            this.adminShellTable.SetRowSpan(this.pnlSidebar, 2);
            this.pnlSidebar.Size = new System.Drawing.Size(266, 834);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblAppName
            // 
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(18, 12);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(222, 52);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "▣  Academic Pulse\r\n     Admin Control";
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
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(12, 72, 12, 8);
            this.flpMenu.Size = new System.Drawing.Size(266, 678);
            this.flpMenu.TabIndex = 2;
            this.flpMenu.WrapContents = false;
            // 
            // lblAdminSystem
            // 
            this.lblAdminSystem.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblAdminSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(195)))), ((int)(((byte)(189)))));
            this.lblAdminSystem.Location = new System.Drawing.Point(12, 76);
            this.lblAdminSystem.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblAdminSystem.Name = "lblAdminSystem";
            this.lblAdminSystem.Padding = new System.Windows.Forms.Padding(10, 6, 0, 0);
            this.lblAdminSystem.Size = new System.Drawing.Size(220, 26);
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
            this.btnAdminDashboard.Location = new System.Drawing.Point(12, 102);
            this.btnAdminDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminDashboard.Name = "btnAdminDashboard";
            this.btnAdminDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminDashboard.Size = new System.Drawing.Size(220, 36);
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
            this.btnAdminUsers.Location = new System.Drawing.Point(12, 140);
            this.btnAdminUsers.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminUsers.Name = "btnAdminUsers";
            this.btnAdminUsers.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminUsers.Size = new System.Drawing.Size(220, 36);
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
            this.btnAdminDepartments.Location = new System.Drawing.Point(12, 178);
            this.btnAdminDepartments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminDepartments.Name = "btnAdminDepartments";
            this.btnAdminDepartments.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminDepartments.Size = new System.Drawing.Size(220, 36);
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
            this.btnAdminTerms.Location = new System.Drawing.Point(12, 216);
            this.btnAdminTerms.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminTerms.Name = "btnAdminTerms";
            this.btnAdminTerms.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminTerms.Size = new System.Drawing.Size(220, 36);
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
            this.btnAdminAudit.Location = new System.Drawing.Point(12, 254);
            this.btnAdminAudit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminAudit.Name = "btnAdminAudit";
            this.btnAdminAudit.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminAudit.Size = new System.Drawing.Size(220, 36);
            this.btnAdminAudit.TabIndex = 5;
            this.btnAdminAudit.Text = "◴   Activty Logs";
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
            this.btnAdminReports.Location = new System.Drawing.Point(12, 292);
            this.btnAdminReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminReports.Name = "btnAdminReports";
            this.btnAdminReports.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminReports.Size = new System.Drawing.Size(220, 36);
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
            this.pnlUser.Location = new System.Drawing.Point(0, 678);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(266, 156);
            this.pnlUser.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(90)))), ((int)(((byte)(83)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(20, 109);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(184, 28);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblUserRole
            // 
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(145)))), ((int)(((byte)(195)))), ((int)(((byte)(189)))));
            this.lblUserRole.Location = new System.Drawing.Point(20, 82);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(184, 20);
            this.lblUserRole.TabIndex = 2;
            this.lblUserRole.Text = "lblUserRole";
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Location = new System.Drawing.Point(20, 60);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(184, 22);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "lblUserName";
            // 
            // btnAdminConfiguration
            // 
            this.btnAdminConfiguration.AccessibleName = "System Configuration";
            this.btnAdminConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdminConfiguration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAdminConfiguration.FlatAppearance.BorderSize = 0;
            this.btnAdminConfiguration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminConfiguration.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdminConfiguration.ForeColor = System.Drawing.Color.White;
            this.btnAdminConfiguration.Location = new System.Drawing.Point(12, 4);
            this.btnAdminConfiguration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.btnAdminConfiguration.Name = "btnAdminConfiguration";
            this.btnAdminConfiguration.Padding = new System.Windows.Forms.Padding(10, 0, 2, 0);
            this.btnAdminConfiguration.Size = new System.Drawing.Size(280, 36);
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
            this.lblAdminAvatar.Location = new System.Drawing.Point(16, 18);
            this.lblAdminAvatar.Name = "lblAdminAvatar";
            this.lblAdminAvatar.Size = new System.Drawing.Size(34, 34);
            this.lblAdminAvatar.TabIndex = 3;
            this.lblAdminAvatar.Text = "AD";
            this.lblAdminAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolStripStatusLabel1, this.toolStripStatusLabel2 });
            this.statusStrip1.Location = new System.Drawing.Point(0, 814);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1280, 26);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(1115, 20);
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
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(275, 67);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlContent.Size = new System.Drawing.Size(1002, 770);
            this.pnlContent.TabIndex = 2;
            // 
            // adminShellTable
            // 
            this.adminShellTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.adminShellTable.ColumnCount = 2;
            this.adminShellTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 272F));
            this.adminShellTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adminShellTable.Controls.Add(this.pnlSidebar, 0, 0);
            this.adminShellTable.Controls.Add(this.adminHeader, 1, 0);
            this.adminShellTable.Controls.Add(this.pnlContent, 1, 1);
            this.adminShellTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adminShellTable.Location = new System.Drawing.Point(0, 0);
            this.adminShellTable.Margin = new System.Windows.Forms.Padding(0);
            this.adminShellTable.Name = "adminShellTable";
            this.adminShellTable.RowCount = 2;
            this.adminShellTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.adminShellTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.adminShellTable.Size = new System.Drawing.Size(1280, 840);
            this.adminShellTable.TabIndex = 2;
            // 
            // adminHeader
            // 
            this.adminHeader.BackColor = System.Drawing.Color.White;
            this.adminHeader.Controls.Add(this.adminPageTitle);
            this.adminHeader.Controls.Add(this.adminTermButton);
            this.adminHeader.Controls.Add(this.adminNotificationButton);
            this.adminHeader.Controls.Add(this.facultyHeaderAction);
            this.adminHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.adminHeader.Location = new System.Drawing.Point(272, 0);
            this.adminHeader.Margin = new System.Windows.Forms.Padding(0);
            this.adminHeader.Name = "adminHeader";
            this.adminHeader.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.adminHeader.Size = new System.Drawing.Size(1008, 64);
            this.adminHeader.TabIndex = 1;
            // 
            // adminPageTitle
            // 
            this.adminPageTitle.AutoEllipsis = true;
            this.adminPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.adminPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.adminPageTitle.Location = new System.Drawing.Point(21, 0);
            this.adminPageTitle.Name = "adminPageTitle";
            this.adminPageTitle.Size = new System.Drawing.Size(711, 58);
            this.adminPageTitle.TabIndex = 0;
            this.adminPageTitle.Text = "Admin Dashboard";
            this.adminPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.adminPageTitle.UseMnemonic = false;
            // 
            // adminTermButton
            // 
            this.adminTermButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.adminTermButton.AutoEllipsis = true;
            this.adminTermButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.adminTermButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.adminTermButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminTermButton.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.adminTermButton.Location = new System.Drawing.Point(766, 16);
            this.adminTermButton.Name = "adminTermButton";
            this.adminTermButton.Size = new System.Drawing.Size(188, 26);
            this.adminTermButton.TabIndex = 2;
            this.adminTermButton.Text = "AY 2026-2027 · 1st Semester";
            this.adminTermButton.UseVisualStyleBackColor = false;
            // 
            // adminNotificationButton
            // 
            this.adminNotificationButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.adminNotificationButton.BackColor = System.Drawing.Color.White;
            this.adminNotificationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminNotificationButton.Location = new System.Drawing.Point(961, 16);
            this.adminNotificationButton.Name = "adminNotificationButton";
            this.adminNotificationButton.Size = new System.Drawing.Size(28, 26);
            this.adminNotificationButton.TabIndex = 3;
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
            this.facultyHeaderAction.Location = new System.Drawing.Point(808, 0);
            this.facultyHeaderAction.Name = "facultyHeaderAction";
            this.facultyHeaderAction.Size = new System.Drawing.Size(172, 36);
            this.facultyHeaderAction.TabIndex = 4;
            this.facultyHeaderAction.Text = "Request Change";
            this.facultyHeaderAction.UseVisualStyleBackColor = false;
            this.facultyHeaderAction.Visible = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 840);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.adminShellTable);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.adminShellTable.ResumeLayout(false);
            this.adminHeader.ResumeLayout(false);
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
        private System.Windows.Forms.Button adminTermButton;
        private System.Windows.Forms.Button adminNotificationButton;
        private System.Windows.Forms.Button facultyHeaderAction;
        private System.Windows.Forms.Label lblAdminAvatar;
        private System.Windows.Forms.Button btnAdminDashboard, btnAdminUsers, btnAdminDepartments, btnAdminTerms, btnAdminConfiguration, btnAdminAudit, btnAdminReports;
        private System.Windows.Forms.Label lblAdminSystem;
#region Presentation and responsive layout
        private void ConfigureAdminRoleBadge()
        {
            if (adminRoleBadge == null)
            {
                flpMenu.Controls.Remove(lblAdminSystem);
                adminRoleBadge = new RoundedPanel
                {
                    Height = 26,
                    Margin = new Padding(0, 4, 0, 2),
                    BackColor = AdminHoverColor,
                    BorderColor = AdminHoverColor,
                    CornerRadius = 8,
                    Padding = Padding.Empty
                };
                adminRoleBadge.Paint += (s, e) =>
                {
                    const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
                    using (var captionFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                    using (var accessFont = new Font("Segoe UI", 7.5F))
                    {
                        int accessLeft = adminRoleBadge.ClientSize.Width - 96;
                        TextRenderer.DrawText(e.Graphics, registrarShell ? "REGISTRAR" : facultyShell ? "FACULTY" : "SYSTEM ADMIN", captionFont, new Rectangle(10, 0, Math.Max(92, accessLeft - 16), adminRoleBadge.ClientSize.Height), Color.White, flags | TextFormatFlags.Left);
                        TextRenderer.DrawText(e.Graphics, registrarShell ? "Scheduling" : facultyShell ? "Read & Request" : "Full Access", accessFont, new Rectangle(accessLeft, 0, 86, adminRoleBadge.ClientSize.Height), Color.FromArgb(190, 224, 219), flags | TextFormatFlags.Right);
                    }
                };
                flpMenu.Controls.Add(adminRoleBadge);
                flpMenu.Controls.SetChildIndex(adminRoleBadge, 0);
                flpMenu.SizeChanged += (s, e) => LayoutAdminRoleBadge();
            }

            LayoutAdminRoleBadge();
        }

        private void LayoutAdminRoleBadge()
        {
            if (adminRoleBadge == null)
                return;
            adminRoleBadge.Width = Math.Max(180, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal);
            adminRoleBadge.Invalidate();
        }

        private void LayoutAdminFooter()
        {
            if (adminShell == null || pnlUser == null || btnLogout == null)
                return;
            int left = registrarShell || facultyShell ? 58 : 20;
            int width = Math.Max(104, pnlUser.ClientSize.Width - left - 16);
            int accountOffset = registrarShell || facultyShell ? 0 : 48;
            if (accountOffset > 0)
                btnAdminConfiguration.SetBounds(12, 4, Math.Max(104, pnlUser.ClientSize.Width - 24), 36);
            lblUserName.SetBounds(left, accountOffset + 12, width, 22);
            lblUserName.AutoSize = false;
            lblUserName.AutoEllipsis = true;
            lblUserRole.SetBounds(left, accountOffset + 34, width, 20);
            lblUserRole.AutoSize = false;
            lblUserRole.AutoEllipsis = true;
            btnLogout.Text = "Log out";
            btnLogout.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLogout.AccessibleName = "Log out";
            btnLogout.SetBounds(left, accountOffset + 61, width, 28);
            if (registrarShell || facultyShell)
            {
                lblAdminAvatar.Visible = true;
            }
        }

        private void ConfigureHeaderControls()
        {
            adminPageTitle.AutoSize = false;
            adminPageTitle.AutoEllipsis = true;
            adminPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            adminHeader.Margin = Padding.Empty;
            adminTermButton.AutoSize = false;
            adminTermButton.AutoEllipsis = true;
            adminTermButton.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            adminTermButton.ForeColor = Color.FromArgb(44, 61, 59);
            adminTermButton.BackColor = Color.FromArgb(244, 247, 246);
            adminTermButton.FlatAppearance.BorderSize = 0;
            adminTermButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 241, 239);
            adminTermButton.TextImageRelation = TextImageRelation.ImageBeforeText;
            adminTermButton.ImageAlign = ContentAlignment.MiddleLeft;
            adminTermButton.TextAlign = ContentAlignment.MiddleCenter;
            adminTermButton.Padding = new Padding(10, 0, 10, 0);
            adminTermButton.Cursor = Cursors.Hand;
            adminTermButton.Image = CreateCalendarIcon(Math.Max(16, 16 * adminHeader.DeviceDpi / 96));
            adminTermButton.Text = FormatAcademicTerm(adminTermButton.Text);
            Disposed += (s, e) => adminTermButton.Image.Dispose();
            adminNotificationButton.Text = "";
            adminNotificationButton.AccessibleName = "Notifications";
            adminNotificationButton.AccessibleDescription = "Open notifications";
            adminNotificationButton.Cursor = Cursors.Hand;
            adminNotificationButton.Visible = true;
            adminNotificationButton.ForeColor = Color.FromArgb(44, 61, 59);
            adminNotificationButton.FlatAppearance.BorderSize = 0;
            adminNotificationButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 246, 244);
            facultyHeaderAction.AutoSize = false;
            facultyHeaderAction.AutoEllipsis = true;
            facultyHeaderAction.FlatAppearance.MouseOverBackColor = AdminHoverColor;
            SetRoundedButton(adminTermButton, 8);
            SetRoundedButton(adminNotificationButton, 8);
            SetRoundedButton(facultyHeaderAction, 8);
            LayoutAdminHeader();
        }

        private static string FormatAcademicTerm(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "No active term";
            Match year = Regex.Match(value, @"\b\d{4}\s*[-\u2013]\s*\d{4}\b");
            Match semester = Regex.Match(value, @"\b([12])(?:st|nd)?\s*sem(?:ester)?\b", RegexOptions.IgnoreCase);
            string semesterText = semester.Success ? (semester.Groups[1].Value == "1" ? "1st Semester" : "2nd Semester") : "";
            if (year.Success)
            {
                string academicYear = Regex.Replace(year.Value, @"\s", "").Replace('\u2013', '-');
                return "AY " + academicYear + (semesterText.Length > 0 ? " \u00b7 " + semesterText : "");
            }

            return semesterText.Length > 0 ? semesterText : value.Trim();
        }

        private static Image CreateCalendarIcon(int size)
        {
            var icon = new Bitmap(size, size);
            using (Graphics graphics = Graphics.FromImage(icon))
            using (var pen = new Pen(Color.FromArgb(74, 100, 95), 1.3F))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.ScaleTransform(size / 16F, size / 16F);
                graphics.DrawRectangle(pen, 2, 3.5F, 12, 10.5F);
                graphics.DrawLine(pen, 2, 6.5F, 14, 6.5F);
                graphics.DrawLine(pen, 5, 1.5F, 5, 5);
                graphics.DrawLine(pen, 11, 1.5F, 11, 5);
                graphics.DrawLine(pen, 5, 9, 7, 9);
                graphics.DrawLine(pen, 9, 9, 11, 9);
                graphics.DrawLine(pen, 5, 11.5F, 7, 11.5F);
                graphics.DrawLine(pen, 9, 11.5F, 11, 11.5F);
            }

            return icon;
        }

        private void LayoutAdminHeader()
        {
            if (adminHeader == null)
                return;
            float scale = adminHeader.DeviceDpi / 96F;
            int inset = (int)(20 * scale);
            int gap = (int)(8 * scale);
            int height = Math.Max(1, Math.Min((int)(32 * scale), adminHeader.ClientSize.Height - (int)(16 * scale)));
            int top = Math.Max(0, (adminHeader.ClientSize.Height - height) / 2);
            int right = Math.Max(inset, adminHeader.ClientSize.Width - inset);
            adminNotificationButton.SetBounds(Math.Max(inset, right - height), top, height, height);
            right = adminNotificationButton.Left - gap;
            int preferredTermWidth = Math.Min((int)(256 * scale), TextRenderer.MeasureText(adminTermButton.Text, adminTermButton.Font).Width + (int)(44 * scale));
            int termWidth = Math.Max(1, Math.Min(preferredTermWidth, right - inset - (int)(160 * scale)));
            adminTermButton.SetBounds(Math.Max(inset, right - termWidth), top, termWidth, height);
            right = adminTermButton.Left - gap;
            bool showAction = facultyShell && facultyActionAvailable && adminHeader.ClientSize.Width >= (int)(760 * scale);
            facultyHeaderAction.Visible = showAction;
            if (showAction)
            {
                int actionWidth = (int)(172 * scale);
                facultyHeaderAction.SetBounds(right - actionWidth, top, actionWidth, height);
                right = facultyHeaderAction.Left - gap;
            }

            adminPageTitle.SetBounds(inset, 0, Math.Max(1, right - inset - gap), adminHeader.ClientSize.Height);
        }

        private static void SetRoundedButton(Button button, int radius)
        {
            Action update = () =>
            {
                if (button.Width < 2 || button.Height < 2)
                    return;
                using (var path = new GraphicsPath())
                {
                    int diameter = Math.Min(radius * 2, Math.Min(button.Width, button.Height));
                    path.AddArc(0, 0, diameter, diameter, 180, 90);
                    path.AddArc(button.Width - diameter, 0, diameter, diameter, 270, 90);
                    path.AddArc(button.Width - diameter, button.Height - diameter, diameter, diameter, 0, 90);
                    path.AddArc(0, button.Height - diameter, diameter, diameter, 90, 90);
                    path.CloseFigure();
                    if (button.Region != null)
                        button.Region.Dispose();
                    button.Region = new Region(path);
                }
            };
            button.Resize += (s, e) => update();
            update();
        }

        private static void DrawRoundedButtonBorder(Button button, Graphics graphics, int radius)
        {
            if (button.Width < 2 || button.Height < 2)
                return;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedButtonPath(button.Width - 1, button.Height - 1, radius))
            using (var pen = new Pen(Color.FromArgb(190, 204, 201), 1F))
                graphics.DrawPath(pen, path);
        }

        private static void DrawNotificationButton(Button button, Graphics graphics)
        {
            DrawRoundedButtonBorder(button, graphics, 8);
            GraphicsState state = graphics.Save();
            float iconScale = Math.Min(button.Width, button.Height) / 36F;
            graphics.TranslateTransform((button.Width - 36F * iconScale) / 2F, (button.Height - 36F * iconScale) / 2F);
            graphics.ScaleTransform(iconScale, iconScale);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bell = new GraphicsPath())
            using (var pen = new Pen(Color.FromArgb(44, 61, 59), 1.6F))
            using (var dotBrush = new SolidBrush(Color.FromArgb(176, 91, 20)))
            {
                bell.StartFigure();
                bell.AddBezier(11, 22, 12, 20, 12, 18, 12, 16);
                bell.AddBezier(12, 16, 12, 12, 14, 9, 18, 9);
                bell.AddBezier(18, 9, 22, 9, 24, 12, 24, 16);
                bell.AddBezier(24, 16, 24, 18, 24, 20, 25, 22);
                bell.AddLine(25, 22, 27, 24);
                bell.AddLine(27, 24, 9, 24);
                bell.AddLine(9, 24, 11, 22);
                graphics.DrawPath(pen, bell);
                graphics.DrawArc(pen, 14, 25, 8, 5, 0, 180);
                graphics.FillEllipse(dotBrush, 24, 6, 6, 6);
            }

            graphics.Restore(state);
        }

        private static GraphicsPath RoundedButtonPath(int width, int height, int radius)
        {
            var path = new GraphicsPath();
            if (width < 2 || height < 2)
                return path;
            int diameter = Math.Min(radius * 2, Math.Min(width, height));
            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(width - diameter, 0, diameter, diameter, 270, 90);
            path.AddArc(width - diameter, height - diameter, diameter, diameter, 0, 90);
            path.AddArc(0, height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void BuildAdminNavigation()
        {
        // All seven Admin links are defined in MainForm.Designer.cs.
        }

        private void BuildRegistrarNavigation()
        {
            flpMenu.Controls.Clear();
            flpMenu.Controls.Add(adminRoleBadge);
            flpMenu.Controls.SetChildIndex(adminRoleBadge, 0);
            AddRegistrarLink("Dashboard", "▦");
            AddRegistrarLink("Subject Management", "▤");
            AddRegistrarLink("Subject Offerings", "⊞");
            AddRegistrarLink("Section Management", "♟");
            AddRegistrarLink("Faculty Management", "♙");
            AddRegistrarLink("Faculty Loading", "▣");
            AddRegistrarLink("Room Management", "◫");
            AddRegistrarLink("Room Assignment", "▯");
            AddRegistrarLink("Schedule Management", "▦");
            AddRegistrarLink("Conflict Monitoring", "⚠");
            AddRegistrarLink("Requests & Approvals", "▧");
            AddRegistrarLink("Reports", "▥");
        }

        private void BuildFacultyNavigation()
        {
            flpMenu.Controls.Clear();
            flpMenu.FlowDirection = FlowDirection.TopDown;
            flpMenu.WrapContents = false;
            flpMenu.AutoScroll = true;
            flpMenu.Controls.Add(adminRoleBadge);
            flpMenu.Controls.SetChildIndex(adminRoleBadge, 0);
            AddFacultySection("MY TEACHING");
            AddFacultyLink("Dashboard", "▦");
            AddFacultyLink("My Teaching Load", "▤");
            AddFacultyLink("Rooms", "◫");
            AddFacultyLink("My Class Schedule", "▥");
            AddFacultySection("REQUESTS & ACCOUNT");
            AddFacultyLink("Schedule Change Request", "▧");
            AddFacultyLink("Overload Request", "⊕");
            AddFacultyLink("Notifications", "♧", "2");
            AddFacultyLink("My Profile", "◎");
        }

        private void FacultySidebar_Resize(object sender, EventArgs e)
        {
            if (!facultyShell || flpMenu == null || pnlSidebar == null)
                return;
            flpMenu.SetBounds(4, 80, Math.Max(220, pnlSidebar.ClientSize.Width - 8), Math.Max(180, pnlSidebar.ClientSize.Height - 190));
            pnlUser.SetBounds(0, Math.Max(0, pnlSidebar.ClientSize.Height - 112), pnlSidebar.ClientSize.Width, 108);
            foreach (Control control in flpMenu.Controls)
            {
                Button button = control as Button;
                if (button != null)
                    button.Width = Math.Max(190, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal - 16);
                Label section = control as Label;
                if (section != null)
                    section.Width = Math.Max(190, flpMenu.ClientSize.Width - flpMenu.Padding.Horizontal - 16);
            }

            LayoutAdminRoleBadge();
        }

        private void AddFacultySection(string text)
        {
            flpMenu.Controls.Add(new Label { Text = text, ForeColor = Color.FromArgb(145, 195, 189), Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), AutoSize = false, Width = Math.Max(180, flpMenu.ClientSize.Width - 16), Height = 20, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Margin = new Padding(0, 8, 0, 1) });
        }

        private void AddFacultyLink(string route, string glyph, string count = null)
        {
            Button button = CreateMenuButton(route);
            button.Text = glyph + "   " + route + (count == null ? "" : "     " + count);
            button.Width = Math.Max(180, flpMenu.ClientSize.Width - 16);
            button.Height = 35;
            button.Margin = new Padding(0, 0, 0, 2);
            button.Padding = new Padding(12, 0, 8, 0);
            button.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            button.AccessibleName = route;
            flpMenu.Controls.Add(button);
        }

        private void AddRegistrarLink(string route, string glyph, string count = null)
        {
            Button button = CreateMenuButton(route);
            button.Text = glyph + "   " + route + (count == null ? "" : "     " + count);
            button.Width = Math.Max(180, flpMenu.ClientSize.Width - 16);
            button.Height = 36;
            button.Margin = new Padding(0, 0, 0, 2);
            button.Padding = new Padding(12, 0, 8, 0);
            button.AccessibleName = route;
            button.Tag = false;
            SetRoundedButton(button, 8);
            flpMenu.Controls.Add(button);
        }

        private Button[] AdminNavButtons()
        {
            return new[]
            {
                btnAdminDashboard,
                btnAdminUsers,
                btnAdminDepartments,
                btnAdminTerms,
                btnAdminConfiguration,
                btnAdminAudit,
                btnAdminReports
            };
        }

        private Button CreateMenuButton(string text)
        {
            var button = new Button
            {
                Text = text,
                AccessibleName = text,
                Width = flpMenu.Width,
                Height = 44,
                Margin = new Padding(0),
                Padding = new Padding(16, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = SidebarColor,
                ForeColor = Color.FromArgb(213, 222, 236),
                Font = MenuFont,
                Cursor = Cursors.Hand,
                Tag = false // false = not the active page
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = HoverColor;
            button.FlatAppearance.MouseDownBackColor = ActiveColor;
            // 4px white accent bar on the left of the active item
            button.Paint += (s, e) =>
            {
                var b = (Button)s;
                if (b.Tag is bool && (bool)b.Tag)
                    e.Graphics.FillRectangle(Brushes.White, 0, 0, 4, b.Height);
            };
            button.Click += (s, e) => ShowPage(text);
            return button;
        }

#endregion
        private void InitializeHeaderAppearance()
        {
            ConfigureHeaderControls();
            WindowState = FormWindowState.Maximized;
            adminHeader.Resize += (s, e) => LayoutAdminHeader();
            adminPageTitle.TextChanged += (s, e) => LayoutAdminHeader();
        }

        private void InitializeHeaderDrawingAndTooltips()
        {
            adminTermButton.Paint += (s, e) => DrawRoundedButtonBorder(adminTermButton, e.Graphics, 8);
            adminNotificationButton.Paint += (s, e) => DrawNotificationButton(adminNotificationButton, e.Graphics);
            var headerTips = new ToolTip();
            headerTips.SetToolTip(adminTermButton, "Open Academic Term Management");
            headerTips.SetToolTip(adminNotificationButton, "View notifications");
            headerTips.SetToolTip(btnLogout, "Log out of this account");
            pnlUser.Resize += (s, e) => LayoutAdminFooter();
        }

        private void ApplyAdminShellAppearance()
        {
            statusStrip1.Visible = false;
            adminShell = adminShellTable;
            adminShellTable.Visible = true;
            if (facultyShell)
            {
                adminShellTable.ColumnStyles[0].Width = 256F;
                pnlSidebar.Dock = DockStyle.Fill;
                pnlSidebar.Resize -= FacultySidebar_Resize;
                pnlSidebar.Resize += FacultySidebar_Resize;
                FacultySidebar_Resize(this, EventArgs.Empty);
            }

            pnlSidebar.Visible = true;
            pnlUser.Height = registrarShell || facultyShell ? 108 : 156;
            btnAdminConfiguration.Visible = !registrarShell && !facultyShell;
            pnlSidebar.BackColor = AdminSidebarColor;
            lblAppName.Text = registrarShell ? "▣  Academic Pulse\n     Registrar Operations" : facultyShell ? "▣  Academic Pulse\n     Faculty Portal" : "▣  Academic Pulse\n     Admin Control";
            flpMenu.BackColor = AdminSidebarColor;
            pnlUser.BackColor = AdminSidebarColor;
            lblUserName.ForeColor = Color.White;
            lblUserRole.ForeColor = Color.FromArgb(145, 195, 189);
            btnLogout.Text = "Log out";
            btnLogout.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.BackColor = AdminHoverColor;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 119, 109);
            SetRoundedButton(btnLogout, 7);
            LayoutAdminFooter();
            ConfigureAdminRoleBadge();
            lblUserName.SetBounds(58, 14, 146, 22);
            lblUserName.AutoSize = false;
            lblUserName.AutoEllipsis = true;
            lblUserRole.SetBounds(58, 37, 146, 20);
            lblUserRole.AutoSize = false;
            lblUserRole.AutoEllipsis = true;
            lblAdminAvatar.Visible = registrarShell || facultyShell;
            if (registrarShell || facultyShell)
            {
                User signedIn = Session.CurrentUser;
                lblAdminAvatar.Text = string.Concat((signedIn.FullName ?? "Registrar").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => part.Substring(0, 1).ToUpperInvariant()));
                lblAdminAvatar.SetBounds(16, 18, 34, 34);
                lblAdminAvatar.BackColor = facultyShell ? Color.FromArgb(153, 83, 0) : AdminHoverColor;
                using (var avatarPath = new GraphicsPath())
                {
                    avatarPath.AddEllipse(0, 0, 34, 34);
                    if (lblAdminAvatar.Region != null)
                        lblAdminAvatar.Region.Dispose();
                    lblAdminAvatar.Region = new Region(avatarPath);
                }

                lblUserName.SetBounds(58, 14, 146, 22);
                lblUserRole.SetBounds(58, 37, 146, 20);
            }

            btnLogout.Text = "Log out";
            btnLogout.BackColor = Color.FromArgb(0, 90, 83);
            btnLogout.FlatAppearance.MouseOverBackColor = AdminHoverColor;
            LayoutAdminFooter();
        }

        private void ApplyAcademicTermAppearance(string termText)
        {
            adminTermButton.Text = FormatAcademicTerm(termText);
            facultyActionAvailable = false;
            facultyHeaderAction.Visible = false;
            LayoutAdminHeader();
            pnlContent.BackColor = Color.FromArgb(247, 249, 247);
            pnlContent.Padding = new Padding(24, 20, 24, 20);
            adminShellTable.BringToFront();
        }

        private void UpdateNavigationAppearance(string name)
        {
            foreach (Button b in flpMenu.Controls.OfType<Button>().Concat(new[] { btnAdminConfiguration }))
            {
                string route = string.IsNullOrEmpty(b.AccessibleName) ? b.Text : b.AccessibleName;
                bool active = route == name;
                b.Tag = active;
                b.BackColor = active ? (adminShell == null ? ActiveColor : Color.White) : (adminShell == null ? SidebarColor : AdminSidebarColor);
                b.ForeColor = active ? (adminShell == null ? Color.White : Color.FromArgb(0, 68, 63)) : (adminShell == null ? Color.FromArgb(213, 222, 236) : Color.White);
                b.Font = active ? MenuFontActive : MenuFont;
                b.FlatAppearance.MouseOverBackColor = active ? (adminShell == null ? ActiveColor : Color.White) : (adminShell == null ? HoverColor : AdminHoverColor);
                b.Invalidate();
            }

            if (adminPageTitle != null)
            {
                switch (name)
                {
                    case "Dashboard":
                        adminPageTitle.Text = facultyShell ? "Faculty Dashboard & Teaching Load" : registrarShell ? "Registrar Dashboard" : "Admin Dashboard";
                        break;
                    case "My Teaching Load":
                        adminPageTitle.Text = "My Teaching Load";
                        break;
                    case "My Class Schedule":
                        adminPageTitle.Text = "My Class Schedule";
                        break;
                    case "Rooms":
                        adminPageTitle.Text = facultyShell ? "Rooms: Assignments & Availability" : "Room Management";
                        break;
                    case "Room Assignments":
                        adminPageTitle.Text = "Rooms: Assignments & Availability";
                        break;
                    case "Room Availability":
                        adminPageTitle.Text = "Rooms: Assignments & Availability";
                        break;
                    case "Schedule Change Request":
                        adminPageTitle.Text = "Schedule Change Request";
                        break;
                    case "Overload Request":
                        adminPageTitle.Text = "Overload Request";
                        break;
                    case "Notifications":
                        adminPageTitle.Text = "Notifications";
                        break;
                    case "My Profile":
                        adminPageTitle.Text = "My Profile";
                        break;
                    case "Room Management":
                        adminPageTitle.Text = registrarShell ? "Room Management & Availability" : name;
                        break;
                    case "Schedule Management":
                        adminPageTitle.Text = "Class Schedule & Conflict Monitor";
                        break;
                    case "Conflict Monitoring":
                        adminPageTitle.Text = "Schedule & Conflict Monitoring";
                        break;
                    case "Requests & Approvals":
                        adminPageTitle.Text = "Requests, Approvals & Reports";
                        break;
                    case "Reports":
                        adminPageTitle.Text = registrarShell ? "Registrar Reports & Export" : "Reports & Analytics";
                        break;
                    case "User Management":
                        adminPageTitle.Text = "Admin Dashboard & User Management";
                        break;
                    case "Department Program":
                        adminPageTitle.Text = "Departments & Programs";
                        break;
                    case "Academic Term":
                        adminPageTitle.Text = "Academic Term Management";
                        break;
                    case "Audit Logs":
                        adminPageTitle.Text = "Audit Logs & Activity Monitoring";
                        break;
                    default:
                        adminPageTitle.Text = name;
                        break;
                }

                if (facultyShell)
                {
                    string action = FacultyActionLabel(name);
                    facultyActionAvailable = action != null;
                    facultyHeaderAction.Text = action ?? "";
                    LayoutAdminHeader();
                }
            }
        }

        private void ConfigureLegacyShellAppearance()
        {
            adminShellTable.Visible = false;
            statusStrip1.Visible = true;
            adminShellTable.Controls.Remove(pnlSidebar);
            adminShellTable.Controls.Remove(pnlContent);
            Controls.Add(pnlContent);
            Controls.Add(statusStrip1);
            Controls.Add(pnlSidebar);
            pnlSidebar.Visible = true;
            pnlSidebar.Width = 204;
            pnlSidebar.Dock = DockStyle.Left;
            pnlContent.Visible = true;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Padding = new Padding(12);
            statusStrip1.Dock = DockStyle.Bottom;
            lblAppName.Text = "Class Scheduler";
            lblAppName.AutoSize = true;
            lblAppName.Location = new Point(23, 29);
            // Restore the existing non-Admin palette; only the Admin shell uses teal.
            pnlSidebar.BackColor = SidebarColor;
            flpMenu.BackColor = SidebarColor;
            pnlUser.BackColor = SidebarColor;
            btnLogout.BackColor = ActiveColor;
            btnLogout.FlatAppearance.MouseOverBackColor = HoverColor;
            flpMenu.Controls.Clear();
            int sidebarWidth = flpMenu.Parent.ClientSize.Width;
            int textWidth = sidebarWidth - 40;
            lblUserName.AutoSize = false;
            lblUserName.AutoEllipsis = true;
            lblUserName.Font = new Font("Segoe UI Semibold", 9.5F);
            lblUserName.ForeColor = Color.White;
            lblUserName.Size = new Size(textWidth, 22);
            lblUserName.Left = 20;
            lblUserRole.AutoSize = false;
            lblUserRole.AutoEllipsis = true;
            lblUserRole.Font = new Font("Segoe UI", 9F);
            lblUserRole.ForeColor = Color.FromArgb(148, 163, 184);
            lblUserRole.Size = new Size(textWidth, 20);
            lblUserRole.Left = 20;
            lblUserRole.Top = lblUserName.Bottom;
            btnLogout.Text = "Log out";
            btnLogout.Left = 20;
            btnLogout.Width = textWidth;
            btnLogout.Top = 75;
            btnLogout.Height = 36;
        }

        private static readonly Color SidebarColor = Color.FromArgb(27, 48, 80);
        private static readonly Color ActiveColor = Color.FromArgb(47, 111, 220);
        private static readonly Color AdminSidebarColor = Color.FromArgb(0, 69, 65);
        private static readonly Color AdminHoverColor = Color.FromArgb(14, 103, 95);
        private static readonly Color HoverColor = Color.FromArgb(37, 64, 105);
        private static readonly Font MenuFont = new Font("Segoe UI", 10F);
        private static readonly Font MenuFontActive = new Font("Segoe UI", 10F);
        private TableLayoutPanel adminShell;
        private RoundedPanel adminRoleBadge;
    }
}
