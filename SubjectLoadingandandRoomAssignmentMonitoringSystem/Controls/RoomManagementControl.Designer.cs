using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RoomManagementControl
    {
        private partial class RoomEditorDialog
        {
            private readonly TextBox txtName = new TextBox();
            private readonly TextBox txtBuilding = new TextBox();
            private readonly NumericUpDown nudCapacity = new NumericUpDown();
            private readonly TextBox txtType = new TextBox();
            private readonly CheckBox chkActive = new CheckBox();
#region Presentation and responsive layout
            private void AddRow(string labelText, Control control, int y)
            {
                Controls.Add(new Label { Text = labelText, Location = new Point(18, y + 5), AutoSize = true });
                control.Location = new Point(145, y);
                control.Size = new Size(220, 26);
                Controls.Add(control);
            }

#endregion
            private void InitializeInventoryEditorAppearance(RoomRecord room)
            {
                Text = room == null ? "Add Room" : "Edit Room";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(390, 266);
                AddRow("Room name", txtName, 18);
                AddRow("Building", txtBuilding, 54);
                AddRow("Capacity (0 = unknown)", nudCapacity, 90);
                AddRow("Room type", txtType, 126);
                chkActive.Text = "Active and available for scheduling";
                chkActive.Location = new Point(145, 164);
                chkActive.AutoSize = true;
                Controls.Add(chkActive);
                nudCapacity.Minimum = 0;
                nudCapacity.Maximum = 10000;
                txtName.MaxLength = 50;
                txtBuilding.MaxLength = 100;
                txtType.MaxLength = 50;
            }

            private void InitializeInventoryEditorButtons()
            {
                var save = new Button
                {
                    Text = "Save",
                    Location = new Point(194, 210),
                    Size = new Size(82, 32),
                    DialogResult = DialogResult.None
                };
                save.Click += Save_Click;
                var cancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(286, 210),
                    Size = new Size(82, 32),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(save);
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }
        }

        private readonly TextBox txtSearch = new TextBox();
        private readonly Label lblCount = new Label();
        private readonly DataGridView grid = new DataGridView();
#region Presentation and responsive layout
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated)
                SendMessage(box.Handle, 0x1501, 1, text);
            else
                box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private static Button AddToolbarButton(FlowLayoutPanel toolbar, string text, EventHandler click)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 32,
                Margin = new Padding(4),
                BackColor = Color.FromArgb(47, 111, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += click;
            toolbar.Controls.Add(button);
            return button;
        }

        private void AddColumn(string property, string header, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight });
        }

#endregion
        private void InitializeRoomInventoryAppearance()
        {
            BackColor = Color.FromArgb(245, 247, 251);
            Padding = new Padding(24, 16, 24, 16);
            var title = new Label
            {
                Text = "Rooms",
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(0, 12, 0, 0),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 39, 61)
            };
            var description = new Label
            {
                Text = "Manage room inventory, capacity, and availability.",
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(2, 4, 0, 0),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(75, 85, 99)
            };
            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 54,
                Padding = new Padding(16, 8, 8, 4),
                BackColor = Color.White,
                WrapContents = false
            };
            txtSearch.Width = 300;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Margin = new Padding(4, 5, 12, 4);
            txtSearch.AccessibleName = "Search rooms";
            SetHint(txtSearch, "Search room name or type...");
            txtSearch.TextChanged += (sender, e) => BindRooms();
            toolbar.Controls.Add(txtSearch);
            AddToolbarButton(toolbar, "Add Room", (sender, e) => EditRoom(null));
            AddToolbarButton(toolbar, "Edit Room", (sender, e) => EditRoom(SelectedRoom()));
            Button btnDelete = AddToolbarButton(toolbar, "Delete Room", (sender, e) => DeleteRoom());
            btnDelete.BackColor = Color.White;
            btnDelete.ForeColor = Color.Firebrick;
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatAppearance.BorderColor = Color.IndianRed;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            AddToolbarButton(toolbar, "Refresh", (sender, e) => LoadRooms());
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Color.FromArgb(229, 231, 235);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.RowTemplate.Height = 44;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            AddColumn("Name", "Room", 1.4F);
            AddColumn("CapacityText", "Capacity", 0.8F);
            AddColumn("RoomType", "Type", 1.0F);
            AddColumn("StatusText", "Status", 0.8F);
            AddColumn("ClassCount", "Scheduled Classes", 0.9F);
            AddColumn("WeeklyHoursText", "Weekly Hours", 0.9F);
            AddColumn("UtilizationText", "Utilization", 0.9F);
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                    EditRoom(SelectedRoom());
            };
            lblCount.Dock = DockStyle.Bottom;
            lblCount.Height = 32;
            lblCount.Padding = new Padding(8, 7, 0, 0);
            lblCount.Font = new Font("Segoe UI", 9F);
            lblCount.ForeColor = Color.FromArgb(75, 85, 99);
            var gap = new Panel
            {
                Dock = DockStyle.Top,
                Height = 12
            };
            Controls.Add(grid);
            Controls.Add(lblCount);
            Controls.Add(gap);
            Controls.Add(toolbar);
            Controls.Add(description);
            Controls.Add(title);
        }
    }
}
