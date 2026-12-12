namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarReportsControl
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

            this.pnlToolbar = new System.Windows.Forms.Panel();

            this.cboReportType = new System.Windows.Forms.ComboBox();

            this.cboTerm = new System.Windows.Forms.ComboBox();

            this.cboDepartment = new System.Windows.Forms.ComboBox();

            this.btnGenerate = new System.Windows.Forms.Button();

            this.btnExportPdf = new System.Windows.Forms.Button();

            this.btnExportExcel = new System.Windows.Forms.Button();

            this.dgvReport = new System.Windows.Forms.DataGridView();

            this.pnlSummary = new System.Windows.Forms.Panel();

            this.lblSummaryTitle = new System.Windows.Forms.Label();

            this.lblFacultyCount = new System.Windows.Forms.Label();

            this.lblTotalUnits = new System.Windows.Forms.Label();

            this.label4 = new System.Windows.Forms.Label();

            this.lblOverloads = new System.Windows.Forms.Label();

            this.pnlToolbar.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();

            this.pnlSummary.SuspendLayout();

            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;

            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.lblTitle.Location = new System.Drawing.Point(11, 23);

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Size = new System.Drawing.Size(143, 39);

            this.lblTitle.TabIndex = 0;

            this.lblTitle.Text = "Reports";

            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));

            this.pnlToolbar.BackColor = System.Drawing.Color.White;

            this.pnlToolbar.Controls.Add(this.btnExportExcel);

            this.pnlToolbar.Controls.Add(this.btnExportPdf);

            this.pnlToolbar.Controls.Add(this.btnGenerate);

            this.pnlToolbar.Controls.Add(this.cboDepartment);

            this.pnlToolbar.Controls.Add(this.cboTerm);

            this.pnlToolbar.Controls.Add(this.cboReportType);

            this.pnlToolbar.Location = new System.Drawing.Point(18, 75);

            this.pnlToolbar.Name = "pnlToolbar";

            this.pnlToolbar.Size = new System.Drawing.Size(1230, 63);

            this.pnlToolbar.TabIndex = 1;

            // 
            // cboReportType
            // 
            this.cboReportType.FormattingEnabled = true;

            this.cboReportType.Location = new System.Drawing.Point(20, 19);

            this.cboReportType.Name = "cboReportType";

            this.cboReportType.Size = new System.Drawing.Size(186, 24);

            this.cboReportType.TabIndex = 0;

            // 
            // cboTerm
            // 
            this.cboTerm.FormattingEnabled = true;

            this.cboTerm.Location = new System.Drawing.Point(223, 19);

            this.cboTerm.Name = "cboTerm";

            this.cboTerm.Size = new System.Drawing.Size(185, 24);

            this.cboTerm.TabIndex = 1;

            // 
            // cboDepartment
            // 
            this.cboDepartment.FormattingEnabled = true;

            this.cboDepartment.Location = new System.Drawing.Point(431, 19);

            this.cboDepartment.Name = "cboDepartment";

            this.cboDepartment.Size = new System.Drawing.Size(198, 24);

            this.cboDepartment.TabIndex = 2;

            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.RoyalBlue;

            this.btnGenerate.FlatAppearance.BorderSize = 0;

            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            this.btnGenerate.ForeColor = System.Drawing.Color.White;

            this.btnGenerate.Location = new System.Drawing.Point(650, 18);

            this.btnGenerate.Name = "btnGenerate";

            this.btnGenerate.Size = new System.Drawing.Size(99, 30);

            this.btnGenerate.TabIndex = 3;

            this.btnGenerate.Text = "Generate";

            this.btnGenerate.UseVisualStyleBackColor = false;

            // 
            // btnExportPdf
            // 
            this.btnExportPdf.Location = new System.Drawing.Point(907, 17);

            this.btnExportPdf.Name = "btnExportPdf";

            this.btnExportPdf.Size = new System.Drawing.Size(163, 30);

            this.btnExportPdf.TabIndex = 4;

            this.btnExportPdf.Text = "Export PDF";

            this.btnExportPdf.UseVisualStyleBackColor = true;

            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Location = new System.Drawing.Point(1084, 17);

            this.btnExportExcel.Name = "btnExportExcel";

            this.btnExportExcel.Size = new System.Drawing.Size(131, 30);

            this.btnExportExcel.TabIndex = 5;

            this.btnExportExcel.Text = "Export Excel";

            this.btnExportExcel.UseVisualStyleBackColor = true;

            // 
            // dgvReport
            // 
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));

            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dgvReport.Location = new System.Drawing.Point(20, 160);

            this.dgvReport.Name = "dgvReport";

            this.dgvReport.RowHeadersWidth = 51;

            this.dgvReport.RowTemplate.Height = 24;

            this.dgvReport.Size = new System.Drawing.Size(915, 507);

            this.dgvReport.TabIndex = 2;

            // 
            // pnlSummary
            // 
            this.pnlSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));

            this.pnlSummary.BackColor = System.Drawing.Color.White;

            this.pnlSummary.Controls.Add(this.lblOverloads);

            this.pnlSummary.Controls.Add(this.label4);

            this.pnlSummary.Controls.Add(this.lblTotalUnits);

            this.pnlSummary.Controls.Add(this.lblFacultyCount);

            this.pnlSummary.Controls.Add(this.lblSummaryTitle);

            this.pnlSummary.Location = new System.Drawing.Point(951, 160);

            this.pnlSummary.Name = "pnlSummary";

            this.pnlSummary.Size = new System.Drawing.Size(297, 507);

            this.pnlSummary.TabIndex = 3;

            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;

            this.lblSummaryTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.lblSummaryTitle.Location = new System.Drawing.Point(13, 15);

            this.lblSummaryTitle.Name = "lblSummaryTitle";

            this.lblSummaryTitle.Size = new System.Drawing.Size(145, 25);

            this.lblSummaryTitle.TabIndex = 0;

            this.lblSummaryTitle.Text = "SummaryTitle";

            // 
            // lblFacultyCount
            // 
            this.lblFacultyCount.AutoSize = true;

            this.lblFacultyCount.Location = new System.Drawing.Point(21, 77);

            this.lblFacultyCount.Name = "lblFacultyCount";

            this.lblFacultyCount.Size = new System.Drawing.Size(84, 16);

            this.lblFacultyCount.TabIndex = 1;

            this.lblFacultyCount.Text = "FacultyCount";

            // 
            // lblTotalUnits
            // 
            this.lblTotalUnits.AutoSize = true;

            this.lblTotalUnits.Location = new System.Drawing.Point(21, 106);

            this.lblTotalUnits.Name = "lblTotalUnits";

            this.lblTotalUnits.Size = new System.Drawing.Size(68, 16);

            this.lblTotalUnits.TabIndex = 2;

            this.lblTotalUnits.Text = "TotalUnits";

            // 
            // label4
            // 
            this.label4.AutoSize = true;

            this.label4.Location = new System.Drawing.Point(22, 139);

            this.label4.Name = "label4";

            this.label4.Size = new System.Drawing.Size(79, 16);

            this.label4.TabIndex = 3;

            this.label4.Text = "WeekHours";

            // 
            // lblOverloads
            // 
            this.lblOverloads.AutoSize = true;

            this.lblOverloads.Location = new System.Drawing.Point(22, 171);

            this.lblOverloads.Name = "lblOverloads";

            this.lblOverloads.Size = new System.Drawing.Size(70, 16);

            this.lblOverloads.TabIndex = 4;

            this.lblOverloads.Text = "Overloads";

            // 
            // ReportsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.Controls.Add(this.pnlSummary);

            this.Controls.Add(this.dgvReport);

            this.Controls.Add(this.pnlToolbar);

            this.Controls.Add(this.lblTitle);

            this.Name = "ReportsControl";

            this.Size = new System.Drawing.Size(1251, 684);

            this.pnlToolbar.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();

            this.pnlSummary.ResumeLayout(false);

            this.pnlSummary.PerformLayout();

            this.ResumeLayout(false);

            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Panel pnlToolbar;

        private System.Windows.Forms.Button btnExportExcel;

        private System.Windows.Forms.Button btnExportPdf;

        private System.Windows.Forms.Button btnGenerate;

        private System.Windows.Forms.ComboBox cboDepartment;

        private System.Windows.Forms.ComboBox cboTerm;

        private System.Windows.Forms.ComboBox cboReportType;

        private System.Windows.Forms.DataGridView dgvReport;

        private System.Windows.Forms.Panel pnlSummary;

        private System.Windows.Forms.Label lblOverloads;

        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.Label lblTotalUnits;

        private System.Windows.Forms.Label lblFacultyCount;

        private System.Windows.Forms.Label lblSummaryTitle;

    }
}
