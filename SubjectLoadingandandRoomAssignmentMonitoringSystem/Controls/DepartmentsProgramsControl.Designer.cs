using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed partial class DepartmentsProgramsControl
    {
        private TableLayoutPanel pageLayout, cardsLayout, bodyLayout;
        private RoundedPanel departmentsCard, programsCard;
        private Panel departmentsHeader, programsHeader;
        private ListBox departmentList;
        private Label deptHeading, departmentSub, rightTitle, programsSub, statusMessage;
        private DataGridView programGrid;
        private DataGridViewButtonColumn colActions;
        private Button addDepartment, editDepartment, refresh, manageCatalog;
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.bodyLayout = new System.Windows.Forms.TableLayoutPanel();
            this.cardsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.statusMessage = new System.Windows.Forms.Label();
            this.departmentsCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.departmentList = new System.Windows.Forms.ListBox();
            this.departmentsHeader = new System.Windows.Forms.Panel();
            this.deptHeading = new System.Windows.Forms.Label();
            this.departmentSub = new System.Windows.Forms.Label();
            this.editDepartment = new System.Windows.Forms.Button();
            this.addDepartment = new System.Windows.Forms.Button();
            this.programsCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.programGrid = new System.Windows.Forms.DataGridView();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sections = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.programsHeader = new System.Windows.Forms.Panel();
            this.rightTitle = new System.Windows.Forms.Label();
            this.programsSub = new System.Windows.Forms.Label();
            this.manageCatalog = new System.Windows.Forms.Button();
            this.refresh = new System.Windows.Forms.Button();
            this.bodyLayout.SuspendLayout();
            this.cardsLayout.SuspendLayout();
            this.departmentsCard.SuspendLayout();
            this.departmentsHeader.SuspendLayout();
            this.programsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.programGrid)).BeginInit();
            this.programsHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.Size = new System.Drawing.Size(200, 100);
            this.pageLayout.TabIndex = 0;
            // 
            // bodyLayout
            // 
            this.bodyLayout.BackColor = this.BackColor;
            this.bodyLayout.ColumnCount = 1;
            this.bodyLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.bodyLayout.Controls.Add(this.cardsLayout, 0, 0);
            this.bodyLayout.Controls.Add(this.statusMessage, 0, 1);
            this.bodyLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyLayout.Location = new System.Drawing.Point(0, 0);
            this.bodyLayout.Name = "bodyLayout";
            this.bodyLayout.RowCount = 2;
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bodyLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.bodyLayout.Size = new System.Drawing.Size(1835, 821);
            this.bodyLayout.TabIndex = 0;
            // 
            // cardsLayout
            // 
            this.cardsLayout.BackColor = this.BackColor;
            this.cardsLayout.ColumnCount = 2;
            this.cardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.cardsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.cardsLayout.Controls.Add(this.departmentsCard, 0, 0);
            this.cardsLayout.Controls.Add(this.programsCard, 1, 0);
            this.cardsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardsLayout.Location = new System.Drawing.Point(3, 3);
            this.cardsLayout.Name = "cardsLayout";
            this.cardsLayout.RowCount = 1;
            this.cardsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardsLayout.Size = new System.Drawing.Size(1829, 783);
            this.cardsLayout.TabIndex = 0;
            // 
            // statusMessage
            // 
            this.statusMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusMessage.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.statusMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.statusMessage.Location = new System.Drawing.Point(3, 789);
            this.statusMessage.Name = "statusMessage";
            this.statusMessage.Size = new System.Drawing.Size(1829, 32);
            this.statusMessage.TabIndex = 1;
            // 
            // departmentsCard
            // 
            this.departmentsCard.BackColor = System.Drawing.Color.White;
            this.departmentsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.departmentsCard.Controls.Add(this.departmentList);
            this.departmentsCard.Controls.Add(this.departmentsHeader);
            this.departmentsCard.CornerRadius = 9;
            this.departmentsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.departmentsCard.Location = new System.Drawing.Point(0, 0);
            this.departmentsCard.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.departmentsCard.Name = "departmentsCard";
            this.departmentsCard.Padding = new System.Windows.Forms.Padding(16, 14, 16, 8);
            this.departmentsCard.Size = new System.Drawing.Size(675, 783);
            this.departmentsCard.TabIndex = 0;
            // 
            // departmentList
            // 
            this.departmentList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.departmentList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.departmentList.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.departmentList.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.departmentList.IntegralHeight = false;
            this.departmentList.ItemHeight = 66;
            this.departmentList.Location = new System.Drawing.Point(16, 88);
            this.departmentList.Name = "departmentList";
            this.departmentList.Size = new System.Drawing.Size(643, 687);
            this.departmentList.TabIndex = 0;
            // 
            // departmentsHeader
            // 
            this.departmentsHeader.BackColor = System.Drawing.Color.White;
            this.departmentsHeader.Controls.Add(this.deptHeading);
            this.departmentsHeader.Controls.Add(this.departmentSub);
            this.departmentsHeader.Controls.Add(this.editDepartment);
            this.departmentsHeader.Controls.Add(this.addDepartment);
            this.departmentsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.departmentsHeader.Location = new System.Drawing.Point(16, 14);
            this.departmentsHeader.Name = "departmentsHeader";
            this.departmentsHeader.Size = new System.Drawing.Size(643, 74);
            this.departmentsHeader.TabIndex = 1;
            // 
            // deptHeading
            // 
            this.deptHeading.AutoSize = true;
            this.deptHeading.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.deptHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.deptHeading.Location = new System.Drawing.Point(0, 0);
            this.deptHeading.Name = "deptHeading";
            this.deptHeading.Size = new System.Drawing.Size(150, 30);
            this.deptHeading.TabIndex = 0;
            this.deptHeading.Text = "Departments";
            // 
            // departmentSub
            // 
            this.departmentSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.departmentSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.departmentSub.Location = new System.Drawing.Point(0, 29);
            this.departmentSub.Name = "departmentSub";
            this.departmentSub.Size = new System.Drawing.Size(210, 36);
            this.departmentSub.TabIndex = 1;
            this.departmentSub.Text = "Select a department to manage its programs.";
            // 
            // editDepartment
            // 
            this.editDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.editDepartment.BackColor = System.Drawing.Color.White;
            this.editDepartment.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.editDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editDepartment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.editDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.editDepartment.Location = new System.Drawing.Point(617, 5);
            this.editDepartment.Name = "editDepartment";
            this.editDepartment.Size = new System.Drawing.Size(66, 38);
            this.editDepartment.TabIndex = 2;
            this.editDepartment.Text = "Edit";
            this.editDepartment.UseVisualStyleBackColor = false;
            // 
            // addDepartment
            // 
            this.addDepartment.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.addDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.addDepartment.FlatAppearance.BorderSize = 0;
            this.addDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addDepartment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.addDepartment.ForeColor = System.Drawing.Color.White;
            this.addDepartment.Location = new System.Drawing.Point(690, 5);
            this.addDepartment.Name = "addDepartment";
            this.addDepartment.Size = new System.Drawing.Size(100, 38);
            this.addDepartment.TabIndex = 3;
            this.addDepartment.Text = "+  Add Dept";
            this.addDepartment.UseVisualStyleBackColor = false;
            // 
            // programsCard
            // 
            this.programsCard.BackColor = System.Drawing.Color.White;
            this.programsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.programsCard.Controls.Add(this.programGrid);
            this.programsCard.Controls.Add(this.programsHeader);
            this.programsCard.CornerRadius = 9;
            this.programsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.programsCard.Location = new System.Drawing.Point(695, 0);
            this.programsCard.Margin = new System.Windows.Forms.Padding(0);
            this.programsCard.Name = "programsCard";
            this.programsCard.Padding = new System.Windows.Forms.Padding(16, 14, 16, 8);
            this.programsCard.Size = new System.Drawing.Size(1134, 783);
            this.programsCard.TabIndex = 1;
            // 
            // programGrid
            // 
            this.programGrid.AllowUserToAddRows = false;
            this.programGrid.AllowUserToDeleteRows = false;
            this.programGrid.AllowUserToResizeRows = false;
            this.programGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.programGrid.BackgroundColor = System.Drawing.Color.White;
            this.programGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.programGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.programGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.programGrid.ColumnHeadersHeight = 40;
            this.programGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.programGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.Code, this.Title, this.Sections, this.Status, this.colActions });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.programGrid.DefaultCellStyle = dataGridViewCellStyle2;
            this.programGrid.EnableHeadersVisualStyles = false;
            this.programGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.programGrid.Location = new System.Drawing.Point(0, 0);
            this.programGrid.Name = "programGrid";
            this.programGrid.ReadOnly = true;
            this.programGrid.RowHeadersVisible = false;
            this.programGrid.RowHeadersWidth = 51;
            this.programGrid.RowTemplate.Height = 52;
            this.programGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.programGrid.Size = new System.Drawing.Size(240, 150);
            this.programGrid.TabIndex = 0;
            // 
            // Code
            // 
            this.Code.FillWeight = 75F;
            this.Code.HeaderText = "Code";
            this.Code.MinimumWidth = 6;
            this.Code.Name = "Code";
            this.Code.ReadOnly = true;
            // 
            // Title
            // 
            this.Title.FillWeight = 190F;
            this.Title.HeaderText = "Program Name";
            this.Title.MinimumWidth = 6;
            this.Title.Name = "Title";
            this.Title.ReadOnly = true;
            // 
            // Sections
            // 
            this.Sections.FillWeight = 85F;
            this.Sections.HeaderText = "Sections";
            this.Sections.MinimumWidth = 6;
            this.Sections.Name = "Sections";
            this.Sections.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.FillWeight = 80F;
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // colActions
            // 
            this.colActions.FillWeight = 70F;
            this.colActions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colActions.HeaderText = "Actions";
            this.colActions.MinimumWidth = 6;
            this.colActions.Name = "colActions";
            this.colActions.ReadOnly = true;
            // 
            // programsHeader
            // 
            this.programsHeader.BackColor = System.Drawing.Color.White;
            this.programsHeader.Controls.Add(this.rightTitle);
            this.programsHeader.Controls.Add(this.programsSub);
            this.programsHeader.Controls.Add(this.manageCatalog);
            this.programsHeader.Controls.Add(this.refresh);
            this.programsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.programsHeader.Location = new System.Drawing.Point(16, 14);
            this.programsHeader.Name = "programsHeader";
            this.programsHeader.Size = new System.Drawing.Size(1102, 74);
            this.programsHeader.TabIndex = 1;
            // 
            // rightTitle
            // 
            this.rightTitle.AutoEllipsis = true;
            this.rightTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.rightTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.rightTitle.Location = new System.Drawing.Point(0, 0);
            this.rightTitle.Name = "rightTitle";
            this.rightTitle.Size = new System.Drawing.Size(320, 24);
            this.rightTitle.TabIndex = 0;
            this.rightTitle.Text = "Academic Programs";
            // 
            // programsSub
            // 
            this.programsSub.AutoEllipsis = true;
            this.programsSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.programsSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.programsSub.Location = new System.Drawing.Point(0, 29);
            this.programsSub.Name = "programsSub";
            this.programsSub.Size = new System.Drawing.Size(360, 28);
            this.programsSub.TabIndex = 1;
            this.programsSub.Text = "Degree programs linked to this department.";
            // 
            // manageCatalog
            // 
            this.manageCatalog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.manageCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.manageCatalog.FlatAppearance.BorderSize = 0;
            this.manageCatalog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageCatalog.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.manageCatalog.ForeColor = System.Drawing.Color.White;
            this.manageCatalog.Location = new System.Drawing.Point(1294, 4);
            this.manageCatalog.Name = "manageCatalog";
            this.manageCatalog.Size = new System.Drawing.Size(180, 36);
            this.manageCatalog.TabIndex = 2;
            this.manageCatalog.Text = "+  Manage Course Catalog";
            this.manageCatalog.UseVisualStyleBackColor = false;
            // 
            // refresh
            // 
            this.refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.refresh.BackColor = System.Drawing.Color.White;
            this.refresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refresh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.refresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            this.refresh.Location = new System.Drawing.Point(1482, 4);
            this.refresh.Name = "refresh";
            this.refresh.Size = new System.Drawing.Size(78, 36);
            this.refresh.TabIndex = 3;
            this.refresh.Text = "Refresh";
            this.refresh.UseVisualStyleBackColor = false;
            // 
            // DepartmentsProgramsControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.bodyLayout);
            this.Name = "DepartmentsProgramsControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.bodyLayout.ResumeLayout(false);
            this.cardsLayout.ResumeLayout(false);
            this.departmentsCard.ResumeLayout(false);
            this.departmentsHeader.ResumeLayout(false);
            this.departmentsHeader.PerformLayout();
            this.programsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.programGrid)).EndInit();
            this.programsHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn Code;
        private DataGridViewTextBoxColumn Title;
        private DataGridViewTextBoxColumn Sections;
        private DataGridViewTextBoxColumn Status;
#region Presentation and responsive layout
        private void DrawDepartmentItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= departmentList.Items.Count)
                return;
            DepartmentListItem item = departmentList.Items[e.Index] as DepartmentListItem;
            if (item == null)
                return;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var background = new SolidBrush(selected ? Color.FromArgb(238, 246, 244) : Color.White))
                e.Graphics.FillRectangle(background, e.Bounds);
            using (var codeFont = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var nameFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (var detailFont = new Font("Segoe UI", 8F))
            using (var linePen = new Pen(AdminPageStyle.Line))
            using (var buttonPen = new Pen(AdminPageStyle.Line))
            using (var buttonBrush = new SolidBrush(Color.White))
            {
                int actionLeft = e.Bounds.Right - 48;
                TextRenderer.DrawText(e.Graphics, item.Department.Code, codeFont, new Rectangle(e.Bounds.X + 12, e.Bounds.Y + 9, 42, 18), AdminPageStyle.Teal, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, item.Department.Name, nameFont, new Rectangle(e.Bounds.X + 58, e.Bounds.Y + 7, Math.Max(55, actionLeft - e.Bounds.X - 66), 20), AdminPageStyle.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(e.Graphics, item.FacultyCount + " Faculty · " + item.SubjectCount + " Subjects", detailFont, new Rectangle(e.Bounds.X + 12, e.Bounds.Y + 33, Math.Max(80, actionLeft - e.Bounds.X - 18), 18), AdminPageStyle.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                Rectangle editButton = new Rectangle(actionLeft, e.Bounds.Y + (e.Bounds.Height - 32) / 2, 32, 32);
                using (var path = RoundedPath(editButton, 7))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(buttonBrush, path);
                    e.Graphics.DrawPath(buttonPen, path);
                }

                using (var editFont = new Font("Segoe MDL2 Assets", 11F))
                    TextRenderer.DrawText(e.Graphics, "\uE70F", editFont, editButton, AdminPageStyle.Teal, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Graphics.DrawLine(linePen, e.Bounds.Left + 10, e.Bounds.Bottom - 1, e.Bounds.Right - 10, e.Bounds.Bottom - 1);
            }

            e.DrawFocusRectangle();
        }

        private void ProgramGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string column = programGrid.Columns[e.ColumnIndex].Name;
            if (column != "colActions" && column != "Status")
                return;
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(text))
                return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Rectangle shape;
            Color fill;
            Color ink;
            if (column == "Status")
            {
                shape = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - Math.Min(72, e.CellBounds.Width - 10)) / 2, e.CellBounds.Y + (e.CellBounds.Height - 23) / 2, Math.Min(72, e.CellBounds.Width - 10), 23);
                fill = string.Equals(text, "Active", StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(220, 252, 231) : Color.FromArgb(229, 231, 235);
                ink = string.Equals(text, "Active", StringComparison.OrdinalIgnoreCase) ? Color.FromArgb(22, 101, 52) : AdminPageStyle.Muted;
            }
            else
            {
                shape = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 30) / 2, Math.Max(40, e.CellBounds.Width - 16), 30);
                fill = Color.White;
                ink = AdminPageStyle.Ink;
            }

            using (var path = RoundedPath(shape, column == "Status" ? 12 : 7))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(column == "Status" ? fill : AdminPageStyle.Line))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                if (column != "Status")
                    e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(e.Graphics, text, new Font("Segoe UI", 8F, FontStyle.Bold), shape, ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private void LayoutDepartmentPage()
        {
            if (cardsLayout == null || departmentsCard == null || programsCard == null)
                return;
            int availableWidth = bodyLayout.ClientSize.Width;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime && availableWidth <= 0)
                availableWidth = ClientSize.Width - Padding.Horizontal;
            int width = Math.Max(620, availableWidth);
            bool stacked = width < 850;
            int availableHeight = Math.Max(320, bodyLayout.ClientSize.Height - 38);
            int departmentHeight = Math.Min(availableHeight, Math.Max(150, 22 + 74 + departmentData.Count * 68));
            int programCount = programData.Count;
            int programHeight = Math.Min(availableHeight, Math.Max(210, 22 + 74 + 40 + programCount * 62));
            cardsLayout.SuspendLayout();
            cardsLayout.Dock = DockStyle.Top;
            cardsLayout.Width = width;
            cardsLayout.ColumnCount = stacked ? 1 : 2;
            cardsLayout.RowCount = stacked ? 2 : 1;
            cardsLayout.ColumnStyles.Clear();
            cardsLayout.RowStyles.Clear();
            if (stacked)
            {
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, departmentHeight));
                cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, programHeight));
                cardsLayout.SetCellPosition(departmentsCard, new TableLayoutPanelCellPosition(0, 0));
                cardsLayout.SetCellPosition(programsCard, new TableLayoutPanelCellPosition(0, 1));
                cardsLayout.Height = departmentHeight + programHeight + 16;
                departmentsCard.Margin = new Padding(0, 0, 0, 16);
            }
            else
            {
                int leftColumnWidth = (int)Math.Round((width - 16) * 0.40);
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, leftColumnWidth));
                cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                cardsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, Math.Max(departmentHeight, programHeight)));
                cardsLayout.SetCellPosition(departmentsCard, new TableLayoutPanelCellPosition(0, 0));
                cardsLayout.SetCellPosition(programsCard, new TableLayoutPanelCellPosition(1, 0));
                cardsLayout.Height = Math.Max(departmentHeight, programHeight);
                departmentsCard.Margin = new Padding(0, 0, 16, 0);
            }

            departmentsCard.Dock = DockStyle.Top;
            programsCard.Dock = DockStyle.Top;
            departmentsCard.Height = departmentHeight;
            programsCard.Height = programHeight;
            departmentsCard.Padding = new Padding(16, 14, 16, 8);
            programsCard.Padding = new Padding(16, 14, 16, 8);
            departmentList.ItemHeight = 68;
            cardsLayout.ResumeLayout(true);
            LayoutHeaders();
        }

        private void LayoutHeaders()
        {
            if (departmentsHeader == null || programsHeader == null)
                return;
            int leftWidth = departmentsHeader.ClientSize.Width;
            editDepartment.Visible = false;
            addDepartment.Text = "+   Add Dept";
            addDepartment.SetBounds(Math.Max(0, leftWidth - 100), 8, 84, 38);
            deptHeading.SetBounds(0, 0, Math.Max(120, leftWidth - 110), 26);
            departmentSub.SetBounds(0, 29, Math.Max(140, leftWidth - 110), 38);
            int rightWidth = programsHeader.ClientSize.Width;
            rightTitle.SetBounds(0, 0, Math.Max(150, rightWidth - 145), 26);
            programsSub.SetBounds(0, 29, Math.Max(160, rightWidth - 145), 38);
            manageCatalog.Text = "+   Add Program";
            manageCatalog.SetBounds(Math.Max(0, rightWidth - 136), 6, 128, 36);
            refresh.Visible = false;
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

#endregion
        private void InitializeDepartmentAppearance()
        {
            statusMessage.Visible = false;
            programGrid.Dock = DockStyle.Fill;
        }

        private void ConfigureProgramGridAppearance()
        {
            programGrid.RowTemplate.Height = 62;
            programGrid.ColumnHeadersHeight = 40;
            programGrid.DefaultCellStyle.Padding = new Padding(6, 5, 6, 5);
            programGrid.Columns[0].FillWeight = 70;
            programGrid.Columns[1].FillWeight = 190;
            programGrid.Columns[2].FillWeight = 80;
            programGrid.Columns[3].FillWeight = 80;
            programGrid.Columns[4].FillWeight = 65;
            programGrid.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            programGrid.Columns[4].DefaultCellStyle.SelectionBackColor = Color.White;
        }

        private partial class MajorManagementDialog
        {
            private readonly DataGridView grid = new DataGridView();
            private DataGridView departmentSubjectsGrid;
            private Label subjectsHeading;
            private TabControl detailsTabs;
            private void InitializeMajorListAppearance(AcademicProgram program)
            {
                Text = "Majors / Specializations — " + program.Code;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(800, 500);
                MinimumSize = new Size(660, 430);
                MinimizeBox = false;
                MaximizeBox = false;
                FormBorderStyle = FormBorderStyle.Sizable;
                Font = new Font("Segoe UI", 9F);
                detailsTabs = new TabControl { Name = "detailsTabs", Dock = DockStyle.Fill };
                var subjectsTab = new TabPage("Department Subjects") { BackColor = Color.White, Padding = new Padding(10) };
                var majorsTab = new TabPage("Majors / Specializations") { BackColor = Color.White };
                InitializeDepartmentSubjectsAppearance(subjectsTab);
                var explanation = new Label
                {
                    Text = "Majors are optional. Archive a major instead of deleting it when it may be referenced by student records.",
                    Dock = DockStyle.Top,
                    Height = 42,
                    Padding = new Padding(14, 12, 14, 0),
                    AutoEllipsis = true
                };
                var add = new Button
                {
                    Text = "+ Add Major",
                    Dock = DockStyle.Top,
                    Height = 38
                };
                add.Click += (s, e) => EditMajor(null);
                grid.Dock = DockStyle.Fill;
                grid.ReadOnly = true;
                grid.AllowUserToAddRows = false;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.Columns.Add("Code", "Code");
                grid.Columns.Add("Name", "Major / Specialization");
                grid.Columns.Add("Status", "Status");
                grid.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0)
                        EditMajor(grid.Rows[e.RowIndex].Tag as AcademicMajor);
                };
                majorsTab.Controls.Add(grid);
                majorsTab.Controls.Add(add);
                majorsTab.Controls.Add(explanation);
                detailsTabs.TabPages.Add(subjectsTab);
                detailsTabs.TabPages.Add(majorsTab);
                detailsTabs.SelectedIndex = 0;
                Controls.Add(detailsTabs);
            }

            private void InitializeDepartmentSubjectsAppearance(TabPage subjectsTab)
            {
                subjectsHeading = new Label
                {
                    Name = "subjectsHeading", Text = "Department Subjects (0)",
                    Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoEllipsis = true
                };
                departmentSubjectsGrid = new DataGridView
                {
                    Name = "departmentSubjectsGrid", Dock = DockStyle.Fill,
                    ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false, RowHeadersVisible = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                    BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                    CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                    ColumnHeadersHeight = 36, EnableHeadersVisualStyles = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };
                departmentSubjectsGrid.DefaultCellStyle.Padding = new Padding(6, 8, 6, 8);
                departmentSubjectsGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                departmentSubjectsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 232);
                departmentSubjectsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(28, 36, 35);
                departmentSubjectsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 243);
                departmentSubjectsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                departmentSubjectsGrid.GridColor = Color.FromArgb(190, 204, 201);
                departmentSubjectsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectCode", HeaderText = "Code", FillWeight = 90 });
                departmentSubjectsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectTitle", HeaderText = "Subject Title", FillWeight = 220 });
                departmentSubjectsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectUnits", HeaderText = "Units", FillWeight = 60 });
                departmentSubjectsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectYear", HeaderText = "Year Level", FillWeight = 90 });
                departmentSubjectsGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectStatus", HeaderText = "Status", FillWeight = 75 });
                subjectsTab.Controls.Add(departmentSubjectsGrid);
                subjectsTab.Controls.Add(subjectsHeading);
            }

            private Form CreateMajorEditor(AcademicMajor existing, out TextBox code, out TextBox name, out ComboBox parent, out CheckBox active)
            {
                var dialog = new Form
                {
                    Text = existing == null ? "Add Major / Specialization" : "Edit Major / Specialization",
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    ClientSize = new Size(360, 220),
                    MinimizeBox = false,
                    MaximizeBox = false
                };
                code = new TextBox
                {
                    Bounds = new Rectangle(145, 24, 195, 28),
                    MaxLength = 20,
                    Text = existing == null ? "" : existing.Code
                };
                parent = new ComboBox
                {
                    Bounds = new Rectangle(145, 70, 195, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                name = new TextBox
                {
                    Bounds = new Rectangle(145, 116, 195, 28),
                    MaxLength = 120,
                    Text = existing == null ? "" : existing.Name
                };
                active = new CheckBox
                {
                    Text = "Active",
                    Bounds = new Rectangle(145, 150, 100, 24),
                    Checked = existing == null || existing.IsActive
                };
                dialog.Controls.Add(new Label { Text = "Major code", Location = new Point(18, 30), AutoSize = true });
                dialog.Controls.Add(code);
                dialog.Controls.Add(new Label { Text = "Parent program", Location = new Point(18, 76), AutoSize = true });
                dialog.Controls.Add(parent);
                dialog.Controls.Add(new Label { Text = "Major name", Location = new Point(18, 122), AutoSize = true });
                dialog.Controls.Add(name);
                dialog.Controls.Add(active);
                var save = new Button
                {
                    Text = "Save",
                    Bounds = new Rectangle(172, 182, 80, 32)
                };
                var cancel = new Button
                {
                    Text = "Cancel",
                    Bounds = new Rectangle(260, 182, 80, 32),
                    DialogResult = DialogResult.Cancel
                };
                dialog.Controls.Add(save);
                dialog.Controls.Add(cancel);
                dialog.AcceptButton = save;
                dialog.CancelButton = cancel;
                return dialog;
            }
        }

        private Form CreateDepartmentEditor(Department existing, out TextBox code, out TextBox name)
        {
            var dialog = new Form();
            dialog.Text = existing == null ? "Add Department" : "Edit Department";
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.MinimizeBox = false;
            dialog.MaximizeBox = false;
            dialog.ClientSize = new Size(360, 220);
            var codeLabel = AdminPageStyle.Label("Department Code", 9, true);
            codeLabel.Location = new Point(20, 18);
            code = new TextBox
            {
                Bounds = new Rectangle(20, 42, 320, 30),
                MaxLength = 20,
                Font = new Font("Segoe UI", 9F)
            };
            var nameLabel = AdminPageStyle.Label("Department Name", 9, true);
            nameLabel.Location = new Point(20, 82);
            name = new TextBox
            {
                Bounds = new Rectangle(20, 106, 320, 30),
                MaxLength = 120,
                Font = new Font("Segoe UI", 9F)
            };
            if (existing != null)
            {
                code.Text = existing.Code;
                name.Text = existing.Name;
            }

            var save = AdminPageStyle.Button("Save Department", true);
            save.SetBounds(180, 160, 160, 36);
            var cancel = AdminPageStyle.Button("Cancel");
            cancel.SetBounds(82, 160, 88, 36);
            cancel.DialogResult = DialogResult.Cancel;
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            dialog.Controls.Add(codeLabel);
            dialog.Controls.Add(code);
            dialog.Controls.Add(nameLabel);
            dialog.Controls.Add(name);
            dialog.Controls.Add(save);
            dialog.Controls.Add(cancel);
            return dialog;
        }

        private Form CreateProgramEditor(AcademicProgram existing, out TextBox code, out TextBox name, out CheckBox active, out Button majors)
        {
            var dialog = new Form
            {
                Text = existing == null ? "Add Program" : "Edit Program",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(360, 250),
                MaximizeBox = false,
                MinimizeBox = false
            };
            code = new TextBox
            {
                Bounds = new Rectangle(20, 42, 320, 28),
                MaxLength = 20,
                Text = existing == null ? "" : existing.Code
            };
            name = new TextBox
            {
                Bounds = new Rectangle(20, 106, 320, 28),
                MaxLength = 120,
                Text = existing == null ? "" : existing.Name
            };
            active = new CheckBox
            {
                Text = "Active",
                Bounds = new Rectangle(20, 148, 100, 26),
                Checked = existing == null || existing.IsActive
            };
            dialog.Controls.Add(new Label { Text = "Program code", Location = new Point(20, 20), AutoSize = true });
            dialog.Controls.Add(code);
            dialog.Controls.Add(new Label { Text = "Program name", Location = new Point(20, 84), AutoSize = true });
            dialog.Controls.Add(name);
            dialog.Controls.Add(active);
            var save = new Button
            {
                Text = "Save",
                Bounds = new Rectangle(172, 196, 80, 32)
            };
            var cancel = new Button
            {
                Text = "Cancel",
                Bounds = new Rectangle(260, 196, 80, 32),
                DialogResult = DialogResult.Cancel
            };
            dialog.Controls.Add(save);
            dialog.Controls.Add(cancel);
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            majors = existing == null ? null : new Button
            {
                Text = "Subjects / Majors",
                Bounds = new Rectangle(20, 196, 145, 32)
            };
            if (majors != null)
                dialog.Controls.Add(majors);
            return dialog;
        }
    }
}
