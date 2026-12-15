using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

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
        /// <param name = "disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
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
            this.dgvMyRooms.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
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
            this.pnlRoomDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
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
#region Presentation and responsive layout
        private void StyleControls()
        {
            DataGridView g = dgvMyRooms;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.FixedSingle;
            g.GridColor = Color.FromArgb(229, 231, 235);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.RowTemplate.Height = 44;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            g.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            // Status colors: green = Published, red = Conflict, gray = Draft
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
                    return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status")
                    return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Published" ? Color.FromArgb(22, 163, 74) : status == "Conflict" ? Color.FromArgb(220, 38, 38) : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
            foreach (Control c in new Control[]
            {
                txtSearch,
                cboDayFilter,
                cboTypeFilter
            }

            )
                c.Font = new Font("Segoe UI", 9.5F);
            btnClear.AutoSize = false;
            btnClear.Size = new Size(100, 32);
            btnClear.Font = new Font("Segoe UI", 9F);
            btnClear.Cursor = Cursors.Hand;
            btnRequestChange.AutoSize = false;
            btnRequestChange.Height = 34;
            btnRequestChange.Font = new Font("Segoe UI", 9.5F);
            btnRequestChange.FlatStyle = FlatStyle.Flat;
            btnRequestChange.BackColor = Color.FromArgb(47, 111, 220);
            btnRequestChange.ForeColor = Color.White;
            btnRequestChange.FlatAppearance.BorderSize = 0;
            btnRequestChange.Cursor = Cursors.Hand;
            lblRoomName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblRoomName.ForeColor = Color.FromArgb(24, 39, 61);
            foreach (Label l in new[]
            {
                lblRoomType,
                lblCapacity
            }

            )
            {
                l.Font = new Font("Segoe UI", 10F);
                l.ForeColor = Color.FromArgb(75, 85, 99);
            }

            lblUsage.Font = new Font("Segoe UI Semibold", 10F);
            lblUsage.ForeColor = Color.FromArgb(24, 39, 61);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;
            int rightEdge = ClientSize.Width - rightMargin;
            // ---- Toolbar: search + filters on the left, Clear on the right ----
            Control bar = btnClear.Parent;
            if (bar != null)
            {
                if (bar.Parent == this)
                    bar.Width = rightEdge - bar.Left;
                txtSearch.Width = 260;
                cboDayFilter.Width = 120;
                cboTypeFilter.Width = 150;
                int x = 16;
                foreach (Control c in new Control[]
                {
                    txtSearch,
                    cboDayFilter,
                    cboTypeFilter
                }

                )
                {
                    c.Location = new Point(x, (bar.ClientSize.Height - c.Height) / 2);
                    x = c.Right + 10;
                }

                btnClear.Location = new Point(bar.ClientSize.Width - 14 - btnClear.Width, (bar.ClientSize.Height - btnClear.Height) / 2);
                btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // ---- Details panel on the right ----
            Control panel = lblRoomName.Parent;
            if (panel == null)
                return;
            if (panel.Parent == this && dgvMyRooms.Parent == this)
            {
                const int panelWidth = 300;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(rightEdge - panelWidth, panel.Top, panelWidth, height);
                dgvMyRooms.SetBounds(dgvMyRooms.Left, dgvMyRooms.Top, panel.Left - 16 - dgvMyRooms.Left, height);
            }

            const int px = 20;
            int width = Math.Max(150, panel.ClientSize.Width - px * 2);
            int y = 16;
            lblRoomName.AutoSize = false;
            lblRoomName.SetBounds(px, y, width, 34);
            y = lblRoomName.Bottom + 8;
            foreach (Label l in new[]
            {
                lblRoomType,
                lblCapacity,
                lblUsage
            }

            )
            {
                l.AutoSize = false;
                l.SetBounds(px, y, width, 24);
                y = l.Bottom + 8;
            }

            btnRequestChange.SetBounds(px, y + 8, width, 34);
        }

#endregion
#region Presentation and responsive layout
        private void ConfigureControls()
        {
            cboDayFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDayFilter.Items.AddRange(new object[] { "All days", "MON", "TUE", "WED", "THU", "FRI", "SAT", "SUN" });
            cboDayFilter.SelectedIndex = 0;
            cboTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvMyRooms.AutoGenerateColumns = false;
            dgvMyRooms.AllowUserToAddRows = false;
            dgvMyRooms.ReadOnly = true;
            dgvMyRooms.RowHeadersVisible = false;
            dgvMyRooms.MultiSelect = false;
            dgvMyRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("Subject", "Subject", 1.4F);
            AddColumn("Section", "Section", 0.8F);
            AddColumn("Room", "Room", 0.8F);
            AddColumn("Days", "Days", 0.8F);
            AddColumn("Time", "Time", 1.0F);
            AddColumn("RoomType", "Room Type", 0.8F);
            AddColumn("Status", "Status", 0.8F);
            btnRequestChange.Enabled = false;
            StyleControls();
            SetHint(txtSearch, "Search subject, room or section...");
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvMyRooms.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight });
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated)
                SendMessage(box.Handle, 0x1501, 1, text);
            else
                box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private Form CreateRequestChangeWindow()
        {
            return new Form
            {
                Text = "Request Schedule Change",
                StartPosition = FormStartPosition.CenterParent,
                WindowState = FormWindowState.Maximized,
                MinimizeBox = false,
                MaximizeBox = true
            };
        }
#endregion
    }
}
