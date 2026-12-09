namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class AdminFacultyLoadingModule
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
            this.DGList = new System.Windows.Forms.DataGridView();
            this.pnlStudentInfo = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.lblResponse = new System.Windows.Forms.Label();
            this.lblTotalUnits = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblSchedule4 = new System.Windows.Forms.Label();
            this.lblSubject4 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblSchedule3 = new System.Windows.Forms.Label();
            this.lblSubject3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblSchedule2 = new System.Windows.Forms.Label();
            this.lblSubject2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblSchedule1 = new System.Windows.Forms.Label();
            this.lblSubject1 = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnApprove = new System.Windows.Forms.Button();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnSetMaxLoad = new System.Windows.Forms.Button();
            this.btnAssign = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbDeparament = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGList)).BeginInit();
            this.pnlStudentInfo.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(20, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(356, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Faculty Loading Module";
            // 
            // DGList
            // 
            this.DGList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGList.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.DGList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGList.Location = new System.Drawing.Point(27, 148);
            this.DGList.Name = "DGList";
            this.DGList.RowHeadersWidth = 51;
            this.DGList.RowTemplate.Height = 24;
            this.DGList.Size = new System.Drawing.Size(1038, 547);
            this.DGList.TabIndex = 2;
            // 
            // pnlStudentInfo
            // 
            this.pnlStudentInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStudentInfo.BackColor = System.Drawing.Color.White;
            this.pnlStudentInfo.Controls.Add(this.panel7);
            this.pnlStudentInfo.Controls.Add(this.panel6);
            this.pnlStudentInfo.Controls.Add(this.panel5);
            this.pnlStudentInfo.Controls.Add(this.panel4);
            this.pnlStudentInfo.Controls.Add(this.panel3);
            this.pnlStudentInfo.Controls.Add(this.lblSubject);
            this.pnlStudentInfo.Controls.Add(this.lblName);
            this.pnlStudentInfo.Controls.Add(this.btnReject);
            this.pnlStudentInfo.Controls.Add(this.btnApprove);
            this.pnlStudentInfo.Location = new System.Drawing.Point(1079, 149);
            this.pnlStudentInfo.Name = "pnlStudentInfo";
            this.pnlStudentInfo.Size = new System.Drawing.Size(364, 547);
            this.pnlStudentInfo.TabIndex = 3;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.lblResponse);
            this.panel7.Controls.Add(this.lblTotalUnits);
            this.panel7.Location = new System.Drawing.Point(19, 424);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(329, 58);
            this.panel7.TabIndex = 9;
            // 
            // lblResponse
            // 
            this.lblResponse.AutoSize = true;
            this.lblResponse.Location = new System.Drawing.Point(3, 32);
            this.lblResponse.Name = "lblResponse";
            this.lblResponse.Size = new System.Drawing.Size(44, 16);
            this.lblResponse.TabIndex = 1;
            this.lblResponse.Text = "Status";
            // 
            // lblTotalUnits
            // 
            this.lblTotalUnits.AutoSize = true;
            this.lblTotalUnits.Location = new System.Drawing.Point(4, 0);
            this.lblTotalUnits.Name = "lblTotalUnits";
            this.lblTotalUnits.Size = new System.Drawing.Size(37, 16);
            this.lblTotalUnits.TabIndex = 0;
            this.lblTotalUnits.Text = "Units";
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.lblSchedule4);
            this.panel6.Controls.Add(this.lblSubject4);
            this.panel6.Location = new System.Drawing.Point(19, 342);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(329, 68);
            this.panel6.TabIndex = 9;
            // 
            // lblSchedule4
            // 
            this.lblSchedule4.AutoSize = true;
            this.lblSchedule4.Location = new System.Drawing.Point(4, 41);
            this.lblSchedule4.Name = "lblSchedule4";
            this.lblSchedule4.Size = new System.Drawing.Size(64, 16);
            this.lblSchedule4.TabIndex = 1;
            this.lblSchedule4.Text = "Schedule";
            // 
            // lblSubject4
            // 
            this.lblSubject4.AutoSize = true;
            this.lblSubject4.Location = new System.Drawing.Point(4, 4);
            this.lblSubject4.Name = "lblSubject4";
            this.lblSubject4.Size = new System.Drawing.Size(52, 16);
            this.lblSubject4.TabIndex = 0;
            this.lblSubject4.Text = "Subject";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.lblSchedule3);
            this.panel5.Controls.Add(this.lblSubject3);
            this.panel5.Location = new System.Drawing.Point(19, 260);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(329, 68);
            this.panel5.TabIndex = 9;
            // 
            // lblSchedule3
            // 
            this.lblSchedule3.AutoSize = true;
            this.lblSchedule3.Location = new System.Drawing.Point(4, 41);
            this.lblSchedule3.Name = "lblSchedule3";
            this.lblSchedule3.Size = new System.Drawing.Size(64, 16);
            this.lblSchedule3.TabIndex = 1;
            this.lblSchedule3.Text = "Schedule";
            // 
            // lblSubject3
            // 
            this.lblSubject3.AutoSize = true;
            this.lblSubject3.Location = new System.Drawing.Point(4, 4);
            this.lblSubject3.Name = "lblSubject3";
            this.lblSubject3.Size = new System.Drawing.Size(52, 16);
            this.lblSubject3.TabIndex = 0;
            this.lblSubject3.Text = "Subject";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblSchedule2);
            this.panel4.Controls.Add(this.lblSubject2);
            this.panel4.Location = new System.Drawing.Point(19, 174);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(329, 68);
            this.panel4.TabIndex = 9;
            // 
            // lblSchedule2
            // 
            this.lblSchedule2.AutoSize = true;
            this.lblSchedule2.Location = new System.Drawing.Point(4, 41);
            this.lblSchedule2.Name = "lblSchedule2";
            this.lblSchedule2.Size = new System.Drawing.Size(64, 16);
            this.lblSchedule2.TabIndex = 1;
            this.lblSchedule2.Text = "Schedule";
            // 
            // lblSubject2
            // 
            this.lblSubject2.AutoSize = true;
            this.lblSubject2.Location = new System.Drawing.Point(4, 4);
            this.lblSubject2.Name = "lblSubject2";
            this.lblSubject2.Size = new System.Drawing.Size(52, 16);
            this.lblSubject2.TabIndex = 0;
            this.lblSubject2.Text = "Subject";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblSchedule1);
            this.panel3.Controls.Add(this.lblSubject1);
            this.panel3.Location = new System.Drawing.Point(19, 86);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(329, 68);
            this.panel3.TabIndex = 8;
            // 
            // lblSchedule1
            // 
            this.lblSchedule1.AutoSize = true;
            this.lblSchedule1.Location = new System.Drawing.Point(4, 41);
            this.lblSchedule1.Name = "lblSchedule1";
            this.lblSchedule1.Size = new System.Drawing.Size(64, 16);
            this.lblSchedule1.TabIndex = 1;
            this.lblSchedule1.Text = "Schedule";
            // 
            // lblSubject1
            // 
            this.lblSubject1.AutoSize = true;
            this.lblSubject1.Location = new System.Drawing.Point(4, 4);
            this.lblSubject1.Name = "lblSubject1";
            this.lblSubject1.Size = new System.Drawing.Size(52, 16);
            this.lblSubject1.TabIndex = 0;
            this.lblSubject1.Text = "Subject";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(19, 51);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(52, 16);
            this.lblSubject.TabIndex = 7;
            this.lblSubject.Text = "Subject";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(19, 20);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(62, 21);
            this.lblName.TabIndex = 6;
            this.lblName.Text = "Name";
            // 
            // btnReject
            // 
            this.btnReject.Location = new System.Drawing.Point(186, 489);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(162, 45);
            this.btnReject.TabIndex = 5;
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = true;
            // 
            // btnApprove
            // 
            this.btnApprove.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnApprove.Location = new System.Drawing.Point(19, 489);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(147, 45);
            this.btnApprove.TabIndex = 4;
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = false;
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.White;
            this.pnlMenu.Controls.Add(this.btnSetMaxLoad);
            this.pnlMenu.Controls.Add(this.btnAssign);
            this.pnlMenu.Controls.Add(this.btnClear);
            this.pnlMenu.Controls.Add(this.cmbStatus);
            this.pnlMenu.Controls.Add(this.cmbDeparament);
            this.pnlMenu.Controls.Add(this.txtSearch);
            this.pnlMenu.Location = new System.Drawing.Point(27, 70);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(1675, 67);
            this.pnlMenu.TabIndex = 8;
            // 
            // btnSetMaxLoad
            // 
            this.btnSetMaxLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetMaxLoad.Location = new System.Drawing.Point(1417, 14);
            this.btnSetMaxLoad.Name = "btnSetMaxLoad";
            this.btnSetMaxLoad.Size = new System.Drawing.Size(166, 36);
            this.btnSetMaxLoad.TabIndex = 6;
            this.btnSetMaxLoad.Text = "Set Max Load";
            this.btnSetMaxLoad.UseVisualStyleBackColor = true;
            // 
            // btnAssign
            // 
            this.btnAssign.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAssign.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssign.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAssign.Location = new System.Drawing.Point(1249, 15);
            this.btnAssign.Name = "btnAssign";
            this.btnAssign.Size = new System.Drawing.Size(157, 36);
            this.btnAssign.TabIndex = 5;
            this.btnAssign.Text = "+ Assign Load";
            this.btnAssign.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(1135, 15);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 36);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // cmbStatus
            // 
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(532, 14);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(168, 30);
            this.cmbStatus.TabIndex = 3;
            // 
            // cmbDeparament
            // 
            this.cmbDeparament.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeparament.FormattingEnabled = true;
            this.cmbDeparament.Location = new System.Drawing.Point(351, 14);
            this.cmbDeparament.Name = "cmbDeparament";
            this.cmbDeparament.Size = new System.Drawing.Size(168, 30);
            this.cmbDeparament.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(19, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(304, 28);
            this.txtSearch.TabIndex = 0;
            // 
            // AdminFacultyLoadingModule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlStudentInfo);
            this.Controls.Add(this.DGList);
            this.Controls.Add(this.lblTitle);
            this.Name = "AdminFacultyLoadingModule";
            this.Size = new System.Drawing.Size(1477, 728);
            ((System.ComponentModel.ISupportInitialize)(this.DGList)).EndInit();
            this.pnlStudentInfo.ResumeLayout(false);
            this.pnlStudentInfo.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView DGList;
        private System.Windows.Forms.Panel pnlStudentInfo;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnSetMaxLoad;
        private System.Windows.Forms.Button btnAssign;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbDeparament;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label lblSchedule4;
        private System.Windows.Forms.Label lblSubject4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblSchedule3;
        private System.Windows.Forms.Label lblSubject3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblSchedule2;
        private System.Windows.Forms.Label lblSubject2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblSchedule1;
        private System.Windows.Forms.Label lblSubject1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label lblResponse;
        private System.Windows.Forms.Label lblTotalUnits;
    }
}
