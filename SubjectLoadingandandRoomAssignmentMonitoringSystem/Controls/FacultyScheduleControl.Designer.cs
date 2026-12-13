using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class FacultyScheduleControl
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
            this.cboWeek = new System.Windows.Forms.ComboBox();
            this.pnlToolBar = new System.Windows.Forms.Panel();
            this.btnListView = new System.Windows.Forms.Button();
            this.btnWeekView = new System.Windows.Forms.Button();
            this.cboTerm = new System.Windows.Forms.ComboBox();
            this.dgvTimetable = new System.Windows.Forms.DataGridView();
            this.pnlToday = new System.Windows.Forms.Panel();
            this.lblTotalLoad = new System.Windows.Forms.Label();
            this.lblNextClass = new System.Windows.Forms.Label();
            this.lblCurrentClass = new System.Windows.Forms.Label();
            this.lblTodayDate = new System.Windows.Forms.Label();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.pnlToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimetable)).BeginInit();
            this.pnlToday.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(28, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(262, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "My Schedule";
            // 
            // cboWeek
            // 
            this.cboWeek.FormattingEnabled = true;
            this.cboWeek.Location = new System.Drawing.Point(25, 25);
            this.cboWeek.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboWeek.Name = "cboWeek";
            this.cboWeek.Size = new System.Drawing.Size(230, 28);
            this.cboWeek.TabIndex = 1;
            // 
            // pnlToolBar
            // 
            this.pnlToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolBar.BackColor = System.Drawing.Color.White;
            this.pnlToolBar.Controls.Add(this.btnListView);
            this.pnlToolBar.Controls.Add(this.btnWeekView);
            this.pnlToolBar.Controls.Add(this.cboTerm);
            this.pnlToolBar.Controls.Add(this.cboWeek);
            this.pnlToolBar.Location = new System.Drawing.Point(36, 93);
            this.pnlToolBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlToolBar.Name = "pnlToolBar";
            this.pnlToolBar.Size = new System.Drawing.Size(1383, 74);
            this.pnlToolBar.TabIndex = 2;
            // 
            // btnListView
            // 
            this.btnListView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListView.Location = new System.Drawing.Point(1205, 20);
            this.btnListView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnListView.Name = "btnListView";
            this.btnListView.Size = new System.Drawing.Size(135, 38);
            this.btnListView.TabIndex = 4;
            this.btnListView.Text = "List View";
            this.btnListView.UseVisualStyleBackColor = true;
            // 
            // btnWeekView
            // 
            this.btnWeekView.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnWeekView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWeekView.ForeColor = System.Drawing.Color.White;
            this.btnWeekView.Location = new System.Drawing.Point(1048, 20);
            this.btnWeekView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnWeekView.Name = "btnWeekView";
            this.btnWeekView.Size = new System.Drawing.Size(142, 38);
            this.btnWeekView.TabIndex = 3;
            this.btnWeekView.Text = "Week View";
            this.btnWeekView.UseVisualStyleBackColor = false;
            // 
            // cboTerm
            // 
            this.cboTerm.FormattingEnabled = true;
            this.cboTerm.Location = new System.Drawing.Point(271, 25);
            this.cboTerm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboTerm.Name = "cboTerm";
            this.cboTerm.Size = new System.Drawing.Size(214, 28);
            this.cboTerm.TabIndex = 2;
            // 
            // dgvTimetable
            // 
            this.dgvTimetable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTimetable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimetable.Location = new System.Drawing.Point(36, 189);
            this.dgvTimetable.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvTimetable.Name = "dgvTimetable";
            this.dgvTimetable.RowHeadersWidth = 51;
            this.dgvTimetable.RowTemplate.Height = 24;
            this.dgvTimetable.Size = new System.Drawing.Size(1012, 630);
            this.dgvTimetable.TabIndex = 4;
            // 
            // pnlToday
            // 
            this.pnlToday.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToday.BackColor = System.Drawing.Color.White;
            this.pnlToday.Controls.Add(this.lblTotalLoad);
            this.pnlToday.Controls.Add(this.lblNextClass);
            this.pnlToday.Controls.Add(this.lblCurrentClass);
            this.pnlToday.Controls.Add(this.lblTodayDate);
            this.pnlToday.Controls.Add(this.lblTodayTitle);
            this.pnlToday.Location = new System.Drawing.Point(1071, 190);
            this.pnlToday.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlToday.Name = "pnlToday";
            this.pnlToday.Size = new System.Drawing.Size(348, 629);
            this.pnlToday.TabIndex = 5;
            // 
            // lblTotalLoad
            // 
            this.lblTotalLoad.AutoSize = true;
            this.lblTotalLoad.Location = new System.Drawing.Point(25, 240);
            this.lblTotalLoad.Name = "lblTotalLoad";
            this.lblTotalLoad.Size = new System.Drawing.Size(80, 20);
            this.lblTotalLoad.TabIndex = 4;
            this.lblTotalLoad.Text = "TotalLoad";
            // 
            // lblNextClass
            // 
            this.lblNextClass.AutoSize = true;
            this.lblNextClass.Location = new System.Drawing.Point(25, 184);
            this.lblNextClass.Name = "lblNextClass";
            this.lblNextClass.Size = new System.Drawing.Size(80, 20);
            this.lblNextClass.TabIndex = 3;
            this.lblNextClass.Text = "NextClass";
            // 
            // lblCurrentClass
            // 
            this.lblCurrentClass.AutoSize = true;
            this.lblCurrentClass.Location = new System.Drawing.Point(25, 128);
            this.lblCurrentClass.Name = "lblCurrentClass";
            this.lblCurrentClass.Size = new System.Drawing.Size(101, 20);
            this.lblCurrentClass.TabIndex = 2;
            this.lblCurrentClass.Text = "CurrentClass";
            // 
            // lblTodayDate
            // 
            this.lblTodayDate.AutoSize = true;
            this.lblTodayDate.Location = new System.Drawing.Point(25, 64);
            this.lblTodayDate.Name = "lblTodayDate";
            this.lblTodayDate.Size = new System.Drawing.Size(87, 20);
            this.lblTodayDate.TabIndex = 1;
            this.lblTodayDate.Text = "TodayDate";
            // 
            // lblTodayTitle
            // 
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTodayTitle.Location = new System.Drawing.Point(21, 21);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(139, 29);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "TodayTitle";
            // 
            // FacultyScheduleControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlToday);
            this.Controls.Add(this.dgvTimetable);
            this.Controls.Add(this.pnlToolBar);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FacultyScheduleControl";
            this.Size = new System.Drawing.Size(1453, 855);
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
#region Presentation and responsive layout
        private void StyleControls()
        {
            DataGridView g = dgvTimetable;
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
            foreach (ComboBox c in new[]
            {
                cboWeek,
                cboTerm
            }

            )
                c.Font = new Font("Segoe UI", 9.5F);
            foreach (Button b in new[]
            {
                btnWeekView,
                btnListView
            }

            )
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.FlatStyle = FlatStyle.Flat;
                b.Cursor = Cursors.Hand;
            }

            lblTodayTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTodayTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblTodayDate.Font = new Font("Segoe UI", 9F);
            lblTodayDate.ForeColor = Color.FromArgb(107, 114, 128);
            foreach (Label l in new[]
            {
                lblCurrentClass,
                lblNextClass,
                lblTotalLoad
            }

            )
            {
                l.Font = new Font("Segoe UI Semibold", 10F);
                l.ForeColor = Color.FromArgb(24, 39, 61);
            }
        }

        // The selected view is blue; the other one is white with a gray border
        private void UpdateViewButtons()
        {
            Button active = weekView ? btnWeekView : btnListView;
            Button other = weekView ? btnListView : btnWeekView;
            active.Enabled = true;
            active.BackColor = Color.FromArgb(47, 111, 220);
            active.ForeColor = Color.White;
            active.FlatAppearance.BorderSize = 0;
            other.Enabled = true;
            other.BackColor = Color.White;
            other.ForeColor = Color.FromArgb(31, 41, 55);
            other.FlatAppearance.BorderSize = 1;
            other.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;
            int rightEdge = ClientSize.Width - rightMargin;
            // ---- Toolbar: filters on the left, view buttons on the right ----
            Control bar = cboWeek.Parent;
            if (bar != null)
            {
                if (bar.Parent == this)
                    bar.Width = rightEdge - bar.Left;
                cboWeek.Width = 150;
                cboTerm.Width = 170;
                int x = 16;
                foreach (Control c in new Control[]
                {
                    cboWeek,
                    cboTerm
                }

                )
                {
                    c.Location = new Point(x, (bar.ClientSize.Height - c.Height) / 2);
                    x = c.Right + 10;
                }

                int top = (bar.ClientSize.Height - btnListView.Height) / 2;
                btnListView.Location = new Point(bar.ClientSize.Width - 14 - btnListView.Width, top);
                btnWeekView.Location = new Point(btnListView.Left - 8 - btnWeekView.Width, top);
                btnListView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnWeekView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // ---- "Today" panel on the right ----
            Control panel = lblTodayTitle.Parent;
            if (panel == null)
                return;
            if (panel.Parent == this && dgvTimetable.Parent == this)
            {
                const int panelWidth = 320;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(rightEdge - panelWidth, panel.Top, panelWidth, height);
                dgvTimetable.SetBounds(dgvTimetable.Left, dgvTimetable.Top, panel.Left - 16 - dgvTimetable.Left, height);
            }

            const int px = 20;
            int width = Math.Max(150, panel.ClientSize.Width - px * 2);
            int y = 16;
            lblTodayTitle.AutoSize = false;
            lblTodayTitle.SetBounds(px, y, width, 28);
            y = lblTodayTitle.Bottom + 2;
            lblTodayDate.AutoSize = false;
            lblTodayDate.SetBounds(px, y, width, 22);
            y = lblTodayDate.Bottom + 20;
            foreach (Label l in new[]
            {
                lblCurrentClass,
                lblNextClass,
                lblTotalLoad
            }

            )
            {
                l.AutoSize = false;
                l.SetBounds(px, y, width, 44); // wraps to 2 lines for long text
                y = l.Bottom + 10;
            }
        }

#endregion
#region Presentation and responsive layout
        private void AddColumn(string property, string header, float weight)
        {
            dgvTimetable.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight });
        }
#endregion
    }
}
