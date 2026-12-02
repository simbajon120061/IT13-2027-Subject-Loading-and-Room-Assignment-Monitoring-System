namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class SubjectsControl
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboTerm = new System.Windows.Forms.ComboBox();
            this.cboDepartmentFilter = new System.Windows.Forms.ComboBox();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboYearFilter = new System.Windows.Forms.ComboBox();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.dgvSubjects = new System.Windows.Forms.DataGridView();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.nudUnits = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nudLecHours = new System.Windows.Forms.NumericUpDown();
            this.nudLabHours = new System.Windows.Forms.NumericUpDown();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.cboYear = new System.Windows.Forms.ComboBox();
            this.cboPrerequisite = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.chkActiveThisTerm = new System.Windows.Forms.CheckBox();
            this.chkRequiresLab = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).BeginInit();
            this.pnlDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLecHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabHours)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(29, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(138, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Subjects";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(862, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Term";
            // 
            // cboTerm
            // 
            this.cboTerm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTerm.FormattingEnabled = true;
            this.cboTerm.Location = new System.Drawing.Point(1049, 27);
            this.cboTerm.Name = "cboTerm";
            this.cboTerm.Size = new System.Drawing.Size(162, 24);
            this.cboTerm.TabIndex = 2;
            // 
            // cboDepartmentFilter
            // 
            this.cboDepartmentFilter.FormattingEnabled = true;
            this.cboDepartmentFilter.Location = new System.Drawing.Point(244, 18);
            this.cboDepartmentFilter.Name = "cboDepartmentFilter";
            this.cboDepartmentFilter.Size = new System.Drawing.Size(138, 24);
            this.cboDepartmentFilter.TabIndex = 3;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.Controls.Add(this.btnDeactivate);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.btnClear);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.cboYearFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.cboDepartmentFilter);
            this.pnlToolbar.Location = new System.Drawing.Point(35, 74);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1178, 56);
            this.pnlToolbar.TabIndex = 4;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(17, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(209, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // cboYearFilter
            // 
            this.cboYearFilter.FormattingEnabled = true;
            this.cboYearFilter.Location = new System.Drawing.Point(397, 18);
            this.cboYearFilter.Name = "cboYearFilter";
            this.cboYearFilter.Size = new System.Drawing.Size(138, 24);
            this.cboYearFilter.TabIndex = 4;
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(553, 18);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(138, 24);
            this.cboStatusFilter.TabIndex = 5;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(707, 17);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 23);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(814, 17);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(95, 23);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add Subject";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Location = new System.Drawing.Point(928, 17);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(95, 23);
            this.btnDeactivate.TabIndex = 8;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.UseVisualStyleBackColor = true;
            // 
            // dgvSubjects
            // 
            this.dgvSubjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSubjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubjects.Location = new System.Drawing.Point(35, 153);
            this.dgvSubjects.Name = "dgvSubjects";
            this.dgvSubjects.RowHeadersWidth = 51;
            this.dgvSubjects.RowTemplate.Height = 24;
            this.dgvSubjects.Size = new System.Drawing.Size(802, 509);
            this.dgvSubjects.TabIndex = 5;
            // 
            // pnlDetails
            // 
            this.pnlDetails.Controls.Add(this.btnCancel);
            this.pnlDetails.Controls.Add(this.btnSave);
            this.pnlDetails.Controls.Add(this.chkRequiresLab);
            this.pnlDetails.Controls.Add(this.chkActiveThisTerm);
            this.pnlDetails.Controls.Add(this.label9);
            this.pnlDetails.Controls.Add(this.label8);
            this.pnlDetails.Controls.Add(this.label7);
            this.pnlDetails.Controls.Add(this.label6);
            this.pnlDetails.Controls.Add(this.label5);
            this.pnlDetails.Controls.Add(this.cboPrerequisite);
            this.pnlDetails.Controls.Add(this.cboYear);
            this.pnlDetails.Controls.Add(this.cboDepartment);
            this.pnlDetails.Controls.Add(this.nudLabHours);
            this.pnlDetails.Controls.Add(this.nudLecHours);
            this.pnlDetails.Controls.Add(this.label4);
            this.pnlDetails.Controls.Add(this.label3);
            this.pnlDetails.Controls.Add(this.label1);
            this.pnlDetails.Controls.Add(this.nudUnits);
            this.pnlDetails.Controls.Add(this.txtTitle);
            this.pnlDetails.Controls.Add(this.txtCode);
            this.pnlDetails.Controls.Add(this.lblFormSubtitle);
            this.pnlDetails.Controls.Add(this.lblFormTitle);
            this.pnlDetails.Location = new System.Drawing.Point(866, 153);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(345, 509);
            this.pnlDetails.TabIndex = 6;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(17, 16);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(111, 20);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Edit Subject";
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Location = new System.Drawing.Point(18, 41);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(44, 16);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "label3";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(24, 95);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(146, 22);
            this.txtCode.TabIndex = 2;
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(27, 153);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(295, 22);
            this.txtTitle.TabIndex = 3;
            // 
            // nudUnits
            // 
            this.nudUnits.DecimalPlaces = 1;
            this.nudUnits.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudUnits.Location = new System.Drawing.Point(182, 96);
            this.nudUnits.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudUnits.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudUnits.Name = "nudUnits";
            this.nudUnits.Size = new System.Drawing.Size(140, 22);
            this.nudUnits.TabIndex = 4;
            this.nudUnits.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = " Subject Code";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(179, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Units";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Descriptive Title";
            // 
            // nudLecHours
            // 
            this.nudLecHours.Location = new System.Drawing.Point(29, 211);
            this.nudLecHours.Name = "nudLecHours";
            this.nudLecHours.Size = new System.Drawing.Size(139, 22);
            this.nudLecHours.TabIndex = 8;
            // 
            // nudLabHours
            // 
            this.nudLabHours.Location = new System.Drawing.Point(181, 211);
            this.nudLabHours.Name = "nudLabHours";
            this.nudLabHours.Size = new System.Drawing.Size(139, 22);
            this.nudLabHours.TabIndex = 9;
            // 
            // cboDepartment
            // 
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(29, 264);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(141, 24);
            this.cboDepartment.TabIndex = 10;
            // 
            // cboYear
            // 
            this.cboYear.FormattingEnabled = true;
            this.cboYear.Location = new System.Drawing.Point(181, 264);
            this.cboYear.Name = "cboYear";
            this.cboYear.Size = new System.Drawing.Size(139, 24);
            this.cboYear.TabIndex = 11;
            // 
            // cboPrerequisite
            // 
            this.cboPrerequisite.FormattingEnabled = true;
            this.cboPrerequisite.Location = new System.Drawing.Point(29, 319);
            this.cboPrerequisite.Name = "cboPrerequisite";
            this.cboPrerequisite.Size = new System.Drawing.Size(291, 24);
            this.cboPrerequisite.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "Lecture  hrs/wk";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(180, 192);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "Lab  hrs/wk";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(31, 245);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 16);
            this.label7.TabIndex = 15;
            this.label7.Text = "Department";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(182, 246);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 16);
            this.label8.TabIndex = 16;
            this.label8.Text = "Year Level";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(29, 299);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 16);
            this.label9.TabIndex = 17;
            this.label9.Text = "Prerequisite";
            // 
            // chkActiveThisTerm
            // 
            this.chkActiveThisTerm.AutoSize = true;
            this.chkActiveThisTerm.Location = new System.Drawing.Point(31, 359);
            this.chkActiveThisTerm.Name = "chkActiveThisTerm";
            this.chkActiveThisTerm.Size = new System.Drawing.Size(118, 20);
            this.chkActiveThisTerm.TabIndex = 18;
            this.chkActiveThisTerm.Text = "Active this term";
            this.chkActiveThisTerm.UseVisualStyleBackColor = true;
            // 
            // chkRequiresLab
            // 
            this.chkRequiresLab.AutoSize = true;
            this.chkRequiresLab.Location = new System.Drawing.Point(31, 387);
            this.chkRequiresLab.Name = "chkRequiresLab";
            this.chkRequiresLab.Size = new System.Drawing.Size(182, 20);
            this.chkRequiresLab.TabIndex = 19;
            this.chkRequiresLab.Text = "Requires laboratory room";
            this.chkRequiresLab.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(57, 440);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(103, 23);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(196, 440);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 23);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // SubjectsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.dgvSubjects);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.cboTerm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTitle);
            this.Name = "SubjectsControl";
            this.Size = new System.Drawing.Size(1251, 684);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLecHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabHours)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboTerm;
        private System.Windows.Forms.ComboBox cboDepartmentFilter;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.ComboBox cboYearFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnDeactivate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.DataGridView dgvSubjects;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblFormSubtitle;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.NumericUpDown nudLabHours;
        private System.Windows.Forms.NumericUpDown nudLecHours;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudUnits;
        private System.Windows.Forms.CheckBox chkRequiresLab;
        private System.Windows.Forms.CheckBox chkActiveThisTerm;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboPrerequisite;
        private System.Windows.Forms.ComboBox cboYear;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}
