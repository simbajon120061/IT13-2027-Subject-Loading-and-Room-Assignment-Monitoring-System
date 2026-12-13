using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using MySqlConnector;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class AdminSubjectsControl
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTerm = new System.Windows.Forms.Label();
            this.cboTerm = new System.Windows.Forms.ComboBox();
            this.cboDepartmentFilter = new System.Windows.Forms.ComboBox();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnDeactivate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.cboYearFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvSubjects = new System.Windows.Forms.DataGridView();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.chkRequiresLab = new System.Windows.Forms.CheckBox();
            this.chkActiveThisTerm = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cboPrerequisite = new System.Windows.Forms.ComboBox();
            this.cboYear = new System.Windows.Forms.ComboBox();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.nudLabHours = new System.Windows.Forms.NumericUpDown();
            this.nudLecHours = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudUnits = new System.Windows.Forms.NumericUpDown();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).BeginInit();
            this.pnlDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLecHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnits)).BeginInit();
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
            // lblTerm
            // 
            this.lblTerm.AutoSize = true;
            this.lblTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTerm.Location = new System.Drawing.Point(985, 24);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(60, 24);
            this.lblTerm.TabIndex = 1;
            this.lblTerm.Text = "Term:";
            // 
            // cboTerm
            // 
            this.cboTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTerm.FormattingEnabled = true;
            this.cboTerm.Location = new System.Drawing.Point(1046, 21);
            this.cboTerm.Name = "cboTerm";
            this.cboTerm.Size = new System.Drawing.Size(250, 30);
            this.cboTerm.TabIndex = 2;
            // 
            // cboDepartmentFilter
            // 
            this.cboDepartmentFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartmentFilter.FormattingEnabled = true;
            this.cboDepartmentFilter.Location = new System.Drawing.Point(299, 18);
            this.cboDepartmentFilter.Name = "cboDepartmentFilter";
            this.cboDepartmentFilter.Size = new System.Drawing.Size(153, 30);
            this.cboDepartmentFilter.TabIndex = 3;
            this.cboDepartmentFilter.Text = "All departments";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.btnDeactivate);
            this.pnlToolbar.Controls.Add(this.btnAdd);
            this.pnlToolbar.Controls.Add(this.btnClear);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.cboYearFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.cboDepartmentFilter);
            this.pnlToolbar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlToolbar.Location = new System.Drawing.Point(35, 74);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1261, 65);
            this.pnlToolbar.TabIndex = 4;
            // 
            // btnDeactivate
            // 
            this.btnDeactivate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeactivate.ForeColor = System.Drawing.Color.Firebrick;
            this.btnDeactivate.Location = new System.Drawing.Point(1129, 14);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(113, 37);
            this.btnDeactivate.TabIndex = 8;
            this.btnDeactivate.Text = "Deactivate";
            this.btnDeactivate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(961, 14);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(145, 37);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "+ Add Subject";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(843, 14);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 37);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(643, 18);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(144, 30);
            this.cboStatusFilter.TabIndex = 5;
            this.cboStatusFilter.Text = "All statuses";
            // 
            // cboYearFilter
            // 
            this.cboYearFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboYearFilter.FormattingEnabled = true;
            this.cboYearFilter.Location = new System.Drawing.Point(464, 18);
            this.cboYearFilter.Name = "cboYearFilter";
            this.cboYearFilter.Size = new System.Drawing.Size(165, 30);
            this.cboYearFilter.TabIndex = 4;
            this.cboYearFilter.Text = "All year levels";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(17, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(255, 28);
            this.txtSearch.TabIndex = 0;
            // 
            // dgvSubjects
            // 
            this.dgvSubjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSubjects.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSubjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSubjects.Location = new System.Drawing.Point(35, 152);
            this.dgvSubjects.Name = "dgvSubjects";
            this.dgvSubjects.RowHeadersWidth = 51;
            this.dgvSubjects.RowTemplate.Height = 24;
            this.dgvSubjects.Size = new System.Drawing.Size(869, 511);
            this.dgvSubjects.TabIndex = 5;
            // 
            // pnlDetails
            // 
            this.pnlDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetails.BackColor = System.Drawing.Color.White;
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
            this.pnlDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDetails.Location = new System.Drawing.Point(920, 151);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(345, 510);
            this.pnlDetails.TabIndex = 6;
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(196, 440);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 37);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(57, 440);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(103, 37);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // chkRequiresLab
            // 
            this.chkRequiresLab.AutoSize = true;
            this.chkRequiresLab.Location = new System.Drawing.Point(31, 387);
            this.chkRequiresLab.Name = "chkRequiresLab";
            this.chkRequiresLab.Size = new System.Drawing.Size(199, 22);
            this.chkRequiresLab.TabIndex = 19;
            this.chkRequiresLab.Text = "Requires laboratory room";
            this.chkRequiresLab.UseVisualStyleBackColor = true;
            // 
            // chkActiveThisTerm
            // 
            this.chkActiveThisTerm.AutoSize = true;
            this.chkActiveThisTerm.Location = new System.Drawing.Point(31, 359);
            this.chkActiveThisTerm.Name = "chkActiveThisTerm";
            this.chkActiveThisTerm.Size = new System.Drawing.Size(130, 22);
            this.chkActiveThisTerm.TabIndex = 18;
            this.chkActiveThisTerm.Text = "Active this term";
            this.chkActiveThisTerm.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(29, 299);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 18);
            this.label9.TabIndex = 17;
            this.label9.Text = "Prerequisite";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(182, 246);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 18);
            this.label8.TabIndex = 16;
            this.label8.Text = "Year Level";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(31, 245);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 18);
            this.label7.TabIndex = 15;
            this.label7.Text = "Department";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(180, 192);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 18);
            this.label6.TabIndex = 14;
            this.label6.Text = "Lab  hrs/wk";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 18);
            this.label5.TabIndex = 13;
            this.label5.Text = "Lecture  hrs/wk";
            // 
            // cboPrerequisite
            // 
            this.cboPrerequisite.FormattingEnabled = true;
            this.cboPrerequisite.Location = new System.Drawing.Point(29, 319);
            this.cboPrerequisite.Name = "cboPrerequisite";
            this.cboPrerequisite.Size = new System.Drawing.Size(291, 26);
            this.cboPrerequisite.TabIndex = 12;
            // 
            // cboYear
            // 
            this.cboYear.FormattingEnabled = true;
            this.cboYear.Location = new System.Drawing.Point(181, 264);
            this.cboYear.Name = "cboYear";
            this.cboYear.Size = new System.Drawing.Size(139, 26);
            this.cboYear.TabIndex = 11;
            // 
            // cboDepartment
            // 
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(29, 264);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(141, 26);
            this.cboDepartment.TabIndex = 10;
            // 
            // nudLabHours
            // 
            this.nudLabHours.Location = new System.Drawing.Point(181, 211);
            this.nudLabHours.Name = "nudLabHours";
            this.nudLabHours.Size = new System.Drawing.Size(139, 24);
            this.nudLabHours.TabIndex = 9;
            // 
            // nudLecHours
            // 
            this.nudLecHours.Location = new System.Drawing.Point(29, 211);
            this.nudLecHours.Name = "nudLecHours";
            this.nudLecHours.Size = new System.Drawing.Size(139, 24);
            this.nudLecHours.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(28, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "Descriptive Title";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(179, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 18);
            this.label3.TabIndex = 6;
            this.label3.Text = "Units";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 18);
            this.label1.TabIndex = 5;
            this.label1.Text = " Subject Code";
            // 
            // nudUnits
            // 
            this.nudUnits.DecimalPlaces = 1;
            this.nudUnits.Increment = new decimal (new int[] { 5, 0, 0, 65536 });
            this.nudUnits.Location = new System.Drawing.Point(182, 96);
            this.nudUnits.Maximum = new decimal (new int[] { 12, 0, 0, 0 });
            this.nudUnits.Minimum = new decimal (new int[] { 5, 0, 0, 65536 });
            this.nudUnits.Name = "nudUnits";
            this.nudUnits.Size = new System.Drawing.Size(140, 24);
            this.nudUnits.TabIndex = 4;
            this.nudUnits.Value = new decimal (new int[] { 5, 0, 0, 65536 });
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(27, 153);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(295, 24);
            this.txtTitle.TabIndex = 3;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(24, 95);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(146, 24);
            this.txtCode.TabIndex = 2;
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Location = new System.Drawing.Point(18, 41);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(46, 18);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "label3";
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
            // AdminSubjectsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.dgvSubjects);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.cboTerm);
            this.Controls.Add(this.lblTerm);
            this.Controls.Add(this.lblTitle);
            this.Name = "AdminSubjectsControl";
            this.Size = new System.Drawing.Size(1299, 684);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLabHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLecHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

#endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTerm;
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
#region Presentation and responsive layout
        private void ConfigureControls()
        {
            cboTerm.Items.Add("1st Sem 2026-2027");
            cboTerm.Items.Add("2nd Sem 2026-2027");
            cboTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTerm.SelectedIndex = 0;
            cboYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYear.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPrerequisite.DropDownStyle = ComboBoxStyle.DropDownList;
            cboYearFilter.Items.Add("All year levels");
            cboYearFilter.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            cboYearFilter.SelectedIndex = 0;
            cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Active", "Inactive" });
            cboStatusFilter.SelectedIndex = 0;
            ConfigureSubjectGrid();
            dgvSubjects.AutoGenerateColumns = false;
            dgvSubjects.AllowUserToAddRows = false;
            dgvSubjects.AllowUserToDeleteRows = false;
            dgvSubjects.ReadOnly = true;
            dgvSubjects.DataSource = subjectBindingSource;
            dgvSubjects.RowHeadersVisible = false;
            dgvSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubjects.MultiSelect = false;
            dgvSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("DisplayId", "ID", 0.7F);
            AddColumn("Code", "Code", 1.0F);
            AddColumn("Title", "Descriptive Title", 2.2F);
            AddColumn("DepartmentName", "Department", 1.3F);
            AddColumn("YearLevel", "Year Level", 1.0F);
            AddColumn("Units", "Units", 0.7F);
            AddColumn("LectureHours", "Lec Hrs", 0.8F);
            AddColumn("LabHours", "Lab Hrs", 0.8F);
            AddColumn("StatusText", "Status", 0.9F);
            AddColumn("ActiveThisTerm", "Active", 0.8F);
            btnDelete = new Button
            {
                Text = "Delete",
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Firebrick,
                Size = new Size(100, 37),
                UseVisualStyleBackColor = false
            };
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.Click += btnDelete_Click;
            pnlToolbar.Controls.Add(btnDelete);
            StyleToolbarButtons();
            lblFormTitle.Text = "Add Subject";
            lblFormSubtitle.Text = "Create a subject record";
            chkActiveThisTerm.Checked = true;
            nudUnits.DecimalPlaces = 0;
            nudUnits.Increment = 1;
            nudUnits.Minimum = 1;
            nudUnits.Maximum = 10;
            nudLecHours.Maximum = 20;
            nudLabHours.Maximum = 20;
        }

        private void AdminSubjectsControl_Resize(object sender, EventArgs e)
        {
            if (pnlToolbar == null || btnDelete == null)
                return;
            int right = pnlToolbar.ClientSize.Width - 14;
            const int gap = 8;
            const int top = 14;
            btnDeactivate.Location = new Point(right - btnDeactivate.Width, top);
            btnDelete.Location = new Point(btnDeactivate.Left - btnDelete.Width - gap, top);
            btnAdd.Location = new Point(btnDelete.Left - btnAdd.Width - gap, top);
            btnClear.Location = new Point(btnAdd.Left - btnClear.Width - gap, top);
        }

        private void ConfigureSubjectGrid()
        {
            // Remove the gray background and the heavy border
            dgvSubjects.BackgroundColor = Color.White;
            dgvSubjects.BorderStyle = BorderStyle.FixedSingle;
            dgvSubjects.GridColor = Color.FromArgb(229, 231, 235);
            dgvSubjects.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            // Taller header with bigger, bold text
            dgvSubjects.EnableHeadersVisualStyles = false;
            dgvSubjects.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSubjects.ColumnHeadersHeight = 42;
            dgvSubjects.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvSubjects.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            dgvSubjects.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            dgvSubjects.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            dgvSubjects.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            dgvSubjects.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            // Taller rows with more breathing room
            dgvSubjects.RowTemplate.Height = 44;
            dgvSubjects.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvSubjects.DefaultCellStyle.BackColor = Color.White;
            dgvSubjects.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            dgvSubjects.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgvSubjects.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvSubjects.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            dgvSubjects.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }

        private void LayoutTerm()
        {
            Control host = cboTerm.Parent;
            if (host == null)
                return;
            const int margin = 24;
            cboTerm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTerm.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboTerm.Left = host.ClientSize.Width - margin - cboTerm.Width;
            lblTerm.Left = cboTerm.Left - lblTerm.Width - 8;
        }

        private void StyleToolbarButtons()
        {
            foreach (Button button in new[]
            {
                btnClear,
                btnAdd,
                btnDelete,
                btnDeactivate
            }

            )
            {
                button.AutoSize = false;
                button.Size = new Size(100, 32);
                button.Font = new Font("Segoe UI", 9F);
            }
        }

        private void AddColumn(string property, string header, float fillWeight)
        {
            dgvSubjects.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = fillWeight, SortMode = DataGridViewColumnSortMode.Automatic });
        }

#endregion
#region Presentation and responsive layout
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private void SetSearchHint()
        {
            SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 1, "Search code or title...");
        }

        private Button btnDelete;
#endregion
    }
}
