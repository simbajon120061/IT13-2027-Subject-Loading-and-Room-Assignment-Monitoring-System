namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class SubjectLoadingControl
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
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboDepartmentFilter = new System.Windows.Forms.ComboBox();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSetMaxLoad = new System.Windows.Forms.Button();
            this.btnApproveOverload = new System.Windows.Forms.Button();
            this.dgvFacultyLoad = new System.Windows.Forms.DataGridView();
            this.pnlAssign = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.cboFaculty = new System.Windows.Forms.ComboBox();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.cboSection = new System.Windows.Forms.ComboBox();
            this.txtUnits = new System.Windows.Forms.TextBox();
            this.lblLoadResult = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAssignSubject = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyLoad)).BeginInit();
            this.pnlAssign.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(9, 29);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(277, 39);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Subject Loading";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.btnApproveOverload);
            this.pnlToolbar.Controls.Add(this.btnSetMaxLoad);
            this.pnlToolbar.Controls.Add(this.btnClear);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.cboDepartmentFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Location = new System.Drawing.Point(18, 86);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1230, 64);
            this.pnlToolbar.TabIndex = 1;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(23, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(247, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // cboDepartmentFilter
            // 
            this.cboDepartmentFilter.FormattingEnabled = true;
            this.cboDepartmentFilter.Location = new System.Drawing.Point(298, 20);
            this.cboDepartmentFilter.Name = "cboDepartmentFilter";
            this.cboDepartmentFilter.Size = new System.Drawing.Size(134, 24);
            this.cboDepartmentFilter.TabIndex = 1;
            this.cboDepartmentFilter.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(446, 19);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(129, 24);
            this.cboStatusFilter.TabIndex = 2;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(595, 19);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 30);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSetMaxLoad
            // 
            this.btnSetMaxLoad.Location = new System.Drawing.Point(824, 17);
            this.btnSetMaxLoad.Name = "btnSetMaxLoad";
            this.btnSetMaxLoad.Size = new System.Drawing.Size(172, 30);
            this.btnSetMaxLoad.TabIndex = 4;
            this.btnSetMaxLoad.Text = "Set Max Load";
            this.btnSetMaxLoad.UseVisualStyleBackColor = true;
            // 
            // btnApproveOverload
            // 
            this.btnApproveOverload.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnApproveOverload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveOverload.ForeColor = System.Drawing.Color.White;
            this.btnApproveOverload.Location = new System.Drawing.Point(1019, 17);
            this.btnApproveOverload.Name = "btnApproveOverload";
            this.btnApproveOverload.Size = new System.Drawing.Size(193, 30);
            this.btnApproveOverload.TabIndex = 5;
            this.btnApproveOverload.Text = "Approve Overload";
            this.btnApproveOverload.UseVisualStyleBackColor = false;
            // 
            // dgvFacultyLoad
            // 
            this.dgvFacultyLoad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacultyLoad.Location = new System.Drawing.Point(20, 170);
            this.dgvFacultyLoad.Name = "dgvFacultyLoad";
            this.dgvFacultyLoad.RowHeadersWidth = 51;
            this.dgvFacultyLoad.RowTemplate.Height = 24;
            this.dgvFacultyLoad.Size = new System.Drawing.Size(846, 499);
            this.dgvFacultyLoad.TabIndex = 2;
            // 
            // pnlAssign
            // 
            this.pnlAssign.BackColor = System.Drawing.Color.White;
            this.pnlAssign.Controls.Add(this.btnCancel);
            this.pnlAssign.Controls.Add(this.btnAssignSubject);
            this.pnlAssign.Controls.Add(this.label5);
            this.pnlAssign.Controls.Add(this.label4);
            this.pnlAssign.Controls.Add(this.label3);
            this.pnlAssign.Controls.Add(this.label2);
            this.pnlAssign.Controls.Add(this.lblLoadResult);
            this.pnlAssign.Controls.Add(this.txtUnits);
            this.pnlAssign.Controls.Add(this.cboSection);
            this.pnlAssign.Controls.Add(this.cboSubject);
            this.pnlAssign.Controls.Add(this.cboFaculty);
            this.pnlAssign.Controls.Add(this.lblFormSubtitle);
            this.pnlAssign.Controls.Add(this.lblFormTitle);
            this.pnlAssign.Location = new System.Drawing.Point(886, 172);
            this.pnlAssign.Name = "pnlAssign";
            this.pnlAssign.Size = new System.Drawing.Size(362, 497);
            this.pnlAssign.TabIndex = 3;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(16, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(157, 25);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Assign Subject";
            this.lblFormTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Location = new System.Drawing.Point(18, 48);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(158, 16);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "Select faculty and subject";
            // 
            // cboFaculty
            // 
            this.cboFaculty.FormattingEnabled = true;
            this.cboFaculty.Location = new System.Drawing.Point(21, 114);
            this.cboFaculty.Name = "cboFaculty";
            this.cboFaculty.Size = new System.Drawing.Size(323, 24);
            this.cboFaculty.TabIndex = 2;
            // 
            // cboSubject
            // 
            this.cboSubject.FormattingEnabled = true;
            this.cboSubject.Location = new System.Drawing.Point(21, 183);
            this.cboSubject.Name = "cboSubject";
            this.cboSubject.Size = new System.Drawing.Size(323, 24);
            this.cboSubject.TabIndex = 3;
            // 
            // cboSection
            // 
            this.cboSection.FormattingEnabled = true;
            this.cboSection.Location = new System.Drawing.Point(21, 246);
            this.cboSection.Name = "cboSection";
            this.cboSection.Size = new System.Drawing.Size(152, 24);
            this.cboSection.TabIndex = 4;
            // 
            // txtUnits
            // 
            this.txtUnits.Location = new System.Drawing.Point(193, 246);
            this.txtUnits.Name = "txtUnits";
            this.txtUnits.Size = new System.Drawing.Size(151, 22);
            this.txtUnits.TabIndex = 5;
            // 
            // lblLoadResult
            // 
            this.lblLoadResult.AutoSize = true;
            this.lblLoadResult.Location = new System.Drawing.Point(22, 303);
            this.lblLoadResult.Name = "lblLoadResult";
            this.lblLoadResult.Size = new System.Drawing.Size(83, 16);
            this.lblLoadResult.TabIndex = 6;
            this.lblLoadResult.Text = "LoadResults";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Section";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(194, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Units";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Subject";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Faculty";
            // 
            // btnAssignSubject
            // 
            this.btnAssignSubject.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAssignSubject.FlatAppearance.BorderSize = 0;
            this.btnAssignSubject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignSubject.ForeColor = System.Drawing.Color.White;
            this.btnAssignSubject.Location = new System.Drawing.Point(21, 367);
            this.btnAssignSubject.Name = "btnAssignSubject";
            this.btnAssignSubject.Size = new System.Drawing.Size(152, 42);
            this.btnAssignSubject.TabIndex = 11;
            this.btnAssignSubject.Text = "Assign";
            this.btnAssignSubject.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(197, 367);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(147, 42);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // SubjectLoadingControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlAssign);
            this.Controls.Add(this.dgvFacultyLoad);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblTitle);
            this.Name = "SubjectLoadingControl";
            this.Size = new System.Drawing.Size(1251, 684);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacultyLoad)).EndInit();
            this.pnlAssign.ResumeLayout(false);
            this.pnlAssign.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.ComboBox cboDepartmentFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnApproveOverload;
        private System.Windows.Forms.Button btnSetMaxLoad;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvFacultyLoad;
        private System.Windows.Forms.Panel pnlAssign;
        private System.Windows.Forms.Label lblFormSubtitle;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAssignSubject;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblLoadResult;
        private System.Windows.Forms.TextBox txtUnits;
        private System.Windows.Forms.ComboBox cboSection;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.ComboBox cboFaculty;
    }
}
