using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarReportsPageControl
    {
        private Panel pageCanvas;
        private RoundedPanel toolbarCard;
        private RoundedPanel tabsCard;
        private RoundedPanel previewCard;
        private Panel previewHeader;
        private Button tabFacultyLoading;
        private Button tabRoomUtilization;
        private Button tabMasterSchedule;
        private Button tabConflictReport;
        private ComboBox departmentFilter;
        private Button btnExportPdf;
        private Button btnExportExcel;
        private Label previewTitle;
        private Label previewSummary;
        private Label readyBadge;
        private DataGridView previewGrid;
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageCanvas = new System.Windows.Forms.Panel();
            this.toolbarCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.tabsCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.tabFacultyLoading = new System.Windows.Forms.Button();
            this.tabRoomUtilization = new System.Windows.Forms.Button();
            this.tabMasterSchedule = new System.Windows.Forms.Button();
            this.tabConflictReport = new System.Windows.Forms.Button();
            this.departmentFilter = new System.Windows.Forms.ComboBox();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.previewCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.previewGrid = new System.Windows.Forms.DataGridView();
            this.previewHeader = new System.Windows.Forms.Panel();
            this.previewTitle = new System.Windows.Forms.Label();
            this.previewSummary = new System.Windows.Forms.Label();
            this.readyBadge = new System.Windows.Forms.Label();
            this.pageCanvas.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            this.tabsCard.SuspendLayout();
            this.previewCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.previewGrid)).BeginInit();
            this.previewHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageCanvas
            // 
            this.pageCanvas.BackColor = this.BackColor;
            this.pageCanvas.Controls.Add(this.toolbarCard);
            this.pageCanvas.Controls.Add(this.previewCard);
            this.pageCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageCanvas.Location = new System.Drawing.Point(0, 0);
            this.pageCanvas.Margin = new System.Windows.Forms.Padding(0);
            this.pageCanvas.Name = "pageCanvas";
            this.pageCanvas.Size = new System.Drawing.Size(1629, 711);
            this.pageCanvas.TabIndex = 0;
            // 
            // toolbarCard
            // 
            this.toolbarCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.toolbarCard.Controls.Add(this.tabsCard);
            this.toolbarCard.Controls.Add(this.departmentFilter);
            this.toolbarCard.Controls.Add(this.btnExportPdf);
            this.toolbarCard.Controls.Add(this.btnExportExcel);
            this.toolbarCard.CornerRadius = 9;
            this.toolbarCard.Location = new System.Drawing.Point(0, 0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Size = new System.Drawing.Size(2709, 70);
            this.toolbarCard.TabIndex = 0;
            // 
            // tabsCard
            // 
            this.tabsCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.tabsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.tabsCard.Controls.Add(this.tabFacultyLoading);
            this.tabsCard.Controls.Add(this.tabRoomUtilization);
            this.tabsCard.Controls.Add(this.tabMasterSchedule);
            this.tabsCard.Controls.Add(this.tabConflictReport);
            this.tabsCard.CornerRadius = 18;
            this.tabsCard.Location = new System.Drawing.Point(16, 17);
            this.tabsCard.Name = "tabsCard";
            this.tabsCard.Size = new System.Drawing.Size(462, 36);
            this.tabsCard.TabIndex = 0;
            // 
            // tabFacultyLoading
            // 
            this.tabFacultyLoading.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.tabFacultyLoading.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabFacultyLoading.FlatAppearance.BorderSize = 0;
            this.tabFacultyLoading.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.tabFacultyLoading.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tabFacultyLoading.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.tabFacultyLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            this.tabFacultyLoading.Location = new System.Drawing.Point(7, 4);
            this.tabFacultyLoading.Margin = new System.Windows.Forms.Padding(0);
            this.tabFacultyLoading.Name = "tabFacultyLoading";
            this.tabFacultyLoading.Size = new System.Drawing.Size(115, 28);
            this.tabFacultyLoading.TabIndex = 0;
            this.tabFacultyLoading.Text = "Faculty Loading";
            this.tabFacultyLoading.UseVisualStyleBackColor = false;
            // 
            // tabRoomUtilization
            // 
            this.tabRoomUtilization.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.tabRoomUtilization.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabRoomUtilization.FlatAppearance.BorderSize = 0;
            this.tabRoomUtilization.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.tabRoomUtilization.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tabRoomUtilization.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.tabRoomUtilization.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            this.tabRoomUtilization.Location = new System.Drawing.Point(122, 4);
            this.tabRoomUtilization.Margin = new System.Windows.Forms.Padding(0);
            this.tabRoomUtilization.Name = "tabRoomUtilization";
            this.tabRoomUtilization.Size = new System.Drawing.Size(109, 28);
            this.tabRoomUtilization.TabIndex = 1;
            this.tabRoomUtilization.Text = "Room Utilization";
            this.tabRoomUtilization.UseVisualStyleBackColor = false;
            // 
            // tabMasterSchedule
            // 
            this.tabMasterSchedule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.tabMasterSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabMasterSchedule.FlatAppearance.BorderSize = 0;
            this.tabMasterSchedule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.tabMasterSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tabMasterSchedule.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.tabMasterSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            this.tabMasterSchedule.Location = new System.Drawing.Point(231, 4);
            this.tabMasterSchedule.Margin = new System.Windows.Forms.Padding(0);
            this.tabMasterSchedule.Name = "tabMasterSchedule";
            this.tabMasterSchedule.Size = new System.Drawing.Size(115, 28);
            this.tabMasterSchedule.TabIndex = 2;
            this.tabMasterSchedule.Text = "Master Schedule";
            this.tabMasterSchedule.UseVisualStyleBackColor = false;
            // 
            // tabConflictReport
            // 
            this.tabConflictReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.tabConflictReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabConflictReport.FlatAppearance.BorderSize = 0;
            this.tabConflictReport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.tabConflictReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.tabConflictReport.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.tabConflictReport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            this.tabConflictReport.Location = new System.Drawing.Point(346, 4);
            this.tabConflictReport.Margin = new System.Windows.Forms.Padding(0);
            this.tabConflictReport.Name = "tabConflictReport";
            this.tabConflictReport.Size = new System.Drawing.Size(109, 28);
            this.tabConflictReport.TabIndex = 3;
            this.tabConflictReport.Text = "Conflict Report";
            this.tabConflictReport.UseVisualStyleBackColor = false;
            // 
            // departmentFilter
            // 
            this.departmentFilter.AccessibleName = "Filter reports by department";
            this.departmentFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(249)))));
            this.departmentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.departmentFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.departmentFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.departmentFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.departmentFilter.Location = new System.Drawing.Point(493, 17);
            this.departmentFilter.Margin = new System.Windows.Forms.Padding(0);
            this.departmentFilter.Name = "departmentFilter";
            this.departmentFilter.Size = new System.Drawing.Size(180, 27);
            this.departmentFilter.TabIndex = 1;
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.BackColor = System.Drawing.Color.White;
            this.btnExportPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportPdf.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.btnExportPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportPdf.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnExportPdf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.btnExportPdf.Location = new System.Drawing.Point(708, 17);
            this.btnExportPdf.Margin = new System.Windows.Forms.Padding(0);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(119, 36);
            this.btnExportPdf.TabIndex = 2;
            this.btnExportPdf.Text = "▧  Export PDF";
            this.btnExportPdf.UseVisualStyleBackColor = false;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(73)))));
            this.btnExportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(836, 17);
            this.btnExportExcel.Margin = new System.Windows.Forms.Padding(0);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(124, 36);
            this.btnExportExcel.TabIndex = 3;
            this.btnExportExcel.Text = "▦  Export Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            // 
            // previewCard
            // 
            this.previewCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.previewCard.BackColor = System.Drawing.Color.White;
            this.previewCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.previewCard.Controls.Add(this.previewGrid);
            this.previewCard.Controls.Add(this.previewHeader);
            this.previewCard.CornerRadius = 9;
            this.previewCard.Location = new System.Drawing.Point(0, 94);
            this.previewCard.Name = "previewCard";
            this.previewCard.Size = new System.Drawing.Size(2709, 262);
            this.previewCard.TabIndex = 1;
            // 
            // previewGrid
            // 
            this.previewGrid.AllowUserToAddRows = false;
            this.previewGrid.AllowUserToDeleteRows = false;
            this.previewGrid.AllowUserToResizeRows = false;
            this.previewGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.previewGrid.BackgroundColor = System.Drawing.Color.White;
            this.previewGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.previewGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.previewGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.previewGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.previewGrid.ColumnHeadersHeight = 40;
            this.previewGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.previewGrid.DefaultCellStyle = dataGridViewCellStyle2;
            this.previewGrid.EnableHeadersVisualStyles = false;
            this.previewGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(216)))), ((int)(((byte)(213)))));
            this.previewGrid.Location = new System.Drawing.Point(12, 72);
            this.previewGrid.Name = "previewGrid";
            this.previewGrid.ReadOnly = true;
            this.previewGrid.RowHeadersVisible = false;
            this.previewGrid.RowHeadersWidth = 51;
            this.previewGrid.RowTemplate.Height = 48;
            this.previewGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.previewGrid.Size = new System.Drawing.Size(1256, 178);
            this.previewGrid.TabIndex = 0;
            // 
            // previewHeader
            // 
            this.previewHeader.BackColor = System.Drawing.Color.White;
            this.previewHeader.Controls.Add(this.previewTitle);
            this.previewHeader.Controls.Add(this.previewSummary);
            this.previewHeader.Controls.Add(this.readyBadge);
            this.previewHeader.Location = new System.Drawing.Point(12, 1);
            this.previewHeader.Name = "previewHeader";
            this.previewHeader.Size = new System.Drawing.Size(1256, 71);
            this.previewHeader.TabIndex = 1;
            // 
            // previewTitle
            // 
            this.previewTitle.AutoEllipsis = true;
            this.previewTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.previewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.previewTitle.Location = new System.Drawing.Point(8, 11);
            this.previewTitle.Name = "previewTitle";
            this.previewTitle.Size = new System.Drawing.Size(690, 26);
            this.previewTitle.TabIndex = 0;
            this.previewTitle.Text = "Faculty Loading Report Preview";
            this.previewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // previewSummary
            // 
            this.previewSummary.AutoEllipsis = true;
            this.previewSummary.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.previewSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.previewSummary.Location = new System.Drawing.Point(8, 39);
            this.previewSummary.Name = "previewSummary";
            this.previewSummary.Size = new System.Drawing.Size(800, 20);
            this.previewSummary.TabIndex = 1;
            this.previewSummary.Text = "Generated today";
            this.previewSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // readyBadge
            // 
            this.readyBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.readyBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.readyBadge.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.readyBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(101)))), ((int)(((byte)(56)))));
            this.readyBadge.Location = new System.Drawing.Point(1120, 20);
            this.readyBadge.Name = "readyBadge";
            this.readyBadge.Size = new System.Drawing.Size(112, 22);
            this.readyBadge.TabIndex = 2;
            this.readyBadge.Text = "Ready to Export";
            this.readyBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RegistrarReportsPageControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageCanvas);
            this.Name = "RegistrarReportsPageControl";
            this.Size = new System.Drawing.Size(1629, 711);
            this.pageCanvas.ResumeLayout(false);
            this.toolbarCard.ResumeLayout(false);
            this.tabsCard.ResumeLayout(false);
            this.previewCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewGrid)).EndInit();
            this.previewHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

#region Presentation and responsive layout
        private void LayoutContent()
        {
            if (pageCanvas == null || reportCardsLayout == null)
                return;
            int width = Math.Max(0, pageCanvas.ClientSize.Width);
            toolbarCard.SetBounds(0, 0, width, 70);
            const int cardsHeight = 160;
            int cardsTop = 82;
            reportCardsLayout.SetBounds(0, cardsTop, width, cardsHeight);
            int previewTop = cardsTop + cardsHeight + 12;
            int previewHeight = Math.Max(180, pageCanvas.ClientSize.Height - previewTop);
            previewCard.SetBounds(0, previewTop, width, previewHeight);
            int pdfX = Math.Max(690, width - 268);
            int excelX = Math.Max(pdfX + 119 + 8, width - 140);
            int excelWidth = Math.Max(96, Math.Min(124, width - excelX - 16));
            int pdfWidth = Math.Max(96, Math.Min(119, excelX - pdfX - 8));
            btnExportPdf.SetBounds(pdfX, 17, pdfWidth, 36);
            btnExportExcel.SetBounds(excelX, 17, excelWidth, 36);
            departmentFilter.SetBounds(493, 17, Math.Max(130, Math.Min(180, pdfX - 508)), 36);
            tabsCard.SetBounds(16, 17, 462, 36);
            previewHeader.SetBounds(12, 1, Math.Max(0, width - 24), 71);
            previewGrid.SetBounds(12, 72, Math.Max(0, width - 24), Math.Max(0, previewHeight - 84));
            readyBadge.Location = new Point(Math.Max(12, previewHeader.ClientSize.Width - readyBadge.Width - 12), 20);
            previewTitle.Width = Math.Max(250, previewHeader.ClientSize.Width - 170);
            previewSummary.Width = Math.Max(250, previewHeader.ClientSize.Width - 35);
        }

        private static void SetTabState(Button button, bool selected)
        {
            button.BackColor = selected ? Color.FromArgb(0, 79, 73) : Color.FromArgb(241, 244, 243);
            button.ForeColor = selected ? Color.White : Color.FromArgb(62, 73, 71);
            button.FlatAppearance.MouseOverBackColor = selected ? Color.FromArgb(0, 79, 73) : Color.FromArgb(227, 235, 232);
            ApplyRoundedRegion(button, 14);
        }

        private void BindGrid(ReportSnapshot report)
        {
            previewGrid.SuspendLayout();
            previewGrid.Rows.Clear();
            previewGrid.Columns.Clear();
            float[] facultyWeights =
            {
                10F,
                18F,
                26F,
                12F,
                10F,
                12F,
                12F
            };
            bool facultyReport = report.Headers.Length == facultyWeights.Length && report.Headers[0] == "Faculty ID";
            for (int columnIndex = 0; columnIndex < report.Headers.Length; columnIndex++)
            {
                string header = report.Headers[columnIndex];
                previewGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = header.Replace(" ", ""), HeaderText = header, FillWeight = facultyReport ? facultyWeights[columnIndex] : 100F / report.Headers.Length, MinimumWidth = 62, SortMode = DataGridViewColumnSortMode.NotSortable, ReadOnly = true });
                if (header == "Department")
                    previewGrid.Columns[columnIndex].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            foreach (ReportRow row in report.Rows)
            {
                int rowIndex = previewGrid.Rows.Add(row.Values);
                if (report.BadgeColumn >= 0)
                {
                    DataGridViewCell cell = previewGrid.Rows[rowIndex].Cells[report.BadgeColumn];
                    string value = Convert.ToString(cell.Value);
                    bool overload = value.StartsWith("+", StringComparison.Ordinal);
                    cell.Style.BackColor = overload ? Color.FromArgb(255, 242, 199) : Color.FromArgb(219, 252, 231);
                    cell.Style.ForeColor = overload ? Color.FromArgb(143, 70, 12) : Color.FromArgb(19, 101, 56);
                    cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    cell.Style.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
                }
            }

            previewGrid.ClearSelection();
            previewGrid.ResumeLayout(true);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control.Width < 2 || control.Height < 2)
                return;
            using (var path = new GraphicsPath())
            {
                int diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
                Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
        }

#endregion
        private void InitializeReportAppearance()
        {
            ApplyRoundedRegion(readyBadge, 11);
            SizeChanged += (sender, args) => LayoutContent();
        }
    }
}
