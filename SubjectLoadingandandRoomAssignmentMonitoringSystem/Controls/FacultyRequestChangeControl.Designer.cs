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
    partial class FacultyRequestChangeControl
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.pnlRequestForm = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.cboPreferredDay = new System.Windows.Forms.ComboBox();
            this.cboPreferredRoom = new System.Windows.Forms.ComboBox();
            this.cboChangeType = new System.Windows.Forms.ComboBox();
            this.cboClass = new System.Windows.Forms.ComboBox();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlRequestForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(15, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(519, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Request Schedule Change";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(25, 94);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(301, 20);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Requests go to the Registrar for approval";
            // 
            // dgvRequests
            // 
            this.dgvRequests.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRequests.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRequests.Location = new System.Drawing.Point(30, 146);
            this.dgvRequests.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.RowHeadersWidth = 51;
            this.dgvRequests.RowTemplate.Height = 24;
            this.dgvRequests.Size = new System.Drawing.Size(901, 689);
            this.dgvRequests.TabIndex = 2;
            // 
            // pnlRequestForm
            // 
            this.pnlRequestForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRequestForm.BackColor = System.Drawing.Color.White;
            this.pnlRequestForm.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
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
            this.pnlRequestForm.Location = new System.Drawing.Point(954, 146);
            this.pnlRequestForm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlRequestForm.Name = "pnlRequestForm";
            this.pnlRequestForm.Size = new System.Drawing.Size(450, 689);
            this.pnlRequestForm.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(28, 340);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 20);
            this.label7.TabIndex = 17;
            this.label7.Text = "Reason";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(315, 258);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 20);
            this.label6.TabIndex = 16;
            this.label6.Text = "End";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(162, 259);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "Start";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 258);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 20);
            this.label4.TabIndex = 14;
            this.label4.Text = "Preferred Day";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(238, 172);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "Preferred room";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "Change type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 11;
            this.label1.Text = "Class";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(237, 528);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(156, 51);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(27, 528);
            this.btnSubmit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(196, 51);
            this.btnSubmit.TabIndex = 9;
            this.btnSubmit.Text = "Submit Requests";
            this.btnSubmit.UseVisualStyleBackColor = true;
            // 
            // txtReason
            // 
            this.txtReason.Location = new System.Drawing.Point(26, 369);
            this.txtReason.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtReason.Multiline = true;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(399, 134);
            this.txtReason.TabIndex = 8;
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.Location = new System.Drawing.Point(303, 281);
            this.dtpEndTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(122, 26);
            this.dtpEndTime.TabIndex = 7;
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.Location = new System.Drawing.Point(163, 282);
            this.dtpStartTime.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(127, 26);
            this.dtpStartTime.TabIndex = 6;
            // 
            // cboPreferredDay
            // 
            this.cboPreferredDay.FormattingEnabled = true;
            this.cboPreferredDay.Location = new System.Drawing.Point(26, 281);
            this.cboPreferredDay.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboPreferredDay.Name = "cboPreferredDay";
            this.cboPreferredDay.Size = new System.Drawing.Size(128, 28);
            this.cboPreferredDay.TabIndex = 5;
            // 
            // cboPreferredRoom
            // 
            this.cboPreferredRoom.FormattingEnabled = true;
            this.cboPreferredRoom.Location = new System.Drawing.Point(237, 196);
            this.cboPreferredRoom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboPreferredRoom.Name = "cboPreferredRoom";
            this.cboPreferredRoom.Size = new System.Drawing.Size(187, 28);
            this.cboPreferredRoom.TabIndex = 4;
            // 
            // cboChangeType
            // 
            this.cboChangeType.FormattingEnabled = true;
            this.cboChangeType.Location = new System.Drawing.Point(26, 196);
            this.cboChangeType.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboChangeType.Name = "cboChangeType";
            this.cboChangeType.Size = new System.Drawing.Size(183, 28);
            this.cboChangeType.TabIndex = 3;
            // 
            // cboClass
            // 
            this.cboClass.FormattingEnabled = true;
            this.cboClass.Location = new System.Drawing.Point(27, 128);
            this.cboClass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboClass.Name = "cboClass";
            this.cboClass.Size = new System.Drawing.Size(398, 28);
            this.cboClass.TabIndex = 2;
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Location = new System.Drawing.Point(24, 58);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(207, 20);
            this.lblFormSubtitle.TabIndex = 1;
            this.lblFormSubtitle.Text = "Fields marked * are required";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(20, 19);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(174, 29);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "New requests";
            // 
            // FacultyRequestChangeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlRequestForm);
            this.Controls.Add(this.dgvRequests);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FacultyRequestChangeControl";
            this.Size = new System.Drawing.Size(1407, 855);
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
#region Presentation and responsive layout
        private void StyleControls()
        {
            DataGridView g = dgvRequests;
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
            // Status colors: green = Approved, red = Rejected, amber = Pending
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
                    return;
                if (g.Columns[e.ColumnIndex].HeaderText != "Status")
                    return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Approved" ? Color.FromArgb(22, 163, 74) : status == "Rejected" ? Color.FromArgb(220, 38, 38) : Color.FromArgb(217, 119, 6);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
            foreach (Control c in new Control[]
            {
                cboClass,
                cboChangeType,
                cboPreferredRoom,
                cboPreferredDay,
                dtpStartTime,
                dtpEndTime,
                txtReason
            }

            )
                c.Font = new Font("Segoe UI", 9.5F);
            // Submit = main action (blue), Cancel = plain
            btnSubmit.AutoSize = false;
            btnSubmit.Size = new Size(130, 34);
            btnSubmit.Text = "Submit Request";
            btnSubmit.Font = new Font("Segoe UI", 9.5F);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.BackColor = Color.FromArgb(47, 111, 220);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.Cursor = Cursors.Hand;
            btnCancel.AutoSize = false;
            btnCancel.Size = new Size(100, 34);
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.Cursor = Cursors.Hand;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void LayoutPage()
        {
            const int rightMargin = 24;
            Control panel = btnSubmit.Parent;
            if (panel == null)
                return;
            // ---- Move the form panel in from the window edge; the grid shrinks to match ----
            if (panel.Parent == this && dgvRequests.Parent == this)
            {
                const int panelWidth = 380;
                int height = Math.Max(300, ClientSize.Height - panel.Top - 16);
                panel.SetBounds(ClientSize.Width - rightMargin - panelWidth, panel.Top, panelWidth, height);
                dgvRequests.SetBounds(dgvRequests.Left, dgvRequests.Top, panel.Left - 16 - dgvRequests.Left, height);
            }

            // ---- Panel content ----
            const int px = 20;
            const int gap = 10;
            int width = Math.Max(240, panel.ClientSize.Width - px * 2);
            int half = (width - gap) / 2;
            int third = (width - gap * 2) / 3;
            Func<string, Label> cap = text => panel.Controls.OfType<Label>().FirstOrDefault(l => l.Text.StartsWith(text, StringComparison.OrdinalIgnoreCase));
            Action<Label> styleCap = l =>
            {
                if (l == null)
                    return;
                l.AutoSize = true;
                l.Font = new Font("Segoe UI", 9F);
                l.ForeColor = Color.FromArgb(107, 114, 128);
            };
            int y = 16;
            Label title = cap("New request");
            if (title != null)
            {
                title.AutoSize = false;
                title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                title.ForeColor = Color.FromArgb(24, 39, 61);
                title.SetBounds(px, y, width, 28);
                y = title.Bottom + 2;
            }

            Label note = cap("Fields marked");
            if (note != null)
            {
                note.AutoSize = false;
                note.Font = new Font("Segoe UI", 9F);
                note.ForeColor = Color.FromArgb(107, 114, 128);
                note.SetBounds(px, y, width, 22);
                y = note.Bottom + 14;
            }

            // Class (full width)
            Label lc = cap("Class");
            styleCap(lc);
            if (lc != null)
            {
                lc.Location = new Point(px, y);
                y = lc.Bottom + 4;
            }

            cboClass.SetBounds(px, y, width, cboClass.Height);
            y = cboClass.Bottom + 14;
            // Change type | Preferred room
            Label lt = cap("Change type");
            Label lr = cap("Preferred room");
            styleCap(lt);
            styleCap(lr);
            if (lt != null)
                lt.Location = new Point(px, y);
            if (lr != null)
                lr.Location = new Point(px + half + gap, y);
            y = (lt != null ? lt.Bottom : y) + 4;
            cboChangeType.SetBounds(px, y, half, cboChangeType.Height);
            cboPreferredRoom.SetBounds(px + half + gap, y, half, cboPreferredRoom.Height);
            y = cboChangeType.Bottom + 14;
            // Preferred day | Start | End
            Label ld = cap("Preferred Day");
            Label ls = cap("Start");
            Label le = cap("End");
            styleCap(ld);
            styleCap(ls);
            styleCap(le);
            int x2 = px + third + gap;
            int x3 = px + (third + gap) * 2;
            if (ld != null)
                ld.Location = new Point(px, y);
            if (ls != null)
                ls.Location = new Point(x2, y);
            if (le != null)
                le.Location = new Point(x3, y);
            y = (ld != null ? ld.Bottom : y) + 4;
            cboPreferredDay.SetBounds(px, y, third, cboPreferredDay.Height);
            dtpStartTime.SetBounds(x2, y, third, dtpStartTime.Height);
            dtpEndTime.SetBounds(x3, y, third, dtpEndTime.Height);
            y = cboPreferredDay.Bottom + 14;
            // Reason (full width, taller)
            Label lreason = cap("Reason");
            styleCap(lreason);
            if (lreason != null)
            {
                lreason.Location = new Point(px, y);
                y = lreason.Bottom + 4;
            }

            txtReason.SetBounds(px, y, width, 110);
            y = txtReason.Bottom + 18;
            // Buttons
            btnSubmit.Location = new Point(px, y);
            btnCancel.Location = new Point(btnSubmit.Right + 8, y);
        }

#endregion
#region Presentation and responsive layout
        private void ConfigureControls()
        {
            cboClass.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChangeType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChangeType.Items.AddRange(new object[] { "Room change", "Time/day change", "Room and time/day change" });
            cboChangeType.SelectedIndex = 0;
            cboPreferredRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPreferredDay.DropDownStyle = ComboBoxStyle.DropDown;
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.CustomFormat = "HH:mm";
            dtpStartTime.ShowUpDown = true;
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.CustomFormat = "HH:mm";
            dtpEndTime.ShowUpDown = true;
            txtReason.MaxLength = 1000;
            dgvRequests.AutoGenerateColumns = false;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("SubmittedText", "Submitted", 0.9F);
            AddColumn("ClassText", "Class", 1.0F);
            AddColumn("ChangeType", "Request", 0.9F);
            AddColumn("ProposedAssignment", "Proposed assignment", 1.6F);
            AddColumn("Reason", "Reason", 1.6F);
            AddColumn("Status", "Status", 0.8F);
        }

        private void AddColumn(string property, string header, float weight)
        {
            dgvRequests.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight });
        }
#endregion
    }
}
