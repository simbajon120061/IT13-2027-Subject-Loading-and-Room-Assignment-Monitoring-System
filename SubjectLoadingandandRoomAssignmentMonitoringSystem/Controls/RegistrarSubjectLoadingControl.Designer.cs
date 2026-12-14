using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarSubjectLoadingControl
    {
        private Form CreateMaximumLoadEditor(string facultyName, int maximumUnits, out NumericUpDown units)
        {
            var dialog = new Form
            {
                Text = "Set Faculty Load Limit",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(360, 140)
            };
            units = new NumericUpDown
            {
                Location = new Point(190, 45),
                Minimum = 1,
                Maximum = 60,
                Value = Math.Max(1, Math.Min(60, maximumUnits))
            };
            dialog.Controls.Add(new Label { Text = facultyName, Location = new Point(16, 15), AutoSize = true });
            dialog.Controls.Add(new Label { Text = "Maximum units per term", Location = new Point(16, 48), AutoSize = true });
            dialog.Controls.Add(units);
            var save = new Button
            {
                Text = "Save",
                Location = new Point(170, 90),
                Size = new Size(78, 30),
                DialogResult = DialogResult.OK
            };
            var cancel = new Button
            {
                Text = "Cancel",
                Location = new Point(260, 90),
                Size = new Size(78, 30),
                DialogResult = DialogResult.Cancel
            };
            dialog.Controls.Add(save);
            dialog.Controls.Add(cancel);
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            return dialog;
        }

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
            this.pnlListCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblFacultyCount = new System.Windows.Forms.Label();
            this.pnlAssigned = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblAssignedTitle = new System.Windows.Forms.Label();
            this.lblAssignedCourses = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnApproveOverload = new System.Windows.Forms.Button();
            this.btnSetMaxLoad = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.cboDepartmentFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvFacultyLoad = new System.Windows.Forms.DataGridView();
            this.pnlAssign = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAssignSubject = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblLoadResult = new System.Windows.Forms.Label();
            this.txtUnits = new System.Windows.Forms.TextBox();
            this.cboSection = new System.Windows.Forms.ComboBox();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.cboFaculty = new System.Windows.Forms.ComboBox();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyLoad)).BeginInit();
            this.pnlAssign.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Visible = false;
            this.lblTitle.Visible = false;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(23, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(323, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Subject Loading";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.btnApproveOverload);
            this.pnlToolbar.Controls.Add(this.btnSetMaxLoad);
            this.pnlToolbar.Controls.Add(this.btnClear);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.cboDepartmentFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Location = new System.Drawing.Point(1, 1);
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(898, 64);
            this.pnlToolbar.TabIndex = 1;
            // 
            // btnApproveOverload
            // 
            this.btnApproveOverload.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnApproveOverload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveOverload.ForeColor = System.Drawing.Color.White;
            this.btnApproveOverload.Location = new System.Drawing.Point(700, 14);
            this.btnApproveOverload.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnApproveOverload.Name = "btnApproveOverload";
            this.btnApproveOverload.Size = new System.Drawing.Size(217, 38);
            this.btnApproveOverload.TabIndex = 5;
            this.btnApproveOverload.Text = "Approve Overload";
            this.btnApproveOverload.UseVisualStyleBackColor = false;
            // 
            // btnSetMaxLoad
            // 
            this.btnSetMaxLoad.Location = new System.Drawing.Point(600, 14);
            this.btnSetMaxLoad.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSetMaxLoad.Name = "btnSetMaxLoad";
            this.btnSetMaxLoad.Size = new System.Drawing.Size(194, 38);
            this.btnSetMaxLoad.TabIndex = 4;
            this.btnSetMaxLoad.Text = "Set Max Load";
            this.btnSetMaxLoad.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(500, 14);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(84, 38);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(450, 20);
            this.cboStatusFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(145, 28);
            this.cboStatusFilter.TabIndex = 2;
            // 
            // cboDepartmentFilter
            // 
            this.cboDepartmentFilter.FormattingEnabled = true;
            this.cboDepartmentFilter.Location = new System.Drawing.Point(268, 19);
            this.cboDepartmentFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboDepartmentFilter.Name = "cboDepartmentFilter";
            this.cboDepartmentFilter.Size = new System.Drawing.Size(180, 28);
            this.cboDepartmentFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(16, 19);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Text = "Search faculty member...";
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(117, 128, 126);
            this.txtSearch.Size = new System.Drawing.Size(240, 26);
            this.txtSearch.TabIndex = 0;
            // 
            // dgvFacultyLoad
            // 
            this.dgvFacultyLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFacultyLoad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacultyLoad.Location = new System.Drawing.Point(1, 65);
            this.dgvFacultyLoad.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvFacultyLoad.Name = "dgvFacultyLoad";
            this.dgvFacultyLoad.RowHeadersWidth = 51;
            this.dgvFacultyLoad.RowTemplate.Height = 24;
            this.dgvFacultyLoad.Size = new System.Drawing.Size(898, 304);
            this.dgvFacultyLoad.TabIndex = 2;
            // Combined faculty table card: toolbar sits above the data inside one border.
            this.pnlListCard.BackColor = System.Drawing.Color.White;
            this.pnlListCard.BorderColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.pnlListCard.CornerRadius = 9;
            this.pnlListCard.Location = new System.Drawing.Point(24, 24);
            this.pnlListCard.Name = "pnlListCard";
            this.pnlListCard.Padding = new System.Windows.Forms.Padding(1);
            this.pnlListCard.Size = new System.Drawing.Size(900, 370);
            this.pnlListCard.Controls.Add(this.dgvFacultyLoad);
            this.pnlListCard.Controls.Add(this.pnlToolbar);
            this.lblFacultyCount.AutoSize = true;
            this.lblFacultyCount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblFacultyCount.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89);
            this.lblFacultyCount.Location = new System.Drawing.Point(760, 25);
            this.lblFacultyCount.Name = "lblFacultyCount";
            this.lblFacultyCount.Text = "42 / 45 loaded";
            this.pnlToolbar.Controls.Add(this.lblFacultyCount);
            // 
            // pnlAssign
            // 
            this.pnlAssign.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAssign.BackColor = System.Drawing.Color.White;
            this.pnlAssign.BorderColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.pnlAssign.CornerRadius = 9;
            this.pnlAssign.Controls.Add(this.btnCancel);
            this.pnlAssign.Controls.Add(this.btnAssignSubject);
            this.pnlAssign.Controls.Add(this.label5);
            this.pnlAssign.Controls.Add(this.label4);
            this.pnlAssign.Controls.Add(this.label3);
            this.pnlAssign.Controls.Add(this.label2);
            this.pnlAssign.Controls.Add(this.lblLoadResult);
            this.pnlAssign.Controls.Add(this.txtUnits);
            this.pnlAssign.Controls.Add(this.cboSection);
            this.pnlAssign.Controls.Add(this.cboSubject);
            this.pnlAssign.Controls.Add(this.cboFaculty);
            this.pnlAssign.Controls.Add(this.lblFormSubtitle);
            this.pnlAssign.Controls.Add(this.lblFormTitle);
            this.pnlAssign.Location = new System.Drawing.Point(948, 24);
            this.pnlAssign.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlAssign.Name = "pnlAssign";
            this.pnlAssign.Size = new System.Drawing.Size(380, 395);
            this.pnlAssign.TabIndex = 3;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(222, 459);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(165, 52);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAssignSubject
            // 
            this.btnAssignSubject.BackColor = System.Drawing.Color.FromArgb(0, 69, 65);
            this.btnAssignSubject.FlatAppearance.BorderSize = 0;
            this.btnAssignSubject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignSubject.ForeColor = System.Drawing.Color.White;
            this.btnAssignSubject.Location = new System.Drawing.Point(20, 333);
            this.btnAssignSubject.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAssignSubject.Name = "btnAssignSubject";
            this.btnAssignSubject.Size = new System.Drawing.Size(340, 38);
            this.btnAssignSubject.TabIndex = 11;
            this.btnAssignSubject.Text = "Assign Subject to Faculty";
            this.btnAssignSubject.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(24, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Faculty";
            this.label5.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(340, 18);
            this.label4.TabIndex = 9;
            this.label4.Text = "Unassigned Subject Offering";
            this.label4.AutoSize = false;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(218, 282);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Units";
            this.label3.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 282);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Section";
            this.label2.Visible = false;
            // 
            // lblLoadResult
            // 
            this.lblLoadResult.AutoSize = true;
            this.lblLoadResult.Location = new System.Drawing.Point(20, 265);
            this.lblLoadResult.Name = "lblLoadResult";
            this.lblLoadResult.Size = new System.Drawing.Size(340, 54);
            this.lblLoadResult.TabIndex = 6;
            this.lblLoadResult.Text = "Within 21-unit limit (New total: 21 / 21 units). Schedule conflicts checked before saving.";
            this.lblLoadResult.AutoSize = false;
            this.lblLoadResult.BackColor = System.Drawing.Color.FromArgb(220, 250, 231);
            this.lblLoadResult.ForeColor = System.Drawing.Color.FromArgb(22, 100, 55);
            this.lblLoadResult.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            // 
            // txtUnits
            // 
            this.txtUnits.Location = new System.Drawing.Point(217, 308);
            this.txtUnits.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtUnits.Name = "txtUnits";
            this.txtUnits.Size = new System.Drawing.Size(169, 26);
            this.txtUnits.TabIndex = 5;
            // 
            // cboSection
            // 
            this.cboSection.FormattingEnabled = true;
            this.cboSection.Location = new System.Drawing.Point(24, 308);
            this.cboSection.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboSection.Name = "cboSection";
            this.cboSection.Size = new System.Drawing.Size(170, 28);
            this.cboSection.TabIndex = 4;
            this.cboSection.Visible = false;
            // 
            // cboSubject
            // 
            this.cboSubject.FormattingEnabled = true;
            this.cboSubject.Location = new System.Drawing.Point(20, 113);
            this.cboSubject.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(340, 38);
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.TabIndex = 3;
            // 
            // cboFaculty
            // 
            this.cboFaculty.FormattingEnabled = true;
            this.cboFaculty.Location = new System.Drawing.Point(24, 142);
            this.cboFaculty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboFaculty.Name = "cboFaculty";
            this.cboFaculty.Visible = false;
            this.cboFaculty.Size = new System.Drawing.Size(363, 28);
            this.cboFaculty.TabIndex = 2;
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Location = new System.Drawing.Point(20, 43);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(258, 20);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "Prof. Marco Villanueva · 18 / 21 units assigned";
            this.lblFormSubtitle.AutoSize = false;
            this.lblFormSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblFormSubtitle.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89);
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.Location = new System.Drawing.Point(18, 19);
            this.lblFormTitle.Text = "Assign Subject Load";
            this.lblFormTitle.AutoSize = false;
            this.lblFormTitle.Size = new System.Drawing.Size(340, 24);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(186, 29);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Assign Subject Load";
            // Assignment summary and availability cards.
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.pnlDivider.Location = new System.Drawing.Point(20, 78);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(340, 1);
            this.pnlAssign.Controls.Add(this.pnlDivider);
            this.lblRemaining.AutoSize = false;
            this.lblRemaining.BackColor = System.Drawing.Color.FromArgb(220, 250, 231);
            this.lblRemaining.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.ForeColor = System.Drawing.Color.FromArgb(22, 100, 55);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Location = new System.Drawing.Point(290, 20);
            this.lblRemaining.Size = new System.Drawing.Size(70, 22);
            this.lblRemaining.Text = "+3u Left";
            this.lblRemaining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlAssign.Controls.Add(this.lblRemaining);
            this.pnlAssigned.BackColor = System.Drawing.Color.FromArgb(242, 245, 244);
            this.pnlAssigned.BorderColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.pnlAssigned.CornerRadius = 8;
            this.pnlAssigned.Name = "pnlAssigned";
            this.pnlAssigned.Location = new System.Drawing.Point(20, 165);
            this.pnlAssigned.Size = new System.Drawing.Size(340, 88);
            this.pnlAssigned.Controls.Add(this.lblAssignedTitle);
            this.pnlAssigned.Controls.Add(this.lblAssignedCourses);
            this.pnlAssign.Controls.Add(this.pnlAssigned);
            this.lblAssignedTitle.AutoSize = true;
            this.lblAssignedTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAssignedTitle.ForeColor = System.Drawing.Color.FromArgb(62, 73, 71);
            this.lblAssignedTitle.Location = new System.Drawing.Point(12, 10);
            this.lblAssignedTitle.Name = "lblAssignedTitle";
            this.lblAssignedTitle.Text = "Current Assigned Subjects (18 units)";
            this.lblAssignedCourses.AutoSize = false;
            this.lblAssignedCourses.Font = new System.Drawing.Font("Consolas", 8F);
            this.lblAssignedCourses.ForeColor = System.Drawing.Color.FromArgb(0, 75, 69);
            this.lblAssignedCourses.Location = new System.Drawing.Point(12, 34);
            this.lblAssignedCourses.Name = "lblAssignedCourses";
            this.lblAssignedCourses.Size = new System.Drawing.Size(310, 46);
            this.lblAssignedCourses.Text = "CS 301  •  BSCS-3A             3.0 u\r\nIT 204  •  BSIT-2B              3.0 u";
            // Reuse the existing status label as the green pre-check message.
            this.lblLoadResult.Text = "Within 21-unit limit (New total: 21 / 21 units). No time conflict.";
            this.lblLoadResult.BackColor = System.Drawing.Color.FromArgb(220, 250, 231);
            this.lblLoadResult.ForeColor = System.Drawing.Color.FromArgb(22, 100, 55);
            this.lblLoadResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RegistrarSubjectLoadingControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlAssign);
            this.Controls.Add(this.pnlListCard);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "RegistrarSubjectLoadingControl";
            this.Size = new System.Drawing.Size(1469, 855);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyLoad)).EndInit();
            this.pnlAssign.ResumeLayout(false);
            this.pnlAssign.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

#endregion
        private System.Windows.Forms.Label lblTitle;
        private SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel pnlListCard;
        private System.Windows.Forms.Label lblFacultyCount;
        private SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel pnlAssigned;
        private System.Windows.Forms.Label lblAssignedTitle;
        private System.Windows.Forms.Label lblAssignedCourses;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.ComboBox cboDepartmentFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnApproveOverload;
        private System.Windows.Forms.Button btnSetMaxLoad;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvFacultyLoad;
        private SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel pnlAssign;
        private System.Windows.Forms.Label lblFormSubtitle;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAssignSubject;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblLoadResult;
        private System.Windows.Forms.TextBox txtUnits;
        private System.Windows.Forms.ComboBox cboSection;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.ComboBox cboFaculty;
#region Presentation and responsive layout
        private void StyleGrid()
        {
            DataGridView g = dgvFacultyLoad;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(193, 207, 204);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 46;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 244, 243);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(62, 73, 71);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 244, 243);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(62, 73, 71);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.RowTemplate.Height = 68;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 8F);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(31, 40, 39);
            g.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 246, 243);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 40, 39);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 250);
            g.CellPainting += Grid_CellPainting;
            // Status colors: green = Within limit, red = Overload/Conflict, gray = No classes
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
                    return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status")
                    return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Available" ? Color.FromArgb(22, 100, 55) : (status == "Overload" || status == "Conflict" || status == "Full Load") ? Color.FromArgb(133, 70, 0) : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
        }

        private void StyleControls()
        {
            // Same font for the search box and both filters
            foreach (Control c in new Control[]
            {
                txtSearch,
                cboDepartmentFilter,
                cboStatusFilter,
                cboFaculty,
                cboSubject
            }

            )
                c.Font = new Font("Segoe UI", 9.5F);
            // Same size for every button
            foreach (Button b in new[]
            {
                btnClear,
                btnSetMaxLoad,
                btnAssignSubject
            }

            )
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }

            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(31, 40, 39);
            lblFormSubtitle.Font = new Font("Segoe UI", 7.5F);
            lblFormSubtitle.ForeColor = Color.FromArgb(77, 91, 89);
            lblLoadResult.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblLoadResult.ForeColor = Color.FromArgb(22, 100, 55);
        }

        private void LayoutPage()
        {
            if (ClientSize.Width < 100 || pnlListCard == null)
                return;
            const int margin = 24;
            const int gap = 24;
            const int top = 24;
            int availableWidth = ClientSize.Width - margin * 2;
            int detailWidth = Math.Min(392, Math.Max(320, (int)(availableWidth * 0.40)));
            int listWidth = Math.Max(420, availableWidth - detailWidth - gap);
            int listHeight = Math.Max(370, ClientSize.Height - margin * 2);
            int detailHeight = Math.Max(360, Math.Min(listHeight, 515));
            pnlListCard.SetBounds(margin, top, listWidth, listHeight);
            pnlToolbar.SetBounds(1, 1, listWidth - 2, 64);
            dgvFacultyLoad.SetBounds(1, 65, listWidth - 2, listHeight - 66);
            pnlAssign.SetBounds(margin + listWidth + gap, top, detailWidth, detailHeight);
            int barWidth = pnlToolbar.ClientSize.Width;
            txtSearch.SetBounds(16, 15, Math.Min(240, Math.Max(160, barWidth / 3)), 36);
            cboDepartmentFilter.SetBounds(txtSearch.Right + 12, 14, Math.Min(180, Math.Max(130, barWidth / 4)), 36);
            lblFacultyCount.Location = new Point(Math.Max(cboDepartmentFilter.Right + 16, barWidth - lblFacultyCount.Width - 16), 24);
            const int px = 20;
            int formWidth = Math.Max(150, detailWidth - px * 2);
            lblFormTitle.AutoSize = false;
            lblFormTitle.SetBounds(px, 18, formWidth, 24);
            lblFormSubtitle.AutoSize = false;
            lblFormSubtitle.SetBounds(px, 43, Math.Max(160, formWidth - 82), 20);
            lblRemaining.SetBounds(detailWidth - px - 70, 20, 70, 22);
            pnlDivider.SetBounds(px, 77, formWidth, 1);
            label4.Text = "Unassigned Subject Offering";
            label4.AutoSize = false;
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(31, 40, 39);
            label4.SetBounds(px, 92, formWidth, 18);
            cboSubject.SetBounds(px, 113, formWidth, 38);
            int assignedHeight = Math.Max(76, detailHeight - 325);
            pnlAssigned.SetBounds(px, 165, formWidth, assignedHeight);
            lblAssignedTitle.SetBounds(12, 10, formWidth - 24, 18);
            lblAssignedCourses.SetBounds(12, 34, formWidth - 24, Math.Max(30, assignedHeight - 45));
            int previewTop = pnlAssigned.Bottom + 11;
            lblLoadResult.SetBounds(px, previewTop, formWidth, Math.Max(30, Math.Min(74, detailHeight - 75 - previewTop)));
            lblLoadResult.AutoSize = false;
            lblLoadResult.Padding = new Padding(10, 4, 10, 4);
            btnAssignSubject.Text = "Assign Subject to Faculty";
            btnAssignSubject.SetBounds(px, detailHeight - 63, formWidth, 38);
            btnAssignSubject.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string column = dgvFacultyLoad.Columns[e.ColumnIndex].DataPropertyName;
            if (column == "Faculty")
            {
                var row = dgvFacultyLoad.Rows[e.RowIndex].DataBoundItem as FacultyLoadRow;
                if (row == null)
                    return;
                e.PaintBackground(e.CellBounds, true);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                Rectangle textBounds = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 10, e.CellBounds.Width - 18, 22);
                using (Font nameFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (Font deptFont = new Font("Segoe UI", 7F))
                {
                    TextRenderer.DrawText(e.Graphics, row.Faculty, nameFont, textBounds, Color.FromArgb(31, 40, 39), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                    textBounds.Y += 22;
                    TextRenderer.DrawText(e.Graphics, row.Department, deptFont, textBounds, Color.FromArgb(77, 91, 89), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                }

                e.Handled = true;
                return;
            }

            if (column != "Status")
                return;
            string status = Convert.ToString(e.Value);
            Color fill = status == "Available" ? Color.FromArgb(220, 250, 231) : status == "Full Load" ? Color.FromArgb(255, 242, 193) : status == "Overload" || status == "Conflict" ? Color.FromArgb(255, 218, 218) : Color.FromArgb(235, 238, 237);
            Color fore = status == "Available" ? Color.FromArgb(22, 100, 55) : status == "Full Load" ? Color.FromArgb(133, 70, 0) : status == "Overload" || status == "Conflict" ? Color.FromArgb(160, 25, 25) : Color.FromArgb(67, 78, 76);
            e.PaintBackground(e.CellBounds, true);
            using (Font badgeFont = new Font("Segoe UI", 7F, FontStyle.Bold))
            {
                int badgeWidth = Math.Min(e.CellBounds.Width - 10, TextRenderer.MeasureText(status, badgeFont).Width + 18);
                Rectangle badge = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - 20) / 2, badgeWidth, 20);
                using (GraphicsPath path = RoundedRectangle(badge, 10))
                using (SolidBrush brush = new SolidBrush(fill))
                    e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, status, badgeFont, badge, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

#endregion
#region Presentation and responsive layout
        private void ConfigureControls()
        {
            cboDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Visible = false;
            dgvFacultyLoad.AutoGenerateColumns = false;
            dgvFacultyLoad.AllowUserToAddRows = false;
            dgvFacultyLoad.ReadOnly = true;
            dgvFacultyLoad.RowHeadersVisible = false;
            dgvFacultyLoad.MultiSelect = false;
            dgvFacultyLoad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacultyLoad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Faculty", "Faculty", 1.55F);
            AddColumn("AssignedSubjectCountText", "Subjects", 0.78F);
            AddColumn("UnitsText", "Units / Max", 0.92F);
            AddColumn("WeeklyHoursText", "Weekly Hrs", 0.85F);
            AddColumn("Status", "Status", 0.9F);
            cboFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFaculty.Visible = false;
            cboSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSubject.Visible = true;
            cboSection.Visible = false;
            txtUnits.Visible = false;
            lblFormTitle.Text = "Assign Subject Load";
            lblFormSubtitle.Text = "Select a faculty member";
            lblLoadResult.Text = "Select an offering to preview the faculty load and schedule check.";
            btnApproveOverload.Visible = false;
            btnClear.Visible = false;
            btnSetMaxLoad.Visible = false;
            btnCancel.Visible = false;
            label5.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            lblRemaining.Cursor = Cursors.Hand;
            lblRemaining.Click += (sender, e) => SetMaxLoad();
            StyleGrid();
            StyleControls();
            txtSearch.Text = string.Empty;
            SetHint(txtSearch, "Search faculty or class...");
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvFacultyLoad.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight });
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated)
                SendMessage(box.Handle, 0x1501, 1, text);
            else
                box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }
#endregion
    }
}
