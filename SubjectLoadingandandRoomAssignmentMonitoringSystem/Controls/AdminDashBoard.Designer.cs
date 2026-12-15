using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class DashBoard
    {
        private IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.page = new System.Windows.Forms.TableLayoutPanel();
            this.metrics = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblDescription1 = new System.Windows.Forms.Label();
            this.lblNumber1 = new System.Windows.Forms.Label();
            this.panel3 = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblDescription2 = new System.Windows.Forms.Label();
            this.lblNumber2 = new System.Windows.Forms.Label();
            this.panel4 = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblDescription3 = new System.Windows.Forms.Label();
            this.lblNumber3 = new System.Windows.Forms.Label();
            this.panel5 = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblDescription4 = new System.Windows.Forms.Label();
            this.lblNumber4 = new System.Windows.Forms.Label();
            this.summary = new System.Windows.Forms.TableLayoutPanel();
            this.lblCatalogSummary = new System.Windows.Forms.Label();
            this.lblRoomsSummary = new System.Windows.Forms.Label();
            this.lblSchedulesSummary = new System.Windows.Forms.Label();
            this.lower = new System.Windows.Forms.TableLayoutPanel();
            this.activityPanel = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.activityGrid = new System.Windows.Forms.DataGridView();
            this.Event = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Details = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.When = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.activityTitle = new System.Windows.Forms.Label();
            this.panel1 = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.lblNotification = new System.Windows.Forms.Label();
            this.lblAlertRooms = new System.Windows.Forms.Label();
            this.lblAlertRoomsDetail = new System.Windows.Forms.Label();
            this.lblAlertSubjects = new System.Windows.Forms.Label();
            this.lblAlertSubjectsDetail = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.quickActionCreate = new System.Windows.Forms.Button();
            this.quickActionTerm = new System.Windows.Forms.Button();
            this.quickActionPolicy = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Room = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Classes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Hours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Utilization = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTerm = new System.Windows.Forms.Label();
            this.cmbTerm = new System.Windows.Forms.ComboBox();
            this.lblRoomUtilizationThisWeek = new System.Windows.Forms.Label();
            this.lblConflict = new System.Windows.Forms.Label();
            this.lblDownload = new System.Windows.Forms.Label();
            this.lblRequest = new System.Windows.Forms.Label();
            this.lblAccounts = new System.Windows.Forms.Label();
            this.lblDescreption1 = new System.Windows.Forms.Label();
            this.lblDescreption2 = new System.Windows.Forms.Label();
            this.lblDescreption3 = new System.Windows.Forms.Label();
            this.lblDescreption4 = new System.Windows.Forms.Label();
            this.page.SuspendLayout();
            this.metrics.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.summary.SuspendLayout();
            this.lower.SuspendLayout();
            this.activityPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.activityGrid)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // page
            // 
            this.page.BackColor = this.BackColor;
            this.page.ColumnCount = 1;
            this.page.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.Controls.Add(this.metrics, 0, 0);
            this.page.Controls.Add(this.summary, 0, 1);
            this.page.Controls.Add(this.lower, 0, 2);
            this.page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.page.Location = new System.Drawing.Point(0, 0);
            this.page.Name = "page";
            this.page.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.page.RowCount = 3;
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 131F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.Size = new System.Drawing.Size(1275, 701);
            this.page.TabIndex = 0;
            this.page.Paint += new System.Windows.Forms.PaintEventHandler(this.page_Paint);
            // 
            // metrics
            // 
            this.metrics.BackColor = this.BackColor;
            this.metrics.ColumnCount = 4;
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.Controls.Add(this.panel2, 0, 0);
            this.metrics.Controls.Add(this.panel3, 1, 0);
            this.metrics.Controls.Add(this.panel4, 2, 0);
            this.metrics.Controls.Add(this.panel5, 3, 0);
            this.metrics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metrics.Location = new System.Drawing.Point(3, 3);
            this.metrics.Name = "metrics";
            this.metrics.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.metrics.RowCount = 1;
            this.metrics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.metrics.Size = new System.Drawing.Size(1269, 125);
            this.metrics.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.panel2.Controls.Add(this.lblDescription1);
            this.panel2.Controls.Add(this.lblNumber1);
            this.panel2.CornerRadius = 9;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(16, 12, 12, 8);
            this.panel2.Size = new System.Drawing.Size(305, 113);
            this.panel2.TabIndex = 0;
            // 
            // lblDescription1
            // 
            this.lblDescription1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblDescription1.Location = new System.Drawing.Point(16, 12);
            this.lblDescription1.Name = "lblDescription1";
            this.lblDescription1.Size = new System.Drawing.Size(180, 22);
            this.lblDescription1.TabIndex = 0;
            this.lblDescription1.Text = "Total Users";
            // 
            // lblNumber1
            // 
            this.lblNumber1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumber1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblNumber1.Location = new System.Drawing.Point(16, 42);
            this.lblNumber1.Name = "lblNumber1";
            this.lblNumber1.Size = new System.Drawing.Size(130, 45);
            this.lblNumber1.TabIndex = 1;
            this.lblNumber1.Text = "—";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.panel3.Controls.Add(this.lblDescription2);
            this.panel3.Controls.Add(this.lblNumber2);
            this.panel3.CornerRadius = 9;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(317, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(16, 12, 12, 8);
            this.panel3.Size = new System.Drawing.Size(305, 113);
            this.panel3.TabIndex = 1;
            // 
            // lblDescription2
            // 
            this.lblDescription2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblDescription2.Location = new System.Drawing.Point(16, 12);
            this.lblDescription2.Name = "lblDescription2";
            this.lblDescription2.Size = new System.Drawing.Size(180, 22);
            this.lblDescription2.TabIndex = 0;
            this.lblDescription2.Text = "Faculty Members";
            // 
            // lblNumber2
            // 
            this.lblNumber2.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumber2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblNumber2.Location = new System.Drawing.Point(16, 42);
            this.lblNumber2.Name = "lblNumber2";
            this.lblNumber2.Size = new System.Drawing.Size(130, 45);
            this.lblNumber2.TabIndex = 1;
            this.lblNumber2.Text = "—";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.panel4.Controls.Add(this.lblDescription3);
            this.panel4.Controls.Add(this.lblNumber3);
            this.panel4.CornerRadius = 9;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(634, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(16, 12, 12, 8);
            this.panel4.Size = new System.Drawing.Size(305, 113);
            this.panel4.TabIndex = 2;
            // 
            // lblDescription3
            // 
            this.lblDescription3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblDescription3.Location = new System.Drawing.Point(16, 12);
            this.lblDescription3.Name = "lblDescription3";
            this.lblDescription3.Size = new System.Drawing.Size(180, 22);
            this.lblDescription3.TabIndex = 0;
            this.lblDescription3.Text = "Departments";
            // 
            // lblNumber3
            // 
            this.lblNumber3.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumber3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblNumber3.Location = new System.Drawing.Point(16, 42);
            this.lblNumber3.Name = "lblNumber3";
            this.lblNumber3.Size = new System.Drawing.Size(130, 45);
            this.lblNumber3.TabIndex = 1;
            this.lblNumber3.Text = "—";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.panel5.Controls.Add(this.lblDescription4);
            this.panel5.Controls.Add(this.lblNumber4);
            this.panel5.CornerRadius = 9;
            this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel5.Location = new System.Drawing.Point(951, 0);
            this.panel5.Margin = new System.Windows.Forms.Padding(0);
            this.panel5.Name = "panel5";
            this.panel5.Padding = new System.Windows.Forms.Padding(16, 12, 12, 8);
            this.panel5.Size = new System.Drawing.Size(318, 113);
            this.panel5.TabIndex = 3;
            // 
            // lblDescription4
            // 
            this.lblDescription4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.lblDescription4.Location = new System.Drawing.Point(16, 12);
            this.lblDescription4.Name = "lblDescription4";
            this.lblDescription4.Size = new System.Drawing.Size(180, 22);
            this.lblDescription4.TabIndex = 0;
            this.lblDescription4.Text = "Active Terms";
            // 
            // lblNumber4
            // 
            this.lblNumber4.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblNumber4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblNumber4.Location = new System.Drawing.Point(16, 42);
            this.lblNumber4.Name = "lblNumber4";
            this.lblNumber4.Size = new System.Drawing.Size(130, 45);
            this.lblNumber4.TabIndex = 1;
            this.lblNumber4.Text = "—";
            // 
            // summary
            // 
            this.summary.BackColor = this.BackColor;
            this.summary.ColumnCount = 3;
            this.summary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.summary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.summary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.334F));
            this.summary.Controls.Add(this.lblCatalogSummary, 0, 0);
            this.summary.Controls.Add(this.lblRoomsSummary, 1, 0);
            this.summary.Controls.Add(this.lblSchedulesSummary, 2, 0);
            this.summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summary.Location = new System.Drawing.Point(3, 134);
            this.summary.Name = "summary";
            this.summary.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.summary.RowCount = 1;
            this.summary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.summary.Size = new System.Drawing.Size(1269, 144);
            this.summary.TabIndex = 1;
            this.summary.Paint += new System.Windows.Forms.PaintEventHandler(this.summary_Paint);
            // 
            // lblCatalogSummary
            // 
            this.lblCatalogSummary.BackColor = System.Drawing.Color.White;
            this.lblCatalogSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCatalogSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCatalogSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.lblCatalogSummary.Location = new System.Drawing.Point(0, 0);
            this.lblCatalogSummary.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblCatalogSummary.Name = "lblCatalogSummary";
            this.lblCatalogSummary.Padding = new System.Windows.Forms.Padding(14, 12, 6, 6);
            this.lblCatalogSummary.Size = new System.Drawing.Size(410, 124);
            this.lblCatalogSummary.TabIndex = 0;
            this.lblCatalogSummary.Text = "Catalog Subjects\n—";
            this.lblCatalogSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRoomsSummary
            // 
            this.lblRoomsSummary.BackColor = System.Drawing.Color.White;
            this.lblRoomsSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoomsSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRoomsSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.lblRoomsSummary.Location = new System.Drawing.Point(422, 0);
            this.lblRoomsSummary.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.lblRoomsSummary.Name = "lblRoomsSummary";
            this.lblRoomsSummary.Padding = new System.Windows.Forms.Padding(14, 12, 6, 6);
            this.lblRoomsSummary.Size = new System.Drawing.Size(410, 124);
            this.lblRoomsSummary.TabIndex = 1;
            this.lblRoomsSummary.Text = "Campus Rooms\n—";
            this.lblRoomsSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSchedulesSummary
            // 
            this.lblSchedulesSummary.BackColor = System.Drawing.Color.White;
            this.lblSchedulesSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSchedulesSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSchedulesSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.lblSchedulesSummary.Location = new System.Drawing.Point(844, 0);
            this.lblSchedulesSummary.Margin = new System.Windows.Forms.Padding(0);
            this.lblSchedulesSummary.Name = "lblSchedulesSummary";
            this.lblSchedulesSummary.Padding = new System.Windows.Forms.Padding(14, 12, 6, 6);
            this.lblSchedulesSummary.Size = new System.Drawing.Size(425, 124);
            this.lblSchedulesSummary.TabIndex = 2;
            this.lblSchedulesSummary.Text = "Active Schedules\n—";
            this.lblSchedulesSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSchedulesSummary.Click += new System.EventHandler(this.lblSchedulesSummary_Click);
            // 
            // lower
            // 
            this.lower.BackColor = this.BackColor;
            this.lower.ColumnCount = 2;
            this.lower.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.lower.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.lower.Controls.Add(this.activityPanel, 0, 0);
            this.lower.Controls.Add(this.panel1, 1, 0);
            this.lower.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lower.Location = new System.Drawing.Point(3, 284);
            this.lower.Name = "lower";
            this.lower.RowCount = 1;
            this.lower.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.lower.Size = new System.Drawing.Size(1269, 402);
            this.lower.TabIndex = 2;
            this.lower.Paint += new System.Windows.Forms.PaintEventHandler(this.lower_Paint);
            // 
            // activityPanel
            // 
            this.activityPanel.BackColor = System.Drawing.Color.White;
            this.activityPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.activityPanel.Controls.Add(this.activityGrid);
            this.activityPanel.Controls.Add(this.activityTitle);
            this.activityPanel.CornerRadius = 9;
            this.activityPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.activityPanel.Location = new System.Drawing.Point(0, 0);
            this.activityPanel.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.activityPanel.Name = "activityPanel";
            this.activityPanel.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.activityPanel.Size = new System.Drawing.Size(774, 459);
            this.activityPanel.TabIndex = 0;
            // 
            // activityGrid
            // 
            this.activityGrid.AllowUserToAddRows = false;
            this.activityGrid.AllowUserToDeleteRows = false;
            this.activityGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.activityGrid.BackgroundColor = System.Drawing.Color.White;
            this.activityGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.activityGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.activityGrid.ColumnHeadersHeight = 29;
            this.activityGrid.ColumnHeadersVisible = false;
            this.activityGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.Event, this.Details, this.When });
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle10.Padding = new System.Windows.Forms.Padding(8, 8, 6, 8);
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(240)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.activityGrid.DefaultCellStyle = dataGridViewCellStyle10;
            this.activityGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.activityGrid.EnableHeadersVisualStyles = false;
            this.activityGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(234)))), ((int)(((byte)(231)))));
            this.activityGrid.Location = new System.Drawing.Point(16, 48);
            this.activityGrid.Name = "activityGrid";
            this.activityGrid.ReadOnly = true;
            this.activityGrid.RowHeadersVisible = false;
            this.activityGrid.RowHeadersWidth = 51;
            this.activityGrid.RowTemplate.Height = 50;
            this.activityGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.activityGrid.Size = new System.Drawing.Size(742, 399);
            this.activityGrid.TabIndex = 0;
            // 
            // Event
            // 
            this.Event.FillWeight = 48F;
            this.Event.HeaderText = "Activity";
            this.Event.MinimumWidth = 6;
            this.Event.Name = "Event";
            this.Event.ReadOnly = true;
            // 
            // Details
            // 
            this.Details.FillWeight = 39F;
            this.Details.HeaderText = "Details";
            this.Details.MinimumWidth = 6;
            this.Details.Name = "Details";
            this.Details.ReadOnly = true;
            // 
            // When
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.When.DefaultCellStyle = dataGridViewCellStyle9;
            this.When.FillWeight = 13F;
            this.When.HeaderText = "Time";
            this.When.MinimumWidth = 6;
            this.When.Name = "When";
            this.When.ReadOnly = true;
            // 
            // activityTitle
            // 
            this.activityTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.activityTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.activityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.activityTitle.Location = new System.Drawing.Point(16, 12);
            this.activityTitle.Name = "activityTitle";
            this.activityTitle.Size = new System.Drawing.Size(742, 36);
            this.activityTitle.TabIndex = 1;
            this.activityTitle.Text = "Recent System Activity";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.panel1.Controls.Add(this.lblNotification);
            this.panel1.Controls.Add(this.lblAlertRooms);
            this.panel1.Controls.Add(this.lblAlertRoomsDetail);
            this.panel1.Controls.Add(this.lblAlertSubjects);
            this.panel1.Controls.Add(this.lblAlertSubjectsDetail);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.quickActionCreate);
            this.panel1.Controls.Add(this.quickActionTerm);
            this.panel1.Controls.Add(this.quickActionPolicy);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.CornerRadius = 9;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(789, 3);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(16);
            this.panel1.Size = new System.Drawing.Size(477, 453);
            this.panel1.TabIndex = 1;
            // 
            // lblNotification
            // 
            this.lblNotification.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotification.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNotification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(38)))), ((int)(((byte)(37)))));
            this.lblNotification.Location = new System.Drawing.Point(16, 16);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(445, 32);
            this.lblNotification.TabIndex = 0;
            this.lblNotification.Text = "System Notifications & Quick Setup";
            // 
            // lblAlertRooms
            // 
            this.lblAlertRooms.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlertRooms.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblAlertRooms.Location = new System.Drawing.Point(16, 54);
            this.lblAlertRooms.Name = "lblAlertRooms";
            this.lblAlertRooms.Size = new System.Drawing.Size(300, 22);
            this.lblAlertRooms.TabIndex = 1;
            this.lblAlertRooms.Text = "Room utilization";
            // 
            // lblAlertRoomsDetail
            // 
            this.lblAlertRoomsDetail.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAlertRoomsDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.lblAlertRoomsDetail.Location = new System.Drawing.Point(16, 76);
            this.lblAlertRoomsDetail.Name = "lblAlertRoomsDetail";
            this.lblAlertRoomsDetail.Size = new System.Drawing.Size(300, 34);
            this.lblAlertRoomsDetail.TabIndex = 2;
            this.lblAlertRoomsDetail.Text = "Loading current room information";
            // 
            // lblAlertSubjects
            // 
            this.lblAlertSubjects.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlertSubjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblAlertSubjects.Location = new System.Drawing.Point(16, 112);
            this.lblAlertSubjects.Name = "lblAlertSubjects";
            this.lblAlertSubjects.Size = new System.Drawing.Size(300, 22);
            this.lblAlertSubjects.TabIndex = 3;
            this.lblAlertSubjects.Text = "Subject assignments";
            // 
            // lblAlertSubjectsDetail
            // 
            this.lblAlertSubjectsDetail.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAlertSubjectsDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.lblAlertSubjectsDetail.Location = new System.Drawing.Point(16, 134);
            this.lblAlertSubjectsDetail.Name = "lblAlertSubjectsDetail";
            this.lblAlertSubjectsDetail.Size = new System.Drawing.Size(300, 34);
            this.lblAlertSubjectsDetail.TabIndex = 4;
            this.lblAlertSubjectsDetail.Text = "Loading current schedule information";
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.button1.Location = new System.Drawing.Point(587, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(78, 28);
            this.button1.TabIndex = 5;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // quickActionCreate
            // 
            this.quickActionCreate.BackColor = System.Drawing.Color.White;
            this.quickActionCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.quickActionCreate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.quickActionCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.quickActionCreate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.quickActionCreate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.quickActionCreate.Location = new System.Drawing.Point(16, 178);
            this.quickActionCreate.Name = "quickActionCreate";
            this.quickActionCreate.Size = new System.Drawing.Size(300, 36);
            this.quickActionCreate.TabIndex = 6;
            this.quickActionCreate.Text = "Create Registrar or Faculty Account   ->";
            this.quickActionCreate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.quickActionCreate.UseVisualStyleBackColor = false;
            // 
            // quickActionTerm
            // 
            this.quickActionTerm.BackColor = System.Drawing.Color.White;
            this.quickActionTerm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.quickActionTerm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.quickActionTerm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.quickActionTerm.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.quickActionTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.quickActionTerm.Location = new System.Drawing.Point(16, 220);
            this.quickActionTerm.Name = "quickActionTerm";
            this.quickActionTerm.Size = new System.Drawing.Size(300, 36);
            this.quickActionTerm.TabIndex = 7;
            this.quickActionTerm.Text = "Configure Upcoming Academic Term   ->";
            this.quickActionTerm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.quickActionTerm.UseVisualStyleBackColor = false;
            // 
            // quickActionPolicy
            // 
            this.quickActionPolicy.BackColor = System.Drawing.Color.White;
            this.quickActionPolicy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.quickActionPolicy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.quickActionPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.quickActionPolicy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.quickActionPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.quickActionPolicy.Location = new System.Drawing.Point(16, 262);
            this.quickActionPolicy.Name = "quickActionPolicy";
            this.quickActionPolicy.Size = new System.Drawing.Size(300, 36);
            this.quickActionPolicy.TabIndex = 8;
            this.quickActionPolicy.Text = "Adjust Teaching Load Policies   ->";
            this.quickActionPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.quickActionPolicy.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.Room, this.Classes, this.Hours, this.Utilization });
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 9;
            this.dataGridView1.Visible = false;
            // 
            // Room
            // 
            this.Room.HeaderText = "Room";
            this.Room.MinimumWidth = 6;
            this.Room.Name = "Room";
            this.Room.ReadOnly = true;
            this.Room.Width = 125;
            // 
            // Classes
            // 
            this.Classes.HeaderText = "Classes";
            this.Classes.MinimumWidth = 6;
            this.Classes.Name = "Classes";
            this.Classes.ReadOnly = true;
            this.Classes.Width = 125;
            // 
            // Hours
            // 
            this.Hours.HeaderText = "Weekly Hours";
            this.Hours.MinimumWidth = 6;
            this.Hours.Name = "Hours";
            this.Hours.ReadOnly = true;
            this.Hours.Width = 125;
            // 
            // Utilization
            // 
            this.Utilization.HeaderText = "Utilization";
            this.Utilization.MinimumWidth = 6;
            this.Utilization.Name = "Utilization";
            this.Utilization.ReadOnly = true;
            this.Utilization.Width = 125;
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(100, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Admin Dashboard";
            this.lblTitle.Visible = false;
            // 
            // lblTerm
            // 
            this.lblTerm.Location = new System.Drawing.Point(0, 0);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(100, 23);
            this.lblTerm.TabIndex = 0;
            this.lblTerm.Text = "Term:";
            this.lblTerm.Visible = false;
            // 
            // cmbTerm
            // 
            this.cmbTerm.Location = new System.Drawing.Point(0, 0);
            this.cmbTerm.Name = "cmbTerm";
            this.cmbTerm.Size = new System.Drawing.Size(121, 24);
            this.cmbTerm.TabIndex = 0;
            this.cmbTerm.Visible = false;
            // 
            // lblRoomUtilizationThisWeek
            // 
            this.lblRoomUtilizationThisWeek.Location = new System.Drawing.Point(0, 0);
            this.lblRoomUtilizationThisWeek.Name = "lblRoomUtilizationThisWeek";
            this.lblRoomUtilizationThisWeek.Size = new System.Drawing.Size(100, 23);
            this.lblRoomUtilizationThisWeek.TabIndex = 0;
            this.lblRoomUtilizationThisWeek.Visible = false;
            // 
            // lblConflict
            // 
            this.lblConflict.Location = new System.Drawing.Point(0, 0);
            this.lblConflict.Name = "lblConflict";
            this.lblConflict.Size = new System.Drawing.Size(100, 23);
            this.lblConflict.TabIndex = 0;
            this.lblConflict.Visible = false;
            // 
            // lblDownload
            // 
            this.lblDownload.Location = new System.Drawing.Point(0, 0);
            this.lblDownload.Name = "lblDownload";
            this.lblDownload.Size = new System.Drawing.Size(100, 23);
            this.lblDownload.TabIndex = 0;
            this.lblDownload.Visible = false;
            // 
            // lblRequest
            // 
            this.lblRequest.Location = new System.Drawing.Point(0, 0);
            this.lblRequest.Name = "lblRequest";
            this.lblRequest.Size = new System.Drawing.Size(100, 23);
            this.lblRequest.TabIndex = 0;
            this.lblRequest.Visible = false;
            // 
            // lblAccounts
            // 
            this.lblAccounts.Location = new System.Drawing.Point(0, 0);
            this.lblAccounts.Name = "lblAccounts";
            this.lblAccounts.Size = new System.Drawing.Size(100, 23);
            this.lblAccounts.TabIndex = 0;
            this.lblAccounts.Visible = false;
            // 
            // lblDescreption1
            // 
            this.lblDescreption1.Location = new System.Drawing.Point(0, 0);
            this.lblDescreption1.Name = "lblDescreption1";
            this.lblDescreption1.Size = new System.Drawing.Size(100, 23);
            this.lblDescreption1.TabIndex = 0;
            this.lblDescreption1.Visible = false;
            // 
            // lblDescreption2
            // 
            this.lblDescreption2.Location = new System.Drawing.Point(0, 0);
            this.lblDescreption2.Name = "lblDescreption2";
            this.lblDescreption2.Size = new System.Drawing.Size(100, 23);
            this.lblDescreption2.TabIndex = 0;
            this.lblDescreption2.Visible = false;
            // 
            // lblDescreption3
            // 
            this.lblDescreption3.Location = new System.Drawing.Point(0, 0);
            this.lblDescreption3.Name = "lblDescreption3";
            this.lblDescreption3.Size = new System.Drawing.Size(100, 23);
            this.lblDescreption3.TabIndex = 0;
            this.lblDescreption3.Visible = false;
            // 
            // lblDescreption4
            // 
            this.lblDescreption4.Location = new System.Drawing.Point(0, 0);
            this.lblDescreption4.Name = "lblDescreption4";
            this.lblDescreption4.Size = new System.Drawing.Size(100, 23);
            this.lblDescreption4.TabIndex = 0;
            this.lblDescreption4.Visible = false;
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.page);
            this.Name = "DashBoard";
            this.Size = new System.Drawing.Size(1275, 701);
            this.page.ResumeLayout(false);
            this.metrics.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.summary.ResumeLayout(false);
            this.lower.ResumeLayout(false);
            this.activityPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.activityGrid)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }

        private TableLayoutPanel page, metrics, summary, lower;
        private RoundedPanel activityPanel;
        private Label activityTitle;
        private Button quickActionCreate, quickActionTerm, quickActionPolicy;
        private DataGridView activityGrid;
        private Label lblCatalogSummary, lblRoomsSummary, lblSchedulesSummary;
        private Label lblAlertRooms, lblAlertRoomsDetail, lblAlertSubjects, lblAlertSubjectsDetail;
        private Label lblTitle;
        private DataGridView dataGridView1;
        private RoundedPanel panel1, panel2, panel3, panel4, panel5;
        private Label lblNumber1, lblNumber2, lblNumber3, lblNumber4;
        private Label lblDescription1, lblDescription2, lblDescription3, lblDescription4;
        private Label lblRoomUtilizationThisWeek, lblNotification;
        private Button button1;
        private Label lblConflict, lblDownload, lblRequest, lblAccounts;
        private Label lblDescreption1, lblDescreption2, lblDescreption3, lblDescreption4;
        private ComboBox cmbTerm;
        private Label lblTerm;
        private DataGridViewTextBoxColumn Event;
        private DataGridViewTextBoxColumn Details;
        private DataGridViewTextBoxColumn When;
        private DataGridViewTextBoxColumn Room;
        private DataGridViewTextBoxColumn Classes;
        private DataGridViewTextBoxColumn Hours;
        private DataGridViewTextBoxColumn Utilization;
#region Presentation and responsive layout
        private void BuildDashboard()
        {
            activityGrid = new DataGridView();
            layout.Dock = DockStyle.Top;
            layout.Height = 574;
            layout.Padding = new Padding(0, 0, 0, 4);
            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout);
            var metrics = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = AdminPageStyle.Canvas
            };
            for (int i = 0; i < 4; i++)
                metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            string[] labels =
            {
                "Total Users",
                "Faculty Members",
                "Departments",
                "Active Terms"
            };
            string[] metricIcons =
            {
                "\uE716",
                "\uE77B",
                "\uE80F",
                "\uE787"
            };
            for (int i = 0; i < labels.Length; i++)
            {
                var card = CreateCard();
                card.Margin = new Padding(0, 0, i == 3 ? 0 : 16, 14);
                var title = AdminPageStyle.Label(labels[i], 9, true);
                title.Location = new Point(18, 18);
                title.AutoSize = true;
                metricValues[i] = new Label
                {
                    Text = "—",
                    AutoSize = true,
                    Location = new Point(18, 47),
                    Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                    ForeColor = AdminPageStyle.Ink
                };
                metricDetails[i] = new Label
                {
                    Text = "Loading",
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = AdminPageStyle.Muted
                };
                Label icon = AddIconBadge(card, metricIcons[i], 18);
                card.Controls.Add(title);
                card.Controls.Add(metricValues[i]);
                card.Controls.Add(metricDetails[i]);
                int metricIndex = i;
                card.SizeChanged += (s, e) => LayoutMetric(card, metricValues[metricIndex], metricDetails[metricIndex], icon);
                metrics.Controls.Add(card, i, 0);
            }

            layout.Controls.Add(metrics, 0, 0);
            var summary = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = AdminPageStyle.Canvas,
                Padding = Padding.Empty
            };
            for (int i = 0; i < 3; i++)
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            string[] summaryTitles =
            {
                "Catalog Subjects",
                "Campus Rooms",
                "Active Schedules"
            };
            string[] summaryIcons =
            {
                "\uE8F1",
                "\uE80F",
                "\uE823"
            };
            for (int i = 0; i < summaryTitles.Length; i++)
            {
                var card = CreateCard();
                card.Margin = new Padding(0, 0, i == 2 ? 0 : 16, 8);
                var title = AdminPageStyle.Label(summaryTitles[i], 8, true);
                title.Location = new Point(16, 12);
                summaries[i] = new Label
                {
                    Text = "Loading…",
                    AutoSize = false,
                    Location = new Point(16, 31),
                    Size = new Size(220, 28),
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = AdminPageStyle.Ink,
                    AutoEllipsis = true
                };
                Label icon = AddIconBadge(card, summaryIcons[i], 16);
                card.Controls.Add(title);
                card.Controls.Add(summaries[i]);
                card.SizeChanged += (s, e) =>
                {
                    summaries[Array.IndexOf(summaryTitles, title.Text)].Width = Math.Max(100, card.ClientSize.Width - 76);
                    Control badge = icon.Tag as Control;
                    if (badge != null)
                        badge.Location = new Point(card.ClientSize.Width - 52, 14);
                };
                summary.Controls.Add(card, i, 0);
            }

            layout.Controls.Add(summary, 0, 1);
            var sectionRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AdminPageStyle.Canvas
            };
            sectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            sectionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            activityTitle = new Label
            {
                Text = "Recent Sign-ins",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = AdminPageStyle.Ink
            };
            var auditLink = new LinkLabel
            {
                Text = "View Audit Logs  →",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                LinkColor = AdminPageStyle.Teal,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                LinkBehavior = LinkBehavior.HoverUnderline
            };
            auditLink.LinkClicked += (s, e) => Go("Audit Logs");
            sectionRow.Controls.Add(activityTitle, 0, 0);
            sectionRow.Controls.Add(auditLink, 1, 0);
            layout.Controls.Add(sectionRow, 0, 2);
            var lower = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = AdminPageStyle.Canvas
            };
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            var activityCard = CreateCard();
            activityCard.Dock = DockStyle.Fill;
            activityCard.Margin = new Padding(0, 0, 16, 0);
            activityCard.Padding = new Padding(14, 10, 14, 10);
            ConfigureActivityGrid();
            activityCard.Controls.Add(activityGrid);
            var setupCard = CreateCard();
            setupCard.Dock = DockStyle.Fill;
            setupCard.Margin = new Padding(0);
            setupCard.Padding = new Padding(16);
            var setupTitle = new Label
            {
                Text = "System Notifications & Quick Setup",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = AdminPageStyle.Ink
            };
            notice.Text = "Loading system status…";
            notice.Dock = DockStyle.Top;
            notice.AutoSize = true;
            notice.Padding = new Padding(10, 8, 8, 6);
            notice.BackColor = Color.FromArgb(255, 243, 199);
            notice.ForeColor = Color.FromArgb(120, 68, 0);
            notice.Font = new Font("Segoe UI", 8.5F);
            notice.AutoEllipsis = true;
            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Color.White
            };
            actions.Controls.Add(ActionButton("＋   Create Registrar or Faculty Account", "User Management"));
            actions.Controls.Add(ActionButton("▣   Configure Upcoming Academic Term", "Academic Term"));
            actions.Controls.Add(ActionButton("⚙   Adjust Teaching Load Policies", "System Configuration"));
            actions.SizeChanged += (s, e) =>
            {
                foreach (Control button in actions.Controls)
                    button.Width = Math.Max(180, actions.ClientSize.Width - actions.Padding.Horizontal - 4);
            };
            setupCard.SizeChanged += (s, e) => notice.MaximumSize = new Size(Math.Max(180, setupCard.ClientSize.Width - setupCard.Padding.Horizontal), 0);
            var refresh = AdminPageStyle.Button("↻  Refresh Dashboard");
            refresh.Dock = DockStyle.Bottom;
            refresh.Height = 34;
            refresh.Click += (s, e) => LoadDashboardData();
            setupCard.Controls.Add(actions);
            setupCard.Controls.Add(notice);
            setupCard.Controls.Add(setupTitle);
            setupCard.Controls.Add(refresh);
            lower.Controls.Add(activityCard, 0, 0);
            lower.Controls.Add(setupCard, 1, 0);
            layout.Controls.Add(lower, 0, 3);
        }

        private static Panel CreateCard()
        {
            return new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderColor = AdminPageStyle.Line,
                CornerRadius = 9,
                Padding = new Padding(14)
            };
        }

        private static Label AddIconBadge(Control parent, string glyph, int padding)
        {
            var badge = new Panel
            {
                Size = new Size(36, 36),
                BackColor = Color.FromArgb(224, 237, 234),
                Location = new Point(parent.ClientSize.Width - 52, padding),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            var icon = new Label
            {
                Text = glyph,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe MDL2 Assets", 14F),
                ForeColor = AdminPageStyle.Teal
            };
            badge.Controls.Add(icon);
            parent.Controls.Add(badge);
            var badgeHandle = new Label
            {
                Tag = badge
            };
            return badgeHandle;
        }

        private static void LayoutMetric(Control card, Label value, Label detail, Label badgeHandle)
        {
            Control badge = badgeHandle.Tag as Control;
            int right = card.ClientSize.Width - 16;
            if (badge != null)
                badge.Location = new Point(right - badge.Width, 14);
            value.Location = new Point(18, 48);
            value.MaximumSize = new Size(Math.Max(80, card.ClientSize.Width - 42), 0);
            if (card.ClientSize.Width < 250)
            {
                detail.SetBounds(18, 91, Math.Max(110, card.ClientSize.Width - 36), 20);
                detail.TextAlign = ContentAlignment.MiddleLeft;
            }
            else
            {
                detail.SetBounds(Math.Max(112, right - 120), 57, 104, 25);
                detail.TextAlign = ContentAlignment.MiddleRight;
            }
        }

        private Button ActionButton(string text, string route)
        {
            var button = new Button
            {
                Text = text + "     →",
                Width = 300,
                Height = 38,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 4, 0),
                Margin = new Padding(0, 0, 0, 7),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = AdminPageStyle.Ink,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = AdminPageStyle.Line;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 245, 243);
            button.Click += (s, e) => Go(route);
            return button;
        }

        private void ConfigureActivityGrid()
        {
            activityGrid.Dock = DockStyle.Fill;
            activityGrid.BackgroundColor = Color.White;
            activityGrid.BorderStyle = BorderStyle.None;
            activityGrid.GridColor = AdminPageStyle.Line;
            activityGrid.EnableHeadersVisualStyles = false;
            activityGrid.ColumnHeadersVisible = false;
            activityGrid.RowHeadersVisible = false;
            activityGrid.ReadOnly = true;
            activityGrid.AllowUserToAddRows = false;
            activityGrid.AllowUserToDeleteRows = false;
            activityGrid.AllowUserToResizeRows = false;
            activityGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            activityGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            activityGrid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9F),
                ForeColor = AdminPageStyle.Ink,
                BackColor = Color.White,
                SelectionBackColor = Color.FromArgb(239, 245, 243),
                SelectionForeColor = AdminPageStyle.Ink,
                Padding = new Padding(6, 8, 6, 8),
                WrapMode = DataGridViewTriState.True
            };
            activityGrid.RowTemplate.Height = 58;
            activityGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Activity", FillWeight = 66, SortMode = DataGridViewColumnSortMode.NotSortable });
            activityGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "When", FillWeight = 34, SortMode = DataGridViewColumnSortMode.NotSortable });
        }

        private void AdjustLayout()
        {
            int width = Math.Max(ClientSize.Width, 600);
            bool narrow = width < 850;
            layout.Width = ClientSize.Width;
            layout.RowStyles[0].Height = narrow ? 240 : 136;
            layout.RowStyles[1].Height = narrow ? 250 : 122;
            layout.RowStyles[2].Height = 38;
            TableLayoutPanel metrics = layout.GetControlFromPosition(0, 0) as TableLayoutPanel;
            TableLayoutPanel summary = layout.GetControlFromPosition(0, 1) as TableLayoutPanel;
            TableLayoutPanel lower = layout.GetControlFromPosition(0, 3) as TableLayoutPanel;
            if (metrics == null || summary == null || lower == null)
                return;
            metrics.ColumnCount = narrow ? 2 : 4;
            metrics.RowCount = narrow ? 2 : 1;
            metrics.RowStyles.Clear();
            for (int i = 0; i < metrics.ColumnCount; i++)
            {
                metrics.ColumnStyles[i].SizeType = SizeType.Percent;
                metrics.ColumnStyles[i].Width = 100F / metrics.ColumnCount;
            }

            if (narrow)
            {
                metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            }

            for (int i = 0; i < metrics.Controls.Count; i++)
                metrics.SetCellPosition(metrics.Controls[i], new TableLayoutPanelCellPosition(narrow ? i % 2 : i, narrow ? i / 2 : 0));
            summary.ColumnCount = narrow ? 1 : 3;
            summary.RowCount = narrow ? 3 : 1;
            summary.RowStyles.Clear();
            for (int i = 0; i < summary.ColumnCount; i++)
            {
                summary.ColumnStyles[i].SizeType = SizeType.Percent;
                summary.ColumnStyles[i].Width = 100F / summary.ColumnCount;
            }

            if (narrow)
                for (int i = 0; i < 3; i++)
                    summary.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
            for (int i = 0; i < summary.Controls.Count; i++)
                summary.SetCellPosition(summary.Controls[i], new TableLayoutPanelCellPosition(narrow ? 0 : i, narrow ? i : 0));
            lower.SuspendLayout();
            lower.ColumnCount = narrow ? 1 : 2;
            lower.RowCount = narrow ? 2 : 1;
            lower.ColumnStyles.Clear();
            lower.RowStyles.Clear();
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, narrow ? 100 : 60));
            if (!narrow)
                lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            if (narrow)
            {
                lower.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                lower.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
                lower.SetCellPosition(lower.Controls[0], new TableLayoutPanelCellPosition(0, 0));
                lower.SetCellPosition(lower.Controls[1], new TableLayoutPanelCellPosition(0, 1));
            }
            else
            {
                lower.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                lower.SetCellPosition(lower.Controls[0], new TableLayoutPanelCellPosition(0, 0));
                lower.SetCellPosition(lower.Controls[1], new TableLayoutPanelCellPosition(1, 0));
            }

            lower.ResumeLayout(true);
            layout.Height = Math.Max(narrow ? 1216 : 602, ClientSize.Height);
            AutoScrollMinSize = new Size(0, layout.Height);
        }

#endregion
        private void InitializeDashboardAppearance()
        {
            BackColor = AdminPageStyle.Canvas;
            Font = new Font("Segoe UI", 9F);
            AutoScroll = true;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                Size = new Size(1280, 860);
            BuildDashboard();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                SetMetric(0, "128", "4 Admin, 6 Reg");
                SetMetric(1, "45", "42 loaded");
                SetMetric(2, "5", "12 programs");
                SetMetric(3, "1", "Open");
                summaries[0].Text = "142 Subjects";
                summaries[1].Text = "42 Rooms";
                summaries[2].Text = "118 Classes";
                activityGrid.Rows.Add("Clarissa Ramos published schedule batch #14\nRegistrar · 24 class schedules finalized for BSCS & BSIT", "10:14 AM");
                activityGrid.Rows.Add("Arthur Dizon updated max teaching load limit\nSystem Configuration · Regular cap set to 21 units", "09:30 AM");
                activityGrid.Rows.Add("Created faculty account FAC-2088\nUser Management · Assigned to Computer Engineering", "Yesterday");
                notice.Text = "⚠  3 faculty accounts have not yet been assigned to a department.";
                notice.BackColor = Color.FromArgb(255, 243, 199);
                notice.ForeColor = Color.FromArgb(120, 68, 0);
            }
        }

        private readonly TableLayoutPanel layout = new TableLayoutPanel();
        private readonly Label[] metricValues = new Label[4];
        private readonly Label[] metricDetails = new Label[4];
        private readonly Label[] summaries = new Label[3];
        private readonly Label notice = new Label();
    }
}
