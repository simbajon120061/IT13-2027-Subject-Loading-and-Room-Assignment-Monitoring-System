using System;
using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarRequestsApprovalsControl
    {
        private Panel pageLayout;
        private TableLayoutPanel queueLayout;
        private TableLayoutPanel columnHeader;
        private RoundedPanel queueCard;
        private Panel queueHeader;
        private FlowLayoutPanel requestRows;
        private Label queueTitle;
        private Label queueDescription;
        private Label pendingCount;
        private void InitializeComponent()
        {
            this.pageLayout = new System.Windows.Forms.Panel();
            this.queueCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.queueLayout = new System.Windows.Forms.TableLayoutPanel();
            this.queueHeader = new System.Windows.Forms.Panel();
            this.queueTitle = new System.Windows.Forms.Label();
            this.queueDescription = new System.Windows.Forms.Label();
            this.pendingCount = new System.Windows.Forms.Label();
            this.columnHeader = new System.Windows.Forms.TableLayoutPanel();
            this.requestRows = new System.Windows.Forms.FlowLayoutPanel();
            this.pageLayout.SuspendLayout();
            this.queueCard.SuspendLayout();
            this.queueLayout.SuspendLayout();
            this.queueHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.Controls.Add(this.queueCard);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.Size = new System.Drawing.Size(1629, 711);
            this.pageLayout.TabIndex = 0;
            // 
            // queueCard
            // 
            this.queueCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.queueCard.BackColor = System.Drawing.Color.White;
            this.queueCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.queueCard.Controls.Add(this.queueLayout);
            this.queueCard.CornerRadius = 9;
            this.queueCard.Location = new System.Drawing.Point(0, 0);
            this.queueCard.Margin = new System.Windows.Forms.Padding(0);
            this.queueCard.Name = "queueCard";
            this.queueCard.Size = new System.Drawing.Size(2709, 216);
            this.queueCard.TabIndex = 0;
            // 
            // queueLayout
            // 
            this.queueLayout.ColumnCount = 1;
            this.queueLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.queueLayout.Controls.Add(this.queueHeader, 0, 0);
            this.queueLayout.Controls.Add(this.columnHeader, 0, 1);
            this.queueLayout.Controls.Add(this.requestRows, 0, 2);
            this.queueLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queueLayout.Location = new System.Drawing.Point(0, 0);
            this.queueLayout.Margin = new System.Windows.Forms.Padding(0);
            this.queueLayout.Name = "queueLayout";
            this.queueLayout.Padding = new System.Windows.Forms.Padding(1);
            this.queueLayout.RowCount = 3;
            this.queueLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.queueLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.queueLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.queueLayout.Size = new System.Drawing.Size(2709, 216);
            this.queueLayout.TabIndex = 0;
            // 
            // queueHeader
            // 
            this.queueHeader.BackColor = System.Drawing.Color.White;
            this.queueHeader.Controls.Add(this.queueTitle);
            this.queueHeader.Controls.Add(this.queueDescription);
            this.queueHeader.Controls.Add(this.pendingCount);
            this.queueHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.queueHeader.Location = new System.Drawing.Point(1, 1);
            this.queueHeader.Margin = new System.Windows.Forms.Padding(0);
            this.queueHeader.Name = "queueHeader";
            this.queueHeader.Size = new System.Drawing.Size(2707, 72);
            this.queueHeader.TabIndex = 0;
            // 
            // queueTitle
            // 
            this.queueTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.queueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.queueTitle.Location = new System.Drawing.Point(19, 10);
            this.queueTitle.Name = "queueTitle";
            this.queueTitle.Size = new System.Drawing.Size(440, 27);
            this.queueTitle.TabIndex = 0;
            this.queueTitle.Text = "Overload / Schedule Change Queue";
            this.queueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // queueDescription
            // 
            this.queueDescription.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.queueDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.queueDescription.Location = new System.Drawing.Point(20, 39);
            this.queueDescription.Name = "queueDescription";
            this.queueDescription.Size = new System.Drawing.Size(630, 22);
            this.queueDescription.TabIndex = 1;
            this.queueDescription.Text = "Authorize faculty overload units or approve schedule adjustments.";
            this.queueDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pendingCount
            // 
            this.pendingCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pendingCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(242)))), ((int)(((byte)(199)))));
            this.pendingCount.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.pendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(143)))), ((int)(((byte)(70)))), ((int)(((byte)(12)))));
            this.pendingCount.Location = new System.Drawing.Point(2507, 17);
            this.pendingCount.Name = "pendingCount";
            this.pendingCount.Size = new System.Drawing.Size(86, 23);
            this.pendingCount.TabIndex = 2;
            this.pendingCount.Text = "0 Pending";
            this.pendingCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // columnHeader
            // 
            this.columnHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.columnHeader.ColumnCount = 4;
            this.columnHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21F));
            this.columnHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.columnHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.columnHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.columnHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnHeader.Location = new System.Drawing.Point(1, 73);
            this.columnHeader.Margin = new System.Windows.Forms.Padding(0);
            this.columnHeader.Name = "columnHeader";
            this.columnHeader.RowCount = 1;
            this.columnHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columnHeader.Size = new System.Drawing.Size(2707, 40);
            this.columnHeader.TabIndex = 1;
            // 
            // requestRows
            // 
            this.requestRows.AutoScroll = true;
            this.requestRows.BackColor = System.Drawing.Color.White;
            this.requestRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.requestRows.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.requestRows.Location = new System.Drawing.Point(1, 113);
            this.requestRows.Margin = new System.Windows.Forms.Padding(0);
            this.requestRows.Name = "requestRows";
            this.requestRows.Size = new System.Drawing.Size(2707, 102);
            this.requestRows.TabIndex = 2;
            this.requestRows.WrapContents = false;
            // 
            // RegistrarRequestsApprovalsControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarRequestsApprovalsControl";
            this.Size = new System.Drawing.Size(1629, 711);
            this.pageLayout.ResumeLayout(false);
            this.queueCard.ResumeLayout(false);
            this.queueLayout.ResumeLayout(false);
            this.queueHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private static Label CreateHeaderLabel(string text, ContentAlignment alignment = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(62, 73, 71),
                Padding = new Padding(12, 0, 8, 0),
                TextAlign = alignment
            };
        }

#region Presentation and responsive layout
        private void ResizeContentCards()
        {
            int width = Math.Max(0, pageLayout.ClientSize.Width);
            queueCard.SetBounds(0, 0, width, pageLayout.ClientSize.Height);
        }

        private Control CreateRequestRow(RequestRowData row)
        {
            var wrapper = new Panel
            {
                Height = 50,
                Width = Math.Max(250, requestRows.ClientSize.Width - SystemInformation.VerticalScrollBarWidth),
                Margin = Padding.Empty,
                BackColor = Color.White,
                Tag = row
            };
            wrapper.Paint += (sender, args) =>
            {
                using (var pen = new Pen(Color.FromArgb(208, 219, 216)))
                    args.Graphics.DrawLine(pen, 0, wrapper.Height - 1, wrapper.Width, wrapper.Height - 1);
            };
            var cells = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent
            };
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            cells.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 164F));
            cells.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var facultyLabel = new Label
            {
                Text = row.Faculty,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 40, 39),
                Padding = new Padding(12, 0, 5, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            cells.Controls.Add(facultyLabel, 0, 0);
            Color pillColor = row.IsOverload ? Color.FromArgb(255, 242, 199) : Color.FromArgb(219, 235, 231);
            Color pillText = row.IsOverload ? Color.FromArgb(143, 70, 12) : Color.FromArgb(0, 79, 73);
            var typeLabel = CreatePillLabel(row.RequestType, pillColor, pillText);
            var typeHolder = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(5, 0, 5, 0)
            };
            typeHolder.Controls.Add(typeLabel);
            typeHolder.Resize += (sender, args) => typeLabel.Location = new Point(0, Math.Max(0, (typeHolder.Height - typeLabel.Height) / 2));
            cells.Controls.Add(typeHolder, 1, 0);
            var details = new Label
            {
                Text = row.Details,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Padding = new Padding(5, 0, 8, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            cells.Controls.Add(details, 2, 0);
            tooltip.SetToolTip(facultyLabel, row.Faculty);
            tooltip.SetToolTip(typeLabel, row.RequestType);
            tooltip.SetToolTip(details, row.Details);
            var decision = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 10, 7, 0),
                Margin = Padding.Empty,
                BackColor = Color.Transparent
            };
            var approve = CreateDecisionButton("Approve", true);
            var reject = CreateDecisionButton(row.IsOverload ? "Reject" : "Decline", false);
            approve.Click += (sender, args) => SetRequestStatus(row, true);
            reject.Click += (sender, args) => SetRequestStatus(row, false);
            // Right-to-left placement keeps Approve at the far right, as in the reference.
            decision.Controls.Add(approve);
            decision.Controls.Add(reject);
            cells.Controls.Add(decision, 3, 0);
            wrapper.Controls.Add(cells);
            return wrapper;
        }

        private static Label CreatePillLabel(string text, Color background, Color foreground)
        {
            var label = new Label
            {
                Text = text,
                AutoSize = false,
                Size = new Size(105, 22),
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                BackColor = background,
                ForeColor = foreground,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };
            ApplyRoundedRegion(label, 10);
            return label;
        }

        private static Button CreateDecisionButton(string text, bool primary)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(text == "Approve" ? 57 : 59, 28),
                Margin = new Padding(4, 0, 0, 0),
                Padding = new Padding(1),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                BackColor = primary ? Color.FromArgb(0, 79, 73) : Color.White,
                ForeColor = primary ? Color.White : Color.FromArgb(38, 49, 47),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(193, 207, 204);
            ApplyRoundedRegion(button, 6);
            return button;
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

        private void PositionPendingCount()
        {
            pendingCount.Location = new Point(Math.Max(12, queueHeader.ClientSize.Width - pendingCount.Width - 19), 17);
        }

        private void SetRequestRowWidths()
        {
            int width = Math.Max(250, requestRows.ClientSize.Width - (requestRows.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0));
            foreach (Control control in requestRows.Controls)
                control.Width = width;
        }

#endregion
        private void InitializeQueueAppearance()
        {
            ApplyRoundedRegion(pendingCount, 11);
            columnHeader.Controls.Add(CreateHeaderLabel("Faculty"), 0, 0);
            columnHeader.Controls.Add(CreateHeaderLabel("Request Type"), 1, 0);
            columnHeader.Controls.Add(CreateHeaderLabel("Details & Reason"), 2, 0);
            columnHeader.Controls.Add(CreateHeaderLabel("Decision", ContentAlignment.MiddleCenter), 3, 0);
            columnHeader.ColumnStyles[3].SizeType = SizeType.Absolute;
            columnHeader.ColumnStyles[3].Width = 164F;
        }

        private void InitializeQueueLayoutEvents()
        {
            pageLayout.SizeChanged += (sender, args) => ResizeContentCards();
            requestRows.SizeChanged += (sender, args) => SetRequestRowWidths();
            queueHeader.SizeChanged += (sender, args) => PositionPendingCount();
        }

        private readonly ToolTip tooltip = new ToolTip();
        private Control CreateEmptyRequestMessage()
        {
            return new Label
            {
                Text = "No pending requests or overload approvals.",
                Dock = DockStyle.Top,
                Height = 56,
                Padding = new Padding(16, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(91, 105, 102),
                BackColor = Color.White
            };
        }
    }
}
