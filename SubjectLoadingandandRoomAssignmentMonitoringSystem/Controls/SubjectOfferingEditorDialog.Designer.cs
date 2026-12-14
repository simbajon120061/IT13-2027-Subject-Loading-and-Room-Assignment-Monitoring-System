using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal partial class SubjectOfferingEditorDialog
    {
        private readonly ComboBox term = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly SearchableComboBox department = new SearchableComboBox();
        private readonly SearchableComboBox program = new SearchableComboBox();
        private readonly SearchableComboBox subject = new SearchableComboBox();
        private readonly ComboBox year = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly TextBox section = new TextBox();
        private readonly ComboBox blockSection = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        private readonly TextBox days = new TextBox
        {
            Text = "Mon,Wed,Fri"
        };
        private readonly DateTimePicker start = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "hh:mm tt",
            ShowUpDown = true,
            Value = System.DateTime.Today.AddHours(8)
        };
        private readonly DateTimePicker end = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "hh:mm tt",
            ShowUpDown = true,
            Value = System.DateTime.Today.AddHours(10)
        };
        private readonly SearchableComboBox room = new SearchableComboBox();
        private readonly NumericUpDown enrollment = new NumericUpDown
        {
            Minimum = 0,
            Maximum = 10000,
            Value = 40
        };
        private readonly DataGridView blocks = new DataGridView();
        private readonly Button addBlock = new Button
        {
            Text = "+ Add Block"
        };
        private readonly Button removeBlock = new Button
        {
            Text = "Remove Block"
        };
        private readonly Button editBlock = new Button
        {
            Text = "Edit Block"
        };
        private readonly Button save = new Button
        {
            Text = "Save Offering",
            BackColor = Color.FromArgb(0, 75, 69),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        private readonly Button cancelOffering = new Button
        {
            Text = "Cancel Offering"
        };
        private void InitializeComponent()
        {
            ClientSize = new Size(760, 640);
            Font = new Font("Segoe UI", 9F);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                ColumnCount = 4,
                RowCount = 11
            };
            for (int index = 0; index < 4; index++)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            for (int index = 0; index < 6; index++)
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, index % 2 == 0 ? 23 : 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            AddInput(layout, "Academic term (active term required)", term, 0, 0, 2);
            AddInput(layout, "Department - type to search", department, 2, 0, 2);
            AddInput(layout, "Program - type code or name", program, 0, 2, 2);
            AddInput(layout, "Subject - type code, title, or keyword", subject, 2, 2, 2);
            AddInput(layout, "Year level", year, 0, 4, 1);
            AddInput(layout, "Sections (comma-separated)", section, 1, 4, 3);
            year.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            var blockInputs = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 2
            };
            for (int index = 0; index < 6; index++)
                blockInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 6));
            blockInputs.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            blockInputs.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            string[] labels =
            {
                "Section",
                "Days",
                "Start",
                "End",
                "Room (optional)",
                "Students"
            };
            Control[] inputs =
            {
                blockSection,
                days,
                start,
                end,
                room,
                enrollment
            };
            for (int index = 0; index < inputs.Length; index++)
            {
                blockInputs.Controls.Add(new Label { Text = labels[index], Dock = DockStyle.Fill, AutoSize = false }, index, 0);
                inputs[index].Dock = DockStyle.Top;
                inputs[index].Margin = new Padding(0, 0, 8, 0);
                blockInputs.Controls.Add(inputs[index], index, 1);
            }

            layout.Controls.Add(blockInputs, 0, 6);
            layout.SetColumnSpan(blockInputs, 4);
            layout.SetRowSpan(blockInputs, 2);
            var blockActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false
            };
            addBlock.Size = new Size(110, 30);
            editBlock.Size = new Size(95, 30);
            removeBlock.Size = new Size(110, 30);
            blockActions.Controls.Add(addBlock);
            blockActions.Controls.Add(editBlock);
            blockActions.Controls.Add(removeBlock);
            blockActions.Controls.Add(new Label { Text = "Separate blocks support 2+1 hours.", AutoSize = true, Margin = new Padding(10, 8, 0, 0) });
            layout.Controls.Add(blockActions, 0, 8);
            layout.SetColumnSpan(blockActions, 4);
            blocks.Dock = DockStyle.Fill;
            blocks.AutoGenerateColumns = false;
            blocks.AllowUserToAddRows = false;
            blocks.AllowUserToDeleteRows = false;
            blocks.ReadOnly = true;
            blocks.RowHeadersVisible = false;
            blocks.MultiSelect = false;
            blocks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            blocks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            blocks.BackgroundColor = Color.White;
            blocks.RowTemplate.Height = 32;
            foreach (string header in new[]
            {
                "Section",
                "Days",
                "Time",
                "Room",
                "Students"
            }

            )
                blocks.Columns.Add(header, header);
            layout.Controls.Add(blocks, 0, 9);
            layout.SetColumnSpan(blocks, 4);
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            var close = new Button
            {
                Text = "Close",
                DialogResult = DialogResult.Cancel,
                Size = new Size(90, 34)
            };
            save.Size = new Size(140, 34);
            cancelOffering.Size = new Size(140, 34);
            buttons.Controls.Add(close);
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancelOffering);
            layout.Controls.Add(buttons, 0, 10);
            layout.SetColumnSpan(buttons, 4);
            Controls.Add(layout);
            CancelButton = close;
        }

        private static void AddInput(TableLayoutPanel layout, string label, Control input, int column, int row, int span)
        {
            var caption = new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                AutoSize = false
            };
            layout.Controls.Add(caption, column, row);
            layout.SetColumnSpan(caption, span);
            input.Dock = DockStyle.Top;
            input.Margin = new Padding(0, 0, 12, 6);
            layout.Controls.Add(input, column, row + 1);
            layout.SetColumnSpan(input, span);
        }
    }
}
