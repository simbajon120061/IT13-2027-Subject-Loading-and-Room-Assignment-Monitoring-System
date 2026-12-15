using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class SystemSettings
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
            this.lblCount = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlAcadTerm = new RoundedPanel();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.cmbCurrentTerm = new System.Windows.Forms.ComboBox();
            this.lblCurrentTerm = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.pnlFacultyLoadLimits = new RoundedPanel();
            this.lbl3 = new System.Windows.Forms.Label();
            this.cmbOverloadApproval = new System.Windows.Forms.ComboBox();
            this.lblOverloadApproval = new System.Windows.Forms.Label();
            this.cmbOverloadCap = new System.Windows.Forms.ComboBox();
            this.lblOverloadCap = new System.Windows.Forms.Label();
            this.cmbPartTimeMax = new System.Windows.Forms.ComboBox();
            this.lblPartTimeMax = new System.Windows.Forms.Label();
            this.cmbFullTimeMax = new System.Windows.Forms.ComboBox();
            this.lblFullTimeMax = new System.Windows.Forms.Label();
            this.lblFacultyLoadLimits = new System.Windows.Forms.Label();
            this.pnlSecurityBackup = new RoundedPanel();
            this.lblLastBackDateTime = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.cmbBackupSched = new System.Windows.Forms.ComboBox();
            this.lblBackupSched = new System.Windows.Forms.Label();
            this.cmbMinPasswordLength = new System.Windows.Forms.ComboBox();
            this.lblMinPasswordLength = new System.Windows.Forms.Label();
            this.cmbFailedLogins = new System.Windows.Forms.ComboBox();
            this.lblFailedLogins = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbSessionTimout = new System.Windows.Forms.ComboBox();
            this.btnBackupNow = new System.Windows.Forms.Button();
            this.lblSessionTimeout = new System.Windows.Forms.Label();
            this.pnlSchedRules = new RoundedPanel();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.cmbClassDays = new System.Windows.Forms.ComboBox();
            this.lblClassDays = new System.Windows.Forms.Label();
            this.dtpTimeEnd = new System.Windows.Forms.DateTimePicker();
            this.cmbSlotLength = new System.Windows.Forms.ComboBox();
            this.dtpTimeStart = new System.Windows.Forms.DateTimePicker();
            this.lblSlotLength = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lblDayEnds = new System.Windows.Forms.Label();
            this.lblSchedulingRules = new System.Windows.Forms.Label();
            this.lblDayStarts = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnResetToDefaults = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.label23 = new System.Windows.Forms.Label();
            this.pnlAcadTerm.SuspendLayout();
            this.pnlFacultyLoadLimits.SuspendLayout();
            this.pnlSecurityBackup.SuspendLayout();
            this.pnlSchedRules.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(1228, 35);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 16);
            this.lblCount.TabIndex = 9;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(29, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(243, 36);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "System Settings";
            // 
            // pnlAcadTerm
            // 
            this.pnlAcadTerm.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlAcadTerm.Controls.Add(this.dtpEndDate);
            this.pnlAcadTerm.Controls.Add(this.dtpStartDate);
            this.pnlAcadTerm.Controls.Add(this.lblEndDate);
            this.pnlAcadTerm.Controls.Add(this.cmbStatus);
            this.pnlAcadTerm.Controls.Add(this.lblStatus);
            this.pnlAcadTerm.Controls.Add(this.lblStartDate);
            this.pnlAcadTerm.Controls.Add(this.cmbCurrentTerm);
            this.pnlAcadTerm.Controls.Add(this.lblCurrentTerm);
            this.pnlAcadTerm.Controls.Add(this.lbl1);
            this.pnlAcadTerm.Controls.Add(this.lblPanelTitle);
            this.pnlAcadTerm.Location = new System.Drawing.Point(36, 71);
            this.pnlAcadTerm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlAcadTerm.Name = "pnlAcadTerm";
            this.pnlAcadTerm.Size = new System.Drawing.Size(626, 274);
            this.pnlAcadTerm.TabIndex = 13;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(317, 175);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(285, 28);
            this.dtpEndDate.TabIndex = 15;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Location = new System.Drawing.Point(18, 175);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(287, 28);
            this.dtpStartDate.TabIndex = 14;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(313, 151);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(88, 24);
            this.lblEndDate.TabIndex = 13;
            this.lblEndDate.Text = "End Date";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(317, 94);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(285, 30);
            this.cmbStatus.TabIndex = 12;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(313, 70);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 24);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Status";
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.Location = new System.Drawing.Point(13, 151);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(89, 24);
            this.lblStartDate.TabIndex = 9;
            this.lblStartDate.Text = "Start Date";
            // 
            // cmbCurrentTerm
            // 
            this.cmbCurrentTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCurrentTerm.FormattingEnabled = true;
            this.cmbCurrentTerm.Location = new System.Drawing.Point(17, 94);
            this.cmbCurrentTerm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbCurrentTerm.Name = "cmbCurrentTerm";
            this.cmbCurrentTerm.Size = new System.Drawing.Size(288, 30);
            this.cmbCurrentTerm.TabIndex = 8;
            // 
            // lblCurrentTerm
            // 
            this.lblCurrentTerm.AutoSize = true;
            this.lblCurrentTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentTerm.Location = new System.Drawing.Point(12, 70);
            this.lblCurrentTerm.Name = "lblCurrentTerm";
            this.lblCurrentTerm.Size = new System.Drawing.Size(122, 24);
            this.lblCurrentTerm.TabIndex = 5;
            this.lblCurrentTerm.Text = "Current Term";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(13, 33);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(201, 16);
            this.lbl1.TabIndex = 4;
            this.lbl1.Text = "Controls which term users work in";
            // 
            // lblPanelTitle
            // 
            this.lblPanelTitle.AutoSize = true;
            this.lblPanelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPanelTitle.Location = new System.Drawing.Point(12, 10);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(163, 25);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "Academic Term";
            // 
            // pnlFacultyLoadLimits
            // 
            this.pnlFacultyLoadLimits.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlFacultyLoadLimits.Controls.Add(this.lbl3);
            this.pnlFacultyLoadLimits.Controls.Add(this.cmbOverloadApproval);
            this.pnlFacultyLoadLimits.Controls.Add(this.lblOverloadApproval);
            this.pnlFacultyLoadLimits.Controls.Add(this.cmbOverloadCap);
            this.pnlFacultyLoadLimits.Controls.Add(this.lblOverloadCap);
            this.pnlFacultyLoadLimits.Controls.Add(this.cmbPartTimeMax);
            this.pnlFacultyLoadLimits.Controls.Add(this.lblPartTimeMax);
            this.pnlFacultyLoadLimits.Controls.Add(this.cmbFullTimeMax);
            this.pnlFacultyLoadLimits.Controls.Add(this.lblFullTimeMax);
            this.pnlFacultyLoadLimits.Controls.Add(this.lblFacultyLoadLimits);
            this.pnlFacultyLoadLimits.Location = new System.Drawing.Point(36, 357);
            this.pnlFacultyLoadLimits.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlFacultyLoadLimits.Name = "pnlFacultyLoadLimits";
            this.pnlFacultyLoadLimits.Size = new System.Drawing.Size(626, 279);
            this.pnlFacultyLoadLimits.TabIndex = 14;
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(14, 36);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(137, 16);
            this.lbl3.TabIndex = 32;
            this.lbl3.Text = "Default units per week";
            // 
            // cmbOverloadApproval
            // 
            this.cmbOverloadApproval.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOverloadApproval.FormattingEnabled = true;
            this.cmbOverloadApproval.Location = new System.Drawing.Point(319, 190);
            this.cmbOverloadApproval.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbOverloadApproval.Name = "cmbOverloadApproval";
            this.cmbOverloadApproval.Size = new System.Drawing.Size(285, 30);
            this.cmbOverloadApproval.TabIndex = 31;
            // 
            // lblOverloadApproval
            // 
            this.lblOverloadApproval.AutoSize = true;
            this.lblOverloadApproval.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverloadApproval.Location = new System.Drawing.Point(315, 166);
            this.lblOverloadApproval.Name = "lblOverloadApproval";
            this.lblOverloadApproval.Size = new System.Drawing.Size(167, 24);
            this.lblOverloadApproval.TabIndex = 30;
            this.lblOverloadApproval.Text = "Overload Approval";
            // 
            // cmbOverloadCap
            // 
            this.cmbOverloadCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOverloadCap.FormattingEnabled = true;
            this.cmbOverloadCap.Location = new System.Drawing.Point(19, 190);
            this.cmbOverloadCap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbOverloadCap.Name = "cmbOverloadCap";
            this.cmbOverloadCap.Size = new System.Drawing.Size(288, 30);
            this.cmbOverloadCap.TabIndex = 29;
            // 
            // lblOverloadCap
            // 
            this.lblOverloadCap.AutoSize = true;
            this.lblOverloadCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverloadCap.Location = new System.Drawing.Point(14, 166);
            this.lblOverloadCap.Name = "lblOverloadCap";
            this.lblOverloadCap.Size = new System.Drawing.Size(172, 24);
            this.lblOverloadCap.TabIndex = 28;
            this.lblOverloadCap.Text = "Overload Cap Units";
            // 
            // cmbPartTimeMax
            // 
            this.cmbPartTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPartTimeMax.FormattingEnabled = true;
            this.cmbPartTimeMax.Location = new System.Drawing.Point(318, 106);
            this.cmbPartTimeMax.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbPartTimeMax.Name = "cmbPartTimeMax";
            this.cmbPartTimeMax.Size = new System.Drawing.Size(285, 30);
            this.cmbPartTimeMax.TabIndex = 27;
            // 
            // lblPartTimeMax
            // 
            this.lblPartTimeMax.AutoSize = true;
            this.lblPartTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartTimeMax.Location = new System.Drawing.Point(314, 82);
            this.lblPartTimeMax.Name = "lblPartTimeMax";
            this.lblPartTimeMax.Size = new System.Drawing.Size(178, 24);
            this.lblPartTimeMax.TabIndex = 26;
            this.lblPartTimeMax.Text = "Part-Time Max Units";
            // 
            // cmbFullTimeMax
            // 
            this.cmbFullTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFullTimeMax.FormattingEnabled = true;
            this.cmbFullTimeMax.Location = new System.Drawing.Point(18, 106);
            this.cmbFullTimeMax.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbFullTimeMax.Name = "cmbFullTimeMax";
            this.cmbFullTimeMax.Size = new System.Drawing.Size(288, 30);
            this.cmbFullTimeMax.TabIndex = 25;
            // 
            // lblFullTimeMax
            // 
            this.lblFullTimeMax.AutoSize = true;
            this.lblFullTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullTimeMax.Location = new System.Drawing.Point(13, 82);
            this.lblFullTimeMax.Name = "lblFullTimeMax";
            this.lblFullTimeMax.Size = new System.Drawing.Size(177, 24);
            this.lblFullTimeMax.TabIndex = 24;
            this.lblFullTimeMax.Text = "Full-Time Max Units";
            // 
            // lblFacultyLoadLimits
            // 
            this.lblFacultyLoadLimits.AutoSize = true;
            this.lblFacultyLoadLimits.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultyLoadLimits.Location = new System.Drawing.Point(12, 13);
            this.lblFacultyLoadLimits.Name = "lblFacultyLoadLimits";
            this.lblFacultyLoadLimits.Size = new System.Drawing.Size(198, 25);
            this.lblFacultyLoadLimits.TabIndex = 6;
            this.lblFacultyLoadLimits.Text = "Faculty Load Limits";
            // 
            // pnlSecurityBackup
            // 
            this.pnlSecurityBackup.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlSecurityBackup.Controls.Add(this.lblLastBackDateTime);
            this.pnlSecurityBackup.Controls.Add(this.lbl4);
            this.pnlSecurityBackup.Controls.Add(this.cmbBackupSched);
            this.pnlSecurityBackup.Controls.Add(this.lblBackupSched);
            this.pnlSecurityBackup.Controls.Add(this.cmbMinPasswordLength);
            this.pnlSecurityBackup.Controls.Add(this.lblMinPasswordLength);
            this.pnlSecurityBackup.Controls.Add(this.cmbFailedLogins);
            this.pnlSecurityBackup.Controls.Add(this.lblFailedLogins);
            this.pnlSecurityBackup.Controls.Add(this.label4);
            this.pnlSecurityBackup.Controls.Add(this.cmbSessionTimout);
            this.pnlSecurityBackup.Controls.Add(this.btnBackupNow);
            this.pnlSecurityBackup.Controls.Add(this.lblSessionTimeout);
            this.pnlSecurityBackup.Location = new System.Drawing.Point(676, 357);
            this.pnlSecurityBackup.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSecurityBackup.Name = "pnlSecurityBackup";
            this.pnlSecurityBackup.Size = new System.Drawing.Size(626, 279);
            this.pnlSecurityBackup.TabIndex = 16;
            // 
            // lblLastBackDateTime
            // 
            this.lblLastBackDateTime.AutoSize = true;
            this.lblLastBackDateTime.Location = new System.Drawing.Point(13, 242);
            this.lblLastBackDateTime.Name = "lblLastBackDateTime";
            this.lblLastBackDateTime.Size = new System.Drawing.Size(132, 16);
            this.lblLastBackDateTime.TabIndex = 22;
            this.lblLastBackDateTime.Text = "Last Back: Date, time";
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Location = new System.Drawing.Point(13, 36);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(184, 16);
            this.lbl4.TabIndex = 23;
            this.lbl4.Text = "Sessions, password and data";
            // 
            // cmbBackupSched
            // 
            this.cmbBackupSched.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBackupSched.FormattingEnabled = true;
            this.cmbBackupSched.Location = new System.Drawing.Point(317, 190);
            this.cmbBackupSched.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbBackupSched.Name = "cmbBackupSched";
            this.cmbBackupSched.Size = new System.Drawing.Size(285, 30);
            this.cmbBackupSched.TabIndex = 23;
            // 
            // lblBackupSched
            // 
            this.lblBackupSched.AutoSize = true;
            this.lblBackupSched.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBackupSched.Location = new System.Drawing.Point(313, 166);
            this.lblBackupSched.Name = "lblBackupSched";
            this.lblBackupSched.Size = new System.Drawing.Size(159, 24);
            this.lblBackupSched.TabIndex = 22;
            this.lblBackupSched.Text = "Backup Schedule";
            // 
            // cmbMinPasswordLength
            // 
            this.cmbMinPasswordLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMinPasswordLength.FormattingEnabled = true;
            this.cmbMinPasswordLength.Location = new System.Drawing.Point(17, 190);
            this.cmbMinPasswordLength.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbMinPasswordLength.Name = "cmbMinPasswordLength";
            this.cmbMinPasswordLength.Size = new System.Drawing.Size(288, 30);
            this.cmbMinPasswordLength.TabIndex = 21;
            // 
            // lblMinPasswordLength
            // 
            this.lblMinPasswordLength.AutoSize = true;
            this.lblMinPasswordLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinPasswordLength.Location = new System.Drawing.Point(12, 166);
            this.lblMinPasswordLength.Name = "lblMinPasswordLength";
            this.lblMinPasswordLength.Size = new System.Drawing.Size(238, 24);
            this.lblMinPasswordLength.TabIndex = 20;
            this.lblMinPasswordLength.Text = "Minimum Password Length";
            // 
            // cmbFailedLogins
            // 
            this.cmbFailedLogins.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFailedLogins.FormattingEnabled = true;
            this.cmbFailedLogins.Location = new System.Drawing.Point(316, 106);
            this.cmbFailedLogins.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbFailedLogins.Name = "cmbFailedLogins";
            this.cmbFailedLogins.Size = new System.Drawing.Size(285, 30);
            this.cmbFailedLogins.TabIndex = 19;
            // 
            // lblFailedLogins
            // 
            this.lblFailedLogins.AutoSize = true;
            this.lblFailedLogins.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFailedLogins.Location = new System.Drawing.Point(312, 82);
            this.lblFailedLogins.Name = "lblFailedLogins";
            this.lblFailedLogins.Size = new System.Drawing.Size(228, 24);
            this.lblFailedLogins.TabIndex = 18;
            this.lblFailedLogins.Text = "Failed Logins Before Lock";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(163, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Academic Term";
            // 
            // cmbSessionTimout
            // 
            this.cmbSessionTimout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSessionTimout.FormattingEnabled = true;
            this.cmbSessionTimout.Location = new System.Drawing.Point(16, 106);
            this.cmbSessionTimout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSessionTimout.Name = "cmbSessionTimout";
            this.cmbSessionTimout.Size = new System.Drawing.Size(288, 30);
            this.cmbSessionTimout.TabIndex = 17;
            // 
            // btnBackupNow
            // 
            this.btnBackupNow.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackupNow.Location = new System.Drawing.Point(436, 233);
            this.btnBackupNow.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBackupNow.Name = "btnBackupNow";
            this.btnBackupNow.Size = new System.Drawing.Size(168, 31);
            this.btnBackupNow.TabIndex = 4;
            this.btnBackupNow.Text = "Back Up Now";
            this.btnBackupNow.UseVisualStyleBackColor = true;
            // 
            // lblSessionTimeout
            // 
            this.lblSessionTimeout.AutoSize = true;
            this.lblSessionTimeout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessionTimeout.Location = new System.Drawing.Point(12, 82);
            this.lblSessionTimeout.Name = "lblSessionTimeout";
            this.lblSessionTimeout.Size = new System.Drawing.Size(151, 24);
            this.lblSessionTimeout.TabIndex = 16;
            this.lblSessionTimeout.Text = "Session Timeout";
            // 
            // pnlSchedRules
            // 
            this.pnlSchedRules.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlSchedRules.Controls.Add(this.checkBox3);
            this.pnlSchedRules.Controls.Add(this.checkBox2);
            this.pnlSchedRules.Controls.Add(this.cmbClassDays);
            this.pnlSchedRules.Controls.Add(this.lblClassDays);
            this.pnlSchedRules.Controls.Add(this.dtpTimeEnd);
            this.pnlSchedRules.Controls.Add(this.cmbSlotLength);
            this.pnlSchedRules.Controls.Add(this.dtpTimeStart);
            this.pnlSchedRules.Controls.Add(this.lblSlotLength);
            this.pnlSchedRules.Controls.Add(this.lbl2);
            this.pnlSchedRules.Controls.Add(this.lblDayEnds);
            this.pnlSchedRules.Controls.Add(this.lblSchedulingRules);
            this.pnlSchedRules.Controls.Add(this.lblDayStarts);
            this.pnlSchedRules.Controls.Add(this.checkBox1);
            this.pnlSchedRules.Location = new System.Drawing.Point(676, 71);
            this.pnlSchedRules.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSchedRules.Name = "pnlSchedRules";
            this.pnlSchedRules.Size = new System.Drawing.Size(626, 274);
            this.pnlSchedRules.TabIndex = 15;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(436, 221);
            this.checkBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(155, 20);
            this.checkBox3.TabIndex = 21;
            this.checkBox3.Text = "Block faculty conflicts";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(216, 221);
            this.checkBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(160, 20);
            this.checkBox2.TabIndex = 20;
            this.checkBox2.Text = "Block section conflicts";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // cmbClassDays
            // 
            this.cmbClassDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbClassDays.FormattingEnabled = true;
            this.cmbClassDays.Location = new System.Drawing.Point(316, 174);
            this.cmbClassDays.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbClassDays.Name = "cmbClassDays";
            this.cmbClassDays.Size = new System.Drawing.Size(285, 30);
            this.cmbClassDays.TabIndex = 19;
            // 
            // lblClassDays
            // 
            this.lblClassDays.AutoSize = true;
            this.lblClassDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassDays.Location = new System.Drawing.Point(312, 150);
            this.lblClassDays.Name = "lblClassDays";
            this.lblClassDays.Size = new System.Drawing.Size(101, 24);
            this.lblClassDays.TabIndex = 18;
            this.lblClassDays.Text = "Class Days";
            // 
            // dtpTimeEnd
            // 
            this.dtpTimeEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeEnd.Location = new System.Drawing.Point(316, 95);
            this.dtpTimeEnd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpTimeEnd.Name = "dtpTimeEnd";
            this.dtpTimeEnd.Size = new System.Drawing.Size(285, 28);
            this.dtpTimeEnd.TabIndex = 19;
            // 
            // cmbSlotLength
            // 
            this.cmbSlotLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSlotLength.FormattingEnabled = true;
            this.cmbSlotLength.Location = new System.Drawing.Point(16, 174);
            this.cmbSlotLength.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbSlotLength.Name = "cmbSlotLength";
            this.cmbSlotLength.Size = new System.Drawing.Size(288, 30);
            this.cmbSlotLength.TabIndex = 17;
            // 
            // dtpTimeStart
            // 
            this.dtpTimeStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeStart.Location = new System.Drawing.Point(16, 95);
            this.dtpTimeStart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtpTimeStart.Name = "dtpTimeStart";
            this.dtpTimeStart.Size = new System.Drawing.Size(287, 28);
            this.dtpTimeStart.TabIndex = 18;
            this.dtpTimeStart.Value = new System.DateTime(2026, 12, 8, 20, 46, 30, 0);
            // 
            // lblSlotLength
            // 
            this.lblSlotLength.AutoSize = true;
            this.lblSlotLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotLength.Location = new System.Drawing.Point(12, 150);
            this.lblSlotLength.Name = "lblSlotLength";
            this.lblSlotLength.Size = new System.Drawing.Size(104, 24);
            this.lblSlotLength.TabIndex = 16;
            this.lblSlotLength.Text = "Slot Length";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(12, 33);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(201, 16);
            this.lbl2.TabIndex = 16;
            this.lbl2.Text = "Apply when a class is scheduled";
            // 
            // lblDayEnds
            // 
            this.lblDayEnds.AutoSize = true;
            this.lblDayEnds.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDayEnds.Location = new System.Drawing.Point(311, 71);
            this.lblDayEnds.Name = "lblDayEnds";
            this.lblDayEnds.Size = new System.Drawing.Size(91, 24);
            this.lblDayEnds.TabIndex = 17;
            this.lblDayEnds.Text = "Day Ends";
            // 
            // lblSchedulingRules
            // 
            this.lblSchedulingRules.AutoSize = true;
            this.lblSchedulingRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSchedulingRules.Location = new System.Drawing.Point(12, 10);
            this.lblSchedulingRules.Name = "lblSchedulingRules";
            this.lblSchedulingRules.Size = new System.Drawing.Size(180, 25);
            this.lblSchedulingRules.TabIndex = 5;
            this.lblSchedulingRules.Text = "Scheduling Rules";
            // 
            // lblDayStarts
            // 
            this.lblDayStarts.AutoSize = true;
            this.lblDayStarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDayStarts.Location = new System.Drawing.Point(12, 71);
            this.lblDayStarts.Name = "lblDayStarts";
            this.lblDayStarts.Size = new System.Drawing.Size(92, 24);
            this.lblDayStarts.TabIndex = 16;
            this.lblDayStarts.Text = "Day Starts";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(16, 221);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(148, 20);
            this.checkBox1.TabIndex = 3;
            this.checkBox1.Text = "Block room conflicts";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnResetToDefaults
            // 
            this.btnResetToDefaults.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetToDefaults.Location = new System.Drawing.Point(893, 692);
            this.btnResetToDefaults.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnResetToDefaults.Name = "btnResetToDefaults";
            this.btnResetToDefaults.Size = new System.Drawing.Size(203, 33);
            this.btnResetToDefaults.TabIndex = 5;
            this.btnResetToDefaults.Text = "Reset to Defaults";
            this.btnResetToDefaults.UseVisualStyleBackColor = true;
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSaveChanges.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveChanges.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSaveChanges.Location = new System.Drawing.Point(1109, 692);
            this.btnSaveChanges.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(193, 33);
            this.btnSaveChanges.TabIndex = 6;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = false;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(32, 702);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(237, 16);
            this.label23.TabIndex = 24;
            this.label23.Text = "Changes apply to all users after saving";
            // 
            // SystemSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label23);
            this.Controls.Add(this.btnResetToDefaults);
            this.Controls.Add(this.btnSaveChanges);
            this.Controls.Add(this.pnlSecurityBackup);
            this.Controls.Add(this.pnlSchedRules);
            this.Controls.Add(this.pnlFacultyLoadLimits);
            this.Controls.Add(this.pnlAcadTerm);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "SystemSettings";
            this.Size = new System.Drawing.Size(1364, 773);
            this.pnlAcadTerm.ResumeLayout(false);
            this.pnlAcadTerm.PerformLayout();
            this.pnlFacultyLoadLimits.ResumeLayout(false);
            this.pnlFacultyLoadLimits.PerformLayout();
            this.pnlSecurityBackup.ResumeLayout(false);
            this.pnlSecurityBackup.PerformLayout();
            this.pnlSchedRules.ResumeLayout(false);
            this.pnlSchedRules.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

#endregion
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTitle;
        private RoundedPanel pnlAcadTerm;
        private RoundedPanel pnlFacultyLoadLimits;
        private RoundedPanel pnlSecurityBackup;
        private RoundedPanel pnlSchedRules;
        private System.Windows.Forms.Label lblPanelTitle;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button btnBackupNow;
        private System.Windows.Forms.Button btnResetToDefaults;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.ComboBox cmbCurrentTerm;
        private System.Windows.Forms.Label lblCurrentTerm;
        private System.Windows.Forms.Label lblFacultyLoadLimits;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblSchedulingRules;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.ComboBox cmbClassDays;
        private System.Windows.Forms.Label lblClassDays;
        private System.Windows.Forms.DateTimePicker dtpTimeEnd;
        private System.Windows.Forms.ComboBox cmbSlotLength;
        private System.Windows.Forms.DateTimePicker dtpTimeStart;
        private System.Windows.Forms.Label lblSlotLength;
        private System.Windows.Forms.Label lblDayEnds;
        private System.Windows.Forms.Label lblDayStarts;
        private System.Windows.Forms.ComboBox cmbOverloadApproval;
        private System.Windows.Forms.Label lblOverloadApproval;
        private System.Windows.Forms.ComboBox cmbOverloadCap;
        private System.Windows.Forms.Label lblOverloadCap;
        private System.Windows.Forms.ComboBox cmbPartTimeMax;
        private System.Windows.Forms.Label lblPartTimeMax;
        private System.Windows.Forms.ComboBox cmbFullTimeMax;
        private System.Windows.Forms.Label lblFullTimeMax;
        private System.Windows.Forms.Label lblLastBackDateTime;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lblBackupSched;
        private System.Windows.Forms.ComboBox cmbMinPasswordLength;
        private System.Windows.Forms.Label lblMinPasswordLength;
        private System.Windows.Forms.ComboBox cmbFailedLogins;
        private System.Windows.Forms.Label lblFailedLogins;
        private System.Windows.Forms.ComboBox cmbSessionTimout;
        private System.Windows.Forms.Label lblSessionTimeout;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.ComboBox cmbBackupSched;
#region Presentation and responsive layout
        private void LayoutSettings()
        {
            const int margin = 0;
            const int gap = 16;
            const int top = 0;
            int width = Math.Max(ClientSize.Width, 900);
            int panelWidth = Math.Max(360, (width - gap) / 2);
            int rightColumn = margin + panelWidth + gap;
            lblTitle.Visible = false;
            LayoutPolicyCard(panelWidth);
            LayoutScheduleCard(panelWidth);
            LayoutTermCard(panelWidth);
            LayoutSecurityCard(panelWidth);
            // Lead with the two reference panels; keep term and backup settings below them.
            int row1 = Math.Max(FitHeight(pnlFacultyLoadLimits), FitHeight(pnlSchedRules));
            int row2 = Math.Max(FitHeight(pnlAcadTerm), FitHeight(pnlSecurityBackup));
            pnlFacultyLoadLimits.SetBounds(margin, top, panelWidth, row1);
            pnlSchedRules.SetBounds(rightColumn, top, panelWidth, row1);
            int row2Top = top + row1 + gap;
            pnlAcadTerm.SetBounds(margin, row2Top, panelWidth, row2);
            pnlSecurityBackup.SetBounds(rightColumn, row2Top, panelWidth, row2);
            // Note on the left, buttons on the right, both under the cards
            int buttonsTop = row2Top + row2 + gap;
            if (lblNote != null)
                lblNote.Location = new Point(margin, buttonsTop + (btnSaveChanges.Height - lblNote.Height) / 2);
            AutoScrollMinSize = new Size(width, buttonsTop + btnSaveChanges.Height + margin);
        }

        private void LayoutPolicyCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            lblFacultyLoadLimits.Location = new Point(20, 16);
            lbl3.Location = new Point(20, 43);
            lblFullTimeMax.SetBounds(20, 80, col, 20);
            cmbFullTimeMax.SetBounds(20, 102, col, 38);
            lblPartTimeMax.SetBounds(right, 80, col, 20);
            cmbPartTimeMax.SetBounds(right, 102, col, 38);
            lblOverloadCap.SetBounds(20, 158, col, 20);
            cmbOverloadCap.SetBounds(20, 180, col, 38);
            lblOverloadApproval.SetBounds(right, 158, col, 20);
            cmbOverloadApproval.SetBounds(right, 180, col, 38);
        }

        private void LayoutScheduleCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            lblSchedulingRules.Location = new Point(20, 16);
            lbl2.Location = new Point(20, 43);
            lblDayStarts.SetBounds(20, 80, col, 20);
            dtpTimeStart.SetBounds(20, 102, col, 38);
            lblDayEnds.SetBounds(right, 80, col, 20);
            dtpTimeEnd.SetBounds(right, 102, col, 38);
            lblSlotLength.SetBounds(20, 158, col, 20);
            cmbSlotLength.SetBounds(20, 180, col, 38);
            lblClassDays.SetBounds(right, 158, col, 20);
            cmbClassDays.SetBounds(right, 180, col, 38);
            if (inner >= 450)
            {
                int toggleWidth = inner / 3;
                checkBox1.SetBounds(20, 238, toggleWidth, 28);
                checkBox2.SetBounds(20 + toggleWidth, 238, toggleWidth, 28);
                checkBox3.SetBounds(20 + toggleWidth * 2, 238, inner - toggleWidth * 2, 28);
            }
            else
            {
                checkBox1.SetBounds(20, 230, inner / 2, 28);
                checkBox2.SetBounds(20 + inner / 2, 230, inner / 2, 28);
                checkBox3.SetBounds(20, 260, inner, 28);
            }

            btnResetToDefaults.SetBounds(Math.Max(20, panelWidth - 20 - 138 - 8 - 138), 300, 138, 34);
            btnSaveChanges.SetBounds(panelWidth - 20 - 138, 300, 138, 34);
        }

        private void LayoutTermCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            lblPanelTitle.Location = new Point(20, 16);
            lbl1.Location = new Point(20, 43);
            lblCurrentTerm.SetBounds(20, 80, col, 20);
            cmbCurrentTerm.SetBounds(20, 102, col, 38);
            lblStatus.SetBounds(right, 80, col, 20);
            cmbStatus.SetBounds(right, 102, col, 38);
            lblStartDate.SetBounds(20, 158, col, 20);
            dtpStartDate.SetBounds(20, 180, col, 34);
            lblEndDate.SetBounds(right, 158, col, 20);
            dtpEndDate.SetBounds(right, 180, col, 34);
        }

        private void LayoutSecurityCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            label4.Location = new Point(20, 16);
            lbl4.Location = new Point(20, 43);
            lblSessionTimeout.SetBounds(20, 80, col, 20);
            cmbSessionTimout.SetBounds(20, 102, col, 38);
            lblFailedLogins.SetBounds(right, 80, col, 20);
            cmbFailedLogins.SetBounds(right, 102, col, 38);
            lblMinPasswordLength.SetBounds(20, 158, col, 20);
            cmbMinPasswordLength.SetBounds(20, 180, col, 38);
            lblBackupSched.SetBounds(right, 158, col, 20);
            cmbBackupSched.SetBounds(right, 180, col, 38);
            lblLastBackDateTime.Location = new Point(20, 238);
            btnBackupNow.SetBounds(Math.Max(20, panelWidth - 20 - 168), 228, 168, 36);
        }

#endregion
        private void InitializeSettingsAppearance()
        {
            AutoScroll = true;
            foreach (Panel card in new[]
            {
                pnlFacultyLoadLimits,
                pnlSchedRules,
                pnlAcadTerm,
                pnlSecurityBackup
            }

            )
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.None;
                RoundedPanel roundedCard = card as RoundedPanel;
                if (roundedCard != null)
                {
                    roundedCard.BorderColor = AdminPageStyle.Line;
                    roundedCard.CornerRadius = 9;
                }

                card.Padding = new Padding(12);
            }

            lblFacultyLoadLimits.Text = "Teaching Load Policies";
            lbl3.Text = "Set institutional unit limits and overload authorization thresholds.";
            lblSchedulingRules.Text = "Schedule & Conflict Settings";
            lbl2.Text = "Configure campus operating hours and automatic conflict detection rules.";
            lblFullTimeMax.Text = "Max Regular Units (Full-Time)";
            lblPartTimeMax.Text = "Max Regular Units (Part-Time)";
            lblOverloadCap.Text = "Max Overload Units Allowed";
            foreach (Label heading in new[]
            {
                lblFacultyLoadLimits,
                lblSchedulingRules
            }

            )
            {
                heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                heading.ForeColor = Color.FromArgb(28, 36, 35);
            }

            foreach (Label subtitle in new[]
            {
                lbl3,
                lbl2
            }

            )
            {
                subtitle.Font = new Font("Segoe UI", 8.5F);
                subtitle.ForeColor = Color.FromArgb(77, 91, 89);
            }

            foreach (Control card in new Control[]
            {
                pnlFacultyLoadLimits,
                pnlSchedRules,
                pnlAcadTerm,
                pnlSecurityBackup
            }

            )
            {
                foreach (Control child in card.Controls)
                {
                    Label label = child as Label;
                    if (label != null && label != lblFacultyLoadLimits && label != lblSchedulingRules && label != lbl3 && label != lbl2 && label != lblPanelTitle)
                    {
                        label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                        label.ForeColor = Color.FromArgb(34, 42, 41);
                    }

                    ComboBox combo = child as ComboBox;
                    if (combo != null)
                    {
                        combo.Font = new Font("Segoe UI", 9F);
                        combo.BackColor = AdminPageStyle.Canvas;
                        combo.FlatStyle = FlatStyle.Flat;
                    }
                }
            }

            lblPanelTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPanelTitle.ForeColor = Color.FromArgb(28, 36, 35);
            label4.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(28, 36, 35);
            foreach (Label subtitle in new[]
            {
                lbl1,
                lbl4
            }

            )
            {
                subtitle.Font = new Font("Segoe UI", 8.5F);
                subtitle.ForeColor = Color.FromArgb(77, 91, 89);
            }

            foreach (DateTimePicker picker in new[]
            {
                dtpStartDate,
                dtpEndDate
            }

            )
                picker.Font = new Font("Segoe UI", 9F);
            foreach (CheckBox check in new[]
            {
                checkBox1,
                checkBox2,
                checkBox3
            }

            )
            {
                check.Font = new Font("Segoe UI", 8.5F);
                check.ForeColor = Color.FromArgb(34, 42, 41);
            }

            dtpTimeStart.Font = new Font("Segoe UI", 9F);
            dtpTimeEnd.Font = new Font("Segoe UI", 9F);
            lblNote = FindLabel(this, l => l.Text.StartsWith("Changes apply"));
            if (lblNote != null)
            {
                lblNote.Parent.Controls.Remove(lblNote);
                Controls.Add(lblNote);
                lblNote.AutoSize = true;
                lblNote.BackColor = Color.Transparent;
                lblNote.ForeColor = Color.FromArgb(107, 114, 128);
                lblNote.Font = new Font("Segoe UI", 9F);
            }

            // The bottom-right card had the same title as the first card
            Label dupTitle = FindLabel(pnlSecurityBackup, l => l.Text == "Academic Term");
            if (dupTitle != null)
                dupTitle.Text = "Security & Data";
            foreach (Button b in new[]
            {
                btnResetToDefaults,
                btnSaveChanges,
                btnBackupNow
            }

            )
            {
                b.AutoSize = false;
                b.UseVisualStyleBackColor = false;
                b.Size = new Size(120, 34);
                b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            btnBackupNow.BackColor = AdminPageStyle.Teal;
            btnBackupNow.ForeColor = Color.White;
            btnBackupNow.FlatStyle = FlatStyle.Flat;
            btnBackupNow.FlatAppearance.BorderSize = 0;
            lblLastBackDateTime.Font = new Font("Segoe UI", 8.5F);
            lblLastBackDateTime.ForeColor = Color.FromArgb(77, 91, 89);
            btnResetToDefaults.Text = "Restore Defaults";
            btnSaveChanges.Text = "Save Configuration";
            btnResetToDefaults.BackColor = Color.White;
            btnResetToDefaults.ForeColor = Color.FromArgb(28, 36, 35);
            btnResetToDefaults.FlatStyle = FlatStyle.Flat;
            btnResetToDefaults.FlatAppearance.BorderColor = AdminPageStyle.Line;
            btnResetToDefaults.FlatAppearance.BorderSize = 1;
            btnSaveChanges.BackColor = AdminPageStyle.Teal;
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            Controls.Remove(btnResetToDefaults);
            Controls.Remove(btnSaveChanges);
            pnlSchedRules.Controls.Add(btnResetToDefaults);
            pnlSchedRules.Controls.Add(btnSaveChanges);
            Resize += SystemSettings_Resize;
            LayoutSettings();
        }

        private Label lblNote;
    }
}
