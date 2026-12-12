namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class AdminReportsControl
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblReportType = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.metricCards = new System.Windows.Forms.TableLayoutPanel();
            this.metricLoadCard = new RoundedPanel(); this.metricRoomCard = new RoundedPanel(); this.metricScheduleCard = new RoundedPanel();
            this.lblMetricLoadTitle = new System.Windows.Forms.Label(); this.lblMetricRoomTitle = new System.Windows.Forms.Label(); this.lblMetricScheduleTitle = new System.Windows.Forms.Label();
            this.metricLoadValue = new System.Windows.Forms.Label(); this.metricRoomValue = new System.Windows.Forms.Label(); this.metricScheduleValue = new System.Windows.Forms.Label();
            this.metricLoadNote = new System.Windows.Forms.Label(); this.metricRoomNote = new System.Windows.Forms.Label(); this.metricScheduleNote = new System.Windows.Forms.Label();
            this.panel2 = new RoundedPanel();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.cmbPerFaculty = new System.Windows.Forms.ComboBox();
            this.pnlFacultyLoadingReport = new RoundedPanel();
            this.lblFacultyLoadingReportResult = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colFacullty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepartment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubjects = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaxUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFacultyLoadingReport = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlFacultyLoadingReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.Controls.Add(this.lblReportType);
            this.panel1.Location = new System.Drawing.Point(24, 64);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(418, 495);
            this.panel1.TabIndex = 0;
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportType.Location = new System.Drawing.Point(12, 10);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(130, 25);
            this.lblReportType.TabIndex = 4;
            this.lblReportType.Text = "Report Type";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(127, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Reports";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.Controls.Add(this.btnExportExcel);
            this.panel2.Controls.Add(this.btnExportPDF);
            this.panel2.Controls.Add(this.btnGenerateReport);
            this.panel2.Controls.Add(this.comboBox2);
            this.panel2.Controls.Add(this.cmbPerFaculty);
            this.panel2.Location = new System.Drawing.Point(460, 64);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(852, 59);
            this.panel2.TabIndex = 1;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportExcel.ForeColor = System.Drawing.Color.Black;
            this.btnExportExcel.Location = new System.Drawing.Point(705, 10);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(130, 37);
            this.btnExportExcel.TabIndex = 9;
            this.btnExportExcel.Text = "Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            // 
            // btnExportPDF
            // 
            this.btnExportPDF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPDF.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportPDF.ForeColor = System.Drawing.Color.Black;
            this.btnExportPDF.Location = new System.Drawing.Point(558, 10);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(132, 37);
            this.btnExportPDF.TabIndex = 7;
            this.btnExportPDF.Text = "Export PDF";
            this.btnExportPDF.UseVisualStyleBackColor = false;
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReport.ForeColor = System.Drawing.Color.White;
            this.btnGenerateReport.Location = new System.Drawing.Point(378, 10);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(145, 37);
            this.btnGenerateReport.TabIndex = 8;
            this.btnGenerateReport.Text = "Generate";
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            // 
            // comboBox2
            // 
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(183, 15);
            this.comboBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(177, 30);
            this.comboBox2.TabIndex = 1;
            this.comboBox2.Text = "All Departments";
            // 
            // cmbPerFaculty
            // 
            this.cmbPerFaculty.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPerFaculty.FormattingEnabled = true;
            this.cmbPerFaculty.Location = new System.Drawing.Point(15, 15);
            this.cmbPerFaculty.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbPerFaculty.Name = "cmbPerFaculty";
            this.cmbPerFaculty.Size = new System.Drawing.Size(155, 30);
            this.cmbPerFaculty.TabIndex = 0;
            this.cmbPerFaculty.Text = "Per Faculty";
            // 
            // pnlFacultyLoadingReport
            // 
            this.pnlFacultyLoadingReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFacultyLoadingReport.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlFacultyLoadingReport.Controls.Add(this.lblFacultyLoadingReportResult);
            this.pnlFacultyLoadingReport.Controls.Add(this.dataGridView1);
            this.pnlFacultyLoadingReport.Controls.Add(this.lblFacultyLoadingReport);
            this.pnlFacultyLoadingReport.Location = new System.Drawing.Point(460, 133);
            this.pnlFacultyLoadingReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlFacultyLoadingReport.Name = "pnlFacultyLoadingReport";
            this.pnlFacultyLoadingReport.Size = new System.Drawing.Size(852, 432);
            this.pnlFacultyLoadingReport.TabIndex = 1;
            // 
            // lblFacultyLoadingReportResult
            // 
            this.lblFacultyLoadingReportResult.AutoSize = true;
            this.lblFacultyLoadingReportResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultyLoadingReportResult.Location = new System.Drawing.Point(11, 400);
            this.lblFacultyLoadingReportResult.Name = "lblFacultyLoadingReportResult";
            this.lblFacultyLoadingReportResult.Size = new System.Drawing.Size(722, 24);
            this.lblFacultyLoadingReportResult.TabIndex = 4;
            this.lblFacultyLoadingReportResult.Text = "Display the number of faculty, overload waiting approval, and data and time gener" +
    "ated";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFacullty,
            this.colDepartment,
            this.colSubjects,
            this.colUnits,
            this.colHours,
            this.colMaxUnits,
            this.colStatus});
            this.dataGridView1.Location = new System.Drawing.Point(3, 43);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(850, 350);
            this.dataGridView1.TabIndex = 3;
            // 
            // colFacullty
            // 
            this.colFacullty.HeaderText = "Faculty";
            this.colFacullty.MinimumWidth = 8;
            this.colFacullty.Name = "colFacullty";
            this.colFacullty.Width = 150;
            // 
            // colDepartment
            // 
            this.colDepartment.HeaderText = "Department";
            this.colDepartment.MinimumWidth = 8;
            this.colDepartment.Name = "colDepartment";
            this.colDepartment.Width = 150;
            // 
            // colSubjects
            // 
            this.colSubjects.HeaderText = "Subjects";
            this.colSubjects.MinimumWidth = 8;
            this.colSubjects.Name = "colSubjects";
            this.colSubjects.Width = 150;
            // 
            // colUnits
            // 
            this.colUnits.HeaderText = "Units";
            this.colUnits.MinimumWidth = 8;
            this.colUnits.Name = "colUnits";
            this.colUnits.Width = 150;
            // 
            // colHours
            // 
            this.colHours.HeaderText = "Hours/week";
            this.colHours.MinimumWidth = 8;
            this.colHours.Name = "colHours";
            this.colHours.Width = 150;
            // 
            // colMaxUnits
            // 
            this.colMaxUnits.HeaderText = "Max Units";
            this.colMaxUnits.MinimumWidth = 8;
            this.colMaxUnits.Name = "colMaxUnits";
            this.colMaxUnits.Width = 150;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.Width = 150;
            // 
            // lblFacultyLoadingReport
            // 
            this.lblFacultyLoadingReport.AutoSize = true;
            this.lblFacultyLoadingReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultyLoadingReport.Location = new System.Drawing.Point(11, 9);
            this.lblFacultyLoadingReport.Name = "lblFacultyLoadingReport";
            this.lblFacultyLoadingReport.Size = new System.Drawing.Size(234, 25);
            this.lblFacultyLoadingReport.TabIndex = 2;
            this.lblFacultyLoadingReport.Text = "Faculty Loading Report";
            // 
            // AdminReportsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlFacultyLoadingReport);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panel1);
            this.BackColor = System.Drawing.Color.FromArgb(247, 249, 247); this.Size = new System.Drawing.Size(1280, 860);
            this.lblTitle.Visible = false; this.panel1.Visible = false;
            this.metricCards.BackColor = System.Drawing.Color.FromArgb(247, 249, 247); this.metricCards.ColumnCount = 3; this.metricCards.RowCount = 1;
            this.metricCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.metricCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.metricCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.metricCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.metricLoadCard.Dock = System.Windows.Forms.DockStyle.Fill; this.metricLoadCard.BackColor = System.Drawing.Color.White; this.metricLoadCard.BorderColor = System.Drawing.Color.FromArgb(190, 204, 201); this.metricLoadCard.CornerRadius = 9; this.metricLoadCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0); this.metricLoadCard.Padding = new System.Windows.Forms.Padding(16);
            this.lblMetricLoadTitle.AutoSize = true; this.lblMetricLoadTitle.Text = "Overall Faculty Load Rate"; this.lblMetricLoadTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.lblMetricLoadTitle.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89); this.lblMetricLoadTitle.Location = new System.Drawing.Point(16, 14);
            this.metricLoadValue.AutoSize = true; this.metricLoadValue.Text = "—"; this.metricLoadValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold); this.metricLoadValue.ForeColor = System.Drawing.Color.FromArgb(0, 79, 72); this.metricLoadValue.Location = new System.Drawing.Point(16, 40);
            this.metricLoadNote.AutoSize = true; this.metricLoadNote.Text = "Loading live metrics"; this.metricLoadNote.Font = new System.Drawing.Font("Segoe UI", 8.5F); this.metricLoadNote.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89); this.metricLoadNote.Location = new System.Drawing.Point(16, 82);
            this.metricLoadCard.Controls.Add(this.lblMetricLoadTitle); this.metricLoadCard.Controls.Add(this.metricLoadValue); this.metricLoadCard.Controls.Add(this.metricLoadNote);
            this.metricRoomCard.Dock = System.Windows.Forms.DockStyle.Fill; this.metricRoomCard.BackColor = System.Drawing.Color.White; this.metricRoomCard.BorderColor = System.Drawing.Color.FromArgb(190, 204, 201); this.metricRoomCard.CornerRadius = 9; this.metricRoomCard.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0); this.metricRoomCard.Padding = new System.Windows.Forms.Padding(16);
            this.lblMetricRoomTitle.AutoSize = true; this.lblMetricRoomTitle.Text = "Room Utilization Rate"; this.lblMetricRoomTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.lblMetricRoomTitle.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89); this.lblMetricRoomTitle.Location = new System.Drawing.Point(16, 14);
            this.metricRoomValue.AutoSize = true; this.metricRoomValue.Text = "—"; this.metricRoomValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold); this.metricRoomValue.ForeColor = System.Drawing.Color.FromArgb(0, 79, 72); this.metricRoomValue.Location = new System.Drawing.Point(16, 40);
            this.metricRoomNote.AutoSize = true; this.metricRoomNote.Text = "Loading live metrics"; this.metricRoomNote.Font = new System.Drawing.Font("Segoe UI", 8.5F); this.metricRoomNote.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89); this.metricRoomNote.Location = new System.Drawing.Point(16, 82);
            this.metricRoomCard.Controls.Add(this.lblMetricRoomTitle); this.metricRoomCard.Controls.Add(this.metricRoomValue); this.metricRoomCard.Controls.Add(this.metricRoomNote);
            this.metricScheduleCard.Dock = System.Windows.Forms.DockStyle.Fill; this.metricScheduleCard.BackColor = System.Drawing.Color.White; this.metricScheduleCard.BorderColor = System.Drawing.Color.FromArgb(190, 204, 201); this.metricScheduleCard.CornerRadius = 9; this.metricScheduleCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0); this.metricScheduleCard.Padding = new System.Windows.Forms.Padding(16);
            this.lblMetricScheduleTitle.AutoSize = true; this.lblMetricScheduleTitle.Text = "Published Schedule Coverage"; this.lblMetricScheduleTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.lblMetricScheduleTitle.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89); this.lblMetricScheduleTitle.Location = new System.Drawing.Point(16, 14);
            this.metricScheduleValue.AutoSize = true; this.metricScheduleValue.Text = "—"; this.metricScheduleValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold); this.metricScheduleValue.ForeColor = System.Drawing.Color.FromArgb(0, 79, 72); this.metricScheduleValue.Location = new System.Drawing.Point(16, 40);
            this.metricScheduleNote.AutoSize = true; this.metricScheduleNote.Text = "Loading live metrics"; this.metricScheduleNote.Font = new System.Drawing.Font("Segoe UI", 8.5F); this.metricScheduleNote.ForeColor = System.Drawing.Color.FromArgb(77, 91, 89); this.metricScheduleNote.Location = new System.Drawing.Point(16, 82);
            this.metricScheduleCard.Controls.Add(this.lblMetricScheduleTitle); this.metricScheduleCard.Controls.Add(this.metricScheduleValue); this.metricScheduleCard.Controls.Add(this.metricScheduleNote);
            this.metricCards.Controls.Add(this.metricLoadCard, 0, 0); this.metricCards.Controls.Add(this.metricRoomCard, 1, 0); this.metricCards.Controls.Add(this.metricScheduleCard, 2, 0);
            this.metricCards.SetBounds(0, 0, 1280, 120); this.panel2.SetBounds(0, 136, 1280, 56); this.pnlFacultyLoadingReport.SetBounds(0, 208, 1280, 640);
            this.Controls.Add(this.metricCards);
            this.panel2.BackColor = System.Drawing.Color.White; this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.None; this.panel2.BorderColor = System.Drawing.Color.FromArgb(190, 204, 201); this.panel2.CornerRadius = 9; this.panel2.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlFacultyLoadingReport.BackColor = System.Drawing.Color.White; this.pnlFacultyLoadingReport.BorderStyle = System.Windows.Forms.BorderStyle.None; this.pnlFacultyLoadingReport.BorderColor = System.Drawing.Color.FromArgb(190, 204, 201); this.pnlFacultyLoadingReport.CornerRadius = 9; this.pnlFacultyLoadingReport.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblFacultyLoadingReport.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold); this.lblFacultyLoadingReport.ForeColor = System.Drawing.Color.FromArgb(28, 36, 35);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AdminReportsControl";
            this.Size = new System.Drawing.Size(1349, 597);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.pnlFacultyLoadingReport.ResumeLayout(false);
            this.pnlFacultyLoadingReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel metricCards;
        private RoundedPanel metricLoadCard, metricRoomCard, metricScheduleCard;
        private System.Windows.Forms.Label lblMetricLoadTitle, lblMetricRoomTitle, lblMetricScheduleTitle;
        private System.Windows.Forms.Label metricLoadValue, metricRoomValue, metricScheduleValue;
        private System.Windows.Forms.Label metricLoadNote, metricRoomNote, metricScheduleNote;

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private RoundedPanel panel2;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox cmbPerFaculty;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportPDF;
        private RoundedPanel pnlFacultyLoadingReport;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblFacultyLoadingReport;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFacullty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepartment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubjects;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaxUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Label lblFacultyLoadingReportResult;
    }
}
