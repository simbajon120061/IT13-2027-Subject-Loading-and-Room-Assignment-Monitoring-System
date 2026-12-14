using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>Preset and checkbox editor for the stored comma-separated day format.</summary>
    public sealed class DayPickerControl : UserControl
    {
        private static readonly string[] DayNames = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
        private readonly ComboBox presets = new ComboBox();
        private readonly CheckBox[] checks = new CheckBox[6];
        private bool syncing;

        public DayPickerControl()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            Height = 60;
            MinimumSize = new Size(270, 60);
            Margin = Padding.Empty;
            Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            presets.DropDownStyle = ComboBoxStyle.DropDownList;
            presets.Font = Font;
            presets.BackColor = Color.FromArgb(248, 250, 249);
            presets.Items.AddRange(new object[] { "MWF", "MW", "TTh", "Mon to Wed", "Mon to Fri", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Custom" });
            presets.SelectedIndexChanged += PresetChanged;
            presets.Dock = DockStyle.Fill;
            var dayRow = new TableLayoutPanel
            {
                ColumnCount = checks.Length,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            for (int i = 0; i < checks.Length; i++)
                dayRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / checks.Length));
            string[] labels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            for (int i = 0; i < checks.Length; i++)
            {
                checks[i] = new CheckBox { Text = labels[i], AutoSize = true, Font = Font, ForeColor = Color.FromArgb(48, 62, 59), Margin = new Padding(0, 0, 8, 0) };
                checks[i].CheckedChanged += (s, e) => { if (!syncing) presets.SelectedItem = "Custom"; };
                dayRow.Controls.Add(checks[i], i, 0);
            }
            var layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Controls.Add(presets, 0, 0);
            layout.Controls.Add(dayRow, 0, 1);
            Controls.Add(layout);
            presets.SelectedItem = "Custom";
        }

        public string SelectedDays
        {
            get { return string.Join(",", DayNames.Where((day, index) => checks[index].Checked)); }
            set
            {
                var selected = new HashSet<string>((value ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(Normalize), StringComparer.OrdinalIgnoreCase);
                syncing = true;
                for (int i = 0; i < checks.Length; i++) checks[i].Checked = selected.Contains(DayNames[i]);
                presets.SelectedItem = MatchingPreset(selected);
                syncing = false;
            }
        }

        private void PresetChanged(object sender, EventArgs e)
        {
            string preset = Convert.ToString(presets.SelectedItem);
            if (preset == "Custom" || string.IsNullOrEmpty(preset)) return;
            IEnumerable<string> days;
            switch (preset)
            {
                case "MWF": days = new[] { "Monday", "Wednesday", "Friday" }; break;
                case "MW": days = new[] { "Monday", "Wednesday" }; break;
                case "TTh": days = new[] { "Tuesday", "Thursday" }; break;
                case "Mon to Wed": days = DayNames.Take(3); break;
                case "Mon to Fri": days = DayNames.Take(5); break;
                default: days = new[] { preset }; break;
            }
            var chosen = new HashSet<string>(days, StringComparer.OrdinalIgnoreCase);
            syncing = true;
            for (int i = 0; i < checks.Length; i++) checks[i].Checked = chosen.Contains(DayNames[i]);
            syncing = false;
        }

        private string MatchingPreset(HashSet<string> selected)
        {
            string[] groups = { "MWF", "MW", "TTh", "Mon to Wed", "Mon to Fri", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            foreach (string group in groups)
            {
                var values = PresetDays(group);
                if (selected.SetEquals(values)) return group;
            }
            return "Custom";
        }

        private static IEnumerable<string> PresetDays(string group)
        {
            switch (group)
            {
                case "MWF": return new[] { "Monday", "Wednesday", "Friday" };
                case "MW": return new[] { "Monday", "Wednesday" };
                case "TTh": return new[] { "Tuesday", "Thursday" };
                case "Mon to Wed": return DayNames.Take(3);
                case "Mon to Fri": return DayNames.Take(5);
                default: return new[] { group };
            }
        }

        private static string Normalize(string value)
        {
            return DayNames.FirstOrDefault(day => day.StartsWith(value, StringComparison.OrdinalIgnoreCase)) ?? value;
        }
    }
}
