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
    public partial class RegistrarSectionManagementControl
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
        private Label detailTitle;
        private Label detailBody;
        private Label sectionCodeLabel;
        private Label programLabel;
        private Label yearLabel;
        private Label capacityLabel;
        private TextBox sectionCodeInput;
        private ComboBox programInput;
        private ComboBox yearInput;
        private NumericUpDown capacityInput;
        private Panel separator;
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
            this.detailTitle = new System.Windows.Forms.Label();
            this.detailBody = new System.Windows.Forms.Label();
            this.separator = new System.Windows.Forms.Panel();
            this.sectionCodeLabel = new System.Windows.Forms.Label();
            this.sectionCodeInput = new System.Windows.Forms.TextBox();
            this.programLabel = new System.Windows.Forms.Label();
            this.programInput = new System.Windows.Forms.ComboBox();
            this.yearLabel = new System.Windows.Forms.Label();
            this.yearInput = new System.Windows.Forms.ComboBox();
            this.capacityLabel = new System.Windows.Forms.Label();
            this.capacityInput = new System.Windows.Forms.NumericUpDown();
            this.actionButton = new System.Windows.Forms.Button();
            this.pageLayout.SuspendLayout();
            this.splitLayout.SuspendLayout();
            this.listCard.SuspendLayout();
            this.listLayout.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.detailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.capacityInput)).BeginInit();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 1;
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
            this.splitLayout.Size = new System.Drawing.Size(1835, 821);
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
            this.listCard.Size = new System.Drawing.Size(1223, 821);
            this.listCard.TabIndex = 0;
            // 
            // listLayout
            // 
            this.listLayout.ColumnCount = 1;
            this.listLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.listLayout.Controls.Add(this.grid, 0, 1);
            this.listLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listLayout.Location = new System.Drawing.Point(0, 0);
            this.listLayout.Margin = new System.Windows.Forms.Padding(0);
            this.listLayout.Name = "listLayout";
            this.listLayout.RowCount = 2;
            this.listLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this.listLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.listLayout.Size = new System.Drawing.Size(1223, 821);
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
            this.toolbarCard.Size = new System.Drawing.Size(1223, 66);
            this.toolbarCard.TabIndex = 0;
            // 
            // search
            // 
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.search.Location = new System.Drawing.Point(16, 17);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(224, 27);
            this.search.TabIndex = 0;
            this.search.Text = "Search section code...";
            // 
            // filter
            // 
            this.filter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filter.Items.AddRange(new object[] { "All Programs", "BSCS", "BSIT", "BSCPE" });
            this.filter.Location = new System.Drawing.Point(252, 16);
            this.filter.Name = "filter";
            this.filter.Size = new System.Drawing.Size(110, 28);
            this.filter.TabIndex = 1;
            // 
            // count
            // 
            this.count.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.count.AutoSize = true;
            this.count.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.count.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.count.Location = new System.Drawing.Point(1543, 24);
            this.count.Name = "count";
            this.count.Size = new System.Drawing.Size(125, 20);
            this.count.TabIndex = 2;
            this.count.Text = "24 active sections";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoGenerateColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(250)))));
            this.grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grid.ColumnHeadersHeight = 40;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle3;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.grid.Location = new System.Drawing.Point(3, 69);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 49;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1217, 749);
            this.grid.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "SectionCode";
            this.dataGridViewTextBoxColumn1.FillWeight = 95F;
            this.dataGridViewTextBoxColumn1.HeaderText = "Section";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 82;
            this.dataGridViewTextBoxColumn1.Name = "SectionCode";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ProgramYear";
            this.dataGridViewTextBoxColumn2.FillWeight = 135F;
            this.dataGridViewTextBoxColumn2.HeaderText = "Program & Year";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 125;
            this.dataGridViewTextBoxColumn2.Name = "ProgramYear";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Students";
            this.dataGridViewTextBoxColumn3.FillWeight = 90F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Students";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 85;
            this.dataGridViewTextBoxColumn3.Name = "Students";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "EnrolledSubjects";
            this.dataGridViewTextBoxColumn4.FillWeight = 125F;
            this.dataGridViewTextBoxColumn4.HeaderText = "Enrolled Subjects";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 112;
            this.dataGridViewTextBoxColumn4.Name = "EnrolledSubjects";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "OverlapCheck";
            this.dataGridViewTextBoxColumn5.FillWeight = 120F;
            this.dataGridViewTextBoxColumn5.HeaderText = "Overlap Check";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 110;
            this.dataGridViewTextBoxColumn5.Name = "OverlapCheck";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // detailCard
            // 
            this.detailCard.BackColor = System.Drawing.Color.White;
            this.detailCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.detailCard.Controls.Add(this.detailTitle);
            this.detailCard.Controls.Add(this.detailBody);
            this.detailCard.Controls.Add(this.separator);
            this.detailCard.Controls.Add(this.sectionCodeLabel);
            this.detailCard.Controls.Add(this.sectionCodeInput);
            this.detailCard.Controls.Add(this.programLabel);
            this.detailCard.Controls.Add(this.programInput);
            this.detailCard.Controls.Add(this.yearLabel);
            this.detailCard.Controls.Add(this.yearInput);
            this.detailCard.Controls.Add(this.capacityLabel);
            this.detailCard.Controls.Add(this.capacityInput);
            this.detailCard.Controls.Add(this.actionButton);
            this.detailCard.CornerRadius = 9;
            this.detailCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailCard.Location = new System.Drawing.Point(1247, 0);
            this.detailCard.Margin = new System.Windows.Forms.Padding(0);
            this.detailCard.Name = "detailCard";
            this.detailCard.Padding = new System.Windows.Forms.Padding(20);
            this.detailCard.Size = new System.Drawing.Size(588, 821);
            this.detailCard.TabIndex = 1;
            // 
            // detailTitle
            // 
            this.detailTitle.AutoSize = true;
            this.detailTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.detailTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.detailTitle.Location = new System.Drawing.Point(20, 18);
            this.detailTitle.Name = "detailTitle";
            this.detailTitle.Size = new System.Drawing.Size(188, 25);
            this.detailTitle.TabIndex = 0;
            this.detailTitle.Text = "Create Class Section";
            // 
            // detailBody
            // 
            this.detailBody.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.detailBody.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.detailBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.detailBody.Location = new System.Drawing.Point(20, 43);
            this.detailBody.Name = "detailBody";
            this.detailBody.Size = new System.Drawing.Size(548, 34);
            this.detailBody.TabIndex = 1;
            this.detailBody.Text = "Group students by program and year level for conflict checking.";
            // 
            // separator
            // 
            this.separator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.separator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.separator.Location = new System.Drawing.Point(20, 88);
            this.separator.Name = "separator";
            this.separator.Size = new System.Drawing.Size(548, 1);
            this.separator.TabIndex = 2;
            // 
            // sectionCodeLabel
            // 
            this.sectionCodeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.sectionCodeLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.sectionCodeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.sectionCodeLabel.Location = new System.Drawing.Point(20, 104);
            this.sectionCodeLabel.Name = "sectionCodeLabel";
            this.sectionCodeLabel.Size = new System.Drawing.Size(528, 18);
            this.sectionCodeLabel.TabIndex = 3;
            this.sectionCodeLabel.Text = "Section Code";
            // 
            // sectionCodeInput
            // 
            this.sectionCodeInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.sectionCodeInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sectionCodeInput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sectionCodeInput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(128)))), ((int)(((byte)(126)))));
            this.sectionCodeInput.Location = new System.Drawing.Point(20, 125);
            this.sectionCodeInput.Name = "sectionCodeInput";
            this.sectionCodeInput.Size = new System.Drawing.Size(548, 27);
            this.sectionCodeInput.TabIndex = 4;
            this.sectionCodeInput.Text = "e.g., BSCS-1C";
            // 
            // programLabel
            // 
            this.programLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.programLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.programLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.programLabel.Location = new System.Drawing.Point(20, 176);
            this.programLabel.Name = "programLabel";
            this.programLabel.Size = new System.Drawing.Size(528, 18);
            this.programLabel.TabIndex = 5;
            this.programLabel.Text = "Academic Program";
            // 
            // programInput
            // 
            this.programInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.programInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.programInput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.programInput.Items.AddRange(new object[] { "B.S. Computer Science (BSCS)", "B.S. Information Technology (BSIT)", "B.S. Computer Engineering (BSCPE)" });
            this.programInput.Location = new System.Drawing.Point(20, 197);
            this.programInput.Name = "programInput";
            this.programInput.Size = new System.Drawing.Size(548, 28);
            this.programInput.TabIndex = 6;
            // 
            // yearLabel
            // 
            this.yearLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.yearLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.yearLabel.Location = new System.Drawing.Point(20, 249);
            this.yearLabel.Name = "yearLabel";
            this.yearLabel.Size = new System.Drawing.Size(110, 18);
            this.yearLabel.TabIndex = 7;
            this.yearLabel.Text = "Year Level";
            // 
            // yearInput
            // 
            this.yearInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.yearInput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.yearInput.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            this.yearInput.Location = new System.Drawing.Point(20, 270);
            this.yearInput.Name = "yearInput";
            this.yearInput.Size = new System.Drawing.Size(116, 28);
            this.yearInput.TabIndex = 8;
            // 
            // capacityLabel
            // 
            this.capacityLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.capacityLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.capacityLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.capacityLabel.Location = new System.Drawing.Point(150, 249);
            this.capacityLabel.Name = "capacityLabel";
            this.capacityLabel.Size = new System.Drawing.Size(398, 18);
            this.capacityLabel.TabIndex = 9;
            this.capacityLabel.Text = "Max Capacity";
            // 
            // capacityInput
            // 
            this.capacityInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.capacityInput.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.capacityInput.Location = new System.Drawing.Point(150, 270);
            this.capacityInput.Maximum = new decimal (new int[] { 200, 0, 0, 0 });
            this.capacityInput.Minimum = new decimal (new int[] { 1, 0, 0, 0 });
            this.capacityInput.Name = "capacityInput";
            this.capacityInput.Size = new System.Drawing.Size(418, 27);
            this.capacityInput.TabIndex = 10;
            this.capacityInput.Value = new decimal (new int[] { 40, 0, 0, 0 });
            // 
            // actionButton
            // 
            this.actionButton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.actionButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.actionButton.FlatAppearance.BorderSize = 0;
            this.actionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.actionButton.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.actionButton.ForeColor = System.Drawing.Color.White;
            this.actionButton.Location = new System.Drawing.Point(20, 333);
            this.actionButton.Name = "actionButton";
            this.actionButton.Size = new System.Drawing.Size(548, 38);
            this.actionButton.TabIndex = 11;
            this.actionButton.Text = "Create Section";
            this.actionButton.UseVisualStyleBackColor = false;
            // 
            // RegistrarSectionManagementControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarSectionManagementControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.ResumeLayout(false);
            this.splitLayout.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.listLayout.ResumeLayout(false);
            this.toolbarCard.ResumeLayout(false);
            this.toolbarCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.detailCard.ResumeLayout(false);
            this.detailCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.capacityInput)).EndInit();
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
            if (pageLayout == null || splitLayout == null || listCard == null || detailCard == null)
                return;
            int width = Math.Max(0, ClientSize.Width);
            if (width == 0)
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
                int tableHeight = Math.Max(320, ClientSize.Height - 399);
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, tableHeight));
                splitLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 399F));
                splitLayout.SetCellPosition(listCard, new TableLayoutPanelCellPosition(0, 0));
                splitLayout.SetCellPosition(detailCard, new TableLayoutPanelCellPosition(0, 1));
                splitLayout.Height = tableHeight + 399;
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
            detailCard.Dock = DockStyle.Top;
            detailCard.Height = 399;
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
            search.SetBounds(16, 17, 224, 32);
            filter.SetBounds(252, 17, 110, 32);
            const int countWidth = 142;
            count.SetBounds(Math.Max(370, width - countWidth - 16), 17, countWidth, 32);
            count.TextAlign = ContentAlignment.MiddleRight;
            count.AutoSize = false;
        }

        private void LayoutDetailCard()
        {
            if (detailCard == null || detailTitle == null || actionButton == null)
                return;
            int contentWidth = Math.Max(0, detailCard.ClientSize.Width - 40);
            if (contentWidth <= 0)
                return;
            const int left = 20;
            detailTitle.SetBounds(left, 18, contentWidth, 26);
            detailBody.SetBounds(left, 43, contentWidth, 36);
            separator.SetBounds(left, 88, contentWidth, 1);
            sectionCodeLabel.SetBounds(left, 104, contentWidth, 18);
            sectionCodeInput.SetBounds(left, 125, contentWidth, 34);
            programLabel.SetBounds(left, 176, contentWidth, 18);
            programInput.SetBounds(left, 197, contentWidth, 34);
            int yearWidth = Math.Max(92, (contentWidth - 12) / 2);
            int capacityLeft = left + yearWidth + 12;
            int capacityWidth = Math.Max(88, contentWidth - yearWidth - 12);
            yearLabel.SetBounds(left, 249, yearWidth, 18);
            yearInput.SetBounds(left, 270, yearWidth, 34);
            capacityLabel.SetBounds(capacityLeft, 249, capacityWidth, 18);
            capacityInput.SetBounds(capacityLeft, 270, capacityWidth, 34);
            actionButton.SetBounds(left, Math.Max(333, detailCard.ClientSize.Height - 58), contentWidth, 38);
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= grid.Rows.Count)
                return;
            string columnName = grid.Columns[e.ColumnIndex].Name;
            string text = Convert.ToString(e.FormattedValue) ?? "";
            if (columnName == "SectionCode")
            {
                e.PaintBackground(e.CellBounds, true);
                using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
                    TextRenderer.DrawText(e.Graphics, text, font, new Rectangle(e.CellBounds.Left + 12, e.CellBounds.Top, e.CellBounds.Width - 20, e.CellBounds.Height), Color.FromArgb(0, 75, 69), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                PaintRowDivider(e);
                e.Handled = true;
                return;
            }

            if (columnName != "OverlapCheck")
                return;
            e.PaintBackground(e.CellBounds, true);
            bool conflict = text.IndexOf("Overlap", StringComparison.OrdinalIgnoreCase) >= 0;
            Color fill = conflict ? Color.FromArgb(255, 218, 216) : Color.FromArgb(220, 252, 231);
            Color ink = conflict ? Color.FromArgb(160, 25, 25) : Color.FromArgb(22, 101, 52);
            using (var font = new Font("Segoe UI", 7F, FontStyle.Bold))
            using (var brush = new SolidBrush(fill))
            {
                int width = Math.Min(e.CellBounds.Width - 12, Math.Max(72, TextRenderer.MeasureText(text, font).Width + 18));
                var badge = new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - width) / 2, e.CellBounds.Top + (e.CellBounds.Height - 23) / 2, width, 23);
                using (GraphicsPath path = RoundedPath(badge, 12))
                    e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, text, font, badge, ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }

            PaintRowDivider(e);
            e.Handled = true;
        }

        private static void PaintRowDivider(DataGridViewCellPaintingEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(193, 207, 204)))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

#endregion
        private void InitializeSectionLayoutEvents()
        {
            grid.CellPainting += Grid_CellPainting;
            toolbarCard.SizeChanged += (sender, args) => LayoutToolbar();
            detailCard.SizeChanged += (sender, args) => LayoutDetailCard();
            SizeChanged += (sender, args) => LayoutPage();
        }

        private void InitializeSectionInputsAppearance()
        {
            search.Text = SearchHint;
            sectionCodeInput.Text = SectionHint;
            search.ForeColor = Color.FromArgb(108, 119, 117);
            sectionCodeInput.ForeColor = Color.FromArgb(108, 119, 117);
            if (filter.Items.Count > 0)
                filter.SelectedIndex = 0;
            if (programInput.Items.Count > 0)
                programInput.SelectedIndex = 0;
            if (yearInput.Items.Count > 0)
                yearInput.SelectedIndex = 0;
            detailTitle.AutoSize = false;
            LayoutPage();
        }
    }
}
