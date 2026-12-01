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
            this.lblDashboard = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtTotalUnitsAssigned = new System.Windows.Forms.GroupBox();
            this.txtTotalFaculty = new System.Windows.Forms.GroupBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDashboard
            // 
            this.lblDashboard.AutoSize = true;
            this.lblDashboard.Location = new System.Drawing.Point(11, 19);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(75, 16);
            this.lblDashboard.TabIndex = 0;
            this.lblDashboard.Text = "Dashboard";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.txtTotalUnitsAssigned);
            this.panel1.Controls.Add(this.txtTotalFaculty);
            this.panel1.Location = new System.Drawing.Point(14, 61);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1239, 201);
            this.panel1.TabIndex = 1;
            // 
            // groupBox4
            // 
            this.groupBox4.Location = new System.Drawing.Point(962, 19);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(254, 162);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Overload Status";
            // 
            // groupBox3
            // 
            this.groupBox3.Location = new System.Drawing.Point(638, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(265, 162);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Total Teaching Hours";
            // 
            // txtTotalUnitsAssigned
            // 
            this.txtTotalUnitsAssigned.Location = new System.Drawing.Point(339, 18);
            this.txtTotalUnitsAssigned.Name = "txtTotalUnitsAssigned";
            this.txtTotalUnitsAssigned.Size = new System.Drawing.Size(251, 162);
            this.txtTotalUnitsAssigned.TabIndex = 1;
            this.txtTotalUnitsAssigned.TabStop = false;
            this.txtTotalUnitsAssigned.Text = "Total Units Assigned";
            // 
            // txtTotalFaculty
            // 
            this.txtTotalFaculty.Location = new System.Drawing.Point(29, 18);
            this.txtTotalFaculty.Name = "txtTotalFaculty";
            this.txtTotalFaculty.Size = new System.Drawing.Size(263, 162);
            this.txtTotalFaculty.TabIndex = 0;
            this.txtTotalFaculty.TabStop = false;
            this.txtTotalFaculty.Text = "Total Faculty";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(14, 278);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1239, 402);
            this.dataGridView1.TabIndex = 4;
            // 
            // DashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblDashboard);
            this.Name = "DashBoard";
            this.Size = new System.Drawing.Size(1275, 701);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox txtTotalUnitsAssigned;
        private System.Windows.Forms.GroupBox txtTotalFaculty;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}
