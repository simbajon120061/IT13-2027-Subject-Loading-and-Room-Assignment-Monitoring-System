using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal sealed partial class UnassignedClassPickerDialog
    {
        private IContainer components;
        private TextBox txtSearch;
        private DataGridView classGrid;
        private Label lblFaculty, lblCount, emptyMessage;
        private Label lblSelectedSubject, lblSelectedSection, lblSelectedMeetings, lblSelectedRoom;
        private Button btnAssign, btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            Text = "Assign Class to Faculty";
            Name = "UnassignedClassPickerDialog";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1040, 720);
            MinimumSize = new Size(880, 600);
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(247, 249, 247);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 6 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            header.Controls.Add(new Label { Text = "Assign a Class", Dock = DockStyle.Fill, Margin = Padding.Empty, Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(28, 36, 35) }, 0, 0);
            lblFaculty = new Label { Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 75, 69) };
            header.Controls.Add(lblFaculty, 0, 1);
            header.Controls.Add(new Label { Text = "Only classes that fit this faculty member's schedule are listed. Search by subject, section, day, or room.", Dock = DockStyle.Fill, Margin = Padding.Empty, ForeColor = Color.FromArgb(77, 91, 89) }, 0, 2);
            var search = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
            search.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
            search.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            search.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            search.Controls.Add(new Label { Text = "Search", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, 0, 8) }, 0, 0);
            txtSearch = new TextBox { Name = "txtSearch", Dock = DockStyle.Fill, Margin = new Padding(0, 5, 12, 8), TabIndex = 0, AccessibleName = "Search unassigned classes" };
            lblCount = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(77, 91, 89), Margin = new Padding(0, 0, 0, 8) };
            search.Controls.Add(txtSearch, 1, 0);
            search.Controls.Add(lblCount, 2, 0);
            var listCard = new RoundedPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(10), BackColor = Color.White };
            classGrid = new DataGridView
            {
                Name = "classGrid", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, RowHeadersVisible = false,
                MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(216, 226, 223), EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 38, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                TabIndex = 1
            };
            classGrid.DefaultCellStyle.Padding = new Padding(8, 9, 8, 9);
            classGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            classGrid.DefaultCellStyle.ForeColor = Color.FromArgb(31, 40, 39);
            classGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 237, 232);
            classGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 69, 65);
            classGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 249);
            classGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 245, 243);
            classGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 69, 65);
            classGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            classGrid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            classGrid.RowTemplate.MinimumHeight = 62;
            classGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Subject", HeaderText = "Subject", FillWeight = 34, MinimumWidth = 220 });
            classGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Section", HeaderText = "Section", FillWeight = 18, MinimumWidth = 125 });
            classGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Meetings", HeaderText = "Days and time", FillWeight = 30, MinimumWidth = 250 });
            classGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Room", HeaderText = "Room", FillWeight = 18, MinimumWidth = 120 });
            emptyMessage = new Label { Text = "No matching classes. Try another subject, section, day, or room.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(77, 91, 89), Visible = false };
            listCard.Controls.Add(classGrid);
            listCard.Controls.Add(emptyMessage);
            var selectionCard = new RoundedPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(12, 8, 12, 8), BackColor = Color.White };
            var details = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Margin = Padding.Empty };
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            lblSelectedSubject = new Label { Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 75, 69) };
            lblSelectedSection = new Label { Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true };
            lblSelectedRoom = new Label { Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true };
            lblSelectedMeetings = new Label { Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true, ForeColor = Color.FromArgb(77, 91, 89) };
            details.Controls.Add(lblSelectedSubject, 0, 0);
            details.SetColumnSpan(lblSelectedSubject, 2);
            details.Controls.Add(lblSelectedSection, 0, 1);
            details.Controls.Add(lblSelectedRoom, 1, 1);
            details.Controls.Add(lblSelectedMeetings, 0, 2);
            details.SetColumnSpan(lblSelectedMeetings, 2);
            selectionCard.Controls.Add(details);
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Margin = Padding.Empty, Padding = new Padding(0, 10, 0, 0) };
            btnAssign = AdminPageStyle.Button("Assign Class", true);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(144, 36);
            btnAssign.TabIndex = 2;
            btnAssign.Margin = new Padding(8, 0, 0, 0);
            btnCancel = AdminPageStyle.Button("Cancel");
            btnCancel.Size = new Size(96, 36);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.TabIndex = 3;
            btnCancel.Margin = Padding.Empty;
            actions.Controls.Add(btnAssign);
            actions.Controls.Add(btnCancel);
            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(search, 0, 1);
            layout.Controls.Add(listCard, 0, 2);
            layout.Controls.Add(selectionCard, 0, 4);
            layout.Controls.Add(actions, 0, 5);
            Controls.Add(layout);
            AcceptButton = btnAssign;
            CancelButton = btnCancel;
        }
    }
}
