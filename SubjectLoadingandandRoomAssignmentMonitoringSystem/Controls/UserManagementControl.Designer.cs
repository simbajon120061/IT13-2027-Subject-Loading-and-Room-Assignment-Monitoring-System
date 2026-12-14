using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class UserManagementControl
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

#region Component Designer generated code
        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cardTotalUsers = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblTotalUsersTitle = new System.Windows.Forms.Label();
            this.lblTotalUsersValue = new System.Windows.Forms.Label();
            this.lblTotalUsersIcon = new System.Windows.Forms.Label();
            this.cardFacultyMembers = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblFacultyMembersTitle = new System.Windows.Forms.Label();
            this.lblFacultyMembersValue = new System.Windows.Forms.Label();
            this.lblFacultyMembersIcon = new System.Windows.Forms.Label();
            this.cardDepartments = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblDepartmentsTitle = new System.Windows.Forms.Label();
            this.lblDepartmentsValue = new System.Windows.Forms.Label();
            this.lblDepartmentsIcon = new System.Windows.Forms.Label();
            this.cardActiveTerms = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblActiveTermsTitle = new System.Windows.Forms.Label();
            this.lblActiveTermsValue = new System.Windows.Forms.Label();
            this.lblActiveTermsIcon = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboRoleFilter = new System.Windows.Forms.ComboBox();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlToolbar = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDept = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.userActionsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuResetPassword = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFormId = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.cardTotalUsers.SuspendLayout();
            this.cardFacultyMembers.SuspendLayout();
            this.cardDepartments.SuspendLayout();
            this.cardActiveTerms.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.userActionsMenu.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(23, 23);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(272, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "User Management";
            this.lblTitle.Visible = false;
            // 
            // cardTotalUsers
            // 
            this.cardTotalUsers.BackColor = System.Drawing.Color.White;
            this.cardTotalUsers.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.cardTotalUsers.Controls.Add(this.lblTotalUsersTitle);
            this.cardTotalUsers.Controls.Add(this.lblTotalUsersValue);
            this.cardTotalUsers.Controls.Add(this.lblTotalUsersIcon);
            this.cardTotalUsers.CornerRadius = 9;
            this.cardTotalUsers.Location = new System.Drawing.Point(24, 0);
            this.cardTotalUsers.Name = "cardTotalUsers";
            this.cardTotalUsers.Padding = new System.Windows.Forms.Padding(16);
            this.cardTotalUsers.Size = new System.Drawing.Size(299, 134);
            this.cardTotalUsers.TabIndex = 8;
            // 
            // lblTotalUsersTitle
            // 
            this.lblTotalUsersTitle.AutoSize = true;
            this.lblTotalUsersTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblTotalUsersTitle.Location = new System.Drawing.Point(16, 16);
            this.lblTotalUsersTitle.Name = "lblTotalUsersTitle";
            this.lblTotalUsersTitle.Size = new System.Drawing.Size(87, 20);
            this.lblTotalUsersTitle.TabIndex = 0;
            this.lblTotalUsersTitle.Text = "Total Users";
            // 
            // lblTotalUsersValue
            // 
            this.lblTotalUsersValue.AutoSize = true;
            this.lblTotalUsersValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.lblTotalUsersValue.Location = new System.Drawing.Point(16, 52);
            this.lblTotalUsersValue.Name = "lblTotalUsersValue";
            this.lblTotalUsersValue.Size = new System.Drawing.Size(69, 60);
            this.lblTotalUsersValue.TabIndex = 1;
            this.lblTotalUsersValue.Text = "—";
            // 
            // lblTotalUsersIcon
            // 
            this.lblTotalUsersIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.lblTotalUsersIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsersIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblTotalUsersIcon.Location = new System.Drawing.Point(164, 14);
            this.lblTotalUsersIcon.Name = "lblTotalUsersIcon";
            this.lblTotalUsersIcon.Size = new System.Drawing.Size(40, 40);
            this.lblTotalUsersIcon.TabIndex = 2;
            this.lblTotalUsersIcon.Text = "♙";
            this.lblTotalUsersIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardFacultyMembers
            // 
            this.cardFacultyMembers.BackColor = System.Drawing.Color.White;
            this.cardFacultyMembers.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.cardFacultyMembers.Controls.Add(this.lblFacultyMembersTitle);
            this.cardFacultyMembers.Controls.Add(this.lblFacultyMembersValue);
            this.cardFacultyMembers.Controls.Add(this.lblFacultyMembersIcon);
            this.cardFacultyMembers.CornerRadius = 9;
            this.cardFacultyMembers.Location = new System.Drawing.Point(335, 0);
            this.cardFacultyMembers.Name = "cardFacultyMembers";
            this.cardFacultyMembers.Padding = new System.Windows.Forms.Padding(16);
            this.cardFacultyMembers.Size = new System.Drawing.Size(299, 134);
            this.cardFacultyMembers.TabIndex = 9;
            // 
            // lblFacultyMembersTitle
            // 
            this.lblFacultyMembersTitle.AutoSize = true;
            this.lblFacultyMembersTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFacultyMembersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblFacultyMembersTitle.Location = new System.Drawing.Point(16, 16);
            this.lblFacultyMembersTitle.Name = "lblFacultyMembersTitle";
            this.lblFacultyMembersTitle.Size = new System.Drawing.Size(129, 20);
            this.lblFacultyMembersTitle.TabIndex = 0;
            this.lblFacultyMembersTitle.Text = "Faculty Members";
            // 
            // lblFacultyMembersValue
            // 
            this.lblFacultyMembersValue.AutoSize = true;
            this.lblFacultyMembersValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblFacultyMembersValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.lblFacultyMembersValue.Location = new System.Drawing.Point(16, 52);
            this.lblFacultyMembersValue.Name = "lblFacultyMembersValue";
            this.lblFacultyMembersValue.Size = new System.Drawing.Size(69, 60);
            this.lblFacultyMembersValue.TabIndex = 1;
            this.lblFacultyMembersValue.Text = "—";
            // 
            // lblFacultyMembersIcon
            // 
            this.lblFacultyMembersIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.lblFacultyMembersIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblFacultyMembersIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblFacultyMembersIcon.Location = new System.Drawing.Point(164, 14);
            this.lblFacultyMembersIcon.Name = "lblFacultyMembersIcon";
            this.lblFacultyMembersIcon.Size = new System.Drawing.Size(40, 40);
            this.lblFacultyMembersIcon.TabIndex = 2;
            this.lblFacultyMembersIcon.Text = "◇";
            this.lblFacultyMembersIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardDepartments
            // 
            this.cardDepartments.BackColor = System.Drawing.Color.White;
            this.cardDepartments.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.cardDepartments.Controls.Add(this.lblDepartmentsTitle);
            this.cardDepartments.Controls.Add(this.lblDepartmentsValue);
            this.cardDepartments.Controls.Add(this.lblDepartmentsIcon);
            this.cardDepartments.CornerRadius = 9;
            this.cardDepartments.Location = new System.Drawing.Point(646, 0);
            this.cardDepartments.Name = "cardDepartments";
            this.cardDepartments.Padding = new System.Windows.Forms.Padding(16);
            this.cardDepartments.Size = new System.Drawing.Size(299, 134);
            this.cardDepartments.TabIndex = 10;
            // 
            // lblDepartmentsTitle
            // 
            this.lblDepartmentsTitle.AutoSize = true;
            this.lblDepartmentsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDepartmentsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblDepartmentsTitle.Location = new System.Drawing.Point(16, 16);
            this.lblDepartmentsTitle.Name = "lblDepartmentsTitle";
            this.lblDepartmentsTitle.Size = new System.Drawing.Size(101, 20);
            this.lblDepartmentsTitle.TabIndex = 0;
            this.lblDepartmentsTitle.Text = "Departments";
            // 
            // lblDepartmentsValue
            // 
            this.lblDepartmentsValue.AutoSize = true;
            this.lblDepartmentsValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblDepartmentsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.lblDepartmentsValue.Location = new System.Drawing.Point(16, 52);
            this.lblDepartmentsValue.Name = "lblDepartmentsValue";
            this.lblDepartmentsValue.Size = new System.Drawing.Size(69, 60);
            this.lblDepartmentsValue.TabIndex = 1;
            this.lblDepartmentsValue.Text = "—";
            // 
            // lblDepartmentsIcon
            // 
            this.lblDepartmentsIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.lblDepartmentsIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblDepartmentsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblDepartmentsIcon.Location = new System.Drawing.Point(164, 14);
            this.lblDepartmentsIcon.Name = "lblDepartmentsIcon";
            this.lblDepartmentsIcon.Size = new System.Drawing.Size(40, 40);
            this.lblDepartmentsIcon.TabIndex = 2;
            this.lblDepartmentsIcon.Text = "▦";
            this.lblDepartmentsIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardActiveTerms
            // 
            this.cardActiveTerms.BackColor = System.Drawing.Color.White;
            this.cardActiveTerms.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.cardActiveTerms.Controls.Add(this.lblActiveTermsTitle);
            this.cardActiveTerms.Controls.Add(this.lblActiveTermsValue);
            this.cardActiveTerms.Controls.Add(this.lblActiveTermsIcon);
            this.cardActiveTerms.CornerRadius = 9;
            this.cardActiveTerms.Location = new System.Drawing.Point(957, 0);
            this.cardActiveTerms.Name = "cardActiveTerms";
            this.cardActiveTerms.Padding = new System.Windows.Forms.Padding(16);
            this.cardActiveTerms.Size = new System.Drawing.Size(299, 134);
            this.cardActiveTerms.TabIndex = 11;
            // 
            // lblActiveTermsTitle
            // 
            this.lblActiveTermsTitle.AutoSize = true;
            this.lblActiveTermsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveTermsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblActiveTermsTitle.Location = new System.Drawing.Point(16, 16);
            this.lblActiveTermsTitle.Name = "lblActiveTermsTitle";
            this.lblActiveTermsTitle.Size = new System.Drawing.Size(100, 20);
            this.lblActiveTermsTitle.TabIndex = 0;
            this.lblActiveTermsTitle.Text = "Active Terms";
            // 
            // lblActiveTermsValue
            // 
            this.lblActiveTermsValue.AutoSize = true;
            this.lblActiveTermsValue.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblActiveTermsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.lblActiveTermsValue.Location = new System.Drawing.Point(16, 52);
            this.lblActiveTermsValue.Name = "lblActiveTermsValue";
            this.lblActiveTermsValue.Size = new System.Drawing.Size(69, 60);
            this.lblActiveTermsValue.TabIndex = 1;
            this.lblActiveTermsValue.Text = "—";
            // 
            // lblActiveTermsIcon
            // 
            this.lblActiveTermsIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.lblActiveTermsIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Bold);
            this.lblActiveTermsIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblActiveTermsIcon.Location = new System.Drawing.Point(164, 14);
            this.lblActiveTermsIcon.Name = "lblActiveTermsIcon";
            this.lblActiveTermsIcon.Size = new System.Drawing.Size(40, 40);
            this.lblActiveTermsIcon.TabIndex = 2;
            this.lblActiveTermsIcon.Text = "▣";
            this.lblActiveTermsIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(1483, 39);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 16);
            this.lblCount.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.Black;
            this.txtSearch.Location = new System.Drawing.Point(13, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(355, 28);
            this.txtSearch.TabIndex = 3;
            // 
            // cboRoleFilter
            // 
            this.cboRoleFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRoleFilter.Location = new System.Drawing.Point(443, 20);
            this.cboRoleFilter.Name = "cboRoleFilter";
            this.cboRoleFilter.Size = new System.Drawing.Size(137, 30);
            this.cboRoleFilter.TabIndex = 4;
            this.cboRoleFilter.Text = "All roles";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(586, 20);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(135, 30);
            this.cboStatusFilter.TabIndex = 5;
            this.cboStatusFilter.Text = "All statuses";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.White;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(946, 16);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(99, 37);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(1062, 16);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(115, 37);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add User";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.Black;
            this.btnEdit.Location = new System.Drawing.Point(1195, 16);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 37);
            this.btnEdit.TabIndex = 8;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Visible = false;
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetPassword.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetPassword.Location = new System.Drawing.Point(1291, 15);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(179, 37);
            this.btnResetPassword.TabIndex = 9;
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.IndianRed;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.Firebrick;
            this.btnDelete.Location = new System.Drawing.Point(1485, 15);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 37);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Visible = false;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.pnlToolbar.Controls.Add(this.btnDelete);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.btnResetPassword);
            this.pnlToolbar.Controls.Add(this.cboRoleFilter);
            this.pnlToolbar.Controls.Add(this.btnEdit);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.btnClear);
            this.pnlToolbar.CornerRadius = 9;
            this.pnlToolbar.Location = new System.Drawing.Point(9, 154);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(16);
            this.pnlToolbar.Size = new System.Drawing.Size(1590, 67);
            this.pnlToolbar.TabIndex = 5;
            // 
            // dgvUsers
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUsers.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(77)))), ((int)(((byte)(75)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsers.ColumnHeadersHeight = 40;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colName,
            this.colRole,
            this.colDept,
            this.colStatus,
            this.colLogin,
            this.colActions});
            this.dgvUsers.ContextMenuStrip = this.userActionsMenu;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(7, 5, 7, 5);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUsers.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.dgvUsers.Location = new System.Drawing.Point(24, 234);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 48;
            this.dgvUsers.Size = new System.Drawing.Size(1218, 552);
            this.dgvUsers.TabIndex = 6;
            // 
            // colId
            // 
            this.colId.DataPropertyName = "DisplayId";
            this.colId.FillWeight = 82F;
            this.colId.HeaderText = "Employee ID";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            // 
            // colName
            // 
            this.colName.DataPropertyName = "FullName";
            this.colName.FillWeight = 142F;
            this.colName.HeaderText = "User";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            // 
            // colRole
            // 
            this.colRole.DataPropertyName = "RoleName";
            this.colRole.FillWeight = 84F;
            this.colRole.HeaderText = "Role";
            this.colRole.MinimumWidth = 6;
            this.colRole.Name = "colRole";
            // 
            // colDept
            // 
            this.colDept.DataPropertyName = "DepartmentName";
            this.colDept.FillWeight = 118F;
            this.colDept.HeaderText = "Department";
            this.colDept.MinimumWidth = 6;
            this.colDept.Name = "colDept";
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            // 
            // colLogin
            // 
            this.colLogin.DataPropertyName = "LastLoginText";
            this.colLogin.HeaderText = "Last Login";
            this.colLogin.MinimumWidth = 6;
            this.colLogin.Name = "colLogin";
            // 
            // colActions
            // 
            this.colActions.FillWeight = 70F;
            this.colActions.HeaderText = "Actions";
            this.colActions.MinimumWidth = 6;
            this.colActions.Name = "colActions";
            this.colActions.Text = "Edit";
            this.colActions.UseColumnTextForButtonValue = true;
            // 
            // userActionsMenu
            // 
            this.userActionsMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.userActionsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuEdit,
            this.menuResetPassword,
            this.menuDelete});
            this.userActionsMenu.Name = "userActionsMenu";
            this.userActionsMenu.Size = new System.Drawing.Size(182, 76);
            // 
            // menuEdit
            // 
            this.menuEdit.Name = "menuEdit";
            this.menuEdit.Size = new System.Drawing.Size(181, 24);
            this.menuEdit.Text = "Edit user";
            // 
            // menuResetPassword
            // 
            this.menuResetPassword.Name = "menuResetPassword";
            this.menuResetPassword.Size = new System.Drawing.Size(181, 24);
            this.menuResetPassword.Text = "Reset password";
            // 
            // menuDelete
            // 
            this.menuDelete.Name = "menuDelete";
            this.menuDelete.Size = new System.Drawing.Size(181, 24);
            this.menuDelete.Text = "Delete user";
            // 
            // pnlDetails
            // 
            this.pnlDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetails.BackColor = System.Drawing.Color.White;
            this.pnlDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetails.Controls.Add(this.btnCancel);
            this.pnlDetails.Controls.Add(this.btnSave);
            this.pnlDetails.Controls.Add(this.cboStatus);
            this.pnlDetails.Controls.Add(this.cboDepartment);
            this.pnlDetails.Controls.Add(this.cboRole);
            this.pnlDetails.Controls.Add(this.lblNewPassword);
            this.pnlDetails.Controls.Add(this.lblStatus);
            this.pnlDetails.Controls.Add(this.lblDepartment);
            this.pnlDetails.Controls.Add(this.lblRole);
            this.pnlDetails.Controls.Add(this.lblEmail);
            this.pnlDetails.Controls.Add(this.lblUsername);
            this.pnlDetails.Controls.Add(this.lblFullName);
            this.pnlDetails.Controls.Add(this.txtPassword);
            this.pnlDetails.Controls.Add(this.txtEmail);
            this.pnlDetails.Controls.Add(this.txtUsername);
            this.pnlDetails.Controls.Add(this.txtFullName);
            this.pnlDetails.Controls.Add(this.lblFormId);
            this.pnlDetails.Controls.Add(this.lblFormTitle);
            this.pnlDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDetails.Location = new System.Drawing.Point(1261, 150);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(359, 553);
            this.pnlDetails.TabIndex = 7;
            this.pnlDetails.Visible = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(180, 490);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(157, 38);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(22, 490);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(151, 38);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // cboStatus
            // 
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Location = new System.Drawing.Point(22, 360);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(312, 30);
            this.cboStatus.TabIndex = 15;
            // 
            // cboDepartment
            // 
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(176, 298);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(158, 30);
            this.cboDepartment.TabIndex = 14;
            // 
            // cboRole
            // 
            this.cboRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRole.FormattingEnabled = true;
            this.cboRole.Location = new System.Drawing.Point(25, 298);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(139, 30);
            this.cboRole.TabIndex = 13;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPassword.Location = new System.Drawing.Point(23, 410);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(136, 24);
            this.lblNewPassword.TabIndex = 12;
            this.lblNewPassword.Text = "New Password";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(19, 336);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 24);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Status";
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.Location = new System.Drawing.Point(176, 274);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(107, 24);
            this.lblDepartment.TabIndex = 10;
            this.lblDepartment.Text = "Department";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.Location = new System.Drawing.Point(19, 274);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(49, 24);
            this.lblRole.TabIndex = 9;
            this.lblRole.Text = "Role";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(18, 206);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(57, 24);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "Email";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(18, 142);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(97, 24);
            this.lblUsername.TabIndex = 7;
            this.lblUsername.Text = "Username";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.Location = new System.Drawing.Point(19, 80);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(94, 24);
            this.lblFullName.TabIndex = 6;
            this.lblFullName.Text = "Full name";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(22, 434);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(312, 28);
            this.txtPassword.TabIndex = 5;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(23, 230);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(312, 28);
            this.txtEmail.TabIndex = 4;
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.Location = new System.Drawing.Point(23, 166);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(314, 28);
            this.txtUsername.TabIndex = 3;
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFullName.Location = new System.Drawing.Point(22, 104);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(315, 28);
            this.txtFullName.TabIndex = 2;
            // 
            // lblFormId
            // 
            this.lblFormId.AutoSize = true;
            this.lblFormId.Location = new System.Drawing.Point(21, 42);
            this.lblFormId.Name = "lblFormId";
            this.lblFormId.Size = new System.Drawing.Size(46, 18);
            this.lblFormId.TabIndex = 1;
            this.lblFormId.Text = "label2";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(18, 10);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(100, 25);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Edit User";
            // 
            // UserManagementControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cardTotalUsers);
            this.Controls.Add(this.cardFacultyMembers);
            this.Controls.Add(this.cardDepartments);
            this.Controls.Add(this.cardActiveTerms);
            this.Name = "UserManagementControl";
            this.Size = new System.Drawing.Size(1282, 862);
            this.cardTotalUsers.ResumeLayout(false);
            this.cardTotalUsers.PerformLayout();
            this.cardFacultyMembers.ResumeLayout(false);
            this.cardFacultyMembers.PerformLayout();
            this.cardDepartments.ResumeLayout(false);
            this.cardDepartments.PerformLayout();
            this.cardActiveTerms.ResumeLayout(false);
            this.cardActiveTerms.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.userActionsMenu.ResumeLayout(false);
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

#endregion
        private System.Windows.Forms.Label lblTitle;
        private RoundedPanel cardTotalUsers;
        private RoundedPanel cardFacultyMembers;
        private RoundedPanel cardDepartments;
        private RoundedPanel cardActiveTerms;
        private System.Windows.Forms.Label lblTotalUsersTitle;
        private System.Windows.Forms.Label lblFacultyMembersTitle;
        private System.Windows.Forms.Label lblDepartmentsTitle;
        private System.Windows.Forms.Label lblActiveTermsTitle;
        private System.Windows.Forms.Label lblTotalUsersValue;
        private System.Windows.Forms.Label lblFacultyMembersValue;
        private System.Windows.Forms.Label lblDepartmentsValue;
        private System.Windows.Forms.Label lblActiveTermsValue;
        private System.Windows.Forms.Label lblTotalUsersIcon;
        private System.Windows.Forms.Label lblFacultyMembersIcon;
        private System.Windows.Forms.Label lblDepartmentsIcon;
        private System.Windows.Forms.Label lblActiveTermsIcon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDept;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogin;
        private System.Windows.Forms.DataGridViewButtonColumn colActions;
        private System.Windows.Forms.ContextMenuStrip userActionsMenu;
        private System.Windows.Forms.ToolStripMenuItem menuEdit;
        private System.Windows.Forms.ToolStripMenuItem menuResetPassword;
        private System.Windows.Forms.ToolStripMenuItem menuDelete;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboRoleFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnDelete;
        private SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel pnlToolbar;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblFormId;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
#region Presentation and responsive layout
        private void SetupGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 241, 245);
            dgvUsers.Columns.Clear();
            AddColumn("colId", "Employee ID", "DisplayId", 12);
            AddColumn("colName", "User", "FullName", 22);
            AddColumn("colRole", "Role", "RoleName", 11);
            AddColumn("colDept", "Department", "DepartmentName", 19);
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLoadLimit", HeaderText = "Load Limit", FillWeight = 13, SortMode = DataGridViewColumnSortMode.NotSortable });
            AddColumn("colStatus", "Status", "Status", 10);
            dgvUsers.Columns.Add(new DataGridViewButtonColumn { Name = "colActions", HeaderText = "Actions", UseColumnTextForButtonValue = false, SortMode = DataGridViewColumnSortMode.NotSortable, FillWeight = 16, FlatStyle = FlatStyle.Flat, DefaultCellStyle = { BackColor = Color.White, ForeColor = AdminPageStyle.Teal, Font = new Font("Segoe UI", 8F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvUsers.RowTemplate.Height = 60;
            dgvUsers.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvUsers.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgvUsers.ColumnHeadersHeight = 40;
        }

        private void AddColumn(string name, string header, string property, int width)
        {
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = name, HeaderText = header, DataPropertyName = property, FillWeight = width, SortMode = DataGridViewColumnSortMode.Automatic });
        }

        private void OnPillCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            if (column == "colActions")
            {
                string actionText = Convert.ToString(e.FormattedValue);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                Rectangle button = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + Math.Max(4, (e.CellBounds.Height - 32) / 2), Math.Max(40, e.CellBounds.Width - 20), 32);
                int radius = 8;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                using (var fill = new SolidBrush(Color.White))
                using (var border = new Pen(cardTotalUsers.BorderColor, 1F))
                {
                    path.AddArc(button.Left, button.Top, radius * 2, radius * 2, 180, 90);
                    path.AddArc(button.Right - radius * 2, button.Top, radius * 2, radius * 2, 270, 90);
                    path.AddArc(button.Right - radius * 2, button.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                    path.AddArc(button.Left, button.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                    path.CloseFigure();
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(border, path);
                }

                TextRenderer.DrawText(e.Graphics, actionText, RowActionFont, button, AdminPageStyle.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }

            if (column != "colRole" && column != "colStatus")
                return;
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(text))
                return;
            Color back = column == "colRole" ? (text == "Admin" ? Color.FromArgb(255, 243, 199) : text == "Registrar" ? Color.FromArgb(222, 237, 234) : Color.FromArgb(236, 239, 238)) : (text == "Active" ? Color.FromArgb(220, 252, 231) : text == "Inactive" ? Color.FromArgb(229, 231, 235) : Color.FromArgb(254, 226, 226));
            Color fore = column == "colRole" ? (text == "Admin" ? Color.FromArgb(146, 64, 14) : AdminPageStyle.Teal) : (text == "Active" ? Color.FromArgb(22, 101, 52) : text == "Inactive" ? Color.FromArgb(75, 85, 99) : Color.FromArgb(153, 27, 27));
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Size textSize = TextRenderer.MeasureText(text, dgvUsers.Font);
            int pillWidth = Math.Min(e.CellBounds.Width - 12, textSize.Width + 18);
            int pillHeight = 23;
            Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2, pillWidth, pillHeight);
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            using (var brush = new SolidBrush(back))
            {
                int radius = pillHeight / 2;
                path.AddArc(pill.Left, pill.Top, radius * 2, radius * 2, 90, 180);
                path.AddArc(pill.Right - radius * 2, pill.Top, radius * 2, radius * 2, 270, 180);
                path.CloseFigure();
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(e.Graphics, text, dgvUsers.Font, pill, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private void BuildAdminMetrics()
        {
            metricValues[0] = lblTotalUsersValue;
            metricValues[1] = lblFacultyMembersValue;
            metricValues[2] = lblDepartmentsValue;
            metricValues[3] = lblActiveTermsValue;
            lblTitle.Text = "Admin Dashboard & User Management";
            lblTitle.Visible = false;
        }

        private void LayoutAdminUserManagement()
        {
            if (pnlToolbar == null || pnlDetails == null || dgvUsers == null)
                return;
            int margin = 16;
            int width = Math.Max(320, ClientSize.Width - margin * 2);
            bool narrow = width < 780;
            int cardColumns = narrow ? 2 : 4;
            int cardAreaHeight = narrow ? 284 : 134;
            int toolbarTop = cardAreaHeight + 20;
            int toolbarHeight = width < 850 ? 104 : 66;
            lblTitle.Visible = false;
            lblCount.Visible = false;
            Control[] children =
            {
                cardTotalUsers,
                cardFacultyMembers,
                cardDepartments,
                cardActiveTerms
            };
            int gap = 16;
            int cardWidth = Math.Max(120, (width - gap * (cardColumns - 1)) / cardColumns);
            for (int i = 0; i < children.Length; i++)
            {
                int col = i % cardColumns;
                int row = i / cardColumns;
                children[i].SetBounds(margin + col * (cardWidth + gap), row * 142, cardWidth, 134);
                RoundedPanel card = children[i] as RoundedPanel;
                if (card != null)
                {
                    Label icon = card.Controls.OfType<Label>().FirstOrDefault(c => c == lblTotalUsersIcon || c == lblFacultyMembersIcon || c == lblDepartmentsIcon || c == lblActiveTermsIcon);
                    if (icon != null)
                        icon.SetBounds(Math.Max(16, card.ClientSize.Width - 56), 14, 40, 40);
                }
            }

            pnlToolbar.SetBounds(margin, toolbarTop, width, toolbarHeight);
            pnlToolbar.BorderStyle = BorderStyle.None;
            pnlToolbar.BorderColor = cardTotalUsers.BorderColor;
            pnlToolbar.CornerRadius = cardTotalUsers.CornerRadius;
            pnlToolbar.BackColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.BackColor = Color.White;
            btnClear.ForeColor = AdminPageStyle.Ink;
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.BorderColor = cardTotalUsers.BorderColor;
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 245, 243);
            if (width < 850)
            {
                txtSearch.SetBounds(12, 8, Math.Max(180, width - 202), 36);
                btnAdd.SetBounds(width - 176, 8, 164, 36);
                cboRoleFilter.SetBounds(12, 55, 120, 36);
                cboStatusFilter.SetBounds(142, 55, 124, 36);
                btnClear.SetBounds(276, 55, 76, 36);
            }
            else
            {
                const int y1 = 14;
                int searchWidth = Math.Min(300, Math.Max(220, width - 650));
                txtSearch.SetBounds(12, y1, searchWidth, 36);
                cboRoleFilter.SetBounds(txtSearch.Right + 12, y1, 120, 36);
                cboStatusFilter.SetBounds(cboRoleFilter.Right + 10, y1, 124, 36);
                btnClear.SetBounds(cboStatusFilter.Right + 8, y1, 76, 36);
                btnAdd.SetBounds(width - 176, y1, 164, 36);
            }

            btnAdd.Text = "＋   Add User Account";
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtSearch.Font = new Font("Segoe UI", 9F);
            cboRoleFilter.Font = new Font("Segoe UI", 9F);
            cboStatusFilter.Font = new Font("Segoe UI", 9F);
            if (width < 850)
            {
                CenterVertically(txtSearch, 8, 36);
                CenterVertically(btnAdd, 8, 36);
                CenterVertically(cboRoleFilter, 55, 36);
                CenterVertically(cboStatusFilter, 55, 36);
                CenterVertically(btnClear, 55, 36);
            }
            else
            {
                foreach (Control control in new Control[]
                {
                    txtSearch,
                    cboRoleFilter,
                    cboStatusFilter,
                    btnClear,
                    btnAdd
                }

                )
                    CenterVertically(control, 0, toolbarHeight);
            }

            btnEdit.Visible = false;
            btnResetPassword.Visible = false;
            btnDelete.Visible = false;
            int gridTop = toolbarTop + toolbarHeight + 12;
            int gridHeight = Math.Max(140, ClientSize.Height - gridTop - margin);
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            if (pnlDetails.Visible)
            {
                int detailWidth = Math.Min(380, Math.Max(360, width / 2));
                dgvUsers.SetBounds(margin, gridTop, Math.Max(420, width - detailWidth - 16), gridHeight);
                pnlDetails.SetBounds(dgvUsers.Right + 16, gridTop, detailWidth, gridHeight);
            }
            else
            {
                dgvUsers.SetBounds(margin, gridTop, width, gridHeight);
                pnlDetails.SetBounds(ClientSize.Width + 8, gridTop, 360, gridHeight);
            }

            pnlDetails.AutoScroll = true;
        }

        private static void CenterVertically(Control control, int rowTop, int rowHeight)
        {
            control.Top = rowTop + Math.Max(0, (rowHeight - control.Height) / 2);
        }

#endregion
        private void InitializeUserManagementAppearance()
        {
            BuildAdminMetrics();
            pnlDetails.Visible = false;
            Resize += (s, e) => LayoutAdminUserManagement();
            LayoutAdminUserManagement();
        }

        private static readonly Font RowActionFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        private readonly Label[] metricValues = new Label[4];
    }
}
