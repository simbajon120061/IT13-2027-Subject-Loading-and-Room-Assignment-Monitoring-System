using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class DashBoard : UserControl
    {
        private UtilizationChartPanel utilizationChart;
        private DataGridView recentActivityGrid;
        private readonly List<Panel> notificationCards = new List<Panel>();

        public DashBoard()
        {
            InitializeComponent();
            ConfigureDashboardAppearance();
            CreateDashboardContent();
            Resize += DashBoard_Resize;
            LayoutDashboard();
        }

        private void ConfigureDashboardAppearance()
        {
            BackColor = Color.FromArgb(245, 247, 251);
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 39, 61);
            lblTerm.Font = new Font("Segoe UI", 10F);
            lblTerm.ForeColor = Color.FromArgb(75, 85, 99);
            cmbTerm.Font = new Font("Segoe UI", 10F);
            cmbTerm.DropDownStyle = ComboBoxStyle.DropDownList;

            ConfigureSummaryCard(panel2, lblNumber1, lblDescription1);
            ConfigureSummaryCard(panel3, lblNumber2, lblDescription2);
            ConfigureSummaryCard(panel4, lblNumber3, lblDescription3);
            ConfigureSummaryCard(panel5, lblNumber4, lblDescription4);

            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            lblNotification.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblNotification.ForeColor = Color.FromArgb(24, 39, 61);
            button1.BackColor = Color.FromArgb(47, 111, 220);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            dataGridView1.GridColor = Color.FromArgb(226, 232, 240);
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(47, 111, 220);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            lblRoomUtilizationThisWeek.Visible = false;
        }

        private static void ConfigureSummaryCard(Panel card, Label number, Label description)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            number.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            number.ForeColor = Color.FromArgb(47, 111, 220);
            description.Font = new Font("Segoe UI", 9.5F);
            description.ForeColor = Color.FromArgb(75, 85, 99);
        }

        private void CreateDashboardContent()
        {
            dataGridView1.Visible = false;

            utilizationChart = new UtilizationChartPanel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(utilizationChart);

            recentActivityGrid = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 32,
                RowTemplate = { Height = 30 }
            };
            recentActivityGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 247);
            recentActivityGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            recentActivityGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            recentActivityGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            recentActivityGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            recentActivityGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            recentActivityGrid.Columns.Add("Time", "Time");
            recentActivityGrid.Columns.Add("User", "User");
            recentActivityGrid.Columns.Add("Action", "Action");
            recentActivityGrid.Rows.Add("Nov 27, 08:12", "admin.reyes", "Logged in");
            recentActivityGrid.Rows.Add("Nov 27, 07:55", "f.delacruz", "Submitted change request REQ-014");
            recentActivityGrid.Rows.Add("Nov 26, 15:40", "reg.santos", "Assigned Lab 2 to IT 305");
            recentActivityGrid.Rows.Add("Nov 25, 10:02", "f.garcia", "Overload flagged on IT 309");
            Controls.Add(recentActivityGrid);

            lblNotification.Location = new Point(12, 12);
            HideLegacyNotifications();
            AddNotificationCard("Conflict", "3 open schedule conflicts", "Room, faculty and section overlaps", Color.FromArgb(254, 226, 226));
            AddNotificationCard("Overload", "1 overload awaiting approval", "Paolo Garcia, +3.0 units", Color.FromArgb(254, 243, 199));
            AddNotificationCard("Request", "2 change requests pending", "Sent to the Registrar", Color.FromArgb(254, 243, 199));
            AddNotificationCard("Accounts", "1 locked, 1 inactive account", "Elena Ramos, Grace Lim", Color.FromArgb(226, 232, 240));
        }

        private void HideLegacyNotifications()
        {
            lblConflict.Visible = false;
            lblDownload.Visible = false;
            lblRequest.Visible = false;
            lblAccounts.Visible = false;
            lblDescreption1.Visible = false;
            lblDescreption2.Visible = false;
            lblDescreption3.Visible = false;
            lblDescreption4.Visible = false;
        }

        private void AddNotificationCard(string tag, string text, string detail, Color tagColor)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Height = 54,
                Margin = new Padding(0)
            };
            var tagLabel = new Label
            {
                Text = tag,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = tagColor,
                ForeColor = Color.FromArgb(75, 85, 99),
                Location = new Point(8, 9),
                Size = new Size(62, 22),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };
            var messageLabel = new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(80, 7),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(31, 41, 55)
            };
            var detailLabel = new Label
            {
                Text = detail,
                AutoSize = true,
                Location = new Point(80, 29),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(75, 85, 99)
            };
            card.Controls.Add(tagLabel);
            card.Controls.Add(messageLabel);
            card.Controls.Add(detailLabel);
            panel1.Controls.Add(card);
            notificationCards.Add(card);
        }

        private void DashBoard_Resize(object sender, EventArgs e)
        {
            LayoutDashboard();
        }

        private void LayoutDashboard()
        {
            const int margin = 24;
            const int gap = 16;
            const int headerHeight = 82;
            const int notificationWidth = 300;

            int width = Math.Max(ClientSize.Width, 700);
            int height = Math.Max(ClientSize.Height, 420);
            int cardWidth = (width - (margin * 2) - (gap * 3)) / 4;
            int cardHeight = 68;

            lblTitle.Location = new Point(margin, 22);
            lblTerm.Location = new Point(Math.Max(margin, width - margin - cmbTerm.Width - lblTerm.Width - 8), 25);
            cmbTerm.Location = new Point(width - margin - cmbTerm.Width, 21);

            panel2.SetBounds(margin, headerHeight, cardWidth, cardHeight);
            panel3.SetBounds(margin + cardWidth + gap, headerHeight, cardWidth, cardHeight);
            panel4.SetBounds(margin + ((cardWidth + gap) * 2), headerHeight, cardWidth, cardHeight);
            panel5.SetBounds(margin + ((cardWidth + gap) * 3), headerHeight, cardWidth, cardHeight);

            LayoutSummaryCard(panel2, lblNumber1, lblDescription1);
            LayoutSummaryCard(panel3, lblNumber2, lblDescription2);
            LayoutSummaryCard(panel4, lblNumber3, lblDescription3);
            LayoutSummaryCard(panel5, lblNumber4, lblDescription4);

            int bodyTop = headerHeight + cardHeight + 18;
            int bodyHeight = Math.Max(160, height - bodyTop - margin);
            int chartWidth = Math.Max(300, width - (margin * 2) - notificationWidth - gap);
            int notificationX = margin + chartWidth + gap;

            int chartHeight = Math.Min(250, Math.Max(210, bodyHeight / 2));
            utilizationChart.SetBounds(margin, bodyTop, chartWidth, chartHeight);
            recentActivityGrid.SetBounds(margin, bodyTop + chartHeight + 12, chartWidth, Math.Max(100, bodyHeight - chartHeight - 12));
            panel1.SetBounds(notificationX, bodyTop, notificationWidth, bodyHeight);
            int notificationTop = 48;
            foreach (Panel card in notificationCards)
            {
                card.SetBounds(12, notificationTop, notificationWidth - 24, 54);
                notificationTop += 62;
            }
            button1.SetBounds(12, Math.Max(notificationTop + 8, bodyHeight - 52), notificationWidth - 24, 34);
        }

        private static void LayoutSummaryCard(Panel card, Label number, Label description)
        {
            number.Location = new Point(16, 16);
            description.Location = new Point(16, 61);
        }

    internal sealed class UtilizationChartPanel : Panel
    {
        private readonly int[] values = { 82, 76, 88, 71, 64, 25 };
        private readonly string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

        public UtilizationChartPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            using (var titleFont = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (var subtitleFont = new Font("Segoe UI", 8F))
            using (var valueFont = new Font("Segoe UI", 8F))
            using (var dayFont = new Font("Segoe UI", 8F))
            using (var barBrush = new SolidBrush(Color.FromArgb(47, 111, 220)))
            using (var textBrush = new SolidBrush(Color.FromArgb(75, 85, 99)))
            {
                g.DrawString("Room utilization this week", titleFont, Brushes.DarkSlateGray, 12, 12);
                g.DrawString("Share of available hours in use", subtitleFont, textBrush, 12, 34);

                int chartLeft = 24;
                int chartTop = 70;
                int chartBottom = Height - 30;
                int chartHeight = Math.Max(30, chartBottom - chartTop);
                int slotWidth = Math.Max(1, (Width - chartLeft - 20) / values.Length);
                int barWidth = Math.Max(18, slotWidth / 2);

                for (int i = 0; i < values.Length; i++)
                {
                    int barHeight = chartHeight * values[i] / 100;
                    int x = chartLeft + i * slotWidth + (slotWidth - barWidth) / 2;
                    int y = chartBottom - barHeight;
                    g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                    string value = values[i] + "%";
                    SizeF valueSize = g.MeasureString(value, valueFont);
                    g.DrawString(value, valueFont, textBrush, x + (barWidth - valueSize.Width) / 2, y - 18);
                    SizeF daySize = g.MeasureString(days[i], dayFont);
                    g.DrawString(days[i], dayFont, textBrush, x + (barWidth - daySize.Width) / 2, chartBottom + 6);
                }
            }
        }
    }
    }
}
