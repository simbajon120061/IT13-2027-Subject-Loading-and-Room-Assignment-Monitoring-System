using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarFacultyManagementControl
    {
        private TableLayoutPanel pageLayout;
        private TableLayoutPanel splitLayout;
        private TableLayoutPanel listLayout;
        private RoundedPanel listCard;
        private RoundedPanel detailCard;
        private Panel toolbarCard;
        private DataGridView grid;
        private TextBox search;
        private ComboBox filter;
        private Label count;
        private RoundedPanel avatar;
        private Label avatarText;
        private Label detailTitle;
        private Label detailSubtitle;
        private Panel separator;
        private Label loadLabel;
        private Label loadValue;
        private Panel loadTrack;
        private Panel loadProgress;
        private RoundedPanel availabilityCard;
        private Label availabilityTitle;
        private Label availabilityBody;
        private Button actionButton;
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.splitLayout = new System.Windows.Forms.TableLayoutPanel();
            this.listCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.listLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new System.Windows.Forms.Panel();
            this.search = new System.Windows.Forms.TextBox();
            this.filter = new System.Windows.Forms.ComboBox();
            this.count = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.detailCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.avatar = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.avatarText = new System.Windows.Forms.Label();
            this.detailTitle = new System.Windows.Forms.Label();
            this.detailSubtitle = new System.Windows.Forms.Label();
            this.separator = new System.Windows.Forms.Panel();
            this.loadLabel = new System.Windows.Forms.Label();
            this.loadValue = new System.Windows.Forms.Label();
            this.loadTrack = new System.Windows.Forms.Panel();
            this.loadProgress = new System.Windows.Forms.Panel();
            this.availabilityCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.availabilityTitle = new System.Windows.Forms.Label();
            this.availabilityBody = new System.Windows.Forms.Label();
            this.actionButton = new System.Windows.Forms.Button();
            this.pageLayout.SuspendLayout();
            this.splitLayout.SuspendLayout();
            this.listCard.SuspendLayout();
            this.listLayout.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.detailCard.SuspendLayout();
            this.avatar.SuspendLayout();
            this.loadTrack.SuspendLayout();
            this.availabilityCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Controls.Add(this.splitLayout, 0, 0);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.RowCount = 1;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.TabIndex = 0;
            // 
            // splitLayout
            // 
            this.splitLayout.BackColor = this.BackColor;
            this.splitLayout.ColumnCount = 2;
            this.splitLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.splitLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.splitLayout.Controls.Add(this.listCard, 0, 0);
            this.splitLayout.Controls.Add(this.detailCard, 1, 0);
            this.splitLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLayout.Location = new System.Drawing.Point(0, 0);
            this.splitLayout.Margin = new System.Windows.Forms.Padding(0);
            this.splitLayout.Name = "splitLayout";
            this.splitLayout.RowCount = 1;
            this.splitLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.splitLayout.Size = new System.Drawing.Size(1835, 300);
            this.splitLayout.TabIndex = 0;
            // 
            // listCard
            // 
            this.listCard.BackColor = System.Drawing.Color.White;
            this.listCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.listCard.Controls.Add(this.listLayout);
            this.listCard.CornerRadius = 9;
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Location = new System.Drawing.Point(0, 0);
            this.listCard.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.listCard.Name = "listCard";
            this.listCard.Padding = new System.Windows.Forms.Padding(12);
            this.listCard.Size = new System.Drawing.Size(1223, 370);
            this.listCard.TabIndex = 0;
            // 
            // listLayout
            // 
            this.listLayout.ColumnCount = 1;
            this.listLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.listLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.listLayout.Controls.Add(this.grid, 0, 1);
            this.listLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listLayout.Location = new System.Drawing.Point(12, 12);
            this.listLayout.Margin = new System.Windows.Forms.Padding(0);
            this.listLayout.Name = "listLayout";
            this.listLayout.RowCount = 2;
            this.listLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.listLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.listLayout.Size = new System.Drawing.Size(1199, 276);
            this.listLayout.TabIndex = 0;
            // 
            // toolbarCard
            // 
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.Controls.Add(this.search);
            this.toolbarCard.Controls.Add(this.filter);
            this.toolbarCard.Controls.Add(this.count);
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Location = new System.Drawing.Point(0, 0);
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Size = new System.Drawing.Size(1199, 56);
            this.toolbarCard.TabIndex = 0;
            // 
            // search
            // 
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(128)))), ((int)(((byte)(126)))));
            this.search.Location = new System.Drawing.Point(16, 12);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(240, 27);
            this.search.TabIndex = 0;
            this.search.Text = "Search faculty name or ID...";
            // 
            // filter
            // 
            this.filter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filter.Items.AddRange(new object[] { "All Departments", "Computer Science", "Information Technology", "Computer Engineering", "General Education" });
            this.filter.Location = new System.Drawing.Point(268, 12);
            this.filter.Name = "filter";
            this.filter.Size = new System.Drawing.Size(180, 28);
            this.filter.TabIndex = 1;
            // 
            // count
            // 
            this.count.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.count.AutoSize = true;
            this.count.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.count.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.count.Location = new System.Drawing.Point(1060, 18);
            this.count.Name = "count";
            this.count.Size = new System.Drawing.Size(108, 19);
            this.count.TabIndex = 2;
            this.count.Text = "45 active faculty";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(250)))));
            this.grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grid.ColumnHeadersHeight = 36;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle3;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.grid.Location = new System.Drawing.Point(0, 66);
            this.grid.Margin = new System.Windows.Forms.Padding(0);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 46;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1223, 272);
            this.grid.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Faculty";
            this.dataGridViewTextBoxColumn1.FillWeight = 138F;
            this.dataGridViewTextBoxColumn1.HeaderText = "Faculty Member";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 150;
            this.dataGridViewTextBoxColumn1.Name = "Faculty";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Department";
            this.dataGridViewTextBoxColumn2.FillWeight = 105F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Department";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 130;
            this.dataGridViewTextBoxColumn2.Name = "Department";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Type";
            this.dataGridViewTextBoxColumn3.FillWeight = 72F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Type";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 86;
            this.dataGridViewTextBoxColumn3.Name = "Type";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "UnitsLimit";
            this.dataGridViewTextBoxColumn4.FillWeight = 82F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Units / Limit";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 92;
            this.dataGridViewTextBoxColumn4.Name = "UnitsLimit";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Availability";
            this.dataGridViewTextBoxColumn5.FillWeight = 92F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Availability";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 105;
            this.dataGridViewTextBoxColumn5.Name = "Availability";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // detailCard
            // 
            this.detailCard.BackColor = System.Drawing.Color.White;
            this.detailCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.detailCard.Controls.Add(this.avatar);
            this.detailCard.Controls.Add(this.detailTitle);
            this.detailCard.Controls.Add(this.detailSubtitle);
            this.detailCard.Controls.Add(this.separator);
            this.detailCard.Controls.Add(this.loadLabel);
            this.detailCard.Controls.Add(this.loadValue);
            this.detailCard.Controls.Add(this.loadTrack);
            this.detailCard.Controls.Add(this.availabilityCard);
            this.detailCard.Controls.Add(this.actionButton);
            this.detailCard.CornerRadius = 9;
            this.detailCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.detailCard.Location = new System.Drawing.Point(1247, 0);
            this.detailCard.Margin = new System.Windows.Forms.Padding(0);
            this.detailCard.Name = "detailCard";
            this.detailCard.Padding = new System.Windows.Forms.Padding(16);
            this.detailCard.Size = new System.Drawing.Size(588, 254);
            this.detailCard.TabIndex = 1;
            // 
            // avatar
            // 
            this.avatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.avatar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.avatar.Controls.Add(this.avatarText);
            this.avatar.CornerRadius = 22;
            this.avatar.Location = new System.Drawing.Point(20, 20);
            this.avatar.Name = "avatar";
            this.avatar.Padding = new System.Windows.Forms.Padding(16);
            this.avatar.Size = new System.Drawing.Size(44, 44);
            this.avatar.TabIndex = 0;
            // 
            // avatarText
            // 
            this.avatarText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.avatarText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.avatarText.ForeColor = System.Drawing.Color.White;
            this.avatarText.Location = new System.Drawing.Point(16, 16);
            this.avatarText.Name = "avatarText";
            this.avatarText.Size = new System.Drawing.Size(12, 12);
            this.avatarText.TabIndex = 0;
            this.avatarText.Text = "ER";
            this.avatarText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // detailTitle
            // 
            this.detailTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.detailTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.detailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.detailTitle.Location = new System.Drawing.Point(76, 19);
            this.detailTitle.Name = "detailTitle";
            this.detailTitle.Size = new System.Drawing.Size(488, 24);
            this.detailTitle.TabIndex = 1;
            this.detailTitle.Text = "Dr. Elena Reyes";
            // 
            // detailSubtitle
            // 
            this.detailSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.detailSubtitle.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.detailSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.detailSubtitle.Location = new System.Drawing.Point(76, 43);
            this.detailSubtitle.Name = "detailSubtitle";
            this.detailSubtitle.Size = new System.Drawing.Size(488, 20);
            this.detailSubtitle.TabIndex = 2;
            this.detailSubtitle.Text = "Computer Science · Full-Time";
            // 
            // separator
            // 
            this.separator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.separator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.separator.Location = new System.Drawing.Point(20, 77);
            this.separator.Name = "separator";
            this.separator.Size = new System.Drawing.Size(548, 1);
            this.separator.TabIndex = 3;
            // 
            // loadLabel
            // 
            this.loadLabel.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.loadLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            this.loadLabel.Location = new System.Drawing.Point(20, 91);
            this.loadLabel.Name = "loadLabel";
            this.loadLabel.Size = new System.Drawing.Size(140, 18);
            this.loadLabel.TabIndex = 4;
            this.loadLabel.Text = "Current Teaching Load";
            // 
            // loadValue
            // 
            this.loadValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.loadValue.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.loadValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.loadValue.Location = new System.Drawing.Point(156, 91);
            this.loadValue.Name = "loadValue";
            this.loadValue.Size = new System.Drawing.Size(412, 18);
            this.loadValue.TabIndex = 5;
            this.loadValue.Text = "21 / 21 Units (24 hrs)";
            this.loadValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // loadTrack
            // 
            this.loadTrack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.loadTrack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(231)))), ((int)(((byte)(220)))));
            this.loadTrack.Controls.Add(this.loadProgress);
            this.loadTrack.Location = new System.Drawing.Point(20, 116);
            this.loadTrack.Name = "loadTrack";
            this.loadTrack.Size = new System.Drawing.Size(548, 10);
            this.loadTrack.TabIndex = 6;
            // 
            // loadProgress
            // 
            this.loadProgress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(83)))), ((int)(((byte)(0)))));
            this.loadProgress.Location = new System.Drawing.Point(0, 0);
            this.loadProgress.Name = "loadProgress";
            this.loadProgress.Size = new System.Drawing.Size(270, 10);
            this.loadProgress.TabIndex = 0;
            // 
            // availabilityCard
            // 
            this.availabilityCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.availabilityCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(244)))));
            this.availabilityCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.availabilityCard.Controls.Add(this.availabilityTitle);
            this.availabilityCard.Controls.Add(this.availabilityBody);
            this.availabilityCard.CornerRadius = 8;
            this.availabilityCard.Location = new System.Drawing.Point(20, 142);
            this.availabilityCard.Name = "availabilityCard";
            this.availabilityCard.Padding = new System.Windows.Forms.Padding(16);
            this.availabilityCard.Size = new System.Drawing.Size(548, 80);
            this.availabilityCard.TabIndex = 7;
            // 
            // availabilityTitle
            // 
            this.availabilityTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.availabilityTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.availabilityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.availabilityTitle.Location = new System.Drawing.Point(12, 8);
            this.availabilityTitle.Name = "availabilityTitle";
            this.availabilityTitle.Size = new System.Drawing.Size(508, 18);
            this.availabilityTitle.TabIndex = 0;
            this.availabilityTitle.Text = "Declared Availability";
            // 
            // availabilityBody
            // 
            this.availabilityBody.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.availabilityBody.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.availabilityBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            this.availabilityBody.Location = new System.Drawing.Point(12, 28);
            this.availabilityBody.Name = "availabilityBody";
            this.availabilityBody.Size = new System.Drawing.Size(524, 44);
            this.availabilityBody.TabIndex = 1;
            this.availabilityBody.Text = "Mon–Thu: 08:00 AM – 04:00 PM\nSpecialization: AI, Operating Systems, Data Structur" + "es";
            // 
            // actionButton
            // 
            this.actionButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.actionButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.actionButton.FlatAppearance.BorderSize = 0;
            this.actionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.actionButton.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.actionButton.ForeColor = System.Drawing.Color.White;
            this.actionButton.Location = new System.Drawing.Point(20, 210);
            this.actionButton.Name = "actionButton";
            this.actionButton.Size = new System.Drawing.Size(548, 32);
            this.actionButton.TabIndex = 8;
            this.actionButton.Text = "Manage Subject Load";
            this.actionButton.UseVisualStyleBackColor = false;
            // 
            // RegistrarFacultyManagementControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarFacultyManagementControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.ResumeLayout(false);
            this.splitLayout.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.listLayout.ResumeLayout(false);
            this.toolbarCard.ResumeLayout(false);
            this.toolbarCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.detailCard.ResumeLayout(false);
            this.avatar.ResumeLayout(false);
            this.loadTrack.ResumeLayout(false);
            this.availabilityCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
#region Presentation and responsive layout
        private void LayoutPage()
        {
            if (splitLayout == null || listCard == null || detailCard == null)
                return;
            int width = ClientSize.Width;
            if (width <= 0)
                return;
            bool stacked = width < 880;
            splitLayout.SuspendLayout();
            splitLayout.Dock = stacked ? DockStyle.Top : DockStyle.Fill;
            splitLayout.Margin = Padding.Empty;
            splitLayout.Width = width;
            splitLayout.ColumnStyles.Clear();
            splitLayout.RowStyles.Clear();
            if (stacked)
            {
                splitLayout.ColumnCount = 1;
                splitLayout.RowCount = 2;
                splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                int tableHeight = Math.Max(316, ClientSize.Height - 254);
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, tableHeight));
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 254F));
                splitLayout.SetCellPosition(listCard, new TableLayoutPanelCellPosition(0, 0));
                splitLayout.SetCellPosition(detailCard, new TableLayoutPanelCellPosition(0, 1));
                splitLayout.Height = tableHeight + 254;
                listCard.Margin = new Padding(0, 0, 0, 16);
            }
            else
            {
                splitLayout.ColumnCount = 2;
                splitLayout.RowCount = 1;
                splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
                splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                splitLayout.SetCellPosition(listCard, new TableLayoutPanelCellPosition(0, 0));
                splitLayout.SetCellPosition(detailCard, new TableLayoutPanelCellPosition(1, 0));
                listCard.Margin = new Padding(0, 0, 24, 0);
            }

            listCard.Dock = DockStyle.Fill;
            listCard.Padding = new Padding(12);
            detailCard.Dock = DockStyle.Top;
            detailCard.Height = 254;
            splitLayout.ResumeLayout(true);
            LayoutToolbar();
            LayoutDetailCard();
        }

        private void LayoutToolbar()
        {
            if (toolbarCard == null || search == null || filter == null || count == null)
                return;
            int width = toolbarCard.ClientSize.Width;
            if (width <= 0)
                return;
            int searchWidth = Math.Min(240, Math.Max(150, width - 360));
            search.SetBounds(16, 12, searchWidth, 32);
            int filterLeft = search.Right + 12;
            int filterWidth = Math.Min(180, Math.Max(132, width - filterLeft - 150));
            filter.SetBounds(filterLeft, 12, filterWidth, 32);
            count.AutoSize = false;
            count.TextAlign = ContentAlignment.MiddleRight;
            count.SetBounds(Math.Max(filter.Right + 12, width - 142), 12, 126, 32);
        }

        private void LayoutDetailCard()
        {
            if (detailCard == null || avatar == null || actionButton == null)
                return;
            int width = detailCard.ClientSize.Width;
            if (width <= 0)
                return;
            int contentWidth = Math.Max(150, width - 40);
            const int left = 20;
            avatar.SetBounds(left, 16, 40, 40);
            detailTitle.SetBounds(left + 54, 14, Math.Max(80, contentWidth - 54), 22);
            detailSubtitle.SetBounds(left + 54, 36, Math.Max(80, contentWidth - 54), 20);
            separator.SetBounds(left, 68, contentWidth, 1);
            loadLabel.SetBounds(left, 78, Math.Min(145, contentWidth / 2), 18);
            loadValue.SetBounds(left + Math.Min(148, contentWidth / 2), 78, Math.Max(70, contentWidth - Math.Min(148, contentWidth / 2)), 18);
            loadTrack.SetBounds(left, 102, contentWidth, 8);
            availabilityCard.SetBounds(left, 120, contentWidth, 80);
            int innerWidth = Math.Max(100, contentWidth - 24);
            availabilityTitle.SetBounds(12, 8, innerWidth, 18);
            availabilityBody.SetBounds(12, 28, innerWidth, 44);
            actionButton.SetBounds(left, Math.Max(210, detailCard.ClientSize.Height - 44), contentWidth, 32);
            ShowSelectedFaculty(GetSelectedRow());
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string column = grid.Columns[e.ColumnIndex].Name;
            if (column == "Faculty")
            {
                e.PaintBackground(e.CellBounds, true);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                string[] lines = (Convert.ToString(e.Value) ?? "").Split(new[] { '\n' }, 2);
                Rectangle textBounds = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + 5, Math.Max(0, e.CellBounds.Width - 20), 19);
                using (Font nameFont = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (Font idFont = new Font("Consolas", 7F))
                {
                    TextRenderer.DrawText(e.Graphics, lines.Length > 0 ? lines[0] : "", nameFont, textBounds, Color.FromArgb(31, 40, 39), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                    textBounds.Y += 19;
                    textBounds.Height = 17;
                    TextRenderer.DrawText(e.Graphics, lines.Length > 1 ? lines[1] : "", idFont, textBounds, Color.FromArgb(0, 75, 69), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                }

                e.Handled = true;
                return;
            }

            if (column != "Availability")
                return;
            string status = Convert.ToString(e.Value) ?? "";
            Color fill = status == "At Limit" ? Color.FromArgb(255, 242, 193) : status == "Over Limit" ? Color.FromArgb(255, 218, 218) : Color.FromArgb(220, 250, 231);
            Color text = status == "At Limit" ? Color.FromArgb(133, 70, 0) : status == "Over Limit" ? Color.FromArgb(158, 28, 28) : Color.FromArgb(22, 100, 55);
            e.PaintBackground(e.CellBounds, true);
            using (Font pillFont = new Font("Segoe UI", 7F, FontStyle.Bold))
            {
                int pillHeight = 20;
                int pillWidth = Math.Min(e.CellBounds.Width - 12, Math.Max(62, TextRenderer.MeasureText(status, pillFont).Width + 18));
                Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2, pillWidth, pillHeight);
                GraphicsState state = e.Graphics.Save();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundedRectangle(pill, 10))
                using (SolidBrush brush = new SolidBrush(fill))
                    e.Graphics.FillPath(brush, path);
                e.Graphics.Restore(state);
                TextRenderer.DrawText(e.Graphics, status, pillFont, pill, text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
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
        private void InitializeFacultyGridAppearance()
        {
            grid.AutoGenerateColumns = false;
            grid.CellPainting += Grid_CellPainting;
        }

        private void InitializeFacultyLayoutEvents()
        {
            toolbarCard.SizeChanged += (sender, args) => LayoutToolbar();
            detailCard.SizeChanged += (sender, args) => LayoutDetailCard();
            SizeChanged += (sender, args) => LayoutPage();
        }

        private void InitializeFacultySearchAppearance()
        {
            search.Text = SearchHint;
            search.ForeColor = Color.FromArgb(108, 119, 117);
            if (filter.Items.Count > 0)
                filter.SelectedIndex = 0;
            LayoutPage();
        }
    }
}
