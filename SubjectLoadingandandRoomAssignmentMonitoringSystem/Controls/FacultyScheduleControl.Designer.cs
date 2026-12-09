namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class FacultyScheduleControl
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
            this.cboWeek = new System.Windows.Forms.ComboBox();
            this.pnlToolBar = new System.Windows.Forms.Panel();
            this.btnListView = new System.Windows.Forms.Button();
            this.btnWeekView = new System.Windows.Forms.Button();
            this.cboTerm = new System.Windows.Forms.ComboBox();
            this.dgvTimetable = new System.Windows.Forms.DataGridView();
            this.pnlToday = new System.Windows.Forms.Panel();
            this.lblTotalLoad = new System.Windows.Forms.Label();
            this.lblNextClass = new System.Windows.Forms.Label();
            this.lblCurrentClass = new System.Windows.Forms.Label();
            this.lblTodayDate = new System.Windows.Forms.Label();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.pnlToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimetable)).BeginInit();
            this.pnlToday.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(28, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(262, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "My Schedule";
            // 
            // cboWeek
            // 
            this.cboWeek.FormattingEnabled = true;
            this.cboWeek.Location = new System.Drawing.Point(25, 25);
            this.cboWeek.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboWeek.Name = "cboWeek";
            this.cboWeek.Size = new System.Drawing.Size(230, 28);
            this.cboWeek.TabIndex = 1;
            // 
            // pnlToolBar
            // 
            this.pnlToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolBar.BackColor = System.Drawing.Color.White;
            this.pnlToolBar.Controls.Add(this.btnListView);
            this.pnlToolBar.Controls.Add(this.btnWeekView);
            this.pnlToolBar.Controls.Add(this.cboTerm);
            this.pnlToolBar.Controls.Add(this.cboWeek);
            this.pnlToolBar.Location = new System.Drawing.Point(36, 93);
            this.pnlToolBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlToolBar.Name = "pnlToolBar";
            this.pnlToolBar.Size = new System.Drawing.Size(1383, 74);
            this.pnlToolBar.TabIndex = 2;
            // 
            // btnListView
            // 
            this.btnListView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListView.Location = new System.Drawing.Point(1205, 20);
            this.btnListView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnListView.Name = "btnListView";
            this.btnListView.Size = new System.Drawing.Size(135, 38);
            this.btnListView.TabIndex = 4;
            this.btnListView.Text = "List View";
            this.btnListView.UseVisualStyleBackColor = true;
            // 
            // btnWeekView
            // 
            this.btnWeekView.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnWeekView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWeekView.ForeColor = System.Drawing.Color.White;
            this.btnWeekView.Location = new System.Drawing.Point(1048, 20);
            this.btnWeekView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnWeekView.Name = "btnWeekView";
            this.btnWeekView.Size = new System.Drawing.Size(142, 38);
            this.btnWeekView.TabIndex = 3;
            this.btnWeekView.Text = "Week View";
            this.btnWeekView.UseVisualStyleBackColor = false;
            // 
            // cboTerm
            // 
            this.cboTerm.FormattingEnabled = true;
            this.cboTerm.Location = new System.Drawing.Point(271, 25);
            this.cboTerm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboTerm.Name = "cboTerm";
            this.cboTerm.Size = new System.Drawing.Size(214, 28);
            this.cboTerm.TabIndex = 2;
            // 
            // dgvTimetable
            // 
            this.dgvTimetable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTimetable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimetable.Location = new System.Drawing.Point(36, 189);
            this.dgvTimetable.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvTimetable.Name = "dgvTimetable";
            this.dgvTimetable.RowHeadersWidth = 51;
            this.dgvTimetable.RowTemplate.Height = 24;
            this.dgvTimetable.Size = new System.Drawing.Size(1012, 630);
            this.dgvTimetable.TabIndex = 4;
            // 
            // pnlToday
            // 
            this.pnlToday.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToday.BackColor = System.Drawing.Color.White;
            this.pnlToday.Controls.Add(this.lblTotalLoad);
            this.pnlToday.Controls.Add(this.lblNextClass);
            this.pnlToday.Controls.Add(this.lblCurrentClass);
            this.pnlToday.Controls.Add(this.lblTodayDate);
            this.pnlToday.Controls.Add(this.lblTodayTitle);
            this.pnlToday.Location = new System.Drawing.Point(1071, 190);
            this.pnlToday.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlToday.Name = "pnlToday";
            this.pnlToday.Size = new System.Drawing.Size(348, 629);
            this.pnlToday.TabIndex = 5;
            // 
            // lblTotalLoad
            // 
            this.lblTotalLoad.AutoSize = true;
            this.lblTotalLoad.Location = new System.Drawing.Point(25, 240);
            this.lblTotalLoad.Name = "lblTotalLoad";
            this.lblTotalLoad.Size = new System.Drawing.Size(80, 20);
            this.lblTotalLoad.TabIndex = 4;
            this.lblTotalLoad.Text = "TotalLoad";
            // 
            // lblNextClass
            // 
            this.lblNextClass.AutoSize = true;
            this.lblNextClass.Location = new System.Drawing.Point(25, 184);
            this.lblNextClass.Name = "lblNextClass";
            this.lblNextClass.Size = new System.Drawing.Size(80, 20);
            this.lblNextClass.TabIndex = 3;
            this.lblNextClass.Text = "NextClass";
            // 
            // lblCurrentClass
            // 
            this.lblCurrentClass.AutoSize = true;
            this.lblCurrentClass.Location = new System.Drawing.Point(25, 128);
            this.lblCurrentClass.Name = "lblCurrentClass";
            this.lblCurrentClass.Size = new System.Drawing.Size(101, 20);
            this.lblCurrentClass.TabIndex = 2;
            this.lblCurrentClass.Text = "CurrentClass";
            // 
            // lblTodayDate
            // 
            this.lblTodayDate.AutoSize = true;
            this.lblTodayDate.Location = new System.Drawing.Point(25, 64);
            this.lblTodayDate.Name = "lblTodayDate";
            this.lblTodayDate.Size = new System.Drawing.Size(87, 20);
            this.lblTodayDate.TabIndex = 1;
            this.lblTodayDate.Text = "TodayDate";
            // 
            // lblTodayTitle
            // 
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayTitle.Location = new System.Drawing.Point(21, 21);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(139, 29);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "TodayTitle";
            // 
            // FacultyScheduleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlToday);
            this.Controls.Add(this.dgvTimetable);
            this.Controls.Add(this.pnlToolBar);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FacultyScheduleControl";
            this.Size = new System.Drawing.Size(1453, 855);
            this.pnlToolBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimetable)).EndInit();
            this.pnlToday.ResumeLayout(false);
            this.pnlToday.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboWeek;
        private System.Windows.Forms.Panel pnlToolBar;
        private System.Windows.Forms.Button btnListView;
        private System.Windows.Forms.Button btnWeekView;
        private System.Windows.Forms.ComboBox cboTerm;
        private System.Windows.Forms.DataGridView dgvTimetable;
        private System.Windows.Forms.Panel pnlToday;
        private System.Windows.Forms.Label lblTotalLoad;
        private System.Windows.Forms.Label lblNextClass;
        private System.Windows.Forms.Label lblCurrentClass;
        private System.Windows.Forms.Label lblTodayDate;
        private System.Windows.Forms.Label lblTodayTitle;
    }
}
