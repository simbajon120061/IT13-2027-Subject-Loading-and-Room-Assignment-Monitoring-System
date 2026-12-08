namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class ScheduleManagementControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnRerunCheck = new System.Windows.Forms.Button();
            this.btnResolve = new System.Windows.Forms.Button();
            this.lblFormId = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.dgvSchedules = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnPublish = new System.Windows.Forms.Button();
            this.cboSelectionFilter = new System.Windows.Forms.ComboBox();
            this.cboFacultyFilter = new System.Windows.Forms.ComboBox();
            this.btnAddClass = new System.Windows.Forms.Button();
            this.pnlConflictCheck = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.cboRoomFilter = new System.Windows.Forms.ComboBox();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFaculty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).BeginInit();
            this.pnlConflictCheck.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRerunCheck
            // 
            this.btnRerunCheck.Location = new System.Drawing.Point(200, 574);
            this.btnRerunCheck.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRerunCheck.Name = "btnRerunCheck";
            this.btnRerunCheck.Size = new System.Drawing.Size(165, 48);
            this.btnRerunCheck.TabIndex = 17;
            this.btnRerunCheck.Text = "Re-run Check";
            this.btnRerunCheck.UseVisualStyleBackColor = true;
            // 
            // btnResolve
            // 
            this.btnResolve.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnResolve.ForeColor = System.Drawing.Color.White;
            this.btnResolve.Location = new System.Drawing.Point(29, 574);
            this.btnResolve.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnResolve.Name = "btnResolve";
            this.btnResolve.Size = new System.Drawing.Size(164, 48);
            this.btnResolve.TabIndex = 16;
            this.btnResolve.Text = "Resolve";
            this.btnResolve.UseVisualStyleBackColor = false;
            // 
            // lblFormId
            // 
            this.lblFormId.AutoSize = true;
            this.lblFormId.Location = new System.Drawing.Point(24, 61);
            this.lblFormId.Name = "lblFormId";
            this.lblFormId.Size = new System.Drawing.Size(163, 22);
            this.lblFormId.TabIndex = 1;
            this.lblFormId.Text = "Number of conflicts";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(25, 18);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(181, 29);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Conflict Check";
            // 
            // dgvSchedules
            // 
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            this.dgvSchedules.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvSchedules.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSchedules.BackgroundColor = System.Drawing.Color.White;
            this.dgvSchedules.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSchedules.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvSchedules.ColumnHeadersHeight = 40;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSchedules.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgvSchedules.EnableHeadersVisualStyles = false;
            this.dgvSchedules.Location = new System.Drawing.Point(33, 181);
            this.dgvSchedules.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvSchedules.Name = "dgvSchedules";
            this.dgvSchedules.RowHeadersVisible = false;
            this.dgvSchedules.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvSchedules.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvSchedules.RowTemplate.Height = 38;
            this.dgvSchedules.Size = new System.Drawing.Size(961, 651);
            this.dgvSchedules.TabIndex = 11;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.Black;
            this.txtSearch.Location = new System.Drawing.Point(16, 22);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(354, 32);
            this.txtSearch.TabIndex = 3;
            // 
            // btnPublish
            // 
            this.btnPublish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPublish.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPublish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublish.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPublish.Location = new System.Drawing.Point(1288, 16);
            this.btnPublish.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(182, 46);
            this.btnPublish.TabIndex = 9;
            this.btnPublish.Text = "Publish";
            this.btnPublish.UseVisualStyleBackColor = false;
            // 
            // cboSelectionFilter
            // 
            this.cboSelectionFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSelectionFilter.Location = new System.Drawing.Point(376, 22);
            this.cboSelectionFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboSelectionFilter.Name = "cboSelectionFilter";
            this.cboSelectionFilter.Size = new System.Drawing.Size(175, 34);
            this.cboSelectionFilter.TabIndex = 4;
            this.cboSelectionFilter.Text = "All selections";
            // 
            // cboFacultyFilter
            // 
            this.cboFacultyFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFacultyFilter.FormattingEnabled = true;
            this.cboFacultyFilter.Location = new System.Drawing.Point(557, 22);
            this.cboFacultyFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboFacultyFilter.Name = "cboFacultyFilter";
            this.cboFacultyFilter.Size = new System.Drawing.Size(165, 34);
            this.cboFacultyFilter.TabIndex = 5;
            this.cboFacultyFilter.Text = "All faculty";
            // 
            // btnAddClass
            // 
            this.btnAddClass.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAddClass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddClass.FlatAppearance.BorderSize = 0;
            this.btnAddClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClass.ForeColor = System.Drawing.Color.White;
            this.btnAddClass.Location = new System.Drawing.Point(1100, 16);
            this.btnAddClass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAddClass.Name = "btnAddClass";
            this.btnAddClass.Size = new System.Drawing.Size(172, 46);
            this.btnAddClass.TabIndex = 7;
            this.btnAddClass.Text = "+ Add Class";
            this.btnAddClass.UseVisualStyleBackColor = false;
            // 
            // pnlConflictCheck
            // 
            this.pnlConflictCheck.BackColor = System.Drawing.Color.White;
            this.pnlConflictCheck.Controls.Add(this.btnRerunCheck);
            this.pnlConflictCheck.Controls.Add(this.btnResolve);
            this.pnlConflictCheck.Controls.Add(this.lblFormId);
            this.pnlConflictCheck.Controls.Add(this.lblFormTitle);
            this.pnlConflictCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlConflictCheck.Location = new System.Drawing.Point(1015, 181);
            this.pnlConflictCheck.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlConflictCheck.Name = "pnlConflictCheck";
            this.pnlConflictCheck.Size = new System.Drawing.Size(507, 651);
            this.pnlConflictCheck.TabIndex = 12;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.cboRoomFilter);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.btnPublish);
            this.pnlToolbar.Controls.Add(this.cboSelectionFilter);
            this.pnlToolbar.Controls.Add(this.cboFacultyFilter);
            this.pnlToolbar.Controls.Add(this.btnAddClass);
            this.pnlToolbar.Location = new System.Drawing.Point(33, 83);
            this.pnlToolbar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1489, 76);
            this.pnlToolbar.TabIndex = 10;
            // 
            // cboRoomFilter
            // 
            this.cboRoomFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRoomFilter.Location = new System.Drawing.Point(728, 22);
            this.cboRoomFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboRoomFilter.Name = "cboRoomFilter";
            this.cboRoomFilter.Size = new System.Drawing.Size(175, 34);
            this.cboRoomFilter.TabIndex = 10;
            this.cboRoomFilter.Text = "All rooms";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(909, 22);
            this.cboStatusFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(173, 34);
            this.cboStatusFilter.TabIndex = 11;
            this.cboStatusFilter.Text = "All statuses";
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(1284, 49);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 20);
            this.lblCount.TabIndex = 9;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(26, 29);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(194, 40);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Schedules";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colSubject,
            this.colSection,
            this.colFaculty,
            this.colDays,
            this.colTime,
            this.colRoom,
            this.colStatus});
            this.dataGridView1.Location = new System.Drawing.Point(49, 199);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(927, 604);
            this.dataGridView1.TabIndex = 13;
            // 
            // colCode
            // 
            this.colCode.HeaderText = "Code";
            this.colCode.MinimumWidth = 8;
            this.colCode.Name = "colCode";
            this.colCode.Width = 150;
            // 
            // colSubject
            // 
            this.colSubject.HeaderText = "Subject";
            this.colSubject.MinimumWidth = 8;
            this.colSubject.Name = "colSubject";
            this.colSubject.Width = 150;
            // 
            // colSection
            // 
            this.colSection.HeaderText = "Section";
            this.colSection.MinimumWidth = 8;
            this.colSection.Name = "colSection";
            this.colSection.Width = 150;
            // 
            // colFaculty
            // 
            this.colFaculty.HeaderText = "Faculty";
            this.colFaculty.MinimumWidth = 8;
            this.colFaculty.Name = "colFaculty";
            this.colFaculty.Width = 150;
            // 
            // colDays
            // 
            this.colDays.HeaderText = "Days";
            this.colDays.MinimumWidth = 8;
            this.colDays.Name = "colDays";
            this.colDays.Width = 150;
            // 
            // colTime
            // 
            this.colTime.HeaderText = "Time";
            this.colTime.MinimumWidth = 8;
            this.colTime.Name = "colTime";
            this.colTime.Width = 150;
            // 
            // colRoom
            // 
            this.colRoom.HeaderText = "Room";
            this.colRoom.MinimumWidth = 8;
            this.colRoom.Name = "colRoom";
            this.colRoom.Width = 150;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.Width = 150;
            // 
            // ScheduleManagementControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.dgvSchedules);
            this.Controls.Add(this.pnlConflictCheck);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblTitle);
            this.Name = "ScheduleManagementControl";
            this.Size = new System.Drawing.Size(1568, 914);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSchedules)).EndInit();
            this.pnlConflictCheck.ResumeLayout(false);
            this.pnlConflictCheck.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRerunCheck;
        private System.Windows.Forms.Button btnResolve;
        private System.Windows.Forms.Label lblFormId;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.DataGridView dgvSchedules;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnPublish;
        private System.Windows.Forms.ComboBox cboSelectionFilter;
        private System.Windows.Forms.ComboBox cboFacultyFilter;
        private System.Windows.Forms.Button btnAddClass;
        private System.Windows.Forms.Panel pnlConflictCheck;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboRoomFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFaculty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
