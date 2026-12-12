using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarRoomManagementControl
    {
        private TableLayoutPanel pageLayout;
        private RoundedPanel toolbarCard;
        private TableLayoutPanel toolbarLayout;
        private TextBox search;
        private ComboBox filter;
        private Button btnAddRoom;
        private RoundedPanel matrixCard;
        private TableLayoutPanel matrixLayout;
        private Panel matrixHeader;
        private Label matrixTitle;
        private Label legend;
        private DataGridView grid;
        private DataGridViewTextBoxColumn roomColumn;
        private DataGridViewTextBoxColumn capacityColumn;
        private DataGridViewTextBoxColumn slotOneColumn;
        private DataGridViewTextBoxColumn slotTwoColumn;
        private DataGridViewTextBoxColumn slotThreeColumn;
        private DataGridViewTextBoxColumn slotFourColumn;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.matrixCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.toolbarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.search = new System.Windows.Forms.TextBox();
            this.filter = new System.Windows.Forms.ComboBox();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.matrixLayout = new System.Windows.Forms.TableLayoutPanel();
            this.matrixHeader = new System.Windows.Forms.Panel();
            this.matrixTitle = new System.Windows.Forms.Label();
            this.legend = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.roomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.capacityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotOneColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotTwoColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotThreeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.slotFourColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pageLayout.SuspendLayout();
            this.toolbarLayout.SuspendLayout();
            this.matrixLayout.SuspendLayout();
            this.matrixHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.pageLayout.Controls.Add(this.matrixCard, 0, 2);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.Padding = new System.Windows.Forms.Padding(24);
            this.pageLayout.RowCount = 4;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 272F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.TabIndex = 0;
            // 
            // toolbarCard
            // 
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.toolbarCard.CornerRadius = 9;
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Location = new System.Drawing.Point(24, 24);
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.toolbarCard.Size = new System.Drawing.Size(1787, 68);
            this.toolbarCard.TabIndex = 0;
            this.toolbarCard.Controls.Add(this.toolbarLayout);
            // 
            // matrixCard
            // 
            this.matrixCard.BackColor = System.Drawing.Color.White;
            this.matrixCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.matrixCard.CornerRadius = 9;
            this.matrixCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.matrixCard.Location = new System.Drawing.Point(24, 116);
            this.matrixCard.Margin = new System.Windows.Forms.Padding(0);
            this.matrixCard.Name = "matrixCard";
            this.matrixCard.Size = new System.Drawing.Size(1787, 272);
            this.matrixCard.TabIndex = 1;
            this.matrixCard.Controls.Add(this.matrixLayout);
            // 
            // toolbarLayout
            // 
            this.toolbarLayout.ColumnCount = 4;
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.toolbarLayout.BackColor = System.Drawing.Color.White;
            this.toolbarLayout.Controls.Add(this.search, 0, 0);
            this.toolbarLayout.Controls.Add(this.filter, 1, 0);
            this.toolbarLayout.Controls.Add(this.btnAddRoom, 3, 0);
            this.toolbarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarLayout.Location = new System.Drawing.Point(16, 15);
            this.toolbarLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarLayout.Name = "toolbarLayout";
            this.toolbarLayout.RowCount = 1;
            this.toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.Size = new System.Drawing.Size(1755, 38);
            this.toolbarLayout.TabIndex = 0;
            // 
            // search
            // 
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(119)))), ((int)(((byte)(117)))));
            this.search.Location = new System.Drawing.Point(0, 0);
            this.search.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(228, 27);
            this.search.TabIndex = 0;
            this.search.Text = "Search room code or building...";
            // 
            // filter
            // 
            this.filter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.filter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.filter.Items.AddRange(new object[] {
            "All Room Types",
            "Lecture",
            "Computer Lab",
            "Hardware Lab"});
            this.filter.Location = new System.Drawing.Point(240, 0);
            this.filter.Margin = new System.Windows.Forms.Padding(0);
            this.filter.Name = "filter";
            this.filter.Size = new System.Drawing.Size(190, 28);
            this.filter.TabIndex = 1;
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(69)))), ((int)(((byte)(65)))));
            this.btnAddRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddRoom.FlatAppearance.BorderSize = 0;
            this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRoom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAddRoom.ForeColor = System.Drawing.Color.White;
            this.btnAddRoom.Location = new System.Drawing.Point(1635, 0);
            this.btnAddRoom.Margin = new System.Windows.Forms.Padding(0);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(120, 38);
            this.btnAddRoom.TabIndex = 2;
            this.btnAddRoom.Text = "+   Add Room";
            this.btnAddRoom.UseVisualStyleBackColor = false;
            // 
            // matrixLayout
            // 
            this.matrixLayout.ColumnCount = 1;
            this.matrixLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.matrixLayout.BackColor = System.Drawing.Color.White;
            this.matrixLayout.Controls.Add(this.matrixHeader, 0, 0);
            this.matrixLayout.Controls.Add(this.grid, 0, 1);
            this.matrixLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.matrixLayout.Location = new System.Drawing.Point(0, 0);
            this.matrixLayout.Margin = new System.Windows.Forms.Padding(0);
            this.matrixLayout.Name = "matrixLayout";
            this.matrixLayout.RowCount = 2;
            this.matrixLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.matrixLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.matrixLayout.Size = new System.Drawing.Size(1787, 272);
            this.matrixLayout.TabIndex = 0;
            // 
            // matrixHeader
            // 
            this.matrixHeader.BackColor = System.Drawing.Color.White;
            this.matrixHeader.Controls.Add(this.matrixTitle);
            this.matrixHeader.Controls.Add(this.legend);
            this.matrixHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.matrixHeader.Location = new System.Drawing.Point(0, 0);
            this.matrixHeader.Margin = new System.Windows.Forms.Padding(0);
            this.matrixHeader.Name = "matrixHeader";
            this.matrixHeader.Size = new System.Drawing.Size(1787, 52);
            this.matrixHeader.TabIndex = 0;
            // 
            // matrixTitle
            // 
            this.matrixTitle.AutoSize = true;
            this.matrixTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.matrixTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.matrixTitle.Location = new System.Drawing.Point(20, 15);
            this.matrixTitle.Name = "matrixTitle";
            this.matrixTitle.Size = new System.Drawing.Size(339, 23);
            this.matrixTitle.TabIndex = 0;
            this.matrixTitle.Text = "Daily Room Availability Matrix (Monday)";
            // 
            // legend
            // 
            this.legend.Dock = System.Windows.Forms.DockStyle.Right;
            this.legend.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.legend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.legend.Location = new System.Drawing.Point(1547, 0);
            this.legend.Name = "legend";
            this.legend.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.legend.Size = new System.Drawing.Size(240, 52);
            this.legend.TabIndex = 1;
            this.legend.Text = "Green = Open  ·  Gray = Occupied";
            this.legend.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.ColumnHeadersHeight = 40;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.roomColumn,
            this.capacityColumn,
            this.slotOneColumn,
            this.slotTwoColumn,
            this.slotThreeColumn,
            this.slotFourColumn});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(218)))));
            this.grid.Location = new System.Drawing.Point(0, 52);
            this.grid.Margin = new System.Windows.Forms.Padding(0);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 58;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1787, 220);
            this.grid.TabIndex = 1;
            // 
            // roomColumn
            // 
            this.roomColumn.DataPropertyName = "RoomName";
            this.roomColumn.FillWeight = 175F;
            this.roomColumn.HeaderText = "Room & Type";
            this.roomColumn.MinimumWidth = 140;
            this.roomColumn.Name = "roomColumn";
            this.roomColumn.ReadOnly = true;
            // 
            // capacityColumn
            // 
            this.capacityColumn.DataPropertyName = "CapacityText";
            this.capacityColumn.FillWeight = 90F;
            this.capacityColumn.HeaderText = "Capacity";
            this.capacityColumn.MinimumWidth = 82;
            this.capacityColumn.Name = "capacityColumn";
            this.capacityColumn.ReadOnly = true;
            // 
            // slotOneColumn
            // 
            this.slotOneColumn.DataPropertyName = "SlotOne";
            this.slotOneColumn.FillWeight = 110F;
            this.slotOneColumn.HeaderText = "08:00–09:30";
            this.slotOneColumn.MinimumWidth = 94;
            this.slotOneColumn.Name = "slotOneColumn";
            this.slotOneColumn.ReadOnly = true;
            // 
            // slotTwoColumn
            // 
            this.slotTwoColumn.DataPropertyName = "SlotTwo";
            this.slotTwoColumn.FillWeight = 110F;
            this.slotTwoColumn.HeaderText = "10:00–11:30";
            this.slotTwoColumn.MinimumWidth = 94;
            this.slotTwoColumn.Name = "slotTwoColumn";
            this.slotTwoColumn.ReadOnly = true;
            // 
            // slotThreeColumn
            // 
            this.slotThreeColumn.DataPropertyName = "SlotThree";
            this.slotThreeColumn.FillWeight = 110F;
            this.slotThreeColumn.HeaderText = "01:00–02:30";
            this.slotThreeColumn.MinimumWidth = 94;
            this.slotThreeColumn.Name = "slotThreeColumn";
            this.slotThreeColumn.ReadOnly = true;
            // 
            // slotFourColumn
            // 
            this.slotFourColumn.DataPropertyName = "SlotFour";
            this.slotFourColumn.FillWeight = 110F;
            this.slotFourColumn.HeaderText = "03:00–04:30";
            this.slotFourColumn.MinimumWidth = 94;
            this.slotFourColumn.Name = "slotFourColumn";
            this.slotFourColumn.ReadOnly = true;
            // 
            // RegistrarRoomManagementControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarRoomManagementControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.ResumeLayout(false);
            this.toolbarLayout.ResumeLayout(false);
            this.toolbarLayout.PerformLayout();
            this.matrixLayout.ResumeLayout(false);
            this.matrixHeader.ResumeLayout(false);
            this.matrixHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
