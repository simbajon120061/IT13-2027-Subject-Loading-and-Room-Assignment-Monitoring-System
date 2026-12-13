using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarScheduleManagementControl
    {
        private TableLayoutPanel pageLayout;
        private TableLayoutPanel splitLayout;
        private TableLayoutPanel toolbarLayout;
        private TableLayoutPanel timetableLayout;
        private RoundedPanel scheduleHost;
        private RoundedPanel toolbarCard;
        private RoundedPanel timetableCard;
        private RoundedPanel conflictsCard;
        private Panel sectionPickerHost;
        private ComboBox sectionPicker;
        private Button btnWeekly;
        private Button btnMaster;
        private Button btnCheckConflicts;
        private Button btnPublish;
        private Label timetableTitle;
        private Label timetableStatus;
        private Label conflictTitle;
        private Label conflictCount;
        private Label conflictEmpty;
        private FlowLayoutPanel conflictList;
        private DataGridView masterList;
        private DataGridViewTextBoxColumn codeColumn;
        private DataGridViewTextBoxColumn classColumn;
        private DataGridViewTextBoxColumn facultyColumn;
        private DataGridViewTextBoxColumn daysColumn;
        private DataGridViewTextBoxColumn timeColumn;
        private DataGridViewTextBoxColumn roomColumn;
        private DataGridViewTextBoxColumn statusColumn;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.toolbarLayout = new System.Windows.Forms.TableLayoutPanel();
            this.sectionPickerHost = new System.Windows.Forms.Panel();
            this.sectionPicker = new System.Windows.Forms.ComboBox();
            this.btnCheckConflicts = new System.Windows.Forms.Button();
            this.btnPublish = new System.Windows.Forms.Button();
            this.splitLayout = new System.Windows.Forms.TableLayoutPanel();
            this.timetableCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.timetableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.scheduleHost = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.masterList = new System.Windows.Forms.DataGridView();
            this.codeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.classColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.facultyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.daysColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.conflictsCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.conflictList = new System.Windows.Forms.FlowLayoutPanel();
            this.conflictEmpty = new System.Windows.Forms.Label();
            this.conflictCount = new System.Windows.Forms.Label();
            this.conflictTitle = new System.Windows.Forms.Label();
            this.btnWeekly = new System.Windows.Forms.Button();
            this.btnMaster = new System.Windows.Forms.Button();
            this.timetableTitle = new System.Windows.Forms.Label();
            this.timetableStatus = new System.Windows.Forms.Label();
            this.pageLayout.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            this.toolbarLayout.SuspendLayout();
            this.sectionPickerHost.SuspendLayout();
            this.splitLayout.SuspendLayout();
            this.timetableCard.SuspendLayout();
            this.timetableLayout.SuspendLayout();
            this.scheduleHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.masterList)).BeginInit();
            this.conflictsCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.pageLayout.Controls.Add(this.splitLayout, 0, 1);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.RowCount = 2;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1629, 711);
            this.pageLayout.TabIndex = 0;
            // 
            // toolbarCard
            // 
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.toolbarCard.Controls.Add(this.toolbarLayout);
            this.toolbarCard.CornerRadius = 9;
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Location = new System.Drawing.Point(0, 0);
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.toolbarCard.Size = new System.Drawing.Size(1629, 68);
            this.toolbarCard.TabIndex = 0;
            // 
            // toolbarLayout
            // 
            this.toolbarLayout.ColumnCount = 5;
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 232F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 164F));
            this.toolbarLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 166F));
            this.toolbarLayout.Controls.Add(this.sectionPickerHost, 0, 0);
            this.toolbarLayout.Controls.Add(this.btnCheckConflicts, 3, 0);
            this.toolbarLayout.Controls.Add(this.btnPublish, 4, 0);
            this.toolbarLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarLayout.Location = new System.Drawing.Point(14, 10);
            this.toolbarLayout.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarLayout.Name = "toolbarLayout";
            this.toolbarLayout.RowCount = 1;
            this.toolbarLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarLayout.Size = new System.Drawing.Size(1601, 48);
            this.toolbarLayout.TabIndex = 0;
            // 
            // sectionPickerHost
            // 
            this.sectionPickerHost.BackColor = System.Drawing.Color.White;
            this.sectionPickerHost.Controls.Add(this.sectionPicker);
            this.sectionPickerHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sectionPickerHost.Location = new System.Drawing.Point(2, 4);
            this.sectionPickerHost.Margin = new System.Windows.Forms.Padding(2, 4, 4, 4);
            this.sectionPickerHost.Name = "sectionPickerHost";
            this.sectionPickerHost.Size = new System.Drawing.Size(226, 40);
            this.sectionPickerHost.TabIndex = 0;
            // 
            // sectionPicker
            // 
            this.sectionPicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.sectionPicker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sectionPicker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sectionPicker.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sectionPicker.IntegralHeight = false;
            this.sectionPicker.Location = new System.Drawing.Point(0, -30);
            this.sectionPicker.Margin = new System.Windows.Forms.Padding(0);
            this.sectionPicker.Name = "sectionPicker";
            this.sectionPicker.Size = new System.Drawing.Size(254, 28);
            this.sectionPicker.TabIndex = 0;
            // 
            // btnCheckConflicts
            // 
            this.btnCheckConflicts.Location = new System.Drawing.Point(1279, 4);
            this.btnCheckConflicts.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.btnCheckConflicts.Name = "btnCheckConflicts";
            this.btnCheckConflicts.Size = new System.Drawing.Size(75, 23);
            this.btnCheckConflicts.TabIndex = 1;
            // 
            // btnPublish
            // 
            this.btnPublish.Location = new System.Drawing.Point(1435, 4);
            this.btnPublish.Margin = new System.Windows.Forms.Padding(0, 4, 2, 4);
            this.btnPublish.Name = "btnPublish";
            this.btnPublish.Size = new System.Drawing.Size(75, 23);
            this.btnPublish.TabIndex = 2;
            // 
            // splitLayout
            // 
            this.splitLayout.ColumnCount = 2;
            this.splitLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
            this.splitLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.splitLayout.Controls.Add(this.timetableCard, 0, 0);
            this.splitLayout.Controls.Add(this.conflictsCard, 1, 0);
            this.splitLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitLayout.Location = new System.Drawing.Point(0, 86);
            this.splitLayout.Margin = new System.Windows.Forms.Padding(0);
            this.splitLayout.Name = "splitLayout";
            this.splitLayout.RowCount = 1;
            this.splitLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.splitLayout.Size = new System.Drawing.Size(1629, 500);
            this.splitLayout.TabIndex = 1;
            // 
            // timetableCard
            // 
            this.timetableCard.BackColor = System.Drawing.Color.White;
            this.timetableCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(169)))), ((int)(((byte)(162)))));
            this.timetableCard.Controls.Add(this.timetableLayout);
            this.timetableCard.CornerRadius = 11;
            this.timetableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.timetableCard.Location = new System.Drawing.Point(0, 0);
            this.timetableCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.timetableCard.Name = "timetableCard";
            this.timetableCard.Padding = new System.Windows.Forms.Padding(4);
            this.timetableCard.Size = new System.Drawing.Size(1063, 500);
            this.timetableCard.TabIndex = 0;
            // 
            // timetableLayout
            // 
            this.timetableLayout.ColumnCount = 1;
            this.timetableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.timetableLayout.Controls.Add(this.scheduleHost, 0, 1);
            this.timetableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.timetableLayout.Location = new System.Drawing.Point(4, 4);
            this.timetableLayout.Margin = new System.Windows.Forms.Padding(0);
            this.timetableLayout.Name = "timetableLayout";
            this.timetableLayout.RowCount = 2;
            this.timetableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.timetableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.timetableLayout.Size = new System.Drawing.Size(1055, 492);
            this.timetableLayout.TabIndex = 0;
            // 
            // scheduleHost
            // 
            this.scheduleHost.BackColor = System.Drawing.Color.White;
            this.scheduleHost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(190)))), ((int)(((byte)(185)))));
            this.scheduleHost.Controls.Add(this.masterList);
            this.scheduleHost.CornerRadius = 8;
            this.scheduleHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduleHost.Location = new System.Drawing.Point(16, 52);
            this.scheduleHost.Margin = new System.Windows.Forms.Padding(16, 0, 16, 16);
            this.scheduleHost.Name = "scheduleHost";
            this.scheduleHost.Padding = new System.Windows.Forms.Padding(3);
            this.scheduleHost.Size = new System.Drawing.Size(1023, 424);
            this.scheduleHost.TabIndex = 0;
            // 
            // masterList
            // 
            this.masterList.AllowUserToAddRows = false;
            this.masterList.AllowUserToDeleteRows = false;
            this.masterList.AllowUserToResizeRows = false;
            this.masterList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.masterList.BackgroundColor = System.Drawing.Color.White;
            this.masterList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.masterList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.masterList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.masterList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.masterList.ColumnHeadersHeight = 40;
            this.masterList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.codeColumn,
            this.classColumn,
            this.facultyColumn,
            this.daysColumn,
            this.timeColumn,
            this.roomColumn,
            this.statusColumn});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.masterList.DefaultCellStyle = dataGridViewCellStyle2;
            this.masterList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.masterList.EnableHeadersVisualStyles = false;
            this.masterList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(220)))), ((int)(((byte)(218)))));
            this.masterList.Location = new System.Drawing.Point(3, 3);
            this.masterList.Margin = new System.Windows.Forms.Padding(0);
            this.masterList.MultiSelect = false;
            this.masterList.Name = "masterList";
            this.masterList.ReadOnly = true;
            this.masterList.RowHeadersVisible = false;
            this.masterList.RowHeadersWidth = 51;
            this.masterList.RowTemplate.Height = 44;
            this.masterList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.masterList.Size = new System.Drawing.Size(1017, 418);
            this.masterList.TabIndex = 0;
            this.masterList.Visible = false;
            // 
            // codeColumn
            // 
            this.codeColumn.MinimumWidth = 6;
            this.codeColumn.Name = "codeColumn";
            this.codeColumn.ReadOnly = true;
            // 
            // classColumn
            // 
            this.classColumn.MinimumWidth = 6;
            this.classColumn.Name = "classColumn";
            this.classColumn.ReadOnly = true;
            // 
            // facultyColumn
            // 
            this.facultyColumn.MinimumWidth = 6;
            this.facultyColumn.Name = "facultyColumn";
            this.facultyColumn.ReadOnly = true;
            // 
            // daysColumn
            // 
            this.daysColumn.MinimumWidth = 6;
            this.daysColumn.Name = "daysColumn";
            this.daysColumn.ReadOnly = true;
            // 
            // timeColumn
            // 
            this.timeColumn.MinimumWidth = 6;
            this.timeColumn.Name = "timeColumn";
            this.timeColumn.ReadOnly = true;
            // 
            // roomColumn
            // 
            this.roomColumn.MinimumWidth = 6;
            this.roomColumn.Name = "roomColumn";
            this.roomColumn.ReadOnly = true;
            // 
            // statusColumn
            // 
            this.statusColumn.MinimumWidth = 6;
            this.statusColumn.Name = "statusColumn";
            this.statusColumn.ReadOnly = true;
            // 
            // conflictsCard
            // 
            this.conflictsCard.BackColor = System.Drawing.Color.White;
            this.conflictsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.conflictsCard.Controls.Add(this.conflictList);
            this.conflictsCard.Controls.Add(this.conflictEmpty);
            this.conflictsCard.Controls.Add(this.conflictCount);
            this.conflictsCard.Controls.Add(this.conflictTitle);
            this.conflictsCard.CornerRadius = 9;
            this.conflictsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.conflictsCard.Location = new System.Drawing.Point(1087, 0);
            this.conflictsCard.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.conflictsCard.Name = "conflictsCard";
            this.conflictsCard.Padding = new System.Windows.Forms.Padding(18, 16, 18, 16);
            this.conflictsCard.Size = new System.Drawing.Size(542, 500);
            this.conflictsCard.TabIndex = 1;
            // 
            // conflictList
            // 
            this.conflictList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.conflictList.AutoScroll = true;
            this.conflictList.BackColor = System.Drawing.Color.White;
            this.conflictList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.conflictList.Location = new System.Drawing.Point(18, 58);
            this.conflictList.Margin = new System.Windows.Forms.Padding(0);
            this.conflictList.Name = "conflictList";
            this.conflictList.Size = new System.Drawing.Size(612, 800);
            this.conflictList.TabIndex = 0;
            this.conflictList.Visible = false;
            this.conflictList.WrapContents = false;
            // 
            // conflictEmpty
            // 
            this.conflictEmpty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.conflictEmpty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.conflictEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.conflictEmpty.Location = new System.Drawing.Point(18, 64);
            this.conflictEmpty.Name = "conflictEmpty";
            this.conflictEmpty.Size = new System.Drawing.Size(612, 62);
            this.conflictEmpty.TabIndex = 1;
            this.conflictEmpty.Text = "No conflicts detected for this section.";
            this.conflictEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // conflictCount
            // 
            this.conflictCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.conflictCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.conflictCount.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.conflictCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.conflictCount.Location = new System.Drawing.Point(554, 16);
            this.conflictCount.Name = "conflictCount";
            this.conflictCount.Size = new System.Drawing.Size(66, 24);
            this.conflictCount.TabIndex = 2;
            this.conflictCount.Text = "0 Active";
            this.conflictCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // conflictTitle
            // 
            this.conflictTitle.AutoSize = true;
            this.conflictTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.conflictTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.conflictTitle.Location = new System.Drawing.Point(18, 17);
            this.conflictTitle.Name = "conflictTitle";
            this.conflictTitle.Size = new System.Drawing.Size(173, 25);
            this.conflictTitle.TabIndex = 3;
            this.conflictTitle.Text = "Detected Conflicts";
            // 
            // btnWeekly
            // 
            this.btnWeekly.Location = new System.Drawing.Point(0, 0);
            this.btnWeekly.Name = "btnWeekly";
            this.btnWeekly.Size = new System.Drawing.Size(75, 23);
            this.btnWeekly.TabIndex = 0;
            // 
            // btnMaster
            // 
            this.btnMaster.Location = new System.Drawing.Point(0, 0);
            this.btnMaster.Name = "btnMaster";
            this.btnMaster.Size = new System.Drawing.Size(75, 23);
            this.btnMaster.TabIndex = 0;
            // 
            // timetableTitle
            // 
            this.timetableTitle.Location = new System.Drawing.Point(0, 0);
            this.timetableTitle.Name = "timetableTitle";
            this.timetableTitle.Size = new System.Drawing.Size(100, 23);
            this.timetableTitle.TabIndex = 0;
            // 
            // timetableStatus
            // 
            this.timetableStatus.Location = new System.Drawing.Point(0, 0);
            this.timetableStatus.Name = "timetableStatus";
            this.timetableStatus.Size = new System.Drawing.Size(100, 23);
            this.timetableStatus.TabIndex = 0;
            // 
            // RegistrarScheduleManagementControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarScheduleManagementControl";
            this.Size = new System.Drawing.Size(1629, 711);
            this.pageLayout.ResumeLayout(false);
            this.toolbarCard.ResumeLayout(false);
            this.toolbarLayout.ResumeLayout(false);
            this.sectionPickerHost.ResumeLayout(false);
            this.splitLayout.ResumeLayout(false);
            this.timetableCard.ResumeLayout(false);
            this.timetableLayout.ResumeLayout(false);
            this.scheduleHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.masterList)).EndInit();
            this.conflictsCard.ResumeLayout(false);
            this.conflictsCard.PerformLayout();
            this.ResumeLayout(false);

        }

        private Control CreateViewSelector()
        {
            var selector = new RoundedPanel();
            selector.BackColor = Color.FromArgb(241, 244, 243);
            selector.BorderColor = Color.FromArgb(160, 184, 179);
            selector.CornerRadius = 15;
            selector.Anchor = AnchorStyles.Left;
            selector.Size = new Size(198, 40);
            selector.Margin = new Padding(12, 0, 0, 0);
            selector.Padding = new Padding(3);

            var buttons = new TableLayoutPanel();
            buttons.BackColor = selector.BackColor;
            buttons.Dock = DockStyle.Fill;
            buttons.ColumnCount = 2;
            buttons.RowCount = 1;
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            buttons.Margin = Padding.Empty;
            buttons.Padding = Padding.Empty;
            buttons.Controls.Add(this.btnWeekly, 0, 0);
            buttons.Controls.Add(this.btnMaster, 1, 0);
            selector.Controls.Add(buttons);

            this.StyleModeButton(this.btnWeekly, "Weekly Grid", true);
            this.btnWeekly.Name = "btnWeekly";
            this.StyleModeButton(this.btnMaster, "Master List", false);
            this.btnWeekly.Dock = DockStyle.Fill;
            this.btnMaster.Dock = DockStyle.Fill;
            this.btnWeekly.Margin = new Padding(0, 0, 2, 0);
            this.btnMaster.Margin = new Padding(2, 0, 0, 0);
            this.btnMaster.Name = "btnMaster";
            return selector;
        }

        private void StyleModeButton(Button button, string text, bool selected)
        {
            button.BackColor = selected ? Color.FromArgb(0, 75, 69) : Color.White;
            button.FlatAppearance.BorderColor = selected
                ? Color.FromArgb(73, 138, 131) : Color.FromArgb(158, 182, 177);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = selected
                ? Color.FromArgb(0, 75, 69) : Color.FromArgb(232, 239, 237);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            button.ForeColor = selected ? Color.White : Color.FromArgb(62, 73, 71);
            button.Margin = Padding.Empty;
            button.Size = new Size(91, 32);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
        }

        private void StyleToolbarButton(Button button, string text, bool primary)
        {
            button.BackColor = primary ? Color.FromArgb(0, 75, 69) : Color.White;
            button.FlatAppearance.BorderColor = Color.FromArgb(113, 153, 146);
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.MouseOverBackColor = primary
                ? Color.FromArgb(0, 87, 80) : Color.FromArgb(239, 245, 243);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            button.ForeColor = primary ? Color.White : Color.FromArgb(31, 40, 39);
            button.Dock = DockStyle.Fill;
            button.Text = text;
            button.UseVisualStyleBackColor = false;
        }

        private Control CreateTimetableHeader()
        {
            var header = new TableLayoutPanel();
            header.ColumnCount = 2;
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            header.Dock = DockStyle.Fill;
            header.Margin = Padding.Empty;
            header.Padding = new Padding(18, 0, 18, 0);
            header.RowCount = 1;
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            header.Controls.Add(this.timetableTitle, 0, 0);
            header.Controls.Add(this.timetableStatus, 1, 0);

            this.timetableTitle.AutoSize = true;
            this.timetableTitle.Dock = DockStyle.Fill;
            this.timetableTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.timetableTitle.ForeColor = Color.FromArgb(31, 40, 39);
            this.timetableTitle.Name = "timetableTitle";
            this.timetableTitle.Text = "Weekly Timetable";
            this.timetableTitle.TextAlign = ContentAlignment.MiddleLeft;

            this.timetableStatus.AutoSize = true;
            this.timetableStatus.Dock = DockStyle.Fill;
            this.timetableStatus.Font = new Font("Segoe UI", 8F);
            this.timetableStatus.ForeColor = Color.FromArgb(77, 91, 89);
            this.timetableStatus.Name = "timetableStatus";
            this.timetableStatus.Text = "Draft Mode";
            this.timetableStatus.TextAlign = ContentAlignment.MiddleRight;
            return header;
        }

        private static void ConfigureColumn(DataGridViewTextBoxColumn column, string header, string property, float weight, int minimumWidth)
        {
            column.DataPropertyName = property;
            column.FillWeight = weight;
            column.HeaderText = header;
            column.MinimumWidth = minimumWidth;
            column.Name = property + "Column";
            column.ReadOnly = true;
        }
    }
}
