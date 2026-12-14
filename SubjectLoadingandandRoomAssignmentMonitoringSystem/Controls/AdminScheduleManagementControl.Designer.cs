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
    partial class AdminScheduleManagementControl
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
            this.btnRerunCheck = new System.Windows.Forms.Button();
            this.btnResolve = new System.Windows.Forms.Button();
            this.lblFormId = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnPublish = new System.Windows.Forms.Button();
            this.cboSelectionFilter = new System.Windows.Forms.ComboBox();
            this.cboFacultyFilter = new System.Windows.Forms.ComboBox();
            this.btnAddClass = new System.Windows.Forms.Button();
            this.pnlConflictCheck = new System.Windows.Forms.Panel();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.cboRoomFilter = new System.Windows.Forms.ComboBox();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFaculty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlConflictCheck.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRerunCheck
            // 
            this.btnRerunCheck.Location = new System.Drawing.Point(178, 459);
            this.btnRerunCheck.Name = "btnRerunCheck";
            this.btnRerunCheck.Size = new System.Drawing.Size(147, 38);
            this.btnRerunCheck.TabIndex = 17;
            this.btnRerunCheck.Text = "Re-run Check";
            this.btnRerunCheck.UseVisualStyleBackColor = true;
            // 
            // btnResolve
            // 
            this.btnResolve.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnResolve.ForeColor = System.Drawing.Color.White;
            this.btnResolve.Location = new System.Drawing.Point(26, 459);
            this.btnResolve.Name = "btnResolve";
            this.btnResolve.Size = new System.Drawing.Size(146, 38);
            this.btnResolve.TabIndex = 16;
            this.btnResolve.Text = "Resolve";
            this.btnResolve.UseVisualStyleBackColor = false;
            // 
            // lblFormId
            // 
            this.lblFormId.AutoSize = true;
            this.lblFormId.Location = new System.Drawing.Point(21, 49);
            this.lblFormId.Name = "lblFormId";
            this.lblFormId.Size = new System.Drawing.Size(137, 18);
            this.lblFormId.TabIndex = 1;
            this.lblFormId.Text = "Number of conflicts";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.Location = new System.Drawing.Point(22, 14);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(153, 25);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Conflict Check";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.Black;
            this.txtSearch.Location = new System.Drawing.Point(14, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(315, 28);
            this.txtSearch.TabIndex = 3;
            // 
            // btnPublish
            // 
            this.btnPublish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPublish.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnPublish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublish.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPublish.Location = new System.Drawing.Point(1393, 13);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(162, 37);
            this.btnPublish.TabIndex = 9;
            this.btnPublish.Text = "Publish";
            this.btnPublish.UseVisualStyleBackColor = false;
            // 
            // cboSelectionFilter
            // 
            this.cboSelectionFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSelectionFilter.Location = new System.Drawing.Point(386, 16);
            this.cboSelectionFilter.Name = "cboSelectionFilter";
            this.cboSelectionFilter.Size = new System.Drawing.Size(156, 30);
            this.cboSelectionFilter.TabIndex = 4;
            this.cboSelectionFilter.Text = "All selections";
            // 
            // cboFacultyFilter
            // 
            this.cboFacultyFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFacultyFilter.FormattingEnabled = true;
            this.cboFacultyFilter.Location = new System.Drawing.Point(554, 16);
            this.cboFacultyFilter.Name = "cboFacultyFilter";
            this.cboFacultyFilter.Size = new System.Drawing.Size(147, 30);
            this.cboFacultyFilter.TabIndex = 5;
            this.cboFacultyFilter.Text = "All faculty";
            // 
            // btnAddClass
            // 
            this.btnAddClass.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAddClass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddClass.FlatAppearance.BorderSize = 0;
            this.btnAddClass.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClass.ForeColor = System.Drawing.Color.White;
            this.btnAddClass.Location = new System.Drawing.Point(1230, 13);
            this.btnAddClass.Name = "btnAddClass";
            this.btnAddClass.Size = new System.Drawing.Size(153, 37);
            this.btnAddClass.TabIndex = 7;
            this.btnAddClass.Text = "+ Add Class";
            this.btnAddClass.UseVisualStyleBackColor = false;
            // 
            // pnlConflictCheck
            // 
            this.pnlConflictCheck.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlConflictCheck.BackColor = System.Drawing.Color.White;
            this.pnlConflictCheck.Controls.Add(this.btnRerunCheck);
            this.pnlConflictCheck.Controls.Add(this.btnResolve);
            this.pnlConflictCheck.Controls.Add(this.lblFormId);
            this.pnlConflictCheck.Controls.Add(this.lblFormTitle);
            this.pnlConflictCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlConflictCheck.Location = new System.Drawing.Point(1155, 145);
            this.pnlConflictCheck.Name = "pnlConflictCheck";
            this.pnlConflictCheck.Size = new System.Drawing.Size(451, 522);
            this.pnlConflictCheck.TabIndex = 12;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.cboRoomFilter);
            this.pnlToolbar.Controls.Add(this.cboStatusFilter);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Controls.Add(this.btnPublish);
            this.pnlToolbar.Controls.Add(this.cboSelectionFilter);
            this.pnlToolbar.Controls.Add(this.cboFacultyFilter);
            this.pnlToolbar.Controls.Add(this.btnAddClass);
            this.pnlToolbar.Location = new System.Drawing.Point(29, 66);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(1577, 62);
            this.pnlToolbar.TabIndex = 10;
            // 
            // cboRoomFilter
            // 
            this.cboRoomFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRoomFilter.Location = new System.Drawing.Point(716, 16);
            this.cboRoomFilter.Name = "cboRoomFilter";
            this.cboRoomFilter.Size = new System.Drawing.Size(156, 30);
            this.cboRoomFilter.TabIndex = 10;
            this.cboRoomFilter.Text = "All rooms";
            // 
            // cboStatusFilter
            // 
            this.cboStatusFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatusFilter.FormattingEnabled = true;
            this.cboStatusFilter.Location = new System.Drawing.Point(888, 16);
            this.cboStatusFilter.Name = "cboStatusFilter";
            this.cboStatusFilter.Size = new System.Drawing.Size(154, 30);
            this.cboStatusFilter.TabIndex = 11;
            this.cboStatusFilter.Text = "All statuses";
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(1394, 39);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(0, 16);
            this.lblCount.TabIndex = 9;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(23, 23);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(164, 36);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "Schedules";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCode, this.colSubject, this.colSection, this.colFaculty, this.colDays, this.colTime, this.colRoom, this.colStatus });
            this.dataGridView1.Location = new System.Drawing.Point(29, 145);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1108, 498);
            this.dataGridView1.TabIndex = 13;
            // 
            // colCode
            // 
            this.colCode.HeaderText = "Code";
            this.colCode.MinimumWidth = 8;
            this.colCode.Name = "colCode";
            this.colCode.Width = 150;
            // 
            // colSubject
            // 
            this.colSubject.HeaderText = "Subject";
            this.colSubject.MinimumWidth = 8;
            this.colSubject.Name = "colSubject";
            this.colSubject.Width = 150;
            // 
            // colSection
            // 
            this.colSection.HeaderText = "Section";
            this.colSection.MinimumWidth = 8;
            this.colSection.Name = "colSection";
            this.colSection.Width = 150;
            // 
            // colFaculty
            // 
            this.colFaculty.HeaderText = "Faculty";
            this.colFaculty.MinimumWidth = 8;
            this.colFaculty.Name = "colFaculty";
            this.colFaculty.Width = 150;
            // 
            // colDays
            // 
            this.colDays.HeaderText = "Days";
            this.colDays.MinimumWidth = 8;
            this.colDays.Name = "colDays";
            this.colDays.Width = 150;
            // 
            // colTime
            // 
            this.colTime.HeaderText = "Time";
            this.colTime.MinimumWidth = 8;
            this.colTime.Name = "colTime";
            this.colTime.Width = 150;
            // 
            // colRoom
            // 
            this.colRoom.HeaderText = "Room";
            this.colRoom.MinimumWidth = 8;
            this.colRoom.Name = "colRoom";
            this.colRoom.Width = 150;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.Width = 150;
            // 
            // AdminScheduleManagementControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pnlConflictCheck);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "AdminScheduleManagementControl";
            this.Size = new System.Drawing.Size(1647, 731);
            this.pnlConflictCheck.ResumeLayout(false);
            this.pnlConflictCheck.PerformLayout();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

#endregion
        private System.Windows.Forms.Button btnRerunCheck;
        private System.Windows.Forms.Button btnResolve;
        private System.Windows.Forms.Label lblFormId;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnPublish;
        private System.Windows.Forms.ComboBox cboSelectionFilter;
        private System.Windows.Forms.ComboBox cboFacultyFilter;
        private System.Windows.Forms.Button btnAddClass;
        private System.Windows.Forms.Panel pnlConflictCheck;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cboRoomFilter;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFaculty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
#region Presentation and responsive layout
        private void StyleGrid()
        {
            DataGridView g = dataGridView1;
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
            // Color the Status text: green = Published, red = Conflict, gray = Draft
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index || e.Value == null)
                    return;
                string status = Convert.ToString(e.Value);
                Color c = status == "Published" ? Color.FromArgb(22, 163, 74) : status == "Conflict" ? Color.FromArgb(220, 38, 38) : Color.FromArgb(107, 114, 128);
                e.CellStyle.ForeColor = c;
                e.CellStyle.SelectionForeColor = c;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            };
        }

        private void StyleButtons()
        {
            foreach (Button b in new[]
            {
                btnAddClass,
                btnPublish,
                btnRerunCheck,
                btnResolve
            }

            )
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Cursor = Cursors.Hand;
            }

            // Remove: red text, white background, red border
            btnResolve.BackColor = Color.White;
            btnResolve.ForeColor = Color.Firebrick;
            btnResolve.FlatStyle = FlatStyle.Flat;
            btnResolve.FlatAppearance.BorderSize = 1;
            btnResolve.FlatAppearance.BorderColor = Color.IndianRed;
            btnResolve.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.ForeColor = Color.FromArgb(107, 114, 128);
            lblFormTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFormId.Font = new Font("Segoe UI", 9.5F);
            lblFormId.ForeColor = Color.FromArgb(107, 114, 128);
        }

        private void LayoutPage()
        {
            const int margin = 24;
            // "0 classes" in the top-right corner
            Control header = lblCount.Parent;
            if (header != null)
            {
                lblCount.AutoSize = false;
                lblCount.TextAlign = ContentAlignment.MiddleRight;
                lblCount.Size = new Size(160, 24);
                lblCount.Location = new Point(header.ClientSize.Width - margin - lblCount.Width, 30);
                lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                lblCount.BringToFront();
            }

            // Add Class and Publish in the right corner of the toolbar
            Control bar = btnAddClass.Parent;
            if (bar != null)
            {
                int top = (bar.ClientSize.Height - btnAddClass.Height) / 2;
                btnPublish.Location = new Point(bar.ClientSize.Width - 14 - btnPublish.Width, top);
                btnAddClass.Location = new Point(btnPublish.Left - 8 - btnAddClass.Width, top);
                btnPublish.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                btnAddClass.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }

            // Conflict panel: title, text, then the two buttons side by side
            Control panel = lblFormTitle.Parent;
            if (panel != null)
            {
                const int x = 20;
                lblFormTitle.AutoSize = true;
                lblFormTitle.Location = new Point(x, 16);
                lblFormId.AutoSize = false;
                lblFormId.SetBounds(x, lblFormTitle.Bottom + 6, Math.Max(150, panel.ClientSize.Width - x * 2), 40);
                int y = lblFormId.Bottom + 16;
                btnResolve.Location = new Point(x, y);
                btnRerunCheck.Location = new Point(btnResolve.Right + 8, y);
            }
        }

#endregion
#region Presentation and responsive layout
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated)
                SendMessage(box.Handle, 0x1501, 1, text);
            else
                box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private void ConfigureControls()
        {
            cboStatusFilter.Items.AddRange(new object[] { "All statuses", "Draft", "Conflict", "Published" });
            cboStatusFilter.SelectedIndex = 0;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            colCode.DataPropertyName = "SubjectCode";
            colSubject.DataPropertyName = "SubjectTitle";
            colSection.DataPropertyName = "Section";
            colFaculty.DataPropertyName = "FacultyName";
            colDays.DataPropertyName = "Days";
            colTime.DataPropertyName = "TimeText";
            colRoom.DataPropertyName = "Room";
            colStatus.DataPropertyName = "StatusText";
            btnResolve.Text = "Remove Selected";
            StyleGrid();
            StyleButtons();
            SetHint(txtSearch, "Search code, subject or section...");
            SizeChanged += (s, e) => LayoutPage();
        }

        private partial class ScheduleDialog
        {
            private readonly ComboBox subject = new ComboBox();
            private readonly ComboBox faculty = new ComboBox();
            private readonly TextBox section = new TextBox();
            private readonly DayPickerControl days = new DayPickerControl();
            private readonly NumericUpDown enrollment = new NumericUpDown();
            private readonly ComboBox room = new ComboBox();
            private readonly DateTimePicker start = CreateTimePicker();
            private readonly DateTimePicker end = CreateTimePicker();
#region Presentation and responsive layout
            private void AddRow(string labelText, Control control, int y)
            {
                Controls.Add(new Label { Text = labelText, Location = new Point(18, y + 5), AutoSize = true });
                control.Location = new Point(150, y);
                control.Size = new Size(250, 26);
                Controls.Add(control);
            }

#endregion
            private void InitializeClassDialogAppearance()
            {
                Text = "Add Class";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(420, 400);
            }

            private void InitializeClassDialogFields()
            {
                AddRow("Subject", subject, 12);
                AddRow("Faculty", faculty, 48);
                AddRow("Section", section, 84);
                Controls.Add(new Label { Text = "Days", Location = new Point(18, 130), AutoSize = true });
                days.Location = new Point(150, 116);
                days.Size = new Size(250, 60);
                Controls.Add(days);
                AddRow("Start time", start, 180);
                AddRow("End time", end, 216);
                AddRow("Room", room, 252);
                enrollment.Minimum = 0;
                enrollment.Maximum = 10000;
                AddRow("Expected enrollment", enrollment, 288);
                var save = new Button
                {
                    Text = "Add Class",
                    DialogResult = DialogResult.None,
                    Location = new Point(214, 340),
                    Size = new Size(ninety(), 36),
                    BackColor = Color.RoyalBlue,
                    ForeColor = Color.White
                };
                save.Click += Save_Click;
                Controls.Add(save);
                var cancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(315, 340),
                    Size = new Size(90, 36)
                };
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }
        }

        private static System.Windows.Forms.Form CreateOfferingAssignmentDialog(SubjectLoadingandandRoomAssignmentMonitoringSystem.Models.User faculty, System.Collections.Generic.List<SubjectLoadingandandRoomAssignmentMonitoringSystem.Models.Schedule> available, System.Collections.Generic.List<SubjectLoadingandandRoomAssignmentMonitoringSystem.Models.Schedule> schedules, out System.Windows.Forms.ComboBox picker)
        {
            var form = new System.Windows.Forms.Form
            {
                Text = "Assign Existing Subject Offering",
                ClientSize = new System.Drawing.Size(650, 380),
                StartPosition = System.Windows.Forms.FormStartPosition.CenterParent,
                FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var layout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Padding = new System.Windows.Forms.Padding(16),
                ColumnCount = 1,
                RowCount = 4
            };
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100));
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40));
            layout.Controls.Add(new System.Windows.Forms.Label { Text = faculty.FullName + " - compatible unassigned offerings", Dock = System.Windows.Forms.DockStyle.Fill }, 0, 0);
            picker = new System.Windows.Forms.ComboBox
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
                DisplayMember = "SubjectText",
                DataSource = available,
                DropDownWidth = 600
            };
            picker.Format += (sender, e) =>
            {
                var item = e.ListItem as SubjectLoadingandandRoomAssignmentMonitoringSystem.Models.Schedule;
                if (item != null)
                    e.Value = item.SubjectCode + " - " + item.Section + " | " + item.Days + " " + item.TimeText;
            };
            layout.Controls.Add(picker, 0, 1);
            var details = new System.Windows.Forms.TextBox
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            };
            details.Text = "Current faculty schedule:" + System.Environment.NewLine;
            foreach (var schedule in schedules)
                if (schedule.FacultyId == faculty.UserId)
                    details.Text += schedule.SubjectCode + " - " + schedule.Section + " | " + schedule.Days + " " + schedule.TimeText + System.Environment.NewLine;
            layout.Controls.Add(details, 0, 2);
            var buttons = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            };
            var cancel = new System.Windows.Forms.Button
            {
                Text = "Cancel",
                DialogResult = System.Windows.Forms.DialogResult.Cancel,
                Width = 100
            };
            var save = new System.Windows.Forms.Button
            {
                Text = "Assign Offering",
                DialogResult = System.Windows.Forms.DialogResult.OK,
                Width = 140
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(save);
            layout.Controls.Add(buttons, 0, 3);
            form.Controls.Add(layout);
            form.AcceptButton = save;
            form.CancelButton = cancel;
            return form;
        }
#endregion
    }
}
