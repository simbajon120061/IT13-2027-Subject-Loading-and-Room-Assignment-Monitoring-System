using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
public sealed partial class AcademicTermsAdminControl : UserControl
    {
        private int editingTermId;
        public AcademicTermsAdminControl()
        {
            InitializeComponent();
            save.Click += (s, e) => SaveCurrentTerm(academicYear.Text.Trim());
            grid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Action")
                {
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
                grid.Rows.Add("AY 2026–2027", "1st Semester", "Aug 10, 2026 – Dec 18, 2026", "Active", "Configure");
            LayoutCards();
        }

        private void LayoutCards()
        {
            int width = pageLayout.ClientSize.Width;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime && width <= 0)
                width = ClientSize.Width;
            int gap = 24;
            int leftWidth = Math.Max(420, (int)((width - gap) * .68));
            int rightWidth = Math.Max(300, width - leftWidth);
            pageLayout.ColumnStyles[0].SizeType = SizeType.Absolute;
            pageLayout.ColumnStyles[0].Width = leftWidth;
            pageLayout.ColumnStyles[1].SizeType = SizeType.Percent;
            pageLayout.ColumnStyles[1].Width = 100;

            listCard.Dock = DockStyle.Top;
            createCard.Dock = DockStyle.Top;
            listCard.Height = 138 + Math.Max(1, grid.Rows.Count) * 52;
            createCard.Height = 395;

            const int inset = 20;
            int innerWidth = Math.Max(220, rightWidth - inset * 2);
            createTitle.Location = new Point(inset, 18);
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

        private void LoadTerm()
        {
            try
            {
                var terms = new AcademicTermRepository(DbConnectionFactory.Default).GetAll();
                grid.Rows.Clear();
                foreach (AcademicTerm term in terms)
                {
                    int index = grid.Rows.Add(term.Name, "Academic Term", term.StartDate.ToString("MMM dd, yyyy") + " – " + term.EndDate.ToString("MMM dd, yyyy"), term.IsCurrent ? "Active" : "Inactive", "Configure");
                    grid.Rows[index].Tag = term.AcademicTermId;
                }
                AcademicTerm current = terms.FirstOrDefault(term => term.IsCurrent) ?? terms.FirstOrDefault();
                if (current != null) PopulateEditor(current);
                else { editingTermId = 0; academicYear.Text = ""; cboSemester.SelectedIndex = 0; }
                LayoutCards();
            }
            catch (Exception ex) { error.Text = "Unable to load term settings: " + ex.Message; }
        }

        private void SaveCurrentTerm(string year)
        {
            if (string.IsNullOrWhiteSpace(year)) { error.Text = "Enter an academic year."; return; }
            if (endDate.Value.Date <= startDate.Value.Date) { error.Text = "End date must be after start date."; return; }
            try
            {
                string name = Convert.ToString(cboSemester.SelectedItem) + " " + year;
                new AcademicTermRepository(DbConnectionFactory.Default).Save(new AcademicTerm { AcademicTermId = editingTermId, Name = name, StartDate = startDate.Value.Date, EndDate = endDate.Value.Date, IsCurrent = true });
                new SystemSettingsStore(DbConnectionFactory.Default).Save(new Dictionary<string, string> { { "CurrentTerm", name } });
                var user = Session.CurrentUser;
                new AuditLogRepository(DbConnectionFactory.Default).Write(user == null ? (int?)null : user.UserId,
                    user == null ? "System" : user.FullName + " (" + user.RoleName + ")", "Academic Term Management",
                    "Configured active academic term: " + name, "Success");
                error.ForeColor = AdminPageStyle.Teal;
                error.Text = "Current academic term saved.";
                LoadTerm();
            }
            catch (Exception ex) { error.ForeColor = Color.Firebrick; error.Text = "Unable to save: " + ex.Message; }
        }

        private void LoadSelectedTerm()
        {
            AcademicTerm term = new AcademicTermRepository(DbConnectionFactory.Default).GetAll().FirstOrDefault(item => item.AcademicTermId == editingTermId);
            if (term != null) PopulateEditor(term);
        }

        private void PopulateEditor(AcademicTerm term)
        {
            editingTermId = term.AcademicTermId;
            cboSemester.SelectedItem = term.Name.StartsWith("2nd", StringComparison.OrdinalIgnoreCase) ? "2nd Sem" : "1st Sem";
            academicYear.Text = term.Name.StartsWith("2nd Sem ", StringComparison.OrdinalIgnoreCase) ? term.Name.Substring(8) :
                term.Name.StartsWith("1st Sem ", StringComparison.OrdinalIgnoreCase) ? term.Name.Substring(8) : term.Name;
            startDate.Value = term.StartDate; endDate.Value = term.EndDate;
        }
    }
}
