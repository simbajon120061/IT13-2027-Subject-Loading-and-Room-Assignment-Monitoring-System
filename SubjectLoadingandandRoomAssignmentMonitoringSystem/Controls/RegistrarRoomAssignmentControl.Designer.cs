using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarRoomAssignmentControl
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel contentLayout;
        private RoundedPanel scheduleCard;
        private TableLayoutPanel scheduleLayout;
        private TableLayoutPanel toolbarLayout;
        private TextBox txtSearch;
        private ComboBox cboClassFilter;
        private Label lblRoomCount;
        private Panel scheduleDivider;
        private DataGridView dgvSchedules;
        private DataGridViewTextBoxColumn classColumn;
        private DataGridViewTextBoxColumn timeColumn;
        private DataGridViewTextBoxColumn requiredTypeColumn;
        private DataGridViewTextBoxColumn assignedRoomColumn;
        private DataGridViewButtonColumn calendarActionColumn;
        private RoundedPanel pnlAssignRoom;
        private Label lblSelectedClass;
        private Label lblAssignmentTitle;
        private Label lblSelectedSlot;
        private Panel assignmentDivider;
        private FlowLayoutPanel roomChoices;
        private Button btnAssignRoom;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.scheduleCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.scheduleLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboClassFilter = new System.Windows.Forms.ComboBox();
            this.lblRoomCount = new System.Windows.Forms.Label();
            this.scheduleDivider = new System.Windows.Forms.Panel();
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.classColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.requiredTypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.assignedRoomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.calendarActionColumn = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlAssignRoom = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblSelectedClass = new System.Windows.Forms.Label();
            this.lblAssignmentTitle = new System.Windows.Forms.Label();
            this.lblSelectedSlot = new System.Windows.Forms.Label();
            this.assignmentDivider = new System.Windows.Forms.Panel();
            this.roomChoices = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAssignRoom = new System.Windows.Forms.Button();
            this.contentLayout.SuspendLayout();
            this.scheduleCard.SuspendLayout();
            this.scheduleLayout.SuspendLayout();
            this.toolbarLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.pnlAssignRoom.SuspendLayout();
            this.SuspendLayout();
            // 
            // contentLayout
            // 
            this.contentLayout.BackColor = this.BackColor;
            this.contentLayout.ColumnCount = 2;
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 59.7F));
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.3F));
            this.contentLayout.Controls.Add(this.scheduleCard, 0, 0);
            this.contentLayout.Controls.Add(this.pnlAssignRoom, 1, 0);
            this.contentLayout.SetColumnSpan(this.scheduleCard, 2);
            this.pnlAssignRoom.Visible = false;
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.Location = new System.Drawing.Point(0, 0);
            this.contentLayout.Margin = new System.Windows.Forms.Padding(0);
            this.contentLayout.Name = "contentLayout";
            this.contentLayout.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.contentLayout.RowCount = 1;
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentLayout.Size = new System.Drawing.Size(1835, 821);
            this.contentLayout.TabIndex = 0;
            // 
            // scheduleCard
            // 
            this.scheduleCard.BackColor = System.Drawing.Color.White;
            this.scheduleCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.scheduleCard.Controls.Add(this.scheduleLayout);
            this.scheduleCard.CornerRadius = 9;
            this.scheduleCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleCard.Location = new System.Drawing.Point(0, 4);
            this.scheduleCard.Margin = new System.Windows.Forms.Padding(0);
            this.scheduleCard.Name = "scheduleCard";
            this.scheduleCard.Padding = new System.Windows.Forms.Padding(12);
            this.scheduleCard.Size = new System.Drawing.Size(1071, 334);
            this.scheduleCard.TabIndex = 0;
            // 
            // scheduleLayout
            // 
            this.scheduleLayout.ColumnCount = 1;
            this.scheduleLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.scheduleLayout.Controls.Add(this.toolbarLayout, 0, 0);
            this.scheduleLayout.Controls.Add(this.scheduleDivider, 0, 1);
            this.scheduleLayout.Controls.Add(this.dgvSchedules, 0, 2);
            this.scheduleLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleLayout.Location = new System.Drawing.Point(1, 1);
            this.scheduleLayout.Margin = new System.Windows.Forms.Padding(0);
            this.scheduleLayout.Name = "scheduleLayout";
            this.scheduleLayout.RowCount = 3;
            this.scheduleLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.scheduleLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1F));
            this.scheduleLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.scheduleLayout.Size = new System.Drawing.Size(1069, 332);
            this.scheduleLayout.TabIndex = 0;
            // 
            // toolbarLayout
            // 
            this.toolbarLayout.ColumnCount = 3;
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 236F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 152F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.Controls.Add(this.txtSearch, 0, 0);
            this.toolbarLayout.Controls.Add(this.cboClassFilter, 1, 0);
            this.toolbarLayout.Controls.Add(this.lblRoomCount, 2, 0);
            this.toolbarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarLayout.Location = new System.Drawing.Point(0, 0);
            this.toolbarLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarLayout.Name = "toolbarLayout";
            this.toolbarLayout.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.toolbarLayout.RowCount = 1;
            this.toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.Size = new System.Drawing.Size(1069, 66);
            this.toolbarLayout.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(119)))), ((int)(((byte)(117)))));
            this.txtSearch.Location = new System.Drawing.Point(16, 15);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(224, 26);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Text = "Search subject, section, or room...";
            // 
            // cboClassFilter
            // 
            this.cboClassFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboClassFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClassFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cboClassFilter.Items.AddRange(new object[] { "Needs Room First", "All Classes" });
            this.cboClassFilter.Location = new System.Drawing.Point(252, 15);
            this.cboClassFilter.Margin = new System.Windows.Forms.Padding(0);
            this.cboClassFilter.Name = "cboClassFilter";
            this.cboClassFilter.Size = new System.Drawing.Size(152, 27);
            this.cboClassFilter.TabIndex = 1;
            // 
            // lblRoomCount
            // 
            this.lblRoomCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoomCount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRoomCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblRoomCount.Location = new System.Drawing.Point(404, 15);
            this.lblRoomCount.Margin = new System.Windows.Forms.Padding(0);
            this.lblRoomCount.Name = "lblRoomCount";
            this.lblRoomCount.Size = new System.Drawing.Size(649, 36);
            this.lblRoomCount.TabIndex = 2;
            this.lblRoomCount.Text = "12 rooms available";
            this.lblRoomCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // scheduleDivider
            // 
            this.scheduleDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.scheduleDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleDivider.Location = new System.Drawing.Point(0, 66);
            this.scheduleDivider.Margin = new System.Windows.Forms.Padding(0);
            this.scheduleDivider.Name = "scheduleDivider";
            this.scheduleDivider.Size = new System.Drawing.Size(1069, 1);
            this.scheduleDivider.TabIndex = 1;
            // 
            // dgvSchedules
            // 
            this.dgvSchedules.AllowUserToAddRows = false;
            this.dgvSchedules.AllowUserToDeleteRows = false;
            this.dgvSchedules.AllowUserToResizeRows = false;
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSchedules.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSchedules.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSchedules.ColumnHeadersHeight = 58;
            this.dgvSchedules.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.classColumn, this.timeColumn, this.requiredTypeColumn, this.assignedRoomColumn, this.calendarActionColumn });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 5, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSchedules.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSchedules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSchedules.EnableHeadersVisualStyles = false;
            this.dgvSchedules.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(218)))));
            this.dgvSchedules.Location = new System.Drawing.Point(0, 67);
            this.dgvSchedules.Margin = new System.Windows.Forms.Padding(0);
            this.dgvSchedules.MultiSelect = false;
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.ReadOnly = true;
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.RowHeadersWidth = 51;
            this.dgvSchedules.RowTemplate.Height = 58;
            this.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSchedules.Size = new System.Drawing.Size(1069, 265);
            this.dgvSchedules.TabIndex = 2;
            // 
            // classColumn
            // 
            this.classColumn.DataPropertyName = "ClassText";
            this.classColumn.FillWeight = 164F;
            this.classColumn.HeaderText = "Class & Section";
            this.classColumn.MinimumWidth = 150;
            this.classColumn.Name = "classColumn";
            this.classColumn.ReadOnly = true;
            // 
            // timeColumn
            // 
            this.timeColumn.DataPropertyName = "TimeText";
            this.timeColumn.FillWeight = 114F;
            this.timeColumn.HeaderText = "Time Slot";
            this.timeColumn.MinimumWidth = 105;
            this.timeColumn.Name = "timeColumn";
            this.timeColumn.ReadOnly = true;
            // 
            // requiredTypeColumn
            // 
            this.requiredTypeColumn.DataPropertyName = "RequiredType";
            this.requiredTypeColumn.HeaderText = "Required Type";
            this.requiredTypeColumn.MinimumWidth = 95;
            this.requiredTypeColumn.Name = "requiredTypeColumn";
            this.requiredTypeColumn.ReadOnly = true;
            // 
            // assignedRoomColumn
            // 
            this.assignedRoomColumn.DataPropertyName = "AssignedRoom";
            this.assignedRoomColumn.FillWeight = 94F;
            this.assignedRoomColumn.HeaderText = "Assigned Room";
            this.assignedRoomColumn.MinimumWidth = 90;
            this.assignedRoomColumn.Name = "assignedRoomColumn";
            this.assignedRoomColumn.ReadOnly = true;
            // calendarActionColumn
            this.calendarActionColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.calendarActionColumn.FillWeight = 90F;
            this.calendarActionColumn.HeaderText = "Actions";
            this.calendarActionColumn.MinimumWidth = 90;
            this.calendarActionColumn.Name = "calendarActionColumn";
            this.calendarActionColumn.ReadOnly = true;
            this.calendarActionColumn.Text = "View Calendar";
            this.calendarActionColumn.UseColumnTextForButtonValue = true;
            // 
            // pnlAssignRoom
            // 
            this.pnlAssignRoom.BackColor = System.Drawing.Color.White;
            this.pnlAssignRoom.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.pnlAssignRoom.Controls.Add(this.lblSelectedClass);
            this.pnlAssignRoom.Controls.Add(this.lblAssignmentTitle);
            this.pnlAssignRoom.Controls.Add(this.lblSelectedSlot);
            this.pnlAssignRoom.Controls.Add(this.assignmentDivider);
            this.pnlAssignRoom.Controls.Add(this.roomChoices);
            this.pnlAssignRoom.Controls.Add(this.btnAssignRoom);
            this.pnlAssignRoom.CornerRadius = 9;
            this.pnlAssignRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAssignRoom.Location = new System.Drawing.Point(1095, 4);
            this.pnlAssignRoom.Margin = new System.Windows.Forms.Padding(0);
            this.pnlAssignRoom.Name = "pnlAssignRoom";
            this.pnlAssignRoom.Padding = new System.Windows.Forms.Padding(16);
            this.pnlAssignRoom.Size = new System.Drawing.Size(740, 441);
            this.pnlAssignRoom.TabIndex = 1;
            // 
            // lblSelectedClass
            // 
            this.lblSelectedClass.AutoEllipsis = true;
            this.lblSelectedClass.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.lblSelectedClass.Location = new System.Drawing.Point(20, 22);
            this.lblSelectedClass.Name = "lblSelectedClass";
            this.lblSelectedClass.Size = new System.Drawing.Size(353, 18);
            this.lblSelectedClass.TabIndex = 0;
            this.lblSelectedClass.Text = "CS 402  •  BSCS-4A";
            // 
            // lblAssignmentTitle
            // 
            this.lblAssignmentTitle.AutoEllipsis = true;
            this.lblAssignmentTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAssignmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.lblAssignmentTitle.Location = new System.Drawing.Point(20, 44);
            this.lblAssignmentTitle.Name = "lblAssignmentTitle";
            this.lblAssignmentTitle.Size = new System.Drawing.Size(353, 23);
            this.lblAssignmentTitle.TabIndex = 1;
            this.lblAssignmentTitle.Text = "Assign Classroom / Laboratory";
            // 
            // lblSelectedSlot
            // 
            this.lblSelectedSlot.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSelectedSlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblSelectedSlot.Location = new System.Drawing.Point(20, 69);
            this.lblSelectedSlot.Name = "lblSelectedSlot";
            this.lblSelectedSlot.Size = new System.Drawing.Size(353, 37);
            this.lblSelectedSlot.TabIndex = 2;
            this.lblSelectedSlot.Text = "Needs Computer Lab · Min 38 seats · Mon/Wed 01:00–02:30 PM";
            // 
            // assignmentDivider
            // 
            this.assignmentDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.assignmentDivider.Location = new System.Drawing.Point(20, 112);
            this.assignmentDivider.Name = "assignmentDivider";
            this.assignmentDivider.Size = new System.Drawing.Size(353, 1);
            this.assignmentDivider.TabIndex = 3;
            // 
            // roomChoices
            // 
            this.roomChoices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.roomChoices.AutoScroll = true;
            this.roomChoices.BackColor = System.Drawing.Color.White;
            this.roomChoices.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.roomChoices.Location = new System.Drawing.Point(20, 128);
            this.roomChoices.Margin = new System.Windows.Forms.Padding(0);
            this.roomChoices.Name = "roomChoices";
            this.roomChoices.Size = new System.Drawing.Size(700, 236);
            this.roomChoices.TabIndex = 4;
            this.roomChoices.WrapContents = false;
            // 
            // btnAssignRoom
            // 
            this.btnAssignRoom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAssignRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAssignRoom.FlatAppearance.BorderSize = 0;
            this.btnAssignRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignRoom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAssignRoom.ForeColor = System.Drawing.Color.White;
            this.btnAssignRoom.Location = new System.Drawing.Point(20, 384);
            this.btnAssignRoom.Name = "btnAssignRoom";
            this.btnAssignRoom.Size = new System.Drawing.Size(700, 36);
            this.btnAssignRoom.TabIndex = 5;
            this.btnAssignRoom.Text = "Confirm Room Assignment";
            this.btnAssignRoom.UseVisualStyleBackColor = false;
            // 
            // RegistrarRoomAssignmentControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.contentLayout);
            this.Name = "RegistrarRoomAssignmentControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.contentLayout.ResumeLayout(false);
            this.scheduleCard.ResumeLayout(false);
            this.scheduleLayout.ResumeLayout(false);
            this.toolbarLayout.ResumeLayout(false);
            this.toolbarLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.pnlAssignRoom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

#region Presentation and responsive layout
        private void ConfigureScheduleViewFilter()
        {
            scheduleViewFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            scheduleViewFilter.Name = "scheduleViewFilter";
            scheduleViewFilter.TabIndex = 2;
            scheduleViewFilter.Font = new Font("Segoe UI", 8.5F);
            scheduleViewFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            scheduleViewFilter.Margin = new Padding(0, 0, 12, 0);
            scheduleViewFilter.Items.AddRange(new object[] { "Weekly view", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            scheduleViewFilter.SelectedIndex = 0;
            scheduleViewFilter.SelectedIndexChanged += (sender, e) => BindSchedules();
            availabilityCalendarButton.Text = "Room Calendar";
            availabilityCalendarButton.Name = "availabilityCalendarButton";
            availabilityCalendarButton.TabIndex = 3;
            availabilityCalendarButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            availabilityCalendarButton.Margin = Padding.Empty;
            availabilityCalendarButton.Height = 30;
            availabilityCalendarButton.FlatStyle = FlatStyle.Flat;
            availabilityCalendarButton.FlatAppearance.BorderSize = 1;
            availabilityCalendarButton.FlatAppearance.BorderColor = Color.FromArgb(193, 207, 204);
            availabilityCalendarButton.BackColor = Color.White;
            availabilityCalendarButton.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            availabilityCalendarButton.Click += (sender, e) => ShowAvailabilityCalendar();
            toolbarLayout.SuspendLayout();
            toolbarLayout.ColumnCount = 4;
            toolbarLayout.RowCount = 2;
            toolbarLayout.Padding = new Padding(16, 10, 16, 10);
            toolbarLayout.ColumnStyles.Clear();
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            toolbarLayout.RowStyles.Clear();
            toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            toolbarLayout.SetCellPosition(txtSearch, new TableLayoutPanelCellPosition(0, 0));
            toolbarLayout.SetColumnSpan(txtSearch, 2);
            toolbarLayout.SetCellPosition(lblRoomCount, new TableLayoutPanelCellPosition(2, 0));
            toolbarLayout.SetColumnSpan(lblRoomCount, 2);
            toolbarLayout.SetCellPosition(cboClassFilter, new TableLayoutPanelCellPosition(0, 1));
            toolbarLayout.Controls.Add(scheduleViewFilter, 1, 1);
            toolbarLayout.Controls.Add(availabilityCalendarButton, 2, 1);
            toolbarLayout.SetColumnSpan(availabilityCalendarButton, 2);
            txtSearch.Dock = DockStyle.None;
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboClassFilter.Dock = DockStyle.None;
            cboClassFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboClassFilter.Margin = new Padding(0, 0, 12, 0);
            lblRoomCount.AutoEllipsis = true;
            toolbarLayout.ResumeLayout(true);
        }

        private void LayoutAssignmentPanel()
        {
            const int inset = 20;
            int width = Math.Max(1, pnlAssignRoom.ClientSize.Width - inset * 2);
            lblSelectedClass.SetBounds(inset, 22, width, 18);
            lblAssignmentTitle.SetBounds(inset, 44, width, 23);
            lblSelectedSlot.SetBounds(inset, 69, width, 37);
            assignmentDivider.SetBounds(inset, 112, width, 1);
            int buttonTop = Math.Max(200, pnlAssignRoom.ClientSize.Height - inset - 36);
            btnAssignRoom.SetBounds(inset, buttonTop, width, 36);
            roomChoices.SetBounds(inset, 128, width, Math.Max(1, buttonTop - 144));
            ResizeRoomCards();
        }

        private int RoomCardWidth()
        {
            return Math.Max(1, roomChoices.Width - roomChoices.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 2);
        }

        private void ResizeRoomCards()
        {
            roomChoices.SuspendLayout();
            int width = RoomCardWidth();
            foreach (Control card in roomChoices.Controls)
                card.Width = width;
            roomChoices.ResumeLayout(true);
        }

        private void ConfigureControls()
        {
            cboClassFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboClassFilter.SelectedIndex = 0;
            dgvSchedules.AutoGenerateColumns = false;
            dgvSchedules.AllowUserToAddRows = false;
            dgvSchedules.AllowUserToDeleteRows = false;
            dgvSchedules.AllowUserToResizeRows = false;
            dgvSchedules.ReadOnly = true;
            dgvSchedules.RowHeadersVisible = false;
            dgvSchedules.MultiSelect = false;
            dgvSchedules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedules.RowTemplate.Height = 58;
            dgvSchedules.ColumnHeadersHeight = 58;
            dgvSchedules.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvSchedules.ColumnHeadersDefaultCellStyle.BackColor;
            dgvSchedules.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvSchedules.ColumnHeadersDefaultCellStyle.ForeColor;
            dgvSchedules.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvSchedules.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 246, 244);
            dgvSchedules.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 40, 39);
            btnAssignRoom.Enabled = false;
        }

        private RoundedPanel CreateRoomCard(RoomChoice choice, bool selected)
        {
            int cardWidth = RoomCardWidth();
            int badgeWidth = choice.Status == "Ineligible" ? 74 : choice.Status == "Occupied" ? 66 : 48;
            Color cardBack = choice.IsEligible && !choice.HasConflict ? Color.White : Color.FromArgb(241, 244, 243);
            var card = new RoundedPanel
            {
                BackColor = cardBack,
                BorderColor = selected ? Color.FromArgb(0, 75, 69) : Color.FromArgb(193, 207, 204),
                CornerRadius = 8,
                Margin = new Padding(0, 0, 0, 8),
                Padding = Padding.Empty,
                Size = new Size(cardWidth, 68),
                Tag = choice.Room,
                Cursor = choice.IsEligible && !choice.HasConflict ? Cursors.Hand : Cursors.Default
            };
            var radio = new RadioButton
            {
                Checked = selected,
                Enabled = choice.IsEligible && !choice.HasConflict,
                Location = new Point(10, 23),
                Size = new Size(20, 20),
                TabStop = choice.IsEligible && !choice.HasConflict,
                Cursor = Cursors.Hand
            };
            var name = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                Font = new Font("Consolas", 8F, FontStyle.Bold),
                ForeColor = choice.IsEligible ? Color.FromArgb(31, 40, 39) : Color.FromArgb(86, 96, 94),
                Location = new Point(40, 10),
                Size = new Size(cardWidth - badgeWidth - 54, 18),
                Text = (choice.Room.Name ?? "") + "  •  " + (choice.Room.RoomType ?? "Room") + (string.IsNullOrWhiteSpace(choice.Room.Building) ? "" : " · " + choice.Room.Building)
            };
            var detail = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Location = new Point(40, 31),
                Size = new Size(cardWidth - badgeWidth - 54, 30),
                Text = choice.Detail
            };
            Color badgeBack;
            Color badgeFore;
            if (choice.Status == "Open")
            {
                badgeBack = Color.FromArgb(218, 250, 231);
                badgeFore = Color.FromArgb(21, 91, 55);
            }
            else if (choice.Status == "Occupied")
            {
                badgeBack = Color.FromArgb(255, 241, 204);
                badgeFore = Color.FromArgb(128, 78, 9);
            }
            else
            {
                badgeBack = Color.FromArgb(231, 235, 234);
                badgeFore = Color.FromArgb(68, 78, 76);
            }

            var statusBadge = new RoundedPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = badgeBack,
                BorderColor = badgeBack,
                CornerRadius = 10,
                Location = new Point(cardWidth - badgeWidth - 10, 23),
                Padding = Padding.Empty,
                Size = new Size(badgeWidth, 20)
            };
            var status = new Label
            {
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                ForeColor = badgeFore,
                Text = choice.Status,
                TextAlign = ContentAlignment.MiddleCenter
            };
            statusBadge.Controls.Add(status);
            card.Controls.Add(radio);
            card.Controls.Add(name);
            card.Controls.Add(detail);
            card.Controls.Add(statusBadge);
            if (choice.IsEligible && !choice.HasConflict)
            {
                card.Click += (sender, e) => SelectRoom(choice.Room);
                radio.Click += (sender, e) => SelectRoom(choice.Room);
                name.Click += (sender, e) => SelectRoom(choice.Room);
                detail.Click += (sender, e) => SelectRoom(choice.Room);
                statusBadge.Click += (sender, e) => SelectRoom(choice.Room);
                status.Click += (sender, e) => SelectRoom(choice.Room);
            }

            return card;
        }

        private void PaintScheduleCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvSchedules.Rows.Count)
                return;
            var item = dgvSchedules.Rows[e.RowIndex].DataBoundItem as ScheduleGridRow;
            if (item == null)
                return;
            if (e.ColumnIndex != 0 && e.ColumnIndex != 3 && e.ColumnIndex != dgvSchedules.Columns["calendarActionColumn"].Index)
                return;
            bool selected = dgvSchedules.Rows[e.RowIndex].Selected;
            Color back = selected ? Color.FromArgb(238, 246, 244) : Color.White;
            using (var backBrush = new SolidBrush(back))
                e.Graphics.FillRectangle(backBrush, e.CellBounds);
            if (e.ColumnIndex == dgvSchedules.Columns["calendarActionColumn"].Index)
            {
                int buttonWidth = Math.Max(1, Math.Min(132, e.CellBounds.Width - 16));
                int buttonHeight = Math.Max(1, Math.Min(34, e.CellBounds.Height - 12));
                var button = new Rectangle(
                    e.CellBounds.Left + (e.CellBounds.Width - buttonWidth) / 2,
                    e.CellBounds.Top + (e.CellBounds.Height - buttonHeight) / 2,
                    buttonWidth,
                    buttonHeight);
                bool hovered = e.RowIndex == hoveredCalendarRow;
                Color buttonFill = hovered ? Color.FromArgb(225, 241, 237) : Color.FromArgb(248, 251, 250);
                Color buttonBorder = hovered ? Color.FromArgb(11, 83, 69) : Color.FromArgb(183, 207, 201);
                GraphicsState graphicsState = e.Graphics.Save();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundedButtonPath(button, 8))
                using (var fill = new SolidBrush(buttonFill))
                using (var border = new Pen(buttonBorder))
                using (var font = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                {
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(border, path);
                    TextRenderer.DrawText(e.Graphics, "View Calendar", font, button,
                        Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                }
                e.Graphics.Restore(graphicsState);
                using (var rowLine = new Pen(Color.FromArgb(210, 220, 218)))
                    e.Graphics.DrawLine(rowLine, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                e.Handled = true;
                return;
            }
            if (e.ColumnIndex == 0)
            {
                using (var primaryFont = new Font("Consolas", 7.5F, FontStyle.Bold))
                using (var detailFont = new Font("Segoe UI", 7F))
                using (var primaryBrush = new SolidBrush(Color.FromArgb(0, 75, 69)))
                using (var detailBrush = new SolidBrush(Color.FromArgb(77, 91, 89)))
                {
                    float x = e.CellBounds.Left + 9;
                    float y = e.CellBounds.Top + 10;
                    e.Graphics.DrawString(item.ClassText, primaryFont, primaryBrush, x, y);
                    e.Graphics.DrawString(item.ClassDetail, detailFont, detailBrush, x, y + 20);
                }
            }
            else
            {
                string text = string.IsNullOrWhiteSpace(item.Schedule.Room) ? "Unassigned" : item.Schedule.Room;
                bool unassigned = string.IsNullOrWhiteSpace(item.Schedule.Room);
                Color fill = unassigned ? Color.FromArgb(255, 241, 204) : Color.FromArgb(218, 250, 231);
                Color fore = unassigned ? Color.FromArgb(128, 78, 9) : Color.FromArgb(21, 91, 55);
                using (var font = new Font("Segoe UI", 7F, FontStyle.Bold))
                using (var brush = new SolidBrush(fill))
                using (var textBrush = new SolidBrush(fore))
                {
                    SizeF measured = e.Graphics.MeasureString(text, font);
                    int width = Math.Min(e.CellBounds.Width - 10, Math.Max(52, (int)Math.Ceiling(measured.Width) + 14));
                    var badge = new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - width) / 2, e.CellBounds.Top + (e.CellBounds.Height - 21) / 2, width, 21);
                    DrawBadge(e.Graphics, badge, fill);
                    using (var format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                        Trimming = StringTrimming.EllipsisCharacter
                    }

                    )
                        e.Graphics.DrawString(text, font, textBrush, badge, format);
                }
            }

            using (var pen = new Pen(Color.FromArgb(210, 220, 218)))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            e.Handled = true;
        }

        private static GraphicsPath RoundedButtonPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void DrawBadge(Graphics graphics, Rectangle bounds, Color color)
        {
            int diameter = bounds.Height;
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 90, 180);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 180);
                path.CloseFigure();
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.SmoothingMode = SmoothingMode.Default;
            }
        }

#endregion
        private void InitializeRoomAssignmentAppearance()
        {
            ConfigureScheduleViewFilter();
            pnlAssignRoom.SizeChanged += (sender, e) => LayoutAssignmentPanel();
            roomChoices.SizeChanged += (sender, e) => ResizeRoomCards();
            LayoutAssignmentPanel();
        }

        private partial class RoomAvailabilityCalendarDialog
        {
            private readonly ComboBox roomSelector = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            private readonly Panel calendarCanvas = new CalendarCanvasPanel();
            private readonly Panel calendarScrollPanel = new Panel();
            private readonly ToolTip calendarToolTip = new ToolTip { InitialDelay = 250, ReshowDelay = 100, AutoPopDelay = 15000 };
            private Label calendarRoomInfo;

            protected override void Dispose(bool disposing)
            {
                if (disposing) calendarToolTip.Dispose();
                base.Dispose(disposing);
            }

            private sealed class CalendarCanvasPanel : Panel
            {
                public CalendarCanvasPanel() { DoubleBuffered = true; ResizeRedraw = true; }
            }

            private void ResizeCalendarCanvas()
            {
                int width = Math.Max(900, calendarScrollPanel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
                int rows = (CalendarLastMinute - CalendarFirstMinute) / 30;
                calendarCanvas.Size = new Size(width, CalendarHeaderHeight + rows * CalendarRowHeight + CalendarRowHeight / 2 + 8);
                calendarCanvas.Invalidate();
            }

            private void PaintRoomCalendar(object sender, PaintEventArgs e)
            {
                Graphics graphics = e.Graphics;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int rows = (CalendarLastMinute - CalendarFirstMinute) / 30;
                int dayWidth = Math.Max(1, (calendarCanvas.ClientSize.Width - CalendarLeftGutter - 1) / days.Length);
                int right = CalendarLeftGutter + dayWidth * days.Length;
                using (var headerBrush = new SolidBrush(Color.FromArgb(241, 244, 243)))
                using (var gridPen = new Pen(Color.FromArgb(218, 226, 224)))
                using (var dayFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                using (var timeFont = new Font("Segoe UI", 7F))
                {
                    graphics.FillRectangle(headerBrush, CalendarLeftGutter, 0, right - CalendarLeftGutter, CalendarHeaderHeight);
                    for (int day = 0; day < days.Length; day++)
                    {
                        int x = CalendarLeftGutter + day * dayWidth;
                        TextRenderer.DrawText(graphics, days[day], dayFont, new Rectangle(x + 3, 0, dayWidth - 6, CalendarHeaderHeight), Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                        graphics.DrawLine(gridPen, x, 0, x, CalendarHeaderHeight + rows * CalendarRowHeight);
                    }
                    graphics.DrawLine(gridPen, right, 0, right, CalendarHeaderHeight + rows * CalendarRowHeight);
                    graphics.DrawLine(gridPen, CalendarLeftGutter, CalendarHeaderHeight, right, CalendarHeaderHeight);
                    for (int row = 0; row <= rows; row++)
                    {
                        int y = CalendarHeaderHeight + row * CalendarRowHeight;
                        string time = FormatTime(TimeSpan.FromMinutes(CalendarFirstMinute + row * 30));
                        TextRenderer.DrawText(graphics, time, timeFont, new Rectangle(0, y - CalendarRowHeight / 2, CalendarLeftGutter - 8, CalendarRowHeight), Color.FromArgb(77, 91, 89), TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                        graphics.DrawLine(gridPen, CalendarLeftGutter, y, right, y);
                    }
                }
                foreach (CalendarMeeting meeting in CalendarMeetings()) DrawCalendarMeeting(graphics, meeting);
            }

            private void DrawCalendarMeeting(Graphics graphics, CalendarMeeting meeting)
            {
                Rectangle bounds = meeting.Bounds;
                if (bounds.Width < 3 || bounds.Height < 3) return;
                int radius = Math.Max(1, Math.Min(7, Math.Min(bounds.Width, bounds.Height) / 2));
                using (var path = RoundedButtonPath(bounds, radius))
                using (var brush = new SolidBrush(Color.FromArgb(218, 250, 231)))
                using (var border = new Pen(Color.FromArgb(71, 166, 110)))
                {
                    graphics.FillPath(brush, path);
                    graphics.DrawPath(border, path);
                }
                bool compact = bounds.Height < 34;
                string text = meeting.Schedule.SubjectCode + " · " + meeting.Schedule.Section;
                if (!compact) text += "\n" + FormatTime(meeting.Schedule.StartTime) + "–" + FormatTime(meeting.Schedule.EndTime);
                using (var font = new Font("Segoe UI", compact ? 6.25F : 7F, FontStyle.Bold))
                    TextRenderer.DrawText(graphics, text, font, new Rectangle(bounds.X + 4, bounds.Y + 1, Math.Max(1, bounds.Width - 8), bounds.Height - 2), Color.FromArgb(21, 91, 55), TextFormatFlags.Left | TextFormatFlags.EndEllipsis | (compact ? TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine : TextFormatFlags.Top | TextFormatFlags.WordBreak));
            }

            private void InitializeCalendarAppearance()
            {
                Text = "Room Availability Calendar";
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(1080, 720);
                MinimumSize = new Size(820, 540);
                Font = new Font("Segoe UI", 9F);
                BackColor = Color.White;
                ShowInTaskbar = false;
                Padding = new Padding(10);
                var header = new Panel { Dock = DockStyle.Top, Height = 110 };
                var title = new Label
                {
                    Text = "Room Availability Calendar", Location = new Point(8, 6), Size = new Size(600, 30),
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(31, 40, 39)
                };
                calendarRoomInfo = new Label
                {
                    Location = new Point(10, 39), Size = new Size(950, 24), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                    ForeColor = Color.FromArgb(77, 91, 89), AutoEllipsis = true
                };
                var roomLabel = new Label { Text = "Room:", Location = new Point(10, 74), AutoSize = true };
                roomSelector.SetBounds(60, 70, 480, 28);
                roomSelector.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                roomSelector.DropDownWidth = 480;
                roomSelector.DisplayMember = "DisplayName";
                roomSelector.ValueMember = "RoomId";
                header.Controls.Add(title);
                header.Controls.Add(calendarRoomInfo);
                header.Controls.Add(roomLabel);
                header.Controls.Add(roomSelector);
                header.Resize += (s, e) =>
                {
                    roomSelector.Width = Math.Max(200, Math.Min(600, header.ClientSize.Width - 76));
                    calendarRoomInfo.Width = Math.Max(200, header.ClientSize.Width - 20);
                    title.Width = Math.Max(200, header.ClientSize.Width - 16);
                };
                calendarScrollPanel.Name = "calendarScrollPanel";
                calendarScrollPanel.Dock = DockStyle.Fill;
                calendarScrollPanel.AutoScroll = true;
                calendarScrollPanel.BackColor = Color.White;
                calendarScrollPanel.BorderStyle = BorderStyle.FixedSingle;
                calendarCanvas.Name = "calendarCanvas";
                calendarCanvas.BackColor = Color.White;
                calendarCanvas.Location = Point.Empty;
                calendarCanvas.Paint += PaintRoomCalendar;
                calendarCanvas.MouseMove += CalendarMouseMove;
                calendarCanvas.MouseLeave += (s, e) => calendarToolTip.SetToolTip(calendarCanvas, null);
                calendarScrollPanel.Controls.Add(calendarCanvas);
                calendarScrollPanel.Resize += (s, e) => ResizeCalendarCanvas();
                var footer = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(0, 10, 0, 0) };
                var close = AdminPageStyle.Button("Close", true);
                close.Dock = DockStyle.Right;
                close.Width = 100;
                close.DialogResult = DialogResult.Cancel;
                footer.Controls.Add(new Label { Text = "Empty time slots are available. Hover over a class for details.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(77, 91, 89) });
                footer.Controls.Add(close);
                Controls.Add(calendarScrollPanel);
                Controls.Add(footer);
                Controls.Add(header);
                roomSelector.SelectedIndexChanged += (s, e) => BindCalendar();
                roomSelector.DataSource = rooms;
                CancelButton = close;
                ResizeCalendarCanvas();
            }
        }

        private readonly ComboBox scheduleViewFilter = new ComboBox();
        private readonly Button availabilityCalendarButton = new Button();
    }
}
