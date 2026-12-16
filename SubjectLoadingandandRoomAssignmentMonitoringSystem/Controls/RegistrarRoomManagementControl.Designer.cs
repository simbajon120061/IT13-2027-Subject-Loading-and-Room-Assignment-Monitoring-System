using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarRoomManagementControl
    {
        private TableLayoutPanel pageLayout;
        private RoundedPanel toolbarCard;
        private TableLayoutPanel toolbarLayout;
        private TextBox search;
        private ComboBox filter;
        private Button btnAddRoom;
        private RoundedPanel matrixCard;
        private TableLayoutPanel matrixLayout;
        private Panel matrixHeader;
        private Label matrixTitle;
        private Label legend;
        private DataGridView grid;
        private DataGridViewTextBoxColumn roomColumn;
        private DataGridViewTextBoxColumn capacityColumn;
        private DataGridViewTextBoxColumn slotOneColumn;
        private DataGridViewTextBoxColumn slotTwoColumn;
        private DataGridViewTextBoxColumn slotThreeColumn;
        private DataGridViewTextBoxColumn slotFourColumn;
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.matrixCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.toolbarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.search = new System.Windows.Forms.TextBox();
            this.filter = new System.Windows.Forms.ComboBox();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.matrixLayout = new System.Windows.Forms.TableLayoutPanel();
            this.matrixHeader = new System.Windows.Forms.Panel();
            this.matrixTitle = new System.Windows.Forms.Label();
            this.legend = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.roomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.capacityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotOneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotTwoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotThreeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotFourColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pageLayout.SuspendLayout();
            this.toolbarLayout.SuspendLayout();
            this.matrixLayout.SuspendLayout();
            this.matrixHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.pageLayout.Controls.Add(this.matrixCard, 0, 2);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.Padding = new System.Windows.Forms.Padding(24);
            this.pageLayout.RowCount = 3;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.TabIndex = 0;
            // 
            // toolbarCard
            // 
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.toolbarCard.CornerRadius = 9;
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Location = new System.Drawing.Point(24, 24);
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.toolbarCard.Size = new System.Drawing.Size(1787, 68);
            this.toolbarCard.TabIndex = 0;
            this.toolbarCard.Controls.Add(this.toolbarLayout);
            // 
            // matrixCard
            // 
            this.matrixCard.BackColor = System.Drawing.Color.White;
            this.matrixCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.matrixCard.CornerRadius = 9;
            this.matrixCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.matrixCard.Location = new System.Drawing.Point(24, 116);
            this.matrixCard.Margin = new System.Windows.Forms.Padding(0);
            this.matrixCard.Name = "matrixCard";
            this.matrixCard.Size = new System.Drawing.Size(1787, 272);
            this.matrixCard.TabIndex = 1;
            this.matrixCard.Controls.Add(this.matrixLayout);
            // 
            // toolbarLayout
            // 
            this.toolbarLayout.ColumnCount = 4;
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.toolbarLayout.BackColor = System.Drawing.Color.White;
            this.toolbarLayout.Controls.Add(this.search, 0, 0);
            this.toolbarLayout.Controls.Add(this.filter, 1, 0);
            this.toolbarLayout.Controls.Add(this.btnAddRoom, 3, 0);
            this.toolbarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarLayout.Location = new System.Drawing.Point(16, 15);
            this.toolbarLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarLayout.Name = "toolbarLayout";
            this.toolbarLayout.RowCount = 1;
            this.toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.Size = new System.Drawing.Size(1755, 38);
            this.toolbarLayout.TabIndex = 0;
            // 
            // search
            // 
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(119)))), ((int)(((byte)(117)))));
            this.search.Location = new System.Drawing.Point(0, 0);
            this.search.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(228, 27);
            this.search.TabIndex = 0;
            this.search.Text = "Search room code or building...";
            // 
            // filter
            // 
            this.filter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filter.Items.AddRange(new object[] { "All Room Types", "Lecture", "Computer Lab", "Hardware Lab" });
            this.filter.Location = new System.Drawing.Point(240, 0);
            this.filter.Margin = new System.Windows.Forms.Padding(0);
            this.filter.Name = "filter";
            this.filter.Size = new System.Drawing.Size(190, 28);
            this.filter.TabIndex = 1;
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAddRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddRoom.FlatAppearance.BorderSize = 0;
            this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRoom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRoom.ForeColor = System.Drawing.Color.White;
            this.btnAddRoom.Location = new System.Drawing.Point(1635, 0);
            this.btnAddRoom.Margin = new System.Windows.Forms.Padding(0);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(120, 38);
            this.btnAddRoom.TabIndex = 2;
            this.btnAddRoom.Text = "+   Add Room";
            this.btnAddRoom.UseVisualStyleBackColor = false;
            // 
            // matrixLayout
            // 
            this.matrixLayout.ColumnCount = 1;
            this.matrixLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.matrixLayout.BackColor = System.Drawing.Color.White;
            this.matrixLayout.Controls.Add(this.matrixHeader, 0, 0);
            this.matrixLayout.Controls.Add(this.grid, 0, 1);
            this.matrixLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.matrixLayout.Location = new System.Drawing.Point(0, 0);
            this.matrixLayout.Margin = new System.Windows.Forms.Padding(0);
            this.matrixLayout.Name = "matrixLayout";
            this.matrixLayout.RowCount = 2;
            this.matrixLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.matrixLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.matrixLayout.Size = new System.Drawing.Size(1787, 272);
            this.matrixLayout.TabIndex = 0;
            // 
            // matrixHeader
            // 
            this.matrixHeader.BackColor = System.Drawing.Color.White;
            this.matrixHeader.Controls.Add(this.matrixTitle);
            this.matrixHeader.Controls.Add(this.legend);
            this.matrixHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.matrixHeader.Location = new System.Drawing.Point(0, 0);
            this.matrixHeader.Margin = new System.Windows.Forms.Padding(0);
            this.matrixHeader.Name = "matrixHeader";
            this.matrixHeader.Size = new System.Drawing.Size(1787, 52);
            this.matrixHeader.TabIndex = 0;
            // 
            // matrixTitle
            // 
            this.matrixTitle.AutoSize = true;
            this.matrixTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.matrixTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.matrixTitle.Location = new System.Drawing.Point(20, 15);
            this.matrixTitle.Name = "matrixTitle";
            this.matrixTitle.Size = new System.Drawing.Size(339, 23);
            this.matrixTitle.TabIndex = 0;
            this.matrixTitle.Text = "Weekly Room Availability Matrix";
            // 
            // legend
            // 
            this.legend.Dock = System.Windows.Forms.DockStyle.Right;
            this.legend.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.legend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.legend.Location = new System.Drawing.Point(1547, 0);
            this.legend.Name = "legend";
            this.legend.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.legend.Size = new System.Drawing.Size(240, 52);
            this.legend.TabIndex = 1;
            this.legend.Text = "Green = Open  ·  Gray = Occupied";
            this.legend.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.AutoGenerateColumns = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.ColumnHeadersHeight = 40;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.roomColumn, this.capacityColumn, this.slotOneColumn, this.slotTwoColumn, this.slotThreeColumn, this.slotFourColumn });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(218)))));
            this.grid.Location = new System.Drawing.Point(0, 52);
            this.grid.Margin = new System.Windows.Forms.Padding(0);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 58;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1787, 220);
            this.grid.TabIndex = 1;
            // 
            // roomColumn
            // 
            this.roomColumn.DataPropertyName = "RoomName";
            this.roomColumn.FillWeight = 175F;
            this.roomColumn.HeaderText = "Room & Type";
            this.roomColumn.MinimumWidth = 140;
            this.roomColumn.Name = "roomColumn";
            this.roomColumn.ReadOnly = true;
            // 
            // capacityColumn
            // 
            this.capacityColumn.DataPropertyName = "CapacityText";
            this.capacityColumn.FillWeight = 90F;
            this.capacityColumn.HeaderText = "Capacity";
            this.capacityColumn.MinimumWidth = 82;
            this.capacityColumn.Name = "capacityColumn";
            this.capacityColumn.ReadOnly = true;
            // 
            // slotOneColumn
            // 
            this.slotOneColumn.DataPropertyName = "SlotOne";
            this.slotOneColumn.FillWeight = 110F;
            this.slotOneColumn.HeaderText = "08:00–09:30";
            this.slotOneColumn.MinimumWidth = 94;
            this.slotOneColumn.Name = "slotOneColumn";
            this.slotOneColumn.ReadOnly = true;
            // 
            // slotTwoColumn
            // 
            this.slotTwoColumn.DataPropertyName = "SlotTwo";
            this.slotTwoColumn.FillWeight = 110F;
            this.slotTwoColumn.HeaderText = "10:00–11:30";
            this.slotTwoColumn.MinimumWidth = 94;
            this.slotTwoColumn.Name = "slotTwoColumn";
            this.slotTwoColumn.ReadOnly = true;
            // 
            // slotThreeColumn
            // 
            this.slotThreeColumn.DataPropertyName = "SlotThree";
            this.slotThreeColumn.FillWeight = 110F;
            this.slotThreeColumn.HeaderText = "01:00–02:30";
            this.slotThreeColumn.MinimumWidth = 94;
            this.slotThreeColumn.Name = "slotThreeColumn";
            this.slotThreeColumn.ReadOnly = true;
            // 
            // slotFourColumn
            // 
            this.slotFourColumn.DataPropertyName = "SlotFour";
            this.slotFourColumn.FillWeight = 110F;
            this.slotFourColumn.HeaderText = "03:00–04:30";
            this.slotFourColumn.MinimumWidth = 94;
            this.slotFourColumn.Name = "slotFourColumn";
            this.slotFourColumn.ReadOnly = true;
            // 
            // RegistrarRoomManagementControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarRoomManagementControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.ResumeLayout(false);
            this.toolbarLayout.ResumeLayout(false);
            this.toolbarLayout.PerformLayout();
            this.matrixLayout.ResumeLayout(false);
            this.matrixHeader.ResumeLayout(false);
            this.matrixHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

#region Presentation and responsive layout
        private void ConfigureScheduleViewFilter()
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "slotFiveColumn", DataPropertyName = "SlotFive", HeaderText = "16:30–18:00", FillWeight = 105, MinimumWidth = 100 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "slotSixColumn", DataPropertyName = "SlotSix", HeaderText = "18:00–19:30", FillWeight = 105, MinimumWidth = 100 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "slotSevenColumn", DataPropertyName = "SlotSeven", HeaderText = "19:30–21:30", FillWeight = 115, MinimumWidth = 110 });
            scheduleViewFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            scheduleViewFilter.Name = "scheduleViewFilter";
            scheduleViewFilter.TabIndex = 2;
            scheduleViewFilter.Font = new Font("Segoe UI", 9F);
            scheduleViewFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            scheduleViewFilter.Margin = new Padding(0, 0, 12, 0);
            scheduleViewFilter.Items.AddRange(new object[] { "Weekly overview", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" });
            scheduleViewFilter.SelectedIndex = 0;
            scheduleViewFilter.SelectedIndexChanged += (sender, e) => ApplyFilters();
            toolbarLayout.ColumnCount = 5;
            toolbarLayout.ColumnStyles.Clear();
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 202F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 162F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            search.Dock = DockStyle.None;
            search.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            filter.Dock = DockStyle.None;
            filter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            filter.Margin = new Padding(0, 0, 12, 0);
            btnAddRoom.TabIndex = 3;
            toolbarLayout.SetCellPosition(btnAddRoom, new TableLayoutPanelCellPosition(4, 0));
            toolbarLayout.Controls.Add(scheduleViewFilter, 2, 0);
        }

        private void PaintMatrixCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= grid.Rows.Count)
                return;
            var row = grid.Rows[e.RowIndex].DataBoundItem as RoomMatrixRow;
            if (row == null)
                return;
            if (e.ColumnIndex == 0)
            {
                e.PaintBackground(e.CellBounds, true);
                Color codeColor = Color.FromArgb(0, 75, 69);
                using (var codeFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
                using (var subtitleFont = new Font("Segoe UI", 7.5F, FontStyle.Regular))
                using (var subtitleBrush = new SolidBrush(Color.FromArgb(77, 91, 89)))
                using (var codeBrush = new SolidBrush(codeColor))
                {
                    float x = e.CellBounds.Left + 12;
                    float y = e.CellBounds.Top + 9;
                    e.Graphics.DrawString(row.RoomName, codeFont, codeBrush, x, y);
                    e.Graphics.DrawString(row.RoomSubtitle, subtitleFont, subtitleBrush, x, y + 19);
                }

                PaintRowDivider(e);
                e.Handled = true;
                return;
            }

            if (e.ColumnIndex >= 2)
            {
                e.PaintBackground(e.CellBounds, true);
                string text = Convert.ToString(e.FormattedValue);
                bool available = string.IsNullOrEmpty(text);
                if (available)
                    text = "Available";
                Color fill = available ? Color.FromArgb(218, 250, 231) : Color.FromArgb(235, 238, 237);
                Color fore = available ? Color.FromArgb(21, 91, 55) : Color.FromArgb(68, 78, 76);
                using (var font = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                using (var brush = new SolidBrush(fill))
                using (var textBrush = new SolidBrush(fore))
                {
                    SizeF measured = e.Graphics.MeasureString(text, font);
                    int width = Math.Min(e.CellBounds.Width - 18, Math.Max(58, (int)Math.Ceiling(measured.Width) + 18));
                    int height = 22;
                    var badge = new Rectangle(e.CellBounds.Left + (e.CellBounds.Width - width) / 2, e.CellBounds.Top + (e.CellBounds.Height - height) / 2, width, height);
                    DrawBadge(e.Graphics, badge, fill);
                    StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center,
                        Trimming = StringTrimming.EllipsisCharacter
                    };
                    e.Graphics.DrawString(text, font, textBrush, badge, format);
                    format.Dispose();
                }

                PaintRowDivider(e);
                e.Handled = true;
            }
        }

        private static void PaintRowDivider(DataGridViewCellPaintingEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(210, 220, 218)))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        private static void DrawBadge(Graphics graphics, Rectangle bounds, Color color)
        {
            int radius = bounds.Height / 2;
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                path.AddArc(bounds.Left, bounds.Top, radius * 2, bounds.Height, 90, 180);
                path.AddArc(bounds.Right - radius * 2, bounds.Top, radius * 2, bounds.Height, 270, 180);
                path.CloseFigure();
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillPath(brush, path);
                graphics.SmoothingMode = SmoothingMode.Default;
            }
        }

        private partial class AddRoomDialog
        {
            private readonly TextBox roomNameInput = new TextBox();
            private readonly TextBox buildingInput = new TextBox();
            private readonly ComboBox roomTypeInput = new ComboBox();
            private readonly NumericUpDown capacityInput = new NumericUpDown();
            private readonly CheckBox activeInput = new CheckBox
            {
                Text = "Active and available for scheduling"
            };
            private void InitializeRoomEditorAppearance(RoomRecord existing)
            {
                Text = existing == null ? "Add Room" : "Edit Room";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowInTaskbar = false;
                ClientSize = new Size(470, existing == null ? 400 : 440);
                BackColor = Color.White;
                Font = new Font("Segoe UI", 9F);
                var heading = new Label
                {
                    Text = existing == null ? "Add Classroom or Laboratory" : "Edit Classroom or Laboratory",
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 40, 39),
                    Location = new Point(22, 20),
                    AutoSize = true
                };
                var codeLabel = MakeLabel("Room Code", 24, 68);
                roomNameInput.SetBounds(22, 89, 426, 34);
                roomNameInput.Font = Font;
                roomNameInput.BorderStyle = BorderStyle.FixedSingle;
                var buildingLabel = MakeLabel("Building", 24, 136);
                buildingInput.SetBounds(22, 157, 426, 34);
                buildingInput.MaxLength = 100;
                var typeLabel = MakeLabel("Room Type", 24, 204);
                roomTypeInput.SetBounds(22, 225, 426, 34);
                roomTypeInput.DropDownStyle = ComboBoxStyle.DropDownList;
                roomTypeInput.Font = Font;
                roomTypeInput.Items.AddRange(new object[] { "Lecture", "Computer Lab", "Hardware Lab", "Science Lab", "Seminar", "General" });
                roomTypeInput.SelectedIndex = 0;
                var capacityLabel = MakeLabel("Capacity", 24, 272);
                capacityInput.SetBounds(22, 293, 180, 30);
                capacityInput.Minimum = 1;
                capacityInput.Maximum = 300;
                capacityInput.Value = 40;
                activeInput.SetBounds(22, 330, 400, 26);
                activeInput.Checked = existing == null || existing.IsActive;
                activeInput.Visible = existing != null;
                if (existing != null)
                {
                    roomNameInput.Text = existing.Name;
                    buildingInput.Text = existing.Building;
                    roomTypeInput.SelectedItem = roomTypeInput.Items.Cast<object>().FirstOrDefault(item => string.Equals(Convert.ToString(item), existing.RoomType, StringComparison.OrdinalIgnoreCase));
                    if (roomTypeInput.SelectedIndex < 0)
                        roomTypeInput.SelectedIndex = 0;
                    capacityInput.Value = Math.Max(capacityInput.Minimum, Math.Min(capacityInput.Maximum, existing.Capacity));
                }

                var cancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    Location = new Point(236, existing == null ? 345 : 385),
                    Size = new Size(100, 36)
                };
                var save = new Button
                {
                    Text = existing == null ? "Add Room" : "Save Room",
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(0, 69, 65),
                    ForeColor = Color.White,
                    Location = new Point(348, existing == null ? 345 : 385),
                    Size = new Size(100, 36)
                };
                save.FlatAppearance.BorderSize = 0;
                save.Click += SaveRoom_Click;
                AcceptButton = save;
                CancelButton = cancel;
                if (existing != null)
                {
                    var delete = new Button
                    {
                        Text = "Delete",
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = Color.Firebrick,
                        Location = new Point(22, 385),
                        Size = new Size(100, 36)
                    };
                    delete.Click += DeleteRoom_Click;
                    Controls.Add(delete);
                }

                Controls.AddRange(new Control[] { heading, codeLabel, roomNameInput, buildingLabel, buildingInput, typeLabel, roomTypeInput, capacityLabel, capacityInput, activeInput, cancel, save });
            }

#region Presentation and responsive layout
            private static Label MakeLabel(string text, int x, int y)
            {
                return new Label
                {
                    Text = text,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 40, 39),
                    Location = new Point(x, y),
                    AutoSize = true
                };
            }
#endregion
        }

        private readonly ComboBox scheduleViewFilter = new ComboBox();
#endregion
    }
}
