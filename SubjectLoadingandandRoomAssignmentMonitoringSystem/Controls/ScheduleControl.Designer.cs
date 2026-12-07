namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class ScheduleControl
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
            this.cboTerm = new System.Windows.Forms.ComboBox();
            this.btnWeekView = new System.Windows.Forms.Button();
            this.btnListView = new System.Windows.Forms.Button();
            this.dgvTimetable = new System.Windows.Forms.DataGridView();
            this.pnlToday = new System.Windows.Forms.Panel();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.lblTodayDate = new System.Windows.Forms.Label();
            this.lblCurrentClass = new System.Windows.Forms.Label();
            this.lblNextClass = new System.Windows.Forms.Label();
            this.lblTotalLoad = new System.Windows.Forms.Label();
            this.pnlToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimetable)).BeginInit();
            this.pnlToday.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(225, 39);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "My Schedule";
            // 
            // cboWeek
            // 
            this.cboWeek.FormattingEnabled = true;
            this.cboWeek.Location = new System.Drawing.Point(22, 20);
            this.cboWeek.Name = "cboWeek";
            this.cboWeek.Size = new System.Drawing.Size(205, 24);
            this.cboWeek.TabIndex = 1;
            // 
            // pnlToolBar
            // 
            this.pnlToolBar.BackColor = System.Drawing.Color.White;
            this.pnlToolBar.Controls.Add(this.btnListView);
            this.pnlToolBar.Controls.Add(this.btnWeekView);
            this.pnlToolBar.Controls.Add(this.cboTerm);
            this.pnlToolBar.Controls.Add(this.cboWeek);
            this.pnlToolBar.Location = new System.Drawing.Point(19, 81);
            this.pnlToolBar.Name = "pnlToolBar";
            this.pnlToolBar.Size = new System.Drawing.Size(1229, 59);
            this.pnlToolBar.TabIndex = 2;
            // 
            // cboTerm
            // 
            this.cboTerm.FormattingEnabled = true;
            this.cboTerm.Location = new System.Drawing.Point(241, 20);
            this.cboTerm.Name = "cboTerm";
            this.cboTerm.Size = new System.Drawing.Size(191, 24);
            this.cboTerm.TabIndex = 2;
            // 
            // btnWeekView
            // 
            this.btnWeekView.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnWeekView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWeekView.ForeColor = System.Drawing.Color.White;
            this.btnWeekView.Location = new System.Drawing.Point(932, 16);
            this.btnWeekView.Name = "btnWeekView";
            this.btnWeekView.Size = new System.Drawing.Size(126, 30);
            this.btnWeekView.TabIndex = 3;
            this.btnWeekView.Text = "Week View";
            this.btnWeekView.UseVisualStyleBackColor = false;
            // 
            // btnListView
            // 
            this.btnListView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListView.Location = new System.Drawing.Point(1071, 16);
            this.btnListView.Name = "btnListView";
            this.btnListView.Size = new System.Drawing.Size(120, 30);
            this.btnListView.TabIndex = 4;
            this.btnListView.Text = "List View";
            this.btnListView.UseVisualStyleBackColor = true;
            // 
            // dgvTimetable
            // 
            this.dgvTimetable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimetable.Location = new System.Drawing.Point(20, 161);
            this.dgvTimetable.Name = "dgvTimetable";
            this.dgvTimetable.RowHeadersWidth = 51;
            this.dgvTimetable.RowTemplate.Height = 24;
            this.dgvTimetable.Size = new System.Drawing.Size(900, 504);
            this.dgvTimetable.TabIndex = 4;
            // 
            // pnlToday
            // 
            this.pnlToday.BackColor = System.Drawing.Color.White;
            this.pnlToday.Controls.Add(this.lblTotalLoad);
            this.pnlToday.Controls.Add(this.lblNextClass);
            this.pnlToday.Controls.Add(this.lblCurrentClass);
            this.pnlToday.Controls.Add(this.lblTodayDate);
            this.pnlToday.Controls.Add(this.lblTodayTitle);
            this.pnlToday.Location = new System.Drawing.Point(939, 162);
            this.pnlToday.Name = "pnlToday";
            this.pnlToday.Size = new System.Drawing.Size(309, 503);
            this.pnlToday.TabIndex = 5;
            // 
            // lblTodayTitle
            // 
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayTitle.Location = new System.Drawing.Point(19, 17);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(115, 25);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "TodayTitle";
            // 
            // lblTodayDate
            // 
            this.lblTodayDate.AutoSize = true;
            this.lblTodayDate.Location = new System.Drawing.Point(22, 51);
            this.lblTodayDate.Name = "lblTodayDate";
            this.lblTodayDate.Size = new System.Drawing.Size(76, 16);
            this.lblTodayDate.TabIndex = 1;
            this.lblTodayDate.Text = "TodayDate";
            // 
            // lblCurrentClass
            // 
            this.lblCurrentClass.AutoSize = true;
            this.lblCurrentClass.Location = new System.Drawing.Point(22, 102);
            this.lblCurrentClass.Name = "lblCurrentClass";
            this.lblCurrentClass.Size = new System.Drawing.Size(83, 16);
            this.lblCurrentClass.TabIndex = 2;
            this.lblCurrentClass.Text = "CurrentClass";
            // 
            // lblNextClass
            // 
            this.lblNextClass.AutoSize = true;
            this.lblNextClass.Location = new System.Drawing.Point(22, 147);
            this.lblNextClass.Name = "lblNextClass";
            this.lblNextClass.Size = new System.Drawing.Size(68, 16);
            this.lblNextClass.TabIndex = 3;
            this.lblNextClass.Text = "NextClass";
            // 
            // lblTotalLoad
            // 
            this.lblTotalLoad.AutoSize = true;
            this.lblTotalLoad.Location = new System.Drawing.Point(22, 192);
            this.lblTotalLoad.Name = "lblTotalLoad";
            this.lblTotalLoad.Size = new System.Drawing.Size(69, 16);
            this.lblTotalLoad.TabIndex = 4;
            this.lblTotalLoad.Text = "TotalLoad";
            // 
            // ScheduleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlToday);
            this.Controls.Add(this.dgvTimetable);
            this.Controls.Add(this.pnlToolBar);
            this.Controls.Add(this.lblTitle);
            this.Name = "ScheduleControl";
            this.Size = new System.Drawing.Size(1251, 684);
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
