using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal static class AdminPageStyle
    {
        internal static readonly Color Ink = Color.FromArgb(31, 40, 39);
        internal static readonly Color Muted = Color.FromArgb(91, 105, 103);
        internal static readonly Color Teal = Color.FromArgb(0, 69, 65);
        internal static readonly Color Line = Color.FromArgb(193, 207, 204);
        internal static readonly Color Canvas = Color.FromArgb(247, 249, 247);

        internal static Label Label(string text, int size = 9, bool bold = false)
        {
            return new Label
            {
                AutoSize = true,
                UseMnemonic = false,
                Text = text,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Ink,
                Margin = new Padding(0, 2, 0, 6)
            };
        }

        internal static Panel Card()
        {
            return new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(16),
                Margin = new Padding(0, 0, 16, 0)
            };
        }

        internal static Button Button(string text, bool primary = false)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                UseVisualStyleBackColor = false,
                MinimumSize = new Size(92, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Teal : Color.White,
                ForeColor = primary ? Color.White : Ink,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4)
            };
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Line;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(0, 94, 86) : Color.FromArgb(239, 245, 243);
            return button;
        }

        internal static DataGridView Grid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Line,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 40,
                ColumnHeadersDefaultCellStyle =
                {
                    BackColor = Color.FromArgb(241, 245, 244),
                    ForeColor = Color.FromArgb(64, 77, 75),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(241, 245, 244),
                    SelectionForeColor = Color.FromArgb(64, 77, 75)
                },
                DefaultCellStyle =
                {
                    BackColor = Color.White,
                    ForeColor = Ink,
                    Font = new Font("Segoe UI", 9F),
                    SelectionBackColor = Color.FromArgb(225, 240, 237),
                    SelectionForeColor = Ink,
                    Padding = new Padding(6, 4, 6, 4)
                },
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(250, 252, 251) },
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
        }

        internal static void AddColumn(DataGridView grid, string name, string title, string property = null)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = title,
                DataPropertyName = property ?? name,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }

        internal static void StyleExistingAdminPage(Control root)
        {
            root.BackColor = Canvas;
            root.Font = new Font("Segoe UI", 9F);
            foreach (Control control in root.Controls)
            {
                if (control is DataGridView grid)
                {
                    grid.BackgroundColor = Color.White;
                    grid.GridColor = Line;
                    grid.BorderStyle = BorderStyle.None;
                    grid.EnableHeadersVisualStyles = false;
                    grid.ColumnHeadersHeight = 42;
                    grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 244);
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(64, 77, 75);
                    grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    grid.DefaultCellStyle.BackColor = Color.White;
                    grid.DefaultCellStyle.ForeColor = Ink;
                    grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                    grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
                    grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 240, 237);
                    grid.DefaultCellStyle.SelectionForeColor = Ink;
                    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 251);
                    grid.RowTemplate.Height = 48;
                }
                else if (control is Button button)
                {
                    button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    button.UseVisualStyleBackColor = false;
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor = Line;
                    button.FlatAppearance.BorderSize = button.Text.IndexOf("delete", StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : 0;
                    button.Cursor = Cursors.Hand;
                    if (button.Text.IndexOf("delete", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        button.BackColor = Color.White;
                        button.ForeColor = Color.Firebrick;
                    }
                    else if (button.Text.IndexOf("cancel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             button.Text.IndexOf("clear", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             button.Text.IndexOf("reset", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        button.BackColor = Color.White;
                        button.ForeColor = Ink;
                    }
                    else
                    {
                        button.BackColor = Teal;
                        button.ForeColor = Color.White;
                    }
                }
                else if (control is TextBoxBase textBox)
                {
                    textBox.Font = new Font("Segoe UI", 9F);
                    textBox.ForeColor = Ink;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is ComboBox combo)
                {
                    combo.Font = new Font("Segoe UI", 9F);
                    combo.ForeColor = Ink;
                    combo.BackColor = Color.White;
                }
                else if (control is CheckBox checkBox)
                {
                    checkBox.Font = new Font("Segoe UI", 8.5F);
                    checkBox.ForeColor = Ink;
                    checkBox.BackColor = Color.White;
                }
                else if (control is Panel panel)
                {
                    panel.BackColor = Color.White;
                }
                else if (control is Label label)
                {
                    label.ForeColor = Ink;
                    label.UseMnemonic = false;
                }
                if (control.HasChildren) StyleExistingAdminPage(control);
            }
        }
    }

    internal static class TextBoxPlaceholderExtensions
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string value);

        internal static void PlaceholderTextCompat(this TextBox textBox, string value)
        {
            textBox.AccessibleName = value;
            if (textBox.IsHandleCreated) SendMessage(textBox.Handle, 0x1501, (IntPtr)1, value);
            else textBox.HandleCreated += (s, e) => SendMessage(textBox.Handle, 0x1501, (IntPtr)1, value);
        }
    }
}
