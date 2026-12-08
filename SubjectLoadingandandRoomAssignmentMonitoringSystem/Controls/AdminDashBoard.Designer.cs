namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class DashBoard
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
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblDescreption4 = new System.Windows.Forms.Label();
            this.lblDescreption3 = new System.Windows.Forms.Label();
            this.lblDescreption2 = new System.Windows.Forms.Label();
            this.lblDescreption1 = new System.Windows.Forms.Label();
            this.lblAccounts = new System.Windows.Forms.Label();
            this.lblRequest = new System.Windows.Forms.Label();
            this.lblDownload = new System.Windows.Forms.Label();
            this.lblConflict = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lblNotification = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDescription1 = new System.Windows.Forms.Label();
            this.lblNumber1 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblDescription2 = new System.Windows.Forms.Label();
            this.lblNumber2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblDescription3 = new System.Windows.Forms.Label();
            this.lblNumber3 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblDescription4 = new System.Windows.Forms.Label();
            this.lblNumber4 = new System.Windows.Forms.Label();
            this.lblRoomUtilizationThisWeek = new System.Windows.Forms.Label();
            this.cmbTerm = new System.Windows.Forms.ComboBox();
            this.lblTerm = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(25, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(213, 42);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(32, 305);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1042, 482);
            this.dataGridView1.TabIndex = 4;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblDescreption4);
            this.panel1.Controls.Add(this.lblDescreption3);
            this.panel1.Controls.Add(this.lblDescreption2);
            this.panel1.Controls.Add(this.lblDescreption1);
            this.panel1.Controls.Add(this.lblAccounts);
            this.panel1.Controls.Add(this.lblRequest);
            this.panel1.Controls.Add(this.lblDownload);
            this.panel1.Controls.Add(this.lblConflict);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.lblNotification);
            this.panel1.Location = new System.Drawing.Point(1091, 305);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(321, 522);
            this.panel1.TabIndex = 7;
            // 
            // lblDescreption4
            // 
            this.lblDescreption4.AutoSize = true;
            this.lblDescreption4.Location = new System.Drawing.Point(190, 261);
            this.lblDescreption4.Name = "lblDescreption4";
            this.lblDescreption4.Size = new System.Drawing.Size(89, 20);
            this.lblDescreption4.TabIndex = 9;
            this.lblDescreption4.Text = "Description";
            // 
            // lblDescreption3
            // 
            this.lblDescreption3.AutoSize = true;
            this.lblDescreption3.Location = new System.Drawing.Point(190, 194);
            this.lblDescreption3.Name = "lblDescreption3";
            this.lblDescreption3.Size = new System.Drawing.Size(89, 20);
            this.lblDescreption3.TabIndex = 8;
            this.lblDescreption3.Text = "Description";
            // 
            // lblDescreption2
            // 
            this.lblDescreption2.AutoSize = true;
            this.lblDescreption2.Location = new System.Drawing.Point(190, 126);
            this.lblDescreption2.Name = "lblDescreption2";
            this.lblDescreption2.Size = new System.Drawing.Size(89, 20);
            this.lblDescreption2.TabIndex = 7;
            this.lblDescreption2.Text = "Description";
            // 
            // lblDescreption1
            // 
            this.lblDescreption1.AutoSize = true;
            this.lblDescreption1.Location = new System.Drawing.Point(190, 69);
            this.lblDescreption1.Name = "lblDescreption1";
            this.lblDescreption1.Size = new System.Drawing.Size(89, 20);
            this.lblDescreption1.TabIndex = 6;
            this.lblDescreption1.Text = "Description";
            // 
            // lblAccounts
            // 
            this.lblAccounts.AutoSize = true;
            this.lblAccounts.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccounts.Location = new System.Drawing.Point(21, 261);
            this.lblAccounts.Name = "lblAccounts";
            this.lblAccounts.Size = new System.Drawing.Size(96, 24);
            this.lblAccounts.TabIndex = 5;
            this.lblAccounts.Text = "Accounts";
            // 
            // lblRequest
            // 
            this.lblRequest.AutoSize = true;
            this.lblRequest.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequest.Location = new System.Drawing.Point(21, 190);
            this.lblRequest.Name = "lblRequest";
            this.lblRequest.Size = new System.Drawing.Size(88, 24);
            this.lblRequest.TabIndex = 4;
            this.lblRequest.Text = "Request";
            // 
            // lblDownload
            // 
            this.lblDownload.AutoSize = true;
            this.lblDownload.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDownload.Location = new System.Drawing.Point(21, 126);
            this.lblDownload.Name = "lblDownload";
            this.lblDownload.Size = new System.Drawing.Size(102, 24);
            this.lblDownload.TabIndex = 3;
            this.lblDownload.Text = "Download";
            // 
            // lblConflict
            // 
            this.lblConflict.AutoSize = true;
            this.lblConflict.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConflict.Location = new System.Drawing.Point(21, 69);
            this.lblConflict.Name = "lblConflict";
            this.lblConflict.Size = new System.Drawing.Size(80, 24);
            this.lblConflict.TabIndex = 2;
            this.lblConflict.Text = "Conflict";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(21, 455);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(277, 52);
            this.button1.TabIndex = 1;
            this.button1.Text = "View Conflict Report";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // lblNotification
            // 
            this.lblNotification.AutoSize = true;
            this.lblNotification.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotification.Location = new System.Drawing.Point(4, 11);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(158, 28);
            this.lblNotification.TabIndex = 0;
            this.lblNotification.Text = "Notifications";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblDescription1);
            this.panel2.Controls.Add(this.lblNumber1);
            this.panel2.Location = new System.Drawing.Point(32, 110);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(321, 151);
            this.panel2.TabIndex = 8;
            // 
            // lblDescription1
            // 
            this.lblDescription1.AutoSize = true;
            this.lblDescription1.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription1.Location = new System.Drawing.Point(3, 101);
            this.lblDescription1.Name = "lblDescription1";
            this.lblDescription1.Size = new System.Drawing.Size(209, 24);
            this.lblDescription1.TabIndex = 1;
            this.lblDescription1.Text = "Active User Accounts";
            // 
            // lblNumber1
            // 
            this.lblNumber1.AutoSize = true;
            this.lblNumber1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber1.Location = new System.Drawing.Point(3, 44);
            this.lblNumber1.Name = "lblNumber1";
            this.lblNumber1.Size = new System.Drawing.Size(105, 28);
            this.lblNumber1.TabIndex = 0;
            this.lblNumber1.Text = "Number";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lblDescription2);
            this.panel3.Controls.Add(this.lblNumber2);
            this.panel3.Location = new System.Drawing.Point(382, 110);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(321, 151);
            this.panel3.TabIndex = 9;
            // 
            // lblDescription2
            // 
            this.lblDescription2.AutoSize = true;
            this.lblDescription2.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription2.Location = new System.Drawing.Point(4, 101);
            this.lblDescription2.Name = "lblDescription2";
            this.lblDescription2.Size = new System.Drawing.Size(192, 24);
            this.lblDescription2.TabIndex = 1;
            this.lblDescription2.Text = "Rooms In Inventory";
            // 
            // lblNumber2
            // 
            this.lblNumber2.AutoSize = true;
            this.lblNumber2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber2.Location = new System.Drawing.Point(3, 44);
            this.lblNumber2.Name = "lblNumber2";
            this.lblNumber2.Size = new System.Drawing.Size(105, 28);
            this.lblNumber2.TabIndex = 0;
            this.lblNumber2.Text = "Number";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblDescription3);
            this.panel4.Controls.Add(this.lblNumber3);
            this.panel4.Location = new System.Drawing.Point(737, 110);
            this.panel4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(321, 151);
            this.panel4.TabIndex = 9;
            // 
            // lblDescription3
            // 
            this.lblDescription3.AutoSize = true;
            this.lblDescription3.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription3.Location = new System.Drawing.Point(4, 101);
            this.lblDescription3.Name = "lblDescription3";
            this.lblDescription3.Size = new System.Drawing.Size(189, 24);
            this.lblDescription3.TabIndex = 2;
            this.lblDescription3.Text = "Classes Scheduled";
            // 
            // lblNumber3
            // 
            this.lblNumber3.AutoSize = true;
            this.lblNumber3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber3.Location = new System.Drawing.Point(3, 44);
            this.lblNumber3.Name = "lblNumber3";
            this.lblNumber3.Size = new System.Drawing.Size(105, 28);
            this.lblNumber3.TabIndex = 1;
            this.lblNumber3.Text = "Number";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.lblDescription4);
            this.panel5.Controls.Add(this.lblNumber4);
            this.panel5.Location = new System.Drawing.Point(1091, 110);
            this.panel5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(321, 151);
            this.panel5.TabIndex = 9;
            // 
            // lblDescription4
            // 
            this.lblDescription4.AutoSize = true;
            this.lblDescription4.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription4.Location = new System.Drawing.Point(4, 101);
            this.lblDescription4.Name = "lblDescription4";
            this.lblDescription4.Size = new System.Drawing.Size(147, 24);
            this.lblDescription4.TabIndex = 2;
            this.lblDescription4.Text = "Open Conflicts";
            // 
            // lblNumber4
            // 
            this.lblNumber4.AutoSize = true;
            this.lblNumber4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber4.Location = new System.Drawing.Point(3, 44);
            this.lblNumber4.Name = "lblNumber4";
            this.lblNumber4.Size = new System.Drawing.Size(105, 28);
            this.lblNumber4.TabIndex = 1;
            this.lblNumber4.Text = "Number";
            // 
            // lblRoomUtilizationThisWeek
            // 
            this.lblRoomUtilizationThisWeek.AutoSize = true;
            this.lblRoomUtilizationThisWeek.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomUtilizationThisWeek.Location = new System.Drawing.Point(44, 328);
            this.lblRoomUtilizationThisWeek.Name = "lblRoomUtilizationThisWeek";
            this.lblRoomUtilizationThisWeek.Size = new System.Drawing.Size(327, 28);
            this.lblRoomUtilizationThisWeek.TabIndex = 10;
            this.lblRoomUtilizationThisWeek.Text = "Room Utilization This Week";
            // 
            // cmbTerm
            // 
            this.cmbTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTerm.FormattingEnabled = true;
            this.cmbTerm.Location = new System.Drawing.Point(1131, 45);
            this.cmbTerm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbTerm.Name = "cmbTerm";
            this.cmbTerm.Size = new System.Drawing.Size(281, 34);
            this.cmbTerm.TabIndex = 12;
            // 
            // lblTerm
            // 
            this.lblTerm.AutoSize = true;
            this.lblTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTerm.Location = new System.Drawing.Point(1067, 48);
            this.lblTerm.Name = "lblTerm";
            this.lblTerm.Size = new System.Drawing.Size(68, 26);
            this.lblTerm.TabIndex = 11;
            this.lblTerm.Text = "Term:";
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmbTerm);
            this.Controls.Add(this.lblTerm);
            this.Controls.Add(this.lblRoomUtilizationThisWeek);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "DashBoard";
            this.Size = new System.Drawing.Size(1434, 876);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblNumber1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblNumber2;
        private System.Windows.Forms.Label lblNumber3;
        private System.Windows.Forms.Label lblNumber4;
        private System.Windows.Forms.Label lblDescription1;
        private System.Windows.Forms.Label lblDescription2;
        private System.Windows.Forms.Label lblDescription3;
        private System.Windows.Forms.Label lblDescription4;
        private System.Windows.Forms.Label lblRoomUtilizationThisWeek;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblNotification;
        private System.Windows.Forms.Label lblDescreption4;
        private System.Windows.Forms.Label lblDescreption3;
        private System.Windows.Forms.Label lblDescreption2;
        private System.Windows.Forms.Label lblDescreption1;
        private System.Windows.Forms.Label lblAccounts;
        private System.Windows.Forms.Label lblRequest;
        private System.Windows.Forms.Label lblDownload;
        private System.Windows.Forms.Label lblConflict;
        private System.Windows.Forms.ComboBox cmbTerm;
        private System.Windows.Forms.Label lblTerm;
    }
}
