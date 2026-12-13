using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class SystemSettings : UserControl
    {
        private readonly SystemSettingsStore settingsStore;

        public SystemSettings()
        {
            InitializeComponent();
            AutoScroll = true;
            foreach (Panel card in new[] { pnlFacultyLoadLimits, pnlSchedRules, pnlAcadTerm, pnlSecurityBackup })
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.None;
                RoundedPanel roundedCard = card as RoundedPanel;
                if (roundedCard != null)
                {
                    roundedCard.BorderColor = AdminPageStyle.Line;
                    roundedCard.CornerRadius = 9;
                }
                card.Padding = new Padding(12);
            }
            lblFacultyLoadLimits.Text = "Teaching Load Policies";
            lbl3.Text = "Set institutional unit limits and overload authorization thresholds.";
            lblSchedulingRules.Text = "Schedule & Conflict Settings";
            lbl2.Text = "Configure campus operating hours and automatic conflict detection rules.";
            lblFullTimeMax.Text = "Max Regular Units (Full-Time)";
            lblPartTimeMax.Text = "Max Regular Units (Part-Time)";
            lblOverloadCap.Text = "Max Overload Units Allowed";

            foreach (Label heading in new[] { lblFacultyLoadLimits, lblSchedulingRules })
            {
                heading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                heading.ForeColor = Color.FromArgb(28, 36, 35);
            }
            foreach (Label subtitle in new[] { lbl3, lbl2 })
            {
                subtitle.Font = new Font("Segoe UI", 8.5F);
                subtitle.ForeColor = Color.FromArgb(77, 91, 89);
            }
            foreach (Control card in new Control[] { pnlFacultyLoadLimits, pnlSchedRules, pnlAcadTerm, pnlSecurityBackup })
            {
                foreach (Control child in card.Controls)
                {
                    Label label = child as Label;
                    if (label != null && label != lblFacultyLoadLimits && label != lblSchedulingRules && label != lbl3 && label != lbl2 && label != lblPanelTitle)
                    {
                        label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                        label.ForeColor = Color.FromArgb(34, 42, 41);
                    }
                    ComboBox combo = child as ComboBox;
                    if (combo != null)
                    {
                        combo.Font = new Font("Segoe UI", 9F);
                        combo.BackColor = AdminPageStyle.Canvas;
                        combo.FlatStyle = FlatStyle.Flat;
                    }
                }
            }
            lblPanelTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPanelTitle.ForeColor = Color.FromArgb(28, 36, 35);
            label4.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(28, 36, 35);
            foreach (Label subtitle in new[] { lbl1, lbl4 })
            {
                subtitle.Font = new Font("Segoe UI", 8.5F);
                subtitle.ForeColor = Color.FromArgb(77, 91, 89);
            }
            foreach (DateTimePicker picker in new[] { dtpStartDate, dtpEndDate })
                picker.Font = new Font("Segoe UI", 9F);
            foreach (CheckBox check in new[] { checkBox1, checkBox2, checkBox3 })
            {
                check.Font = new Font("Segoe UI", 8.5F);
                check.ForeColor = Color.FromArgb(34, 42, 41);
            }
            dtpTimeStart.Font = new Font("Segoe UI", 9F);
            dtpTimeEnd.Font = new Font("Segoe UI", 9F);
            lblNote = FindLabel(this, l => l.Text.StartsWith("Changes apply"));
            if (lblNote != null)
            {
                lblNote.Parent.Controls.Remove(lblNote);
                Controls.Add(lblNote);
                lblNote.AutoSize = true;
                lblNote.BackColor = Color.Transparent;
                lblNote.ForeColor = Color.FromArgb(107, 114, 128);
                lblNote.Font = new Font("Segoe UI", 9F);
            }

            // The bottom-right card had the same title as the first card
            Label dupTitle = FindLabel(pnlSecurityBackup, l => l.Text == "Academic Term");
            if (dupTitle != null) dupTitle.Text = "Security & Data";

            foreach (Button b in new[] { btnResetToDefaults, btnSaveChanges, btnBackupNow })
            {
                b.AutoSize = false;
                b.UseVisualStyleBackColor = false;
                b.Size = new Size(120, 34);
                b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
            btnBackupNow.BackColor = AdminPageStyle.Teal;
            btnBackupNow.ForeColor = Color.White;
            btnBackupNow.FlatStyle = FlatStyle.Flat;
            btnBackupNow.FlatAppearance.BorderSize = 0;
            lblLastBackDateTime.Font = new Font("Segoe UI", 8.5F);
            lblLastBackDateTime.ForeColor = Color.FromArgb(77, 91, 89);
            btnResetToDefaults.Text = "Restore Defaults";
            btnSaveChanges.Text = "Save Configuration";
            btnResetToDefaults.BackColor = Color.White;
            btnResetToDefaults.ForeColor = Color.FromArgb(28, 36, 35);
            btnResetToDefaults.FlatStyle = FlatStyle.Flat;
            btnResetToDefaults.FlatAppearance.BorderColor = AdminPageStyle.Line;
            btnResetToDefaults.FlatAppearance.BorderSize = 1;
            btnSaveChanges.BackColor = AdminPageStyle.Teal;
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.FlatStyle = FlatStyle.Flat;
            btnSaveChanges.FlatAppearance.BorderSize = 0;
            Controls.Remove(btnResetToDefaults);
            Controls.Remove(btnSaveChanges);
            pnlSchedRules.Controls.Add(btnResetToDefaults);
            pnlSchedRules.Controls.Add(btnSaveChanges);
            Resize += SystemSettings_Resize;
            LayoutSettings();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                ConfigureChoices();
                SetPreviewChoice(cmbCurrentTerm, "1st Sem 2026-2027");
                SetPreviewChoice(cmbStatus, "Active");
                SetPreviewChoice(cmbSlotLength, "60");
                SetPreviewChoice(cmbClassDays, "Mon-Fri");
                SetPreviewChoice(cmbFullTimeMax, "21");
                SetPreviewChoice(cmbPartTimeMax, "12");
                SetPreviewChoice(cmbOverloadCap, "6");
                SetPreviewChoice(cmbOverloadApproval, "Required");
                SetPreviewChoice(cmbSessionTimout, "30");
                SetPreviewChoice(cmbFailedLogins, "10");
                SetPreviewChoice(cmbMinPasswordLength, "8");
                SetPreviewChoice(cmbBackupSched, "Manual");
                return;
            }

            settingsStore = new SystemSettingsStore(DbConnectionFactory.Default);
            ConfigureChoices();
            LoadSettings();
            btnSaveChanges.Click += btnSaveChanges_Click;
            btnResetToDefaults.Click += btnResetToDefaults_Click;
            btnBackupNow.Click += btnBackupNow_Click;
        }

        private void ConfigureChoices()
        {
            Fill(cmbCurrentTerm, "1st Sem 2026-2027", "2nd Sem 2026-2027");
            Fill(cmbStatus, "Planning", "Active", "Closed");
            Fill(cmbSlotLength, "30", "45", "60", "90");
            Fill(cmbClassDays, "Mon-Fri", "Mon-Sat", "Mon-Sun");
            Fill(cmbFullTimeMax, "18", "21", "24", "27", "30");
            Fill(cmbPartTimeMax, "6", "9", "12", "15", "18");
            Fill(cmbOverloadCap, "0", "3", "6", "9", "12");
            Fill(cmbOverloadApproval, "Required", "Not Required");
            Fill(cmbSessionTimout, "15", "30", "60", "120");
            Fill(cmbFailedLogins, "3", "5", "10");
            Fill(cmbMinPasswordLength, "8", "10", "12", "14");
            Fill(cmbBackupSched, "Manual", "Daily", "Weekly");
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpTimeStart.Format = DateTimePickerFormat.Custom;
            dtpTimeStart.CustomFormat = "HH:mm";
            dtpTimeStart.ShowUpDown = true;
            dtpTimeEnd.Format = DateTimePickerFormat.Custom;
            dtpTimeEnd.CustomFormat = "HH:mm";
            dtpTimeEnd.ShowUpDown = true;
        }

        private static void Fill(ComboBox combo, params string[] values)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.Clear();
            combo.Items.AddRange(values.Cast<object>().ToArray());
        }

        private static void SetPreviewChoice(ComboBox combo, string value)
        {
            int index = combo.Items.IndexOf(value);
            if (index >= 0) combo.SelectedIndex = index;
        }

        private void LoadSettings()
        {
            try
            {
                Dictionary<string, string> saved = settingsStore.GetAll();
                SetChoice(cmbCurrentTerm, Get(saved, "CurrentTerm", "1st Sem 2026-2027"));
                SetChoice(cmbStatus, Get(saved, "TermStatus", "Active"));
                dtpStartDate.Value = ReadDate(saved, "TermStart", DateTime.Today);
                dtpEndDate.Value = ReadDate(saved, "TermEnd", DateTime.Today.AddMonths(4));
                SetChoice(cmbSlotLength, Get(saved, "SlotLength", "60"));
                dtpTimeStart.Value = DateTime.Today.Add(ReadTime(saved, "DayStart", "08:00"));
                dtpTimeEnd.Value = DateTime.Today.Add(ReadTime(saved, "DayEnd", "17:00"));
                SetChoice(cmbClassDays, Get(saved, "ClassDays", "Mon-Fri"));
                checkBox1.Checked = ReadBool(saved, "BlockRoomConflicts", true);
                checkBox2.Checked = ReadBool(saved, "BlockSectionConflicts", true);
                checkBox3.Checked = ReadBool(saved, "BlockFacultyConflicts", true);
                SetChoice(cmbFullTimeMax, Get(saved, "FullTimeMaxUnits", "24"));
                SetChoice(cmbPartTimeMax, Get(saved, "PartTimeMaxUnits", "18"));
                SetChoice(cmbOverloadCap, Get(saved, "OverloadCapUnits", "6"));
                SetChoice(cmbOverloadApproval, Get(saved, "OverloadApproval", "Required"));
                SetChoice(cmbSessionTimout, Get(saved, "SessionTimeoutMinutes", "30"));
                SetChoice(cmbFailedLogins, Get(saved, "FailedLoginLimit", "5"));
                SetChoice(cmbMinPasswordLength, Get(saved, "MinimumPasswordLength", "8"));
                SetChoice(cmbBackupSched, Get(saved, "BackupSchedule", "Manual"));
                string backup = Get(saved, "LastBackup", "");
                lblLastBackDateTime.Text = string.IsNullOrEmpty(backup) ? "Last backup: Never" : "Last backup: " + backup;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load system settings.\n\n" + ex.Message,
                    "System Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Get(Dictionary<string, string> values, string key, string defaultValue)
        {
            string value;
            return values.TryGetValue(key, out value) ? value : defaultValue;
        }

        private static DateTime ReadDate(Dictionary<string, string> values, string key, DateTime defaultValue)
        {
            DateTime result;
            return DateTime.TryParse(Get(values, key, ""), CultureInfo.InvariantCulture, DateTimeStyles.None, out result)
                ? result : defaultValue;
        }

        private static TimeSpan ReadTime(Dictionary<string, string> values, string key, string defaultValue)
        {
            TimeSpan result;
            return TimeSpan.TryParse(Get(values, key, defaultValue), CultureInfo.InvariantCulture, out result)
                ? result : TimeSpan.Parse(defaultValue, CultureInfo.InvariantCulture);
        }

        private static bool ReadBool(Dictionary<string, string> values, string key, bool defaultValue)
        {
            bool result;
            return bool.TryParse(Get(values, key, defaultValue.ToString()), out result) ? result : defaultValue;
        }

        private static void SetChoice(ComboBox combo, string value)
        {
            int index = combo.Items.IndexOf(value);
            combo.SelectedIndex = index >= 0 ? index : 0;
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (dtpEndDate.Value.Date <= dtpStartDate.Value.Date)
            {
                MessageBox.Show("The term end date must be after the start date.", "System Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpTimeEnd.Value.TimeOfDay <= dtpTimeStart.Value.TimeOfDay)
            {
                MessageBox.Show("The day end time must be after the start time.", "System Settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                settingsStore.Save(new Dictionary<string, string>
                {
                    { "CurrentTerm", Convert.ToString(cmbCurrentTerm.SelectedItem) },
                    { "TermStatus", Convert.ToString(cmbStatus.SelectedItem) },
                    { "TermStart", dtpStartDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                    { "TermEnd", dtpEndDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                    { "SlotLength", Convert.ToString(cmbSlotLength.SelectedItem) },
                    { "DayStart", dtpTimeStart.Value.ToString("HH:mm", CultureInfo.InvariantCulture) },
                    { "DayEnd", dtpTimeEnd.Value.ToString("HH:mm", CultureInfo.InvariantCulture) },
                    { "ClassDays", Convert.ToString(cmbClassDays.SelectedItem) },
                    { "BlockRoomConflicts", checkBox1.Checked.ToString() },
                    { "BlockSectionConflicts", checkBox2.Checked.ToString() },
                    { "BlockFacultyConflicts", checkBox3.Checked.ToString() },
                    { "FullTimeMaxUnits", Convert.ToString(cmbFullTimeMax.SelectedItem) },
                    { "PartTimeMaxUnits", Convert.ToString(cmbPartTimeMax.SelectedItem) },
                    { "OverloadCapUnits", Convert.ToString(cmbOverloadCap.SelectedItem) },
                    { "OverloadApproval", Convert.ToString(cmbOverloadApproval.SelectedItem) },
                    { "SessionTimeoutMinutes", Convert.ToString(cmbSessionTimout.SelectedItem) },
                    { "FailedLoginLimit", Convert.ToString(cmbFailedLogins.SelectedItem) },
                    { "MinimumPasswordLength", Convert.ToString(cmbMinPasswordLength.SelectedItem) },
                    { "BackupSchedule", Convert.ToString(cmbBackupSched.SelectedItem) }
                });
                WriteAudit("System Configuration", "Updated teaching-load, scheduling, academic-term, and security settings.");
                MessageBox.Show("System settings saved.", "System Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save system settings.\n\n" + ex.Message,
                    "System Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetToDefaults_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reset all system settings to their defaults?", "Reset Settings",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                settingsStore.Reset();
                LoadSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to reset system settings.\n\n" + ex.Message,
                    "System Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBackupNow_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog
            {
                Filter = "MySQL backup (*.sql)|*.sql",
                FileName = "SubjectLoadingDB_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql",
                AddExtension = true,
                DefaultExt = "sql"
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    DatabaseBackup.Create(DbConnectionFactory.Default, dialog.FileName);
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    settingsStore.Save(new Dictionary<string, string>
                    {
                        { "LastBackup", timestamp },
                        { "BackupDirectory", System.IO.Path.GetDirectoryName(dialog.FileName) }
                    });
                    lblLastBackDateTime.Text = "Last backup: " + timestamp;
                    WriteAudit("Database Operations", "Created database backup: " + System.IO.Path.GetFileName(dialog.FileName));
                    MessageBox.Show("Database backup created successfully.", "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to back up the database.\n\n" + ex.Message,
                        "Backup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SystemSettings_Resize(object sender, EventArgs e)
        {
            LayoutSettings();
        }

        private Label lblNote;

        private static Label FindLabel(Control root, Func<Label, bool> match)
        {
            foreach (Control c in root.Controls)
            {
                Label l = c as Label;
                if (l != null && match(l)) return l;
                Label inner = FindLabel(c, match);
                if (inner != null) return inner;
            }
            return null;
        }

        private static int FitHeight(Panel panel)
        {
            int bottom = 0;
            foreach (Control c in panel.Controls) bottom = Math.Max(bottom, c.Bottom);
            return bottom + 24;
        }

        private void LayoutSettings()
        {
            const int margin = 0;
            const int gap = 16;
            const int top = 0;
            int width = Math.Max(ClientSize.Width, 900);
            int panelWidth = Math.Max(360, (width - gap) / 2);
            int rightColumn = margin + panelWidth + gap;
            lblTitle.Visible = false;

            LayoutPolicyCard(panelWidth);
            LayoutScheduleCard(panelWidth);
            LayoutTermCard(panelWidth);
            LayoutSecurityCard(panelWidth);

            // Lead with the two reference panels; keep term and backup settings below them.
            int row1 = Math.Max(FitHeight(pnlFacultyLoadLimits), FitHeight(pnlSchedRules));
            int row2 = Math.Max(FitHeight(pnlAcadTerm), FitHeight(pnlSecurityBackup));

            pnlFacultyLoadLimits.SetBounds(margin, top, panelWidth, row1);
            pnlSchedRules.SetBounds(rightColumn, top, panelWidth, row1);
            int row2Top = top + row1 + gap;
            pnlAcadTerm.SetBounds(margin, row2Top, panelWidth, row2);
            pnlSecurityBackup.SetBounds(rightColumn, row2Top, panelWidth, row2);
            // Note on the left, buttons on the right, both under the cards
            int buttonsTop = row2Top + row2 + gap;
            if (lblNote != null)
                lblNote.Location = new Point(margin, buttonsTop + (btnSaveChanges.Height - lblNote.Height) / 2);

            AutoScrollMinSize = new Size(width, buttonsTop + btnSaveChanges.Height + margin);
        }

        private void LayoutPolicyCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            lblFacultyLoadLimits.Location = new Point(20, 16);
            lbl3.Location = new Point(20, 43);
            lblFullTimeMax.SetBounds(20, 80, col, 20);
            cmbFullTimeMax.SetBounds(20, 102, col, 38);
            lblPartTimeMax.SetBounds(right, 80, col, 20);
            cmbPartTimeMax.SetBounds(right, 102, col, 38);
            lblOverloadCap.SetBounds(20, 158, col, 20);
            cmbOverloadCap.SetBounds(20, 180, col, 38);
            lblOverloadApproval.SetBounds(right, 158, col, 20);
            cmbOverloadApproval.SetBounds(right, 180, col, 38);
        }

        private void LayoutScheduleCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            lblSchedulingRules.Location = new Point(20, 16);
            lbl2.Location = new Point(20, 43);
            lblDayStarts.SetBounds(20, 80, col, 20);
            dtpTimeStart.SetBounds(20, 102, col, 38);
            lblDayEnds.SetBounds(right, 80, col, 20);
            dtpTimeEnd.SetBounds(right, 102, col, 38);
            lblSlotLength.SetBounds(20, 158, col, 20);
            cmbSlotLength.SetBounds(20, 180, col, 38);
            lblClassDays.SetBounds(right, 158, col, 20);
            cmbClassDays.SetBounds(right, 180, col, 38);
            if (inner >= 450)
            {
                int toggleWidth = inner / 3;
                checkBox1.SetBounds(20, 238, toggleWidth, 28);
                checkBox2.SetBounds(20 + toggleWidth, 238, toggleWidth, 28);
                checkBox3.SetBounds(20 + toggleWidth * 2, 238, inner - toggleWidth * 2, 28);
            }
            else
            {
                checkBox1.SetBounds(20, 230, inner / 2, 28);
                checkBox2.SetBounds(20 + inner / 2, 230, inner / 2, 28);
                checkBox3.SetBounds(20, 260, inner, 28);
            }
            btnResetToDefaults.SetBounds(Math.Max(20, panelWidth - 20 - 138 - 8 - 138), 300, 138, 34);
            btnSaveChanges.SetBounds(panelWidth - 20 - 138, 300, 138, 34);
        }

        private void LayoutTermCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            lblPanelTitle.Location = new Point(20, 16);
            lbl1.Location = new Point(20, 43);
            lblCurrentTerm.SetBounds(20, 80, col, 20);
            cmbCurrentTerm.SetBounds(20, 102, col, 38);
            lblStatus.SetBounds(right, 80, col, 20);
            cmbStatus.SetBounds(right, 102, col, 38);
            lblStartDate.SetBounds(20, 158, col, 20);
            dtpStartDate.SetBounds(20, 180, col, 34);
            lblEndDate.SetBounds(right, 158, col, 20);
            dtpEndDate.SetBounds(right, 180, col, 34);
        }

        private void LayoutSecurityCard(int panelWidth)
        {
            int inner = Math.Max(280, panelWidth - 40);
            int col = (inner - 16) / 2;
            int right = 20 + col + 16;
            label4.Location = new Point(20, 16);
            lbl4.Location = new Point(20, 43);
            lblSessionTimeout.SetBounds(20, 80, col, 20);
            cmbSessionTimout.SetBounds(20, 102, col, 38);
            lblFailedLogins.SetBounds(right, 80, col, 20);
            cmbFailedLogins.SetBounds(right, 102, col, 38);
            lblMinPasswordLength.SetBounds(20, 158, col, 20);
            cmbMinPasswordLength.SetBounds(20, 180, col, 38);
            lblBackupSched.SetBounds(right, 158, col, 20);
            cmbBackupSched.SetBounds(right, 180, col, 38);
            lblLastBackDateTime.Location = new Point(20, 238);
            btnBackupNow.SetBounds(Math.Max(20, panelWidth - 20 - 168), 228, 168, 36);
        }

        private static void WriteAudit(string module, string details)
        {
            try
            {
                var user = Session.CurrentUser;
                new AuditLogRepository(DbConnectionFactory.Default).Write(user == null ? (int?)null : user.UserId,
                    user == null ? "System" : user.FullName + " (" + user.RoleName + ")", module, details, "Success");
            }
            catch { }
        }
    }
}
