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
        private bool populatingEditor;
        private bool yearEditedManually;
        private List<AcademicTerm> termData = new List<AcademicTerm>();
        public event EventHandler CurrentTermChanged;
        public AcademicTermsAdminControl()
        {
            InitializeComponent();
            InitializeTermActionsAppearance();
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
                        SwitchTerm(Convert.ToInt32(grid.Rows[e.RowIndex].Tag));
                        return;
                    }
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
    }
}
