namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RequestChangeControl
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.pnlRequestForm = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.cboClass = new System.Windows.Forms.ComboBox();
            this.cboChangeType = new System.Windows.Forms.ComboBox();
            this.cboPreferredRoom = new System.Windows.Forms.ComboBox();
            this.cboPreferredDay = new System.Windows.Forms.ComboBox();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlRequestForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(13, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(448, 39);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Request Schedule Change";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(22, 75);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(252, 16);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Requests go to the Registrar for approval";
            // 
            // dgvRequests
            // 
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequests.Location = new System.Drawing.Point(27, 117);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.RowHeadersWidth = 51;
            this.dgvRequests.RowTemplate.Height = 24;
            this.dgvRequests.Size = new System.Drawing.Size(801, 551);
            this.dgvRequests.TabIndex = 2;
            // 
            // pnlRequestForm
            // 
            this.pnlRequestForm.BackColor = System.Drawing.Color.White;
            this.pnlRequestForm.Controls.Add(this.label7);
            this.pnlRequestForm.Controls.Add(this.label6);
            this.pnlRequestForm.Controls.Add(this.label5);
            this.pnlRequestForm.Controls.Add(this.label4);
            this.pnlRequestForm.Controls.Add(this.label3);
            this.pnlRequestForm.Controls.Add(this.label2);
            this.pnlRequestForm.Controls.Add(this.label1);
            this.pnlRequestForm.Controls.Add(this.btnCancel);
            this.pnlRequestForm.Controls.Add(this.btnSubmit);
            this.pnlRequestForm.Controls.Add(this.txtReason);
            this.pnlRequestForm.Controls.Add(this.dtpEndTime);
            this.pnlRequestForm.Controls.Add(this.dtpStartTime);
            this.pnlRequestForm.Controls.Add(this.cboPreferredDay);
            this.pnlRequestForm.Controls.Add(this.cboPreferredRoom);
            this.pnlRequestForm.Controls.Add(this.cboChangeType);
            this.pnlRequestForm.Controls.Add(this.cboClass);
            this.pnlRequestForm.Controls.Add(this.lblFormSubtitle);
            this.pnlRequestForm.Controls.Add(this.lblFormTitle);
            this.pnlRequestForm.Location = new System.Drawing.Point(848, 117);
            this.pnlRequestForm.Name = "pnlRequestForm";
            this.pnlRequestForm.Size = new System.Drawing.Size(400, 551);
            this.pnlRequestForm.TabIndex = 3;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(18, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(143, 25);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "New requests";
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Location = new System.Drawing.Point(21, 46);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(177, 16);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "Fields marked * are required";
            // 
            // cboClass
            // 
            this.cboClass.FormattingEnabled = true;
            this.cboClass.Location = new System.Drawing.Point(24, 102);
            this.cboClass.Name = "cboClass";
            this.cboClass.Size = new System.Drawing.Size(354, 24);
            this.cboClass.TabIndex = 2;
            // 
            // cboChangeType
            // 
            this.cboChangeType.FormattingEnabled = true;
            this.cboChangeType.Location = new System.Drawing.Point(23, 157);
            this.cboChangeType.Name = "cboChangeType";
            this.cboChangeType.Size = new System.Drawing.Size(163, 24);
            this.cboChangeType.TabIndex = 3;
            // 
            // cboPreferredRoom
            // 
            this.cboPreferredRoom.FormattingEnabled = true;
            this.cboPreferredRoom.Location = new System.Drawing.Point(211, 157);
            this.cboPreferredRoom.Name = "cboPreferredRoom";
            this.cboPreferredRoom.Size = new System.Drawing.Size(167, 24);
            this.cboPreferredRoom.TabIndex = 4;
            // 
            // cboPreferredDay
            // 
            this.cboPreferredDay.FormattingEnabled = true;
            this.cboPreferredDay.Location = new System.Drawing.Point(23, 225);
            this.cboPreferredDay.Name = "cboPreferredDay";
            this.cboPreferredDay.Size = new System.Drawing.Size(114, 24);
            this.cboPreferredDay.TabIndex = 5;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.Location = new System.Drawing.Point(145, 226);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(113, 22);
            this.dtpStartTime.TabIndex = 6;
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.Location = new System.Drawing.Point(269, 225);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(109, 22);
            this.dtpEndTime.TabIndex = 7;
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(23, 295);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(355, 108);
            this.txtReason.TabIndex = 8;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(24, 422);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(174, 41);
            this.btnSubmit.TabIndex = 9;
            this.btnSubmit.Text = "Submit Requests";
            this.btnSubmit.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(211, 422);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(139, 41);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Class";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Change type";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(212, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "Preferred room";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 206);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Preferred Day";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(144, 207);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 16);
            this.label5.TabIndex = 15;
            this.label5.Text = "Start";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(280, 206);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(31, 16);
            this.label6.TabIndex = 16;
            this.label6.Text = "End";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 272);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "Reason";
            // 
            // RequestChangeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlRequestForm);
            this.Controls.Add(this.dgvRequests);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Name = "RequestChangeControl";
            this.Size = new System.Drawing.Size(1251, 684);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlRequestForm.ResumeLayout(false);
            this.pnlRequestForm.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Panel pnlRequestForm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.ComboBox cboPreferredDay;
        private System.Windows.Forms.ComboBox cboPreferredRoom;
        private System.Windows.Forms.ComboBox cboChangeType;
        private System.Windows.Forms.ComboBox cboClass;
        private System.Windows.Forms.Label lblFormSubtitle;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}
