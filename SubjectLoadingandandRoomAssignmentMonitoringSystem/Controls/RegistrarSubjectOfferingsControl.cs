using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarSubjectOfferingsControl : UserControl
    {
        public RegistrarSubjectOfferingsControl()
        {
            InitializeComponent();
            programFilter.SelectedIndex = 0;
            yearFilter.SelectedIndex = 0;
            if (grid.Rows.Count == 0) AddSampleOfferings();
            programFilter.SelectedIndexChanged += FilterOptionsChanged;
            yearFilter.SelectedIndexChanged += FilterOptionsChanged;
            grid.CellFormatting += Grid_CellFormatting;
            grid.CellPainting += Grid_CellPainting;
            btnCreateOffering.Click += BtnCreateOffering_Click;
            ApplyFilters();
        }

        private void AddSampleOfferings()
        {
            grid.Rows.Add("OFF-261-01", "CS 301 — Algorithms & Complexity\n3.0 Units • Lecture",
                "BSCS • 3rd Year", "BSCS-3A, BSCS-3B", "Faculty & Room Set", "Manage Load");
            grid.Rows.Add("OFF-261-02", "CS 402 — Machine Learning\n3.0 Units • Lab Required",
                "BSCS • 4th Year", "BSCS-4A", "Needs Room", "Assign Room");
            grid.Rows.Add("OFF-261-03", "CS 105 — Discrete Structures\n3.0 Units • Lecture",
                "BSCS • 1st Year", "BSCS-1A, BSCS-1B", "Unassigned", "Assign Faculty");
            grid.Rows[0].Height = 60;
            grid.Rows[1].Height = 60;
            grid.Rows[2].Height = 60;
        }

        private void BtnCreateOffering_Click(object sender, EventArgs e)
        {
            using (CreateSubjectOfferingDialog dialog = new CreateSubjectOfferingDialog())
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

                string subject = dialog.SubjectName;
                string details = subject.StartsWith("CS 402", StringComparison.OrdinalIgnoreCase)
                    ? "3.0 Units • Lab Required" : "3.0 Units • Lecture";
                string offeringId = "OFF-261-" + (grid.Rows.Count + 1).ToString("00");
                int rowIndex = grid.Rows.Add(offeringId, subject + "\n" + details, dialog.ProgramYear,
                    dialog.SelectedSections, "Unassigned", "Assign Faculty");
                grid.Rows[rowIndex].Height = 60;

                programFilter.SelectedIndex = dialog.ProgramCode == "BSIT" ? 1 :
                    dialog.ProgramCode == "BSCPE" ? 2 : 0;
                yearFilter.SelectedItem = dialog.YearLevel;
                ApplyFilters();
                grid.ClearSelection();
                grid.Rows[rowIndex].Selected = true;
            }
        }

        private void FilterOptionsChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string program = programFilter.SelectedIndex == 1 ? "BSIT" :
                programFilter.SelectedIndex == 2 ? "BSCPE" : "BSCS";
            string year = Convert.ToString(yearFilter.SelectedItem);

            grid.CurrentCell = null;
            grid.ClearSelection();
            foreach (DataGridViewRow row in grid.Rows)
            {
                string programAndYear = Convert.ToString(row.Cells["colProgramYear"].Value);
                bool matchesProgram = programAndYear.IndexOf(program, StringComparison.OrdinalIgnoreCase) >= 0;
                bool matchesYear = string.IsNullOrEmpty(year) || year == "All Year Levels" ||
                    programAndYear.IndexOf(year, StringComparison.OrdinalIgnoreCase) >= 0;
                row.Visible = matchesProgram && matchesYear;
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (grid.Columns[e.ColumnIndex].Name == "colLoadingStatus")
            {
                string status = Convert.ToString(e.Value);
                e.CellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                e.CellStyle.BackColor = Color.White;
                if (status == "Faculty & Room Set")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(22, 100, 55);
                }
                else if (status == "Needs Room")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(133, 70, 0);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(67, 78, 76);
                }
            }
            else if (grid.Columns[e.ColumnIndex].Name == "colAction")
            {
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                e.CellStyle.BackColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.White;
                e.CellStyle.ForeColor = Color.FromArgb(0, 75, 69);
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            }
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (grid.Columns[e.ColumnIndex].Name == "colAction")
            {
                string action = Convert.ToString(e.Value);
                bool isManage = action == "Manage Load";
                Color fill = isManage ? Color.White : Color.FromArgb(0, 75, 69);
                Color foreground = isManage ? Color.FromArgb(0, 75, 69) : Color.White;
                Color border = Color.FromArgb(0, 75, 69);

                e.PaintBackground(e.CellBounds, false);
                int buttonWidth = Math.Min(150, e.CellBounds.Width - 20);
                int buttonHeight = Math.Min(42, e.CellBounds.Height - 16);
                if (buttonWidth > 0 && buttonHeight > 0)
                {
                    Rectangle button = new Rectangle(
                        e.CellBounds.X + (e.CellBounds.Width - buttonWidth) / 2,
                        e.CellBounds.Y + (e.CellBounds.Height - buttonHeight) / 2,
                        buttonWidth, buttonHeight);
                    GraphicsState state = e.Graphics.Save();
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = RoundedRectangle(button, 9))
                    using (SolidBrush brush = new SolidBrush(fill))
                    using (Pen outline = new Pen(border, 1F))
                    {
                        e.Graphics.FillPath(brush, path);
                        e.Graphics.DrawPath(outline, path);
                    }
                    e.Graphics.Restore(state);
                    using (Font buttonFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(e.Graphics, action, buttonFont, button, foreground,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                            TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                    }
                }
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                e.Handled = true;
                return;
            }

            if (grid.Columns[e.ColumnIndex].Name == "colLoadingStatus")
            {
                string status = Convert.ToString(e.Value);
                Color fill = status == "Faculty & Room Set" ? Color.FromArgb(220, 250, 231) :
                    status == "Needs Room" ? Color.FromArgb(255, 242, 193) : Color.FromArgb(235, 238, 237);
                Color foreground = status == "Faculty & Room Set" ? Color.FromArgb(22, 100, 55) :
                    status == "Needs Room" ? Color.FromArgb(133, 70, 0) : Color.FromArgb(67, 78, 76);
                e.PaintBackground(e.CellBounds, false);
                using (Font pillFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
                {
                    int pillWidth = Math.Min(e.CellBounds.Width - 12, TextRenderer.MeasureText(status, pillFont).Width + 20);
                    int pillHeight = 24;
                    Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2,
                        e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2, pillWidth, pillHeight);
                    using (GraphicsPath path = RoundedRectangle(pill, 12))
                    using (SolidBrush brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
                    TextRenderer.DrawText(e.Graphics, status, pillFont, pill, foreground,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                }
                e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
                e.Handled = true;
                return;
            }

            if (grid.Columns[e.ColumnIndex].Name != "colSubject") return;

            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            string[] lines = Convert.ToString(e.Value).Split(new[] { '\n' }, 2);
            Rectangle textBounds = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + 7,
                e.CellBounds.Width - 18, 22);
            using (Font titleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (Font subtitleFont = new Font("Segoe UI", 7.5F, FontStyle.Regular))
            {
                TextRenderer.DrawText(e.Graphics, lines.Length > 0 ? lines[0] : string.Empty,
                    titleFont, textBounds, e.CellStyle.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                textBounds.Y += 22;
                TextRenderer.DrawText(e.Graphics, lines.Length > 1 ? lines[1] : string.Empty,
                    subtitleFont, textBounds, Color.FromArgb(78, 89, 87),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
            e.Handled = true;
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
