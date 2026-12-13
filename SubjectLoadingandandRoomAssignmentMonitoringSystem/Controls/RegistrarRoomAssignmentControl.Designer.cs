using System.Drawing;
using System.Windows.Forms;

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
        private RoundedPanel pnlAssignRoom;
        private Label lblSelectedClass;
        private Label lblAssignmentTitle;
        private Label lblSelectedSlot;
        private Panel assignmentDivider;
        private FlowLayoutPanel roomChoices;
        private Button btnAssignRoom;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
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
            this.scheduleCard.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.scheduleCard.Name = "scheduleCard";
            this.scheduleCard.Padding = new System.Windows.Forms.Padding(1);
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
            this.cboClassFilter.Items.AddRange(new object[] {
            "Needs Room First",
            "All Classes"});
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
            this.dgvSchedules.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.classColumn,
            this.timeColumn,
            this.requiredTypeColumn,
            this.assignedRoomColumn});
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
            this.roomChoices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
            this.btnAssignRoom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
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
    }
}
