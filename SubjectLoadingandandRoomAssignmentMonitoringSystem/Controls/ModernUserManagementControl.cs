using System;
using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    /// <summary>
    /// Applies a responsive, modern layout to the existing user-management screen while
    /// retaining its repository-backed behavior and designer-created controls.
    /// </summary>
    public sealed class ModernUserManagementControl : UserManagementControl
    {
        private static readonly Color Canvas = Color.FromArgb(245, 247, 251);
        private static readonly Color Ink = Color.FromArgb(31, 41, 55);
        private static readonly Color Muted = Color.FromArgb(107, 114, 128);
        private static readonly Color Blue = Color.FromArgb(37, 99, 235);
        private static readonly Color Border = Color.FromArgb(220, 226, 234);

        public ModernUserManagementControl()
        {
            BuildModernLayout();
        }

        private void BuildModernLayout()
        {
            Label title = FindControl<Label>("lblTitle");
            Label count = FindControl<Label>("lblCount");
            Panel toolbar = FindControl<Panel>("pnlToolbar");
            DataGridView grid = FindControl<DataGridView>("dgvUsers");
            Panel details = FindControl<Panel>("pnlDetails");

            if (title == null || count == null || toolbar == null || grid == null || details == null)
                return;

            // Detach the existing designer controls before composing the responsive layout.
            Controls.Clear();
            title.Parent.Controls.Remove(title);
            count.Parent.Controls.Remove(count);
            toolbar.Parent.Controls.Remove(toolbar);
            grid.Parent.Controls.Remove(grid);
            details.Parent.Controls.Remove(details);

            BackColor = Canvas;
            Padding = new Padding(24, 18, 24, 20);
            MinimumSize = new Size(760, 520);

            var page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Canvas,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(page);

            var heading = new Panel { Dock = DockStyle.Fill, BackColor = Canvas, Margin = Padding.Empty };
            title.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            title.ForeColor = Ink;
            title.Location = new Point(0, 5);
            title.AutoSize = true;
            count.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            count.ForeColor = Muted;
            count.AutoSize = true;
            count.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            count.Location = new Point(0, 23);
            heading.Controls.Add(title);
            heading.Controls.Add(count);
            heading.Resize += (s, e) => count.Left = Math.Max(title.Right + 16, heading.ClientSize.Width - count.Width);
            page.Controls.Add(heading, 0, 0);

            var toolbarHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10, 9, 10, 9),
                Margin = new Padding(0, 0, 0, 12)
            };
            toolbarHost.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, toolbarHost.ClientRectangle, Border, ButtonBorderStyle.Solid);
            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                WrapContents = true,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            Control[] toolbarItems =
            {
                FindControl<TextBox>("txtSearch"), FindControl<ComboBox>("cboRoleFilter"),
                FindControl<ComboBox>("cboStatusFilter"), FindControl<Button>("btnClear"),
                FindControl<Button>("btnAdd"), FindControl<Button>("btnEdit"),
                FindControl<Button>("btnResetPassword"), FindControl<Button>("btnDelete")
            };
            int[] widths = { 260, 140, 140, 82, 108, 78, 142, 84 };
            for (int i = 0; i < toolbarItems.Length; i++)
            {
                Control item = toolbarItems[i];
                if (item == null) continue;
                if (item.Parent != null) item.Parent.Controls.Remove(item);
                item.Width = widths[i];
                item.Height = 40;
                item.Margin = new Padding(4, 3, 4, 3);
                item.Font = new Font("Segoe UI", 9.5F);
                if (item is TextBox || item is ComboBox)
                {
                    item.BackColor = Color.White;
                    item.ForeColor = Ink;
                }
                if (item is Button) StyleButton((Button)item, item.Name == "btnAdd");
                actions.Controls.Add(item);
            }
            toolbarHost.Controls.Add(actions);
            page.Controls.Add(toolbarHost, 0, 1);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Canvas,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            page.Controls.Add(content, 0, 2);

            StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0, 0, 14, 0);
            content.Controls.Add(grid, 0, 0);

            StyleDetails(details);
            details.Dock = DockStyle.Fill;
            details.Margin = new Padding(0);
            content.Controls.Add(details, 1, 0);

            BuildDetailsLayout(details);
        }

        private void BuildDetailsLayout(Panel details)
        {
            Label formTitle = FindControl<Label>("lblFormTitle");
            Label formId = FindControl<Label>("lblFormId");
            if (formTitle == null || formId == null) return;

            Control[] fields =
            {
                FindControl<TextBox>("txtFullName"), FindControl<TextBox>("txtUsername"),
                FindControl<TextBox>("txtEmail"), FindControl<ComboBox>("cboRole"),
                FindControl<ComboBox>("cboDepartment"), FindControl<ComboBox>("cboStatus"),
                FindControl<TextBox>("txtPassword"), FindControl<Button>("btnSave"),
                FindControl<Button>("btnCancel")
            };
            Label[] labels =
            {
                FindControl<Label>("lblFullName"), FindControl<Label>("lblUsername"),
                FindControl<Label>("lblEmail"), FindControl<Label>("lblRole"),
                FindControl<Label>("lblDepartment"), FindControl<Label>("lblStatus"),
                FindControl<Label>("lblNewPassword")
            };

            details.Controls.Clear();
            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 0,
                Padding = new Padding(18, 16, 18, 18),
                Margin = Padding.Empty
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            details.Controls.Add(form);

            var formHeading = new Panel { Height = 52, Dock = DockStyle.Top, Margin = Padding.Empty };
            formTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            formTitle.ForeColor = Ink;
            formTitle.Location = new Point(0, 0);
            formTitle.AutoSize = true;
            formId.Font = new Font("Segoe UI", 8.5F);
            formId.ForeColor = Muted;
            formId.Location = new Point(0, 29);
            formId.AutoSize = true;
            formHeading.Controls.Add(formTitle);
            formHeading.Controls.Add(formId);
            AddFormRow(form, formHeading);

            string[] captions = { "Full name", "Username", "Email address", "Role", "Department", "Account status", "New password" };
            for (int i = 0; i < labels.Length; i++)
            {
                Label label = labels[i];
                Control input = fields[i];
                if (label == null || input == null) continue;
                if (label.Parent != null) label.Parent.Controls.Remove(label);
                if (input.Parent != null) input.Parent.Controls.Remove(input);
                label.Text = captions[i];
                label.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(75, 85, 99);
                label.AutoSize = true;
                input.Font = new Font("Segoe UI", 9.5F);
                input.Margin = new Padding(0, 5, 0, 0);
                input.Width = 280;
                if (input is TextBox) ((TextBox)input).BorderStyle = BorderStyle.FixedSingle;
                AddFormRow(form, CreateField(label, input));
            }

            Button save = FindControl<Button>("btnSave");
            Button cancel = FindControl<Button>("btnCancel");
            var buttonRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 48,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 14, 0, 0)
            };
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            buttonRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            foreach (Button button in new[] { save, cancel })
            {
                if (button == null) continue;
                if (button.Parent != null) button.Parent.Controls.Remove(button);
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(0, 0, 8, 0);
                button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                StyleButton(button, button == save);
            }
            if (save != null) buttonRow.Controls.Add(save, 0, 0);
            if (cancel != null) buttonRow.Controls.Add(cancel, 1, 0);
            AddFormRow(form, buttonRow);
        }

        private static Control CreateField(Label label, Control input)
        {
            var field = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 10),
                Padding = Padding.Empty
            };
            field.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            field.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            input.Dock = DockStyle.Top;
            input.Height = 34;
            field.Controls.Add(label, 0, 0);
            field.Controls.Add(input, 0, 1);
            return field;
        }

        private static void AddFormRow(TableLayoutPanel form, Control control)
        {
            int row = form.RowCount++;
            form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Top;
            form.Controls.Add(control, 0, row);
        }

        private static void StyleButton(Button button, bool primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(29, 78, 216) : Color.FromArgb(239, 243, 249);
            button.Cursor = Cursors.Hand;
            button.BackColor = primary ? Blue : Color.White;
            button.ForeColor = primary ? Color.White : Ink;
            if (button.Name == "btnDelete")
            {
                button.ForeColor = Color.FromArgb(185, 28, 28);
                button.FlatAppearance.BorderColor = Color.FromArgb(252, 205, 205);
            }
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(235, 239, 244);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(75, 85, 99);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 4, 4);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 239, 255);
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 252);
            grid.RowTemplate.Height = 42;
            grid.ColumnHeadersHeight = 42;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void StyleDetails(Panel details)
        {
            details.BackColor = Color.White;
            details.BorderStyle = BorderStyle.None;
            details.AutoScroll = true;
            details.Padding = Padding.Empty;
            details.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, details.ClientRectangle,
                Border, ButtonBorderStyle.Solid);
        }

        private T FindControl<T>(string name) where T : Control
        {
            return FindControlRecursive<T>(this, name);
        }

        private static T FindControlRecursive<T>(Control parent, string name) where T : Control
        {
            foreach (Control child in parent.Controls)
            {
                if (child.Name == name && child is T) return (T)child;
                T nested = FindControlRecursive<T>(child, name);
                if (nested != null) return nested;
            }
            return null;
        }
    }
}
