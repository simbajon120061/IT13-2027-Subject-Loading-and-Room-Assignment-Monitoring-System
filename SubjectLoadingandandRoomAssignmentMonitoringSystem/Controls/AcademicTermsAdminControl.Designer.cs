using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed partial class AcademicTermsAdminControl
    {
        private TableLayoutPanel pageLayout;
        private RoundedPanel listCard, createCard;
        private Panel listHeader, gridHost;
        private Label listTitle, listSub, createTitle, createSub, academicYearLabel, semesterLabel, startLabel, endLabel, error;
        private TextBox academicYear;
        private ComboBox cboSemester;
        private DateTimePicker startDate, endDate;
        private Button save;
        private DataGridView grid;
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.listCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.gridHost = new System.Windows.Forms.Panel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.Year = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Semester = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dates = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Action = new System.Windows.Forms.DataGridViewButtonColumn();
            this.listHeader = new System.Windows.Forms.Panel();
            this.listTitle = new System.Windows.Forms.Label();
            this.listSub = new System.Windows.Forms.Label();
            this.createCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.createTitle = new System.Windows.Forms.Label();
            this.createSub = new System.Windows.Forms.Label();
            this.academicYearLabel = new System.Windows.Forms.Label();
            this.academicYear = new System.Windows.Forms.TextBox();
            this.semesterLabel = new System.Windows.Forms.Label();
            this.cboSemester = new System.Windows.Forms.ComboBox();
            this.startLabel = new System.Windows.Forms.Label();
            this.endLabel = new System.Windows.Forms.Label();
            this.startDate = new System.Windows.Forms.DateTimePicker();
            this.endDate = new System.Windows.Forms.DateTimePicker();
            this.error = new System.Windows.Forms.Label();
            this.save = new System.Windows.Forms.Button();
            this.pageLayout.SuspendLayout();
            this.listCard.SuspendLayout();
            this.gridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.listHeader.SuspendLayout();
            this.createCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 2;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.pageLayout.Controls.Add(this.listCard);
            this.pageLayout.Controls.Add(this.createCard);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.RowCount = 1;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.TabIndex = 0;
            // 
            // listCard
            // 
            this.listCard.BackColor = System.Drawing.Color.White;
            this.listCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.listCard.Controls.Add(this.gridHost);
            this.listCard.Controls.Add(this.listHeader);
            this.listCard.CornerRadius = 9;
            this.listCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.listCard.Location = new System.Drawing.Point(0, 0);
            this.listCard.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.listCard.Name = "listCard";
            this.listCard.Padding = new System.Windows.Forms.Padding(16, 14, 16, 12);
            this.listCard.Size = new System.Drawing.Size(1227, 318);
            this.listCard.TabIndex = 0;
            // 
            // gridHost
            // 
            this.gridHost.BackColor = System.Drawing.Color.White;
            this.gridHost.Controls.Add(this.grid);
            this.gridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHost.Location = new System.Drawing.Point(16, 72);
            this.gridHost.Name = "gridHost";
            this.gridHost.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.gridHost.Size = new System.Drawing.Size(1195, 234);
            this.gridHost.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.ColumnHeadersHeight = 42;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.Year, this.Semester, this.Dates, this.Status, this.Action });
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle3;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.grid.Location = new System.Drawing.Point(0, 12);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 52;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1195, 222);
            this.grid.TabIndex = 0;
            // 
            // Year
            // 
            this.Year.FillWeight = 75F;
            this.Year.HeaderText = "Academic Year";
            this.Year.MinimumWidth = 6;
            this.Year.Name = "Year";
            this.Year.ReadOnly = true;
            // 
            // Semester
            // 
            this.Semester.FillWeight = 85F;
            this.Semester.HeaderText = "Semester";
            this.Semester.MinimumWidth = 6;
            this.Semester.Name = "Semester";
            this.Semester.ReadOnly = true;
            // 
            // Dates
            // 
            this.Dates.FillWeight = 125F;
            this.Dates.HeaderText = "Date Range";
            this.Dates.MinimumWidth = 6;
            this.Dates.Name = "Dates";
            this.Dates.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.FillWeight = 70F;
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // Action
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.Action.DefaultCellStyle = dataGridViewCellStyle2;
            this.Action.FillWeight = 48F;
            this.Action.HeaderText = "Actions";
            this.Action.MinimumWidth = 6;
            this.Action.Name = "Action";
            this.Action.ReadOnly = true;
            this.Action.Text = "Edit";
            this.Action.UseColumnTextForButtonValue = true;
            // 
            // listHeader
            // 
            this.listHeader.BackColor = System.Drawing.Color.White;
            this.listHeader.Controls.Add(this.listTitle);
            this.listHeader.Controls.Add(this.listSub);
            this.listHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.listHeader.Location = new System.Drawing.Point(16, 14);
            this.listHeader.Name = "listHeader";
            this.listHeader.Size = new System.Drawing.Size(1195, 58);
            this.listHeader.TabIndex = 1;
            // 
            // listTitle
            // 
            this.listTitle.AutoSize = true;
            this.listTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.listTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.listTitle.Location = new System.Drawing.Point(0, 0);
            this.listTitle.Name = "listTitle";
            this.listTitle.Size = new System.Drawing.Size(292, 30);
            this.listTitle.TabIndex = 0;
            this.listTitle.Text = "Academic Years & Semesters";
            // 
            // listSub
            // 
            this.listSub.AutoSize = true;
            this.listSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.listSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.listSub.Location = new System.Drawing.Point(0, 29);
            this.listSub.Name = "listSub";
            this.listSub.Size = new System.Drawing.Size(437, 20);
            this.listSub.TabIndex = 1;
            this.listSub.Text = "Configure and activate terms before Registrar scheduling begins.";
            // 
            // createCard
            // 
            this.createCard.BackColor = System.Drawing.Color.White;
            this.createCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.createCard.Controls.Add(this.createTitle);
            this.createCard.Controls.Add(this.createSub);
            this.createCard.Controls.Add(this.academicYearLabel);
            this.createCard.Controls.Add(this.academicYear);
            this.createCard.Controls.Add(this.semesterLabel);
            this.createCard.Controls.Add(this.cboSemester);
            this.createCard.Controls.Add(this.startLabel);
            this.createCard.Controls.Add(this.endLabel);
            this.createCard.Controls.Add(this.startDate);
            this.createCard.Controls.Add(this.endDate);
            this.createCard.Controls.Add(this.error);
            this.createCard.Controls.Add(this.save);
            this.createCard.CornerRadius = 9;
            this.createCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.createCard.Location = new System.Drawing.Point(1247, 0);
            this.createCard.Margin = new System.Windows.Forms.Padding(0);
            this.createCard.Name = "createCard";
            this.createCard.Padding = new System.Windows.Forms.Padding(20, 18, 20, 18);
            this.createCard.Size = new System.Drawing.Size(588, 395);
            this.createCard.TabIndex = 1;
            // 
            // createTitle
            // 
            this.createTitle.AutoSize = true;
            this.createTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.createTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.createTitle.Location = new System.Drawing.Point(0, 0);
            this.createTitle.Name = "createTitle";
            this.createTitle.Size = new System.Drawing.Size(246, 30);
            this.createTitle.TabIndex = 0;
            this.createTitle.Text = "Create Academic Term";
            // 
            // createSub
            // 
            this.createSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.createSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.createSub.Location = new System.Drawing.Point(0, 31);
            this.createSub.Name = "createSub";
            this.createSub.Size = new System.Drawing.Size(260, 38);
            this.createSub.TabIndex = 1;
            this.createSub.Text = "Open a new term for subject offerings and faculty loading.";
            // 
            // academicYearLabel
            // 
            this.academicYearLabel.AutoSize = true;
            this.academicYearLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.academicYearLabel.Location = new System.Drawing.Point(0, 84);
            this.academicYearLabel.Name = "academicYearLabel";
            this.academicYearLabel.Size = new System.Drawing.Size(111, 20);
            this.academicYearLabel.TabIndex = 2;
            this.academicYearLabel.Text = "Academic Year";
            // 
            // academicYear
            // 
            this.academicYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.academicYear.Location = new System.Drawing.Point(0, 106);
            this.academicYear.Name = "academicYear";
            this.academicYear.Size = new System.Drawing.Size(260, 27);
            this.academicYear.TabIndex = 3;
            this.academicYear.Text = "2026-2027";
            // 
            // semesterLabel
            // 
            this.semesterLabel.AutoSize = true;
            this.semesterLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.semesterLabel.Location = new System.Drawing.Point(0, 160);
            this.semesterLabel.Name = "semesterLabel";
            this.semesterLabel.Size = new System.Drawing.Size(125, 20);
            this.semesterLabel.TabIndex = 4;
            this.semesterLabel.Text = "Semester / Term";
            // 
            // cboSemester
            // 
            this.cboSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSemester.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboSemester.Items.AddRange(new object[] { "1st Sem", "2nd Sem" });
            this.cboSemester.Location = new System.Drawing.Point(0, 182);
            this.cboSemester.Name = "cboSemester";
            this.cboSemester.Size = new System.Drawing.Size(260, 28);
            this.cboSemester.TabIndex = 5;
            // 
            // startLabel
            // 
            this.startLabel.AutoSize = true;
            this.startLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.startLabel.Location = new System.Drawing.Point(0, 236);
            this.startLabel.Name = "startLabel";
            this.startLabel.Size = new System.Drawing.Size(80, 20);
            this.startLabel.TabIndex = 6;
            this.startLabel.Text = "Start Date";
            // 
            // endLabel
            // 
            this.endLabel.AutoSize = true;
            this.endLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.endLabel.Location = new System.Drawing.Point(136, 236);
            this.endLabel.Name = "endLabel";
            this.endLabel.Size = new System.Drawing.Size(72, 20);
            this.endLabel.TabIndex = 7;
            this.endLabel.Text = "End Date";
            // 
            // startDate
            // 
            this.startDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDate.Location = new System.Drawing.Point(0, 258);
            this.startDate.Name = "startDate";
            this.startDate.Size = new System.Drawing.Size(124, 22);
            this.startDate.TabIndex = 8;
            // 
            // endDate
            // 
            this.endDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.endDate.Location = new System.Drawing.Point(136, 258);
            this.endDate.Name = "endDate";
            this.endDate.Size = new System.Drawing.Size(124, 22);
            this.endDate.TabIndex = 9;
            // 
            // error
            // 
            this.error.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.error.ForeColor = System.Drawing.Color.Firebrick;
            this.error.Location = new System.Drawing.Point(0, 310);
            this.error.Name = "error";
            this.error.Size = new System.Drawing.Size(260, 42);
            this.error.TabIndex = 10;
            // 
            // save
            // 
            this.save.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.save.FlatAppearance.BorderSize = 0;
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.save.ForeColor = System.Drawing.Color.White;
            this.save.Location = new System.Drawing.Point(0, 364);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(648, 40);
            this.save.TabIndex = 11;
            this.save.Text = "Create Academic Term";
            this.save.UseVisualStyleBackColor = false;
            // 
            // AcademicTermsAdminControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "AcademicTermsAdminControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            this.gridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.listHeader.ResumeLayout(false);
            this.listHeader.PerformLayout();
            this.createCard.ResumeLayout(false);
            this.createCard.PerformLayout();
            this.ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn Year;
        private DataGridViewTextBoxColumn Semester;
        private DataGridViewTextBoxColumn Dates;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewButtonColumn Action;
#region Presentation and responsive layout
        private void InitializeTermActionsAppearance()
        {
            var switchTerm = new DataGridViewButtonColumn
            {
                Name = "SwitchTerm", HeaderText = "Active Term", FillWeight = 58F,
                FlatStyle = FlatStyle.Flat, ReadOnly = true
            };
            grid.Columns.Add(switchTerm);
            createTitle.AutoSize = false;
            createTitle.AutoEllipsis = true;
            error.AutoEllipsis = true;
        }

        private void LayoutCards()
        {
            int width = pageLayout.ClientSize.Width;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime && width <= 0)
                width = ClientSize.Width;
            int gap = 24;
            int leftWidth = facultyReadOnly ? Math.Max(0, width) : Math.Max(420, (int)((width - gap) * .68));
            int rightWidth = Math.Max(300, width - leftWidth);
            pageLayout.ColumnStyles[0].SizeType = SizeType.Absolute;
            pageLayout.ColumnStyles[0].Width = leftWidth;
            pageLayout.ColumnStyles[1].SizeType = SizeType.Percent;
            pageLayout.ColumnStyles[1].Width = 100;
            listCard.Dock = DockStyle.Top;
            createCard.Dock = DockStyle.Top;
            int rowHeight = grid.Rows.Count == 0
                ? grid.RowTemplate.Height
                : grid.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            int desiredListHeight = listCard.Padding.Vertical + listHeader.Height + gridHost.Padding.Vertical
                + grid.ColumnHeadersHeight + rowHeight + 2;
            listCard.Height = Math.Min(Math.Max(desiredListHeight, 190), Math.Max(190, pageLayout.ClientSize.Height));
            createCard.Height = 395;
            const int inset = 20;
            int innerWidth = Math.Max(220, rightWidth - inset * 2);
            createTitle.Location = new Point(inset, 18);
            createTitle.Size = new Size(innerWidth, 30);
            createSub.Location = new Point(inset, 49);
            createSub.Width = innerWidth;
            academicYearLabel.Location = new Point(inset, 84);
            academicYear.Location = new Point(inset, 106);
            academicYear.Width = innerWidth;
            semesterLabel.Location = new Point(inset, 160);
            cboSemester.Location = new Point(inset, 182);
            cboSemester.Width = innerWidth;
            save.SetBounds(inset, 342, innerWidth, 40);
            error.SetBounds(inset, 298, innerWidth, 30);
            error.Width = innerWidth;
            int half = (innerWidth - 12) / 2;
            startLabel.Location = new Point(inset, 236);
            endLabel.Location = new Point(inset + half + 12, 236);
            startDate.SetBounds(inset, 258, half, 34);
            endDate.SetBounds(inset + half + 12, 258, half, 34);
        }
#endregion
    }
}
