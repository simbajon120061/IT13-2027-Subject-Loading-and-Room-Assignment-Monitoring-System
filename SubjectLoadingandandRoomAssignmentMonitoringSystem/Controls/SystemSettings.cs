using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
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

            foreach (Button b in new[] { btnResetToDefaults, btnSaveChanges })
            {
                b.AutoSize = false;
                b.Size = new Size(120, 34);
                b.Font = new Font("Segoe UI", 9F);
            }
            Resize += SystemSettings_Resize;
            LayoutSettings();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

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
                Filter = "SQL Server backup (*.bak)|*.bak",
                FileName = "SubjectLoadingDB_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak",
                AddExtension = true,
                DefaultExt = "bak"
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                try
                {
                    using (var connection = DbConnectionFactory.Default.CreateConnection())
                    using (var command = new SqlCommand("BACKUP DATABASE [SubjectLoadingDB] TO DISK = @path WITH INIT", connection))
                    {
                        command.Parameters.AddWithValue("@path", dialog.FileName);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    settingsStore.Save(new Dictionary<string, string>
                    {
                        { "LastBackup", timestamp },
                        { "BackupDirectory", System.IO.Path.GetDirectoryName(dialog.FileName) }
                    });
                    lblLastBackDateTime.Text = "Last backup: " + timestamp;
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
            const int margin = 24;
            const int gap = 16;
            const int top = 78;
            int width = Math.Max(ClientSize.Width, 900);
            int panelWidth = Math.Max(360, (width - (margin * 2) - gap) / 2);
            int rightColumn = margin + panelWidth + gap;
            lblTitle.Location = new Point(margin, 20);

            // Each card is as tall as its content; cards in the same row match
            int row1 = Math.Max(FitHeight(pnlAcadTerm), FitHeight(pnlSchedRules));
            int row2 = Math.Max(FitHeight(pnlFacultyLoadLimits), FitHeight(pnlSecurityBackup));

            pnlAcadTerm.SetBounds(margin, top, panelWidth, row1);
            pnlSchedRules.SetBounds(rightColumn, top, panelWidth, row1);
            int row2Top = top + row1 + gap;
            pnlFacultyLoadLimits.SetBounds(margin, row2Top, panelWidth, row2);
            pnlSecurityBackup.SetBounds(rightColumn, row2Top, panelWidth, row2);

            // Note on the left, buttons on the right, both under the cards
            int buttonsTop = row2Top + row2 + gap;
            btnSaveChanges.Location = new Point(width - margin - btnSaveChanges.Width, buttonsTop);
            btnResetToDefaults.Location = new Point(btnSaveChanges.Left - gap - btnResetToDefaults.Width, buttonsTop);
            if (lblNote != null)
                lblNote.Location = new Point(margin, buttonsTop + (btnSaveChanges.Height - lblNote.Height) / 2);

            AutoScrollMinSize = new Size(width, buttonsTop + btnSaveChanges.Height + margin);
        }
    }
}
