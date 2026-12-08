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
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.pnlAcadTerm = new System.Windows.Forms.Panel();
            this.pnlFacultyLoadLimits = new System.Windows.Forms.Panel();
            this.pnlSecurityBackup = new System.Windows.Forms.Panel();
            this.pnlSchedRules = new System.Windows.Forms.Panel();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnBackupNow = new System.Windows.Forms.Button();
            this.btnResetToDefaults = new System.Windows.Forms.Button();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lblSchedulingRules = new System.Windows.Forms.Label();
            this.lblFacultyLoadLimits = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCurrentTerm = new System.Windows.Forms.Label();
            this.cmbCurrentTerm = new System.Windows.Forms.ComboBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lbl2 = new System.Windows.Forms.Label();
            this.dtpTimeEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpTimeStart = new System.Windows.Forms.DateTimePicker();
            this.lblDayEnds = new System.Windows.Forms.Label();
            this.lblDayStarts = new System.Windows.Forms.Label();
            this.cmbClassDays = new System.Windows.Forms.ComboBox();
            this.lblClassDays = new System.Windows.Forms.Label();
            this.cmbSlotLength = new System.Windows.Forms.ComboBox();
            this.lblSlotLength = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.cmbFailedLogins = new System.Windows.Forms.ComboBox();
            this.lblFailedLogins = new System.Windows.Forms.Label();
            this.cmbSessionTimout = new System.Windows.Forms.ComboBox();
            this.lblSessionTimeout = new System.Windows.Forms.Label();
            this.lblBackupSched = new System.Windows.Forms.Label();
            this.cmbMinPasswordLength = new System.Windows.Forms.ComboBox();
            this.lblMinPasswordLength = new System.Windows.Forms.Label();
            this.lblLastBackDateTime = new System.Windows.Forms.Label();
            this.lbl4 = new System.Windows.Forms.Label();
            this.cmbOverloadApproval = new System.Windows.Forms.ComboBox();
            this.lblOverloadApproval = new System.Windows.Forms.Label();
            this.cmbOverloadCap = new System.Windows.Forms.ComboBox();
            this.lblOverloadCap = new System.Windows.Forms.Label();
            this.cmbPartTimeMax = new System.Windows.Forms.ComboBox();
            this.lblPartTimeMax = new System.Windows.Forms.Label();
            this.cmbFullTimeMax = new System.Windows.Forms.ComboBox();
            this.lblFullTimeMax = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.cmbBackupSched = new System.Windows.Forms.ComboBox();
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
            this.lblCount.Location = new System.Drawing.Point(1382, 44);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 20);
            this.lblCount.TabIndex = 9;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(33, 24);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(292, 40);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "System Settings";
            // 
            // pnlAcadTerm
            // 
            this.pnlAcadTerm.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlAcadTerm.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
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
            this.pnlAcadTerm.Location = new System.Drawing.Point(40, 89);
            this.pnlAcadTerm.Name = "pnlAcadTerm";
            this.pnlAcadTerm.Size = new System.Drawing.Size(704, 341);
            this.pnlAcadTerm.TabIndex = 13;
            // 
            // pnlFacultyLoadLimits
            // 
            this.pnlFacultyLoadLimits.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlFacultyLoadLimits.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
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
            this.pnlFacultyLoadLimits.Location = new System.Drawing.Point(40, 446);
            this.pnlFacultyLoadLimits.Name = "pnlFacultyLoadLimits";
            this.pnlFacultyLoadLimits.Size = new System.Drawing.Size(704, 348);
            this.pnlFacultyLoadLimits.TabIndex = 14;
            // 
            // pnlSecurityBackup
            // 
            this.pnlSecurityBackup.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlSecurityBackup.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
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
            this.pnlSecurityBackup.Location = new System.Drawing.Point(761, 446);
            this.pnlSecurityBackup.Name = "pnlSecurityBackup";
            this.pnlSecurityBackup.Size = new System.Drawing.Size(704, 348);
            this.pnlSecurityBackup.TabIndex = 16;
            // 
            // pnlSchedRules
            // 
            this.pnlSchedRules.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlSchedRules.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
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
            this.pnlSchedRules.Location = new System.Drawing.Point(761, 89);
            this.pnlSchedRules.Name = "pnlSchedRules";
            this.pnlSchedRules.Size = new System.Drawing.Size(704, 341);
            this.pnlSchedRules.TabIndex = 15;
            // 
            // lblPanelTitle
            // 
            this.lblPanelTitle.AutoSize = true;
            this.lblPanelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPanelTitle.Location = new System.Drawing.Point(14, 12);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(196, 29);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "Academic Term";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(18, 276);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(176, 24);
            this.checkBox1.TabIndex = 3;
            this.checkBox1.Text = "Block room conflicts";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnBackupNow
            // 
            this.btnBackupNow.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackupNow.Location = new System.Drawing.Point(490, 291);
            this.btnBackupNow.Name = "btnBackupNow";
            this.btnBackupNow.Size = new System.Drawing.Size(189, 39);
            this.btnBackupNow.TabIndex = 4;
            this.btnBackupNow.Text = "Back Up Now";
            this.btnBackupNow.UseVisualStyleBackColor = true;
            // 
            // btnResetToDefaults
            // 
            this.btnResetToDefaults.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetToDefaults.Location = new System.Drawing.Point(1005, 865);
            this.btnResetToDefaults.Name = "btnResetToDefaults";
            this.btnResetToDefaults.Size = new System.Drawing.Size(228, 41);
            this.btnResetToDefaults.TabIndex = 5;
            this.btnResetToDefaults.Text = "Reset to Defaults";
            this.btnResetToDefaults.UseVisualStyleBackColor = true;
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSaveChanges.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveChanges.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSaveChanges.Location = new System.Drawing.Point(1248, 865);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(217, 41);
            this.btnSaveChanges.TabIndex = 6;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.UseVisualStyleBackColor = false;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(15, 41);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(244, 20);
            this.lbl1.TabIndex = 4;
            this.lbl1.Text = "Controls which term users work in";
            // 
            // lblSchedulingRules
            // 
            this.lblSchedulingRules.AutoSize = true;
            this.lblSchedulingRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSchedulingRules.Location = new System.Drawing.Point(13, 12);
            this.lblSchedulingRules.Name = "lblSchedulingRules";
            this.lblSchedulingRules.Size = new System.Drawing.Size(218, 29);
            this.lblSchedulingRules.TabIndex = 5;
            this.lblSchedulingRules.Text = "Scheduling Rules";
            // 
            // lblFacultyLoadLimits
            // 
            this.lblFacultyLoadLimits.AutoSize = true;
            this.lblFacultyLoadLimits.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultyLoadLimits.Location = new System.Drawing.Point(14, 16);
            this.lblFacultyLoadLimits.Name = "lblFacultyLoadLimits";
            this.lblFacultyLoadLimits.Size = new System.Drawing.Size(237, 29);
            this.lblFacultyLoadLimits.TabIndex = 6;
            this.lblFacultyLoadLimits.Text = "Faculty Load Limits";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(196, 29);
            this.label4.TabIndex = 7;
            this.label4.Text = "Academic Term";
            // 
            // lblCurrentTerm
            // 
            this.lblCurrentTerm.AutoSize = true;
            this.lblCurrentTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentTerm.Location = new System.Drawing.Point(14, 88);
            this.lblCurrentTerm.Name = "lblCurrentTerm";
            this.lblCurrentTerm.Size = new System.Drawing.Size(140, 26);
            this.lblCurrentTerm.TabIndex = 5;
            this.lblCurrentTerm.Text = "Current Term";
            // 
            // cmbCurrentTerm
            // 
            this.cmbCurrentTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCurrentTerm.FormattingEnabled = true;
            this.cmbCurrentTerm.Location = new System.Drawing.Point(19, 117);
            this.cmbCurrentTerm.Name = "cmbCurrentTerm";
            this.cmbCurrentTerm.Size = new System.Drawing.Size(323, 34);
            this.cmbCurrentTerm.TabIndex = 8;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.Location = new System.Drawing.Point(15, 189);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(110, 26);
            this.lblStartDate.TabIndex = 9;
            this.lblStartDate.Text = "Start Date";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(352, 189);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(103, 26);
            this.lblEndDate.TabIndex = 13;
            this.lblEndDate.Text = "End Date";
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(357, 117);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(320, 34);
            this.cmbStatus.TabIndex = 12;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(352, 88);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(74, 26);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Status";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Location = new System.Drawing.Point(20, 219);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(322, 32);
            this.dtpStartDate.TabIndex = 14;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(357, 219);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(320, 32);
            this.dtpEndDate.TabIndex = 15;
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(14, 41);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(235, 20);
            this.lbl2.TabIndex = 16;
            this.lbl2.Text = "Apply when a class is scheduled";
            // 
            // dtpTimeEnd
            // 
            this.dtpTimeEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeEnd.Location = new System.Drawing.Point(355, 119);
            this.dtpTimeEnd.Name = "dtpTimeEnd";
            this.dtpTimeEnd.Size = new System.Drawing.Size(320, 32);
            this.dtpTimeEnd.TabIndex = 19;
            // 
            // dtpTimeStart
            // 
            this.dtpTimeStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTimeStart.Location = new System.Drawing.Point(18, 119);
            this.dtpTimeStart.Name = "dtpTimeStart";
            this.dtpTimeStart.Size = new System.Drawing.Size(322, 32);
            this.dtpTimeStart.TabIndex = 18;
            this.dtpTimeStart.Value = new System.DateTime(2026, 12, 8, 20, 46, 30, 0);
            // 
            // lblDayEnds
            // 
            this.lblDayEnds.AutoSize = true;
            this.lblDayEnds.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDayEnds.Location = new System.Drawing.Point(350, 89);
            this.lblDayEnds.Name = "lblDayEnds";
            this.lblDayEnds.Size = new System.Drawing.Size(107, 26);
            this.lblDayEnds.TabIndex = 17;
            this.lblDayEnds.Text = "Day Ends";
            // 
            // lblDayStarts
            // 
            this.lblDayStarts.AutoSize = true;
            this.lblDayStarts.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDayStarts.Location = new System.Drawing.Point(13, 89);
            this.lblDayStarts.Name = "lblDayStarts";
            this.lblDayStarts.Size = new System.Drawing.Size(114, 26);
            this.lblDayStarts.TabIndex = 16;
            this.lblDayStarts.Text = "Day Starts";
            // 
            // cmbClassDays
            // 
            this.cmbClassDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbClassDays.FormattingEnabled = true;
            this.cmbClassDays.Location = new System.Drawing.Point(356, 217);
            this.cmbClassDays.Name = "cmbClassDays";
            this.cmbClassDays.Size = new System.Drawing.Size(320, 34);
            this.cmbClassDays.TabIndex = 19;
            // 
            // lblClassDays
            // 
            this.lblClassDays.AutoSize = true;
            this.lblClassDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassDays.Location = new System.Drawing.Point(351, 188);
            this.lblClassDays.Name = "lblClassDays";
            this.lblClassDays.Size = new System.Drawing.Size(123, 26);
            this.lblClassDays.TabIndex = 18;
            this.lblClassDays.Text = "Class Days";
            // 
            // cmbSlotLength
            // 
            this.cmbSlotLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSlotLength.FormattingEnabled = true;
            this.cmbSlotLength.Location = new System.Drawing.Point(18, 217);
            this.cmbSlotLength.Name = "cmbSlotLength";
            this.cmbSlotLength.Size = new System.Drawing.Size(323, 34);
            this.cmbSlotLength.TabIndex = 17;
            // 
            // lblSlotLength
            // 
            this.lblSlotLength.AutoSize = true;
            this.lblSlotLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlotLength.Location = new System.Drawing.Point(13, 188);
            this.lblSlotLength.Name = "lblSlotLength";
            this.lblSlotLength.Size = new System.Drawing.Size(122, 26);
            this.lblSlotLength.TabIndex = 16;
            this.lblSlotLength.Text = "Slot Length";
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(243, 276);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(191, 24);
            this.checkBox2.TabIndex = 20;
            this.checkBox2.Text = "Block section conflicts";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(490, 276);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(186, 24);
            this.checkBox3.TabIndex = 21;
            this.checkBox3.Text = "Block faculty conflicts";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // cmbFailedLogins
            // 
            this.cmbFailedLogins.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFailedLogins.FormattingEnabled = true;
            this.cmbFailedLogins.Location = new System.Drawing.Point(356, 132);
            this.cmbFailedLogins.Name = "cmbFailedLogins";
            this.cmbFailedLogins.Size = new System.Drawing.Size(320, 34);
            this.cmbFailedLogins.TabIndex = 19;
            // 
            // lblFailedLogins
            // 
            this.lblFailedLogins.AutoSize = true;
            this.lblFailedLogins.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFailedLogins.Location = new System.Drawing.Point(351, 103);
            this.lblFailedLogins.Name = "lblFailedLogins";
            this.lblFailedLogins.Size = new System.Drawing.Size(263, 26);
            this.lblFailedLogins.TabIndex = 18;
            this.lblFailedLogins.Text = "Failed Logins Before Lock";
            // 
            // cmbSessionTimout
            // 
            this.cmbSessionTimout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSessionTimout.FormattingEnabled = true;
            this.cmbSessionTimout.Location = new System.Drawing.Point(18, 132);
            this.cmbSessionTimout.Name = "cmbSessionTimout";
            this.cmbSessionTimout.Size = new System.Drawing.Size(323, 34);
            this.cmbSessionTimout.TabIndex = 17;
            // 
            // lblSessionTimeout
            // 
            this.lblSessionTimeout.AutoSize = true;
            this.lblSessionTimeout.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessionTimeout.Location = new System.Drawing.Point(13, 103);
            this.lblSessionTimeout.Name = "lblSessionTimeout";
            this.lblSessionTimeout.Size = new System.Drawing.Size(174, 26);
            this.lblSessionTimeout.TabIndex = 16;
            this.lblSessionTimeout.Text = "Session Timeout";
            // 
            // lblBackupSched
            // 
            this.lblBackupSched.AutoSize = true;
            this.lblBackupSched.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBackupSched.Location = new System.Drawing.Point(352, 208);
            this.lblBackupSched.Name = "lblBackupSched";
            this.lblBackupSched.Size = new System.Drawing.Size(182, 26);
            this.lblBackupSched.TabIndex = 22;
            this.lblBackupSched.Text = "Backup Schedule";
            // 
            // cmbMinPasswordLength
            // 
            this.cmbMinPasswordLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMinPasswordLength.FormattingEnabled = true;
            this.cmbMinPasswordLength.Location = new System.Drawing.Point(19, 237);
            this.cmbMinPasswordLength.Name = "cmbMinPasswordLength";
            this.cmbMinPasswordLength.Size = new System.Drawing.Size(323, 34);
            this.cmbMinPasswordLength.TabIndex = 21;
            // 
            // lblMinPasswordLength
            // 
            this.lblMinPasswordLength.AutoSize = true;
            this.lblMinPasswordLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinPasswordLength.Location = new System.Drawing.Point(14, 208);
            this.lblMinPasswordLength.Name = "lblMinPasswordLength";
            this.lblMinPasswordLength.Size = new System.Drawing.Size(276, 26);
            this.lblMinPasswordLength.TabIndex = 20;
            this.lblMinPasswordLength.Text = "Minimum Password Length";
            // 
            // lblLastBackDateTime
            // 
            this.lblLastBackDateTime.AutoSize = true;
            this.lblLastBackDateTime.Location = new System.Drawing.Point(15, 302);
            this.lblLastBackDateTime.Name = "lblLastBackDateTime";
            this.lblLastBackDateTime.Size = new System.Drawing.Size(161, 20);
            this.lblLastBackDateTime.TabIndex = 22;
            this.lblLastBackDateTime.Text = "Last Back: Date, time";
            // 
            // lbl4
            // 
            this.lbl4.AutoSize = true;
            this.lbl4.Location = new System.Drawing.Point(15, 45);
            this.lbl4.Name = "lbl4";
            this.lbl4.Size = new System.Drawing.Size(217, 20);
            this.lbl4.TabIndex = 23;
            this.lbl4.Text = "Sessions, password and data";
            // 
            // cmbOverloadApproval
            // 
            this.cmbOverloadApproval.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOverloadApproval.FormattingEnabled = true;
            this.cmbOverloadApproval.Location = new System.Drawing.Point(359, 237);
            this.cmbOverloadApproval.Name = "cmbOverloadApproval";
            this.cmbOverloadApproval.Size = new System.Drawing.Size(320, 34);
            this.cmbOverloadApproval.TabIndex = 31;
            // 
            // lblOverloadApproval
            // 
            this.lblOverloadApproval.AutoSize = true;
            this.lblOverloadApproval.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverloadApproval.Location = new System.Drawing.Point(354, 208);
            this.lblOverloadApproval.Name = "lblOverloadApproval";
            this.lblOverloadApproval.Size = new System.Drawing.Size(192, 26);
            this.lblOverloadApproval.TabIndex = 30;
            this.lblOverloadApproval.Text = "Overload Approval";
            // 
            // cmbOverloadCap
            // 
            this.cmbOverloadCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOverloadCap.FormattingEnabled = true;
            this.cmbOverloadCap.Location = new System.Drawing.Point(21, 237);
            this.cmbOverloadCap.Name = "cmbOverloadCap";
            this.cmbOverloadCap.Size = new System.Drawing.Size(323, 34);
            this.cmbOverloadCap.TabIndex = 29;
            // 
            // lblOverloadCap
            // 
            this.lblOverloadCap.AutoSize = true;
            this.lblOverloadCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverloadCap.Location = new System.Drawing.Point(16, 208);
            this.lblOverloadCap.Name = "lblOverloadCap";
            this.lblOverloadCap.Size = new System.Drawing.Size(202, 26);
            this.lblOverloadCap.TabIndex = 28;
            this.lblOverloadCap.Text = "Overload Cap Units";
            // 
            // cmbPartTimeMax
            // 
            this.cmbPartTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPartTimeMax.FormattingEnabled = true;
            this.cmbPartTimeMax.Location = new System.Drawing.Point(358, 132);
            this.cmbPartTimeMax.Name = "cmbPartTimeMax";
            this.cmbPartTimeMax.Size = new System.Drawing.Size(320, 34);
            this.cmbPartTimeMax.TabIndex = 27;
            // 
            // lblPartTimeMax
            // 
            this.lblPartTimeMax.AutoSize = true;
            this.lblPartTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartTimeMax.Location = new System.Drawing.Point(353, 103);
            this.lblPartTimeMax.Name = "lblPartTimeMax";
            this.lblPartTimeMax.Size = new System.Drawing.Size(210, 26);
            this.lblPartTimeMax.TabIndex = 26;
            this.lblPartTimeMax.Text = "Part-Time Max Units";
            // 
            // cmbFullTimeMax
            // 
            this.cmbFullTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFullTimeMax.FormattingEnabled = true;
            this.cmbFullTimeMax.Location = new System.Drawing.Point(20, 132);
            this.cmbFullTimeMax.Name = "cmbFullTimeMax";
            this.cmbFullTimeMax.Size = new System.Drawing.Size(323, 34);
            this.cmbFullTimeMax.TabIndex = 25;
            // 
            // lblFullTimeMax
            // 
            this.lblFullTimeMax.AutoSize = true;
            this.lblFullTimeMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullTimeMax.Location = new System.Drawing.Point(15, 103);
            this.lblFullTimeMax.Name = "lblFullTimeMax";
            this.lblFullTimeMax.Size = new System.Drawing.Size(205, 26);
            this.lblFullTimeMax.TabIndex = 24;
            this.lblFullTimeMax.Text = "Full-Time Max Units";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(36, 877);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(280, 20);
            this.label23.TabIndex = 24;
            this.label23.Text = "Changes apply to all users after saving";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(16, 45);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(167, 20);
            this.lbl3.TabIndex = 32;
            this.lbl3.Text = "Default units per week";
            // 
            // cmbBackupSched
            // 
            this.cmbBackupSched.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBackupSched.FormattingEnabled = true;
            this.cmbBackupSched.Location = new System.Drawing.Point(357, 237);
            this.cmbBackupSched.Name = "cmbBackupSched";
            this.cmbBackupSched.Size = new System.Drawing.Size(320, 34);
            this.cmbBackupSched.TabIndex = 23;
            // 
            // SystemSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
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
            this.Name = "SystemSettings";
            this.Size = new System.Drawing.Size(1535, 966);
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
        private System.Windows.Forms.Panel pnlAcadTerm;
        private System.Windows.Forms.Panel pnlFacultyLoadLimits;
        private System.Windows.Forms.Panel pnlSecurityBackup;
        private System.Windows.Forms.Panel pnlSchedRules;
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
    }
}
