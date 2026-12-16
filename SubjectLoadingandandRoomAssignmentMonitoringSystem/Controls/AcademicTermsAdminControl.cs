using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed partial class AcademicTermsAdminControl : UserControl
    {
        private int editingTermId;
        private readonly bool facultyReadOnly;
        private bool populatingEditor;
        private bool yearEditedManually;
        private int hoveredSwitchRow = -1;
        private List<AcademicTerm> termData = new List<AcademicTerm>();
        public event EventHandler CurrentTermChanged;
        public AcademicTermsAdminControl()
        {
            facultyReadOnly = Session.CurrentUser != null && Session.CurrentUser.GetRole() == UserRole.Faculty;
            InitializeComponent();
            InitializeTermActionsAppearance();
            if (facultyReadOnly)
            {
                createCard.Visible = false;
                grid.Columns["Action"].Visible = false;
                listSub.Text = "Switching the active term applies to all users.";
                listHeader.Height = 76;
                listHeader.Controls.Add(error);
                error.SetBounds(0, 52, 600, 20);
            }
            grid.CellPainting += PaintTermActionCell;
            grid.CellMouseEnter += TermGrid_CellMouseEnter;
            grid.CellMouseLeave += TermGrid_CellMouseLeave;
            save.Click += (s, e) => SaveCurrentTerm(academicYear.Text.Trim());
            academicYear.TextChanged += (s, e) => { if (!populatingEditor) yearEditedManually = true; };
            startDate.ValueChanged += (s, e) =>
            {
                if (!populatingEditor && !yearEditedManually)
                {
                    populatingEditor = true;
                    academicYear.Text = AcademicTermNaming.YearFor(startDate.Value.Year);
                    populatingEditor = false;
                }
            };
            grid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    if (grid.Columns[e.ColumnIndex].Name == "SwitchTerm")
                    {
                        if (string.Equals(Convert.ToString(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value), "Switch", StringComparison.Ordinal))
                            SwitchTerm(Convert.ToInt32(grid.Rows[e.RowIndex].Tag));
                        return;
                    }
                    if (facultyReadOnly) return;
                    if (grid.Columns[e.ColumnIndex].Name != "Action") return;
                    if (e.RowIndex < grid.Rows.Count)
                    {
                        editingTermId = Convert.ToInt32(grid.Rows[e.RowIndex].Tag);
                        LoadSelectedTerm();
                        error.Text = "Academic term loaded for editing.";
                        error.ForeColor = AdminPageStyle.Teal;
                    }
                }
            };
            Resize += (s, e) => LayoutCards();
            Load += (s, e) => LoadTerm();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                grid.Rows.Add("AY 2026–2027", "1st Semester", "Aug 10, 2026 – Dec 18, 2026", "Active", "Edit", "Current");
            LayoutCards();
        }

        private void LoadTerm()
        {
            try
            {
                var terms = new AcademicTermRepository(DbConnectionFactory.Default).GetAll();
                termData = terms;
                grid.Rows.Clear();
                foreach (AcademicTerm term in terms)
                {
                    int index = grid.Rows.Add(AcademicTermNaming.ExtractYear(term.Name, term.StartDate.Year), term.Name.StartsWith("2nd", StringComparison.OrdinalIgnoreCase) ? "2nd Sem" : "1st Sem", term.StartDate.ToString("MMM dd, yyyy") + " – " + term.EndDate.ToString("MMM dd, yyyy"), term.IsCurrent ? "Active" : "Inactive", "Edit");
                    grid.Rows[index].Tag = term.AcademicTermId;
                    grid.Rows[index].Cells["SwitchTerm"].Value = term.IsCurrent ? "Current" : "Switch";
                }

                PrepareNewTerm();

                LayoutCards();
            }
            catch (Exception ex)
            {
                error.Text = "Unable to load term settings: " + ex.Message;
            }
        }

        private void SaveCurrentTerm(string year)
        {
            if (facultyReadOnly) return;
            if (string.IsNullOrWhiteSpace(year))
            {
                error.Text = "Enter an academic year.";
                return;
            }

            if (endDate.Value.Date <= startDate.Value.Date)
            {
                error.Text = "End date must be after start date.";
                return;
            }

            try
            {
                string name = Convert.ToString(cboSemester.SelectedItem) + " " + year;
                bool creating = editingTermId == 0;
                var existing = termData.FirstOrDefault(t => t.AcademicTermId == editingTermId);
                new AcademicTermRepository(DbConnectionFactory.Default).Save(new AcademicTerm { AcademicTermId = editingTermId, Name = name, StartDate = startDate.Value.Date, EndDate = endDate.Value.Date, IsCurrent = creating || (existing != null && existing.IsCurrent) });
                var user = Session.CurrentUser;
                new AuditLogRepository(DbConnectionFactory.Default).Write(user == null ? (int? )null : user.UserId, user == null ? "System" : user.FullName + " (" + user.RoleName + ")", "Academic Term Management", (creating ? "Created and activated academic term: " : "Updated academic term: ") + name, "Success");
                error.ForeColor = AdminPageStyle.Teal;
                LoadTerm();
                error.Text = creating ? "Term created and activated. Schedules are ready for faculty assignment." : "Academic term updated.";
                CurrentTermChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                error.ForeColor = Color.Firebrick;
                error.Text = "Unable to save: " + ex.Message;
            }
        }

        private void LoadSelectedTerm()
        {
            AcademicTerm term = new AcademicTermRepository(DbConnectionFactory.Default).GetAll().FirstOrDefault(item => item.AcademicTermId == editingTermId);
            if (term != null)
                PopulateEditor(term);
        }

        private void PopulateEditor(AcademicTerm term)
        {
            populatingEditor = true;
            editingTermId = term.AcademicTermId;
            cboSemester.SelectedItem = term.Name.StartsWith("2nd", StringComparison.OrdinalIgnoreCase) ? "2nd Sem" : "1st Sem";
            academicYear.Text = term.Name.StartsWith("2nd Sem ", StringComparison.OrdinalIgnoreCase) ? term.Name.Substring(8) : term.Name.StartsWith("1st Sem ", StringComparison.OrdinalIgnoreCase) ? term.Name.Substring(8) : term.Name;
            startDate.Value = term.StartDate;
            endDate.Value = term.EndDate;
            academicYear.Text = AcademicTermNaming.ExtractYear(term.Name, term.StartDate.Year);
            createTitle.Text = "Edit Academic Term";
            createSub.Text = "Edit the academic year, semester, and dates. Use Switch to change the active term.";
            save.Text = "Save Term Changes";
            yearEditedManually = true;
            populatingEditor = false;
        }

        private void PrepareNewTerm()
        {
            populatingEditor = true;
            editingTermId = 0;
            var current = termData.FirstOrDefault(t => t.IsCurrent) ?? termData.FirstOrDefault();
            DateTime nextStart = current == null ? DateTime.Today : current.StartDate.AddYears(1);
            startDate.Value = nextStart;
            endDate.Value = current == null ? nextStart.AddMonths(5) : current.EndDate.AddYears(1);
            academicYear.Text = current == null ? AcademicTermNaming.YearFor(nextStart.Year) : AcademicTermNaming.NextYear(current.Name, current.StartDate.Year);
            cboSemester.SelectedIndex = current != null && current.Name.StartsWith("2nd", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            createTitle.Text = "Create Academic Term";
            createSub.Text = "Defaults advance one year. You can edit them before creating and switching terms.";
            save.Text = "Create and Switch Term";
            yearEditedManually = false;
            populatingEditor = false;
        }

        private void SwitchTerm(int termId)
        {
            var term = termData.FirstOrDefault(t => t.AcademicTermId == termId);
            if (term == null || term.IsCurrent) return;
            try
            {
                new AcademicTermRepository(DbConnectionFactory.Default).SwitchCurrent(termId);
                LoadTerm();
                error.ForeColor = AdminPageStyle.Teal;
                error.Text = "Active term changed. Open Faculty Loading to assign the saved subject schedules.";
                CurrentTermChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                error.ForeColor = Color.Firebrick;
                error.Text = "Unable to switch term: " + ex.Message;
            }
        }

        private void TermGrid_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            bool isSwitch = e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                grid.Columns[e.ColumnIndex].Name == "SwitchTerm" &&
                string.Equals(Convert.ToString(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value), "Switch", StringComparison.Ordinal);
            grid.Cursor = isSwitch ? Cursors.Hand : Cursors.Default;
            hoveredSwitchRow = isSwitch ? e.RowIndex : -1;
            if (isSwitch)
                grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private void TermGrid_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "SwitchTerm")
            {
                if (hoveredSwitchRow == e.RowIndex)
                    hoveredSwitchRow = -1;
                grid.Cursor = Cursors.Default;
                if (e.RowIndex >= 0)
                    grid.InvalidateCell(e.ColumnIndex, e.RowIndex);
            }
        }

        private void PaintTermActionCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string column = grid.Columns[e.ColumnIndex].Name;
            if (column != "Action" && column != "SwitchTerm")
                return;

            string text = Convert.ToString(e.FormattedValue);
            bool isCurrent = column == "SwitchTerm" && string.Equals(text, "Current", StringComparison.Ordinal);
            bool isHoveredSwitch = column == "SwitchTerm" && e.RowIndex == hoveredSwitchRow && !isCurrent;

            // Paint only the normal cell background/border; omit the native button,
            // focus rectangle, and selection outline before drawing the rounded control.
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            int horizontalInset = ScaleForDpi(12);
            int verticalInset = ScaleForDpi(9);
            Rectangle bounds = Rectangle.Inflate(e.CellBounds, -horizontalInset, -verticalInset);
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                e.Handled = true;
                return;
            }

            Color fillColor = isCurrent ? Color.FromArgb(220, 252, 231) : isHoveredSwitch ? Color.FromArgb(232, 245, 241) : Color.White;
            Color borderColor = isCurrent ? Color.FromArgb(187, 230, 202) : Color.FromArgb(190, 204, 201);
            Color textColor = isCurrent ? Color.FromArgb(0, 79, 73) : Color.FromArgb(28, 36, 35);
            int radius = Math.Min(ScaleForDpi(6), Math.Min(bounds.Width, bounds.Height) / 2);

            using (GraphicsPath path = RoundedRectangle(bounds, radius))
            using (SolidBrush fill = new SolidBrush(fillColor))
            using (Pen border = new Pen(borderColor, Math.Max(1f, ScaleForDpi(1))))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(border, path);
            }

            TextRenderer.DrawText(e.Graphics, text, grid.Font, bounds, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private int ScaleForDpi(int logicalPixels)
        {
            return (int)Math.Round(logicalPixels * (grid.DeviceDpi / 96.0));
        }

        private static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = radius * 2;
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
