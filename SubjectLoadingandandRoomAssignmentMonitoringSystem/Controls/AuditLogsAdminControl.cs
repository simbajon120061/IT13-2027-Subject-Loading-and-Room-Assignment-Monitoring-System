using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
public sealed partial class AuditLogsAdminControl : UserControl
    {
        private const int EmSetCueBanner = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, string lParam);

        private readonly UserRepository users = new UserRepository(DbConnectionFactory.Default);
        private List<AuditRow> rows = new List<AuditRow>();

        public AuditLogsAdminControl()
        {
            InitializeComponent();
            search.TextChanged += (s, e) => BindRows();
            cboModule.SelectedIndexChanged += (s, e) => BindRows();
            export.Click += (s, e) => ExportCsv();
            search.HandleCreated += (s, e) => SetSearchCueBanner();
            if (search.IsHandleCreated) SetSearchCueBanner();
            Resize += (s, e) => LayoutAuditCard();
            toolbar.Resize += (s, e) => LayoutToolbar();
            Load += (s, e) => LoadRows();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                grid.Rows.Add("2026-12-10 10:14:08", "Clarissa Ramos (Registrar)", "Schedule Management", "Published 24 finalized schedules for BSCS & BSIT", "Success");
                grid.Rows.Add("2026-12-10 09:30:42", "Arthur Dizon (Admin)", "System Configuration", "Updated Max Regular Units from 18 to 21", "Success");
                grid.Rows.Add("2026-12-09 16:45:19", "Dr. Elena Reyes (Faculty)", "Overload Request", "Submitted overload request for CS 402 (+3 units)", "Pending");
                grid.Rows.Add("2026-12-09 14:12:03", "Unknown IP (192.168.14.88)", "Authentication", "3 failed login attempts for account EMP-1004", "Blocked");
                note.Text = "Showing each account’s latest successful sign-in. The application does not currently persist a full transaction audit history.";
            }
            LayoutToolbar();
        }

        private void SetSearchCueBanner()
        {
            SendMessage(search.Handle, EmSetCueBanner, (IntPtr)1, "Search actor, module, or transaction...");
        }

        private void LoadRows()
        {
            try
            {
                rows = users.GetAll().Where(u => u.LastLogin.HasValue).Select(u => new AuditRow
                {
                    Timestamp = u.LastLogin.Value,
                    Actor = u.FullName + " (" + u.RoleName + ")",
                    Module = "Authentication",
                    Details = "Most recent successful sign-in for " + u.Username,
                    Outcome = "Success"
                }).OrderByDescending(r => r.Timestamp).ToList();
                note.Text = "Showing each account’s latest successful sign-in. The application does not currently persist a full transaction audit history.";
                BindRows();
            }
            catch (Exception ex) { note.Text = "Unable to load sign-in activity: " + ex.Message; }
        }

        private void BindRows()
        {
            if (grid.Columns.Count == 0) return;
            string query = search.Text.Trim();
            var filtered = rows.Where(r =>
                (cboModule.SelectedItem == null || Convert.ToString(cboModule.SelectedItem) == "All Modules" || r.Module == Convert.ToString(cboModule.SelectedItem)) &&
                (query.Length == 0 || (r.Actor + " " + r.Module + " " + r.Details).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            grid.Rows.Clear();
            foreach (AuditRow row in filtered)
                grid.Rows.Add(row.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"), row.Actor, row.Module, row.Details, row.Outcome);
            LayoutAuditCard();
        }

        private void LayoutToolbar()
        {
            if (toolbar == null) return;
            int width = toolbar.ClientSize.Width;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime && width <= 0)
                width = ClientSize.Width - card.Padding.Horizontal;
            search.SetBounds(0, 2, Math.Min(290, Math.Max(180, width - 500)), 36);
            cboModule.SetBounds(search.Right + 12, 2, 174, 36);
            export.SetBounds(width - export.Width, 2, export.Width, 36);
        }

        private void LayoutAuditCard()
        {
            if (card == null || grid == null || tableLayout == null) return;
            int rowHeight = grid.RowTemplate.Height;
            int gridHeight = grid.ColumnHeadersHeight + grid.Rows.Count * rowHeight;
            tableLayout.RowStyles[0].SizeType = SizeType.Absolute;
            tableLayout.RowStyles[0].Height = Math.Max(gridHeight, grid.ColumnHeadersHeight);
            tableLayout.RowStyles[1].SizeType = SizeType.Absolute;
            tableLayout.RowStyles[1].Height = 28;
            card.Dock = DockStyle.Top;
            card.Height = card.Padding.Vertical + toolbar.Height + gridHeight + 28 + 8;
        }

        private void ExportCsv()
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = "AuditLogs.csv", AddExtension = true })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                var csv = new StringBuilder("Timestamp,Actor,Module,Transaction Details,Outcome\r\n");
                foreach (AuditRow row in rows)
                    csv.Append(Csv(row.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))).Append(',')
                        .Append(Csv(row.Actor)).Append(',').Append(Csv(row.Module)).Append(',')
                        .Append(Csv(row.Details)).Append(',').Append(Csv(row.Outcome)).Append("\r\n");
                File.WriteAllText(dialog.FileName, csv.ToString(), Encoding.UTF8);
            }
        }

        private static string Csv(string value) { return "\"" + (value ?? "").Replace("\"", "\"\"") + "\""; }

        private sealed class AuditRow
        {
            public DateTime Timestamp; public string Actor, Module, Details, Outcome;
        }
    }
}
