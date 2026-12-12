using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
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
        public AcademicTermsAdminControl()
        {
            InitializeComponent();
            save.Click += (s, e) => SaveCurrentTerm(academicYear.Text.Trim());
            grid.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Action")
                {
                    LoadTerm();
                    error.Text = "Current academic term loaded for editing.";
                    error.ForeColor = AdminPageStyle.Teal;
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
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                Dictionary<string, string> values = settings.GetAll();
                string current = Get(values, "CurrentTerm", "1st Sem 2026-2027");
                string sem = current.StartsWith("2nd", StringComparison.OrdinalIgnoreCase) ? "2nd Sem" : "1st Sem";
                cboSemester.SelectedItem = sem;
                string year = current.IndexOf(' ') >= 0 ? current.Substring(current.LastIndexOf(' ') + 1) : "2026-2027";
                academicYear.Text = year;
                DateTime start, end;
                if (DateTime.TryParse(Get(values, "TermStart", "2026-08-10"), out start)) startDate.Value = start;
                if (DateTime.TryParse(Get(values, "TermEnd", "2026-12-18"), out end)) endDate.Value = end;
                grid.Rows.Clear();
                grid.Rows.Add(year, sem == "1st Sem" ? "1st Semester" : "2nd Semester",
                    startDate.Value.ToString("MMM dd, yyyy") + " – " + endDate.Value.ToString("MMM dd, yyyy"),
                    Get(values, "TermStatus", "Active"), "Configure");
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
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                settings.Save(new Dictionary<string, string>
                {
                    { "CurrentTerm", Convert.ToString(cboSemester.SelectedItem) + " " + year },
                    { "TermStart", startDate.Value.ToString("yyyy-MM-dd") },
                    { "TermEnd", endDate.Value.ToString("yyyy-MM-dd") },
                    { "TermStatus", "Active" }
                });
                error.ForeColor = AdminPageStyle.Teal;
                error.Text = "Current academic term saved.";
                LoadTerm();
            }
            catch (Exception ex) { error.ForeColor = Color.Firebrick; error.Text = "Unable to save: " + ex.Message; }
        }

        private static string Get(Dictionary<string, string> values, string key, string fallback)
        {
            string value;
            return values.TryGetValue(key, out value) ? value : fallback;
        }
    }
}
