namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class FacultyRoomsControl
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
            this.cboDayFilter = new System.Windows.Forms.ComboBox();
            this.cboTypeFilter = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvMyRooms = new System.Windows.Forms.DataGridView();
            this.pnlRoomDetails = new System.Windows.Forms.Panel();
            this.lblRoomName = new System.Windows.Forms.Label();
            this.lblRoomType = new System.Windows.Forms.Label();
            this.btnRequestChange = new System.Windows.Forms.Button();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblUsage = new System.Windows.Forms.Label();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyRooms)).BeginInit();
            this.pnlRoomDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(9, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(328, 39);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Room Assignments";
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.btnClear);
            this.pnlToolbar.Controls.Add(this.cboTypeFilter);
            this.pnlToolbar.Controls.Add(this.cboDayFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Location = new System.Drawing.Point(16, 89);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1232, 57);
            this.pnlToolbar.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(22, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(229, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // cboDayFilter
            // 
            this.cboDayFilter.FormattingEnabled = true;
            this.cboDayFilter.Location = new System.Drawing.Point(271, 17);
            this.cboDayFilter.Name = "cboDayFilter";
            this.cboDayFilter.Size = new System.Drawing.Size(168, 24);
            this.cboDayFilter.TabIndex = 1;
            // 
            // cboTypeFilter
            // 
            this.cboTypeFilter.FormattingEnabled = true;
            this.cboTypeFilter.Location = new System.Drawing.Point(455, 17);
            this.cboTypeFilter.Name = "cboTypeFilter";
            this.cboTypeFilter.Size = new System.Drawing.Size(161, 24);
            this.cboTypeFilter.TabIndex = 2;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(639, 13);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvMyRooms
            // 
            this.dgvMyRooms.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMyRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyRooms.Location = new System.Drawing.Point(16, 167);
            this.dgvMyRooms.Name = "dgvMyRooms";
            this.dgvMyRooms.RowHeadersWidth = 51;
            this.dgvMyRooms.RowTemplate.Height = 24;
            this.dgvMyRooms.Size = new System.Drawing.Size(887, 490);
            this.dgvMyRooms.TabIndex = 3;
            // 
            // pnlRoomDetails
            // 
            this.pnlRoomDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRoomDetails.AccessibleRole = System.Windows.Forms.AccessibleRole.WhiteSpace;
            this.pnlRoomDetails.BackColor = System.Drawing.Color.White;
            this.pnlRoomDetails.Controls.Add(this.lblUsage);
            this.pnlRoomDetails.Controls.Add(this.lblCapacity);
            this.pnlRoomDetails.Controls.Add(this.btnRequestChange);
            this.pnlRoomDetails.Controls.Add(this.lblRoomType);
            this.pnlRoomDetails.Controls.Add(this.lblRoomName);
            this.pnlRoomDetails.Location = new System.Drawing.Point(925, 166);
            this.pnlRoomDetails.Name = "pnlRoomDetails";
            this.pnlRoomDetails.Size = new System.Drawing.Size(323, 491);
            this.pnlRoomDetails.TabIndex = 4;
            // 
            // lblRoomName
            // 
            this.lblRoomName.AutoSize = true;
            this.lblRoomName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomName.Location = new System.Drawing.Point(21, 17);
            this.lblRoomName.Name = "lblRoomName";
            this.lblRoomName.Size = new System.Drawing.Size(123, 25);
            this.lblRoomName.TabIndex = 0;
            this.lblRoomName.Text = "RoomName";
            // 
            // lblRoomType
            // 
            this.lblRoomType.AutoSize = true;
            this.lblRoomType.Location = new System.Drawing.Point(23, 58);
            this.lblRoomType.Name = "lblRoomType";
            this.lblRoomType.Size = new System.Drawing.Size(76, 16);
            this.lblRoomType.TabIndex = 1;
            this.lblRoomType.Text = "RoomType";
            // 
            // btnRequestChange
            // 
            this.btnRequestChange.Location = new System.Drawing.Point(26, 197);
            this.btnRequestChange.Name = "btnRequestChange";
            this.btnRequestChange.Size = new System.Drawing.Size(273, 30);
            this.btnRequestChange.TabIndex = 2;
            this.btnRequestChange.Text = "Request a change ";
            this.btnRequestChange.UseVisualStyleBackColor = true;
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(23, 92);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(60, 16);
            this.lblCapacity.TabIndex = 3;
            this.lblCapacity.Text = "Capacity";
            // 
            // lblUsage
            // 
            this.lblUsage.AutoSize = true;
            this.lblUsage.Location = new System.Drawing.Point(24, 130);
            this.lblUsage.Name = "lblUsage";
            this.lblUsage.Size = new System.Drawing.Size(48, 16);
            this.lblUsage.TabIndex = 4;
            this.lblUsage.Text = "Usage";
            // 
            // RoomsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlRoomDetails);
            this.Controls.Add(this.dgvMyRooms);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblTitle);
            this.Name = "RoomsControl";
            this.Size = new System.Drawing.Size(1251, 684);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyRooms)).EndInit();
            this.pnlRoomDetails.ResumeLayout(false);
            this.pnlRoomDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ComboBox cboTypeFilter;
        private System.Windows.Forms.ComboBox cboDayFilter;
        private System.Windows.Forms.DataGridView dgvMyRooms;
        private System.Windows.Forms.Panel pnlRoomDetails;
        private System.Windows.Forms.Label lblUsage;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Button btnRequestChange;
        private System.Windows.Forms.Label lblRoomType;
        private System.Windows.Forms.Label lblRoomName;
    }
}
