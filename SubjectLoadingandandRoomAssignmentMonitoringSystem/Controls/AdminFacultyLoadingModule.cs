using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class AdminFacultyLoadingModule : UserControl
    {
        private readonly UserRepository userRepository =
            new UserRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository =
            new ScheduleRepository(DbConnectionFactory.Default);
        private readonly SubjectRepository subjectRepository =
            new SubjectRepository(DbConnectionFactory.Default);
        private readonly FacultyLoadRepository facultyLoadRepository =
            new FacultyLoadRepository(DbConnectionFactory.Default);
        private List<User> faculty = new List<User>();
        private List<Department> departments = new List<Department>();
        private bool loading;

        private readonly Panel pnlLoadTrack = new Panel();
        private readonly Panel pnlLoadFill = new Panel();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        public AdminFacultyLoadingModule()
        {
            InitializeComponent();
            ConfigureControls();
            WireEvents();
            Load += AdminFacultyLoadingModule_Load;
            SizeChanged += (s, e) => LayoutToolbar();
        }

        private void LayoutToolbar()
        {
            Control bar = btnClear.Parent;          // the white toolbar panel
            Control details = lblName.Parent;       // the white details panel on the right
            if (bar == null || bar == this || details == null) return;

            // Stretch the toolbar so its right edge lines up with the details panel
            if (details.Parent == bar.Parent)
                bar.Width = details.Right - bar.Left;
            bar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Put the buttons in the right corner, vertically centered
            const int padding = 14;
            const int gap = 8;
            int top = (bar.ClientSize.Height - btnClear.Height) / 2;
            btnSetMaxLoad.Location = new Point(bar.ClientSize.Width - padding - btnSetMaxLoad.Width, top);
            btnAssign.Location = new Point(btnSetMaxLoad.Left - gap - btnAssign.Width, top);
            btnClear.Location = new Point(btnAssign.Left - gap - btnClear.Width, top);

            btnSetMaxLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAssign.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private static void SetHint(TextBox box, string text)
        {
            if (box.IsHandleCreated) SendMessage(box.Handle, 0x1501, 1, text);
            else box.HandleCreated += (s, e) => SendMessage(box.Handle, 0x1501, 1, text);
        }

        private void StyleGrid()
        {
            DGList.BackgroundColor = Color.White;
            DGList.BorderStyle = BorderStyle.FixedSingle;
            DGList.GridColor = Color.FromArgb(229, 231, 235);
            DGList.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            DGList.EnableHeadersVisualStyles = false;
            DGList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            DGList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            DGList.ColumnHeadersHeight = 42;
            DGList.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            DGList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            DGList.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(24, 39, 61);
            DGList.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            DGList.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            DGList.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);

            DGList.RowTemplate.Height = 44;
            DGList.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            DGList.DefaultCellStyle.BackColor = Color.White;
            DGList.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
            DGList.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            DGList.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            DGList.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 39, 61);
            DGList.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
        }

        private void StyleToolbarButtons()
        {
            Button[] buttons = { btnClear, btnAssign, btnSetMaxLoad };
            int right = btnSetMaxLoad.Right;
            int top = btnClear.Top;
            foreach (Button b in buttons)
            {
                b.AutoSize = false;
                b.Size = new Size(100, 32);
                b.Font = new Font("Segoe UI", 9F);
                b.Top = top;
            }
            btnSetMaxLoad.Left = right - btnSetMaxLoad.Width;
            btnAssign.Left = btnSetMaxLoad.Left - 8 - btnAssign.Width;
            btnClear.Left = btnAssign.Left - 8 - btnClear.Width;
        }

        private void StyleDetailsPanel()
        {
            // Name + subtitle
            lblName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(24, 39, 61);
            lblName.AutoSize = false;
            lblName.AutoEllipsis = true;
            lblName.Width = Math.Max(150, lblName.Parent.ClientSize.Width - lblName.Left * 2);
            lblName.Height = 28;
            lblSubject.Font = new Font("Segoe UI", 9F);
            lblSubject.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubject.AutoSize = false;
            lblSubject.AutoEllipsis = true;
            lblSubject.Width = lblName.Width;

            // Captions (gray, small) and values (dark, semibold)
            foreach (Label caption in new[] { lblSubject1, lblSubject2, lblSubject3, lblSubject4 })
            {
                caption.Font = new Font("Segoe UI", 8.5F);
                caption.ForeColor = Color.FromArgb(107, 114, 128);
            }
            foreach (Label value in new[] { lblSchedule1, lblSchedule2, lblSchedule3, lblSchedule4 })
            {
                value.Font = new Font("Segoe UI Semibold", 11F);
                value.ForeColor = Color.FromArgb(24, 39, 61);
            }

            // Load text + progress bar
            lblTotalUnits.Font = new Font("Segoe UI Semibold", 10F);
            lblTotalUnits.ForeColor = Color.FromArgb(24, 39, 61);
            lblResponse.Font = new Font("Segoe UI", 8.5F);
            lblResponse.ForeColor = Color.FromArgb(107, 114, 128);

            pnlLoadTrack.BackColor = Color.FromArgb(229, 231, 235);
            pnlLoadTrack.Height = 8;
            pnlLoadFill.Dock = DockStyle.Left;
            pnlLoadFill.Width = 0;
            pnlLoadTrack.Controls.Add(pnlLoadFill);
            lblTotalUnits.Parent.Controls.Add(pnlLoadTrack);
        }

        private void UpdateLoadBar(int current, int max)
        {
            LayoutDetails();
            double ratio = max <= 0 ? 0 : Math.Min(1.0, (double)current / max);
            pnlLoadFill.Width = (int)(pnlLoadTrack.Width * ratio);
            pnlLoadFill.BackColor = current > max ? Color.FromArgb(220, 38, 38)
                : ratio >= 0.9 ? Color.FromArgb(245, 158, 11)
                : Color.FromArgb(47, 111, 220);
            pnlLoadTrack.Visible = true;
        }

        private void ConfigureControls()
        {
            cmbStatus.Items.AddRange(new object[] { "All statuses", "Active", "Inactive", "Locked" });
            cmbStatus.SelectedIndex = 0;

            DGList.AutoGenerateColumns = false;
            DGList.AllowUserToAddRows = false;
            DGList.ReadOnly = true;
            DGList.RowHeadersVisible = false;
            DGList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGList.MultiSelect = false;
            DGList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AddColumn("DisplayId", "ID", 0.8F);
            AddColumn("FullName", "Faculty Name", 1.8F);
            AddColumn("Username", "Username", 1.2F);
            AddColumn("Email", "Email", 2.0F);
            AddColumn("DepartmentName", "Department", 1.3F);
            AddColumn("Status", "Status", 1.0F);

            btnAssign.Enabled = false;
            btnSetMaxLoad.Enabled = false;
            btnApprove.Visible = false;
            btnReject.Visible = false;
            lblSubject.Text = "Faculty account details";
            lblTotalUnits.Text = "Select faculty to view assigned load";
            lblResponse.Text = "Use the filters to find faculty";
            StyleGrid();
            StyleToolbarButtons();
            StyleDetailsPanel();
            SetHint(txtSearch, "Search name, username or email...");

            LayoutDetails();
            lblName.Parent.SizeChanged += (s, e) => LayoutDetails();
        }

        private void WireEvents()
        {
            txtSearch.TextChanged += FilterChanged;
            cmbDeparament.SelectedIndexChanged += FilterChanged;
            cmbStatus.SelectedIndexChanged += FilterChanged;
            btnClear.Click += btnClear_Click;
            btnAssign.Click += btnAssign_Click;
            btnSetMaxLoad.Click += btnSetMaxLoad_Click;
            DGList.SelectionChanged += DGList_SelectionChanged;
        }

        private void LayoutDetails()
        {
            Control host = lblName.Parent;
            if (host == null) return;

            Control[] all =
            {
                lblSubject1, lblSubject2, lblSubject3, lblSubject4,
                lblSchedule1, lblSchedule2, lblSchedule3, lblSchedule4,
                lblTotalUnits, lblResponse
            };
            foreach (Control c in all)
            {
                if (c.Parent != host) host.Controls.Add(c);
                c.Visible = true;
                c.BringToFront();
            }

            const int x = 20;
            int width = Math.Max(150, host.ClientSize.Width - x * 2);
            int y = 16;

            // Name and subtitle
            lblName.AutoSize = false;
            lblName.SetBounds(x, y, width, 28);
            y = lblName.Bottom + 2;

            lblSubject.AutoSize = false;
            lblSubject.SetBounds(x, y, width, 22);
            y = lblSubject.Bottom + 18;

            // Caption + value pairs, evenly spaced
            Label[] captions = { lblSubject1, lblSubject2, lblSubject3, lblSubject4 };
            Label[] values = { lblSchedule1, lblSchedule2, lblSchedule3, lblSchedule4 };
            for (int i = 0; i < captions.Length; i++)
            {
                captions[i].AutoSize = true;
                captions[i].Location = new Point(x, y);
                values[i].AutoSize = true;
                values[i].Location = new Point(x, captions[i].Bottom + 2);
                y = values[i].Bottom + 14;
            }

            // Load text and bar
            lblTotalUnits.AutoSize = true;
            lblTotalUnits.Location = new Point(x, y + 6);
            pnlLoadTrack.SetBounds(x, lblTotalUnits.Bottom + 8, width, 8);

            // "1 faculty found" goes to the bottom of the panel
            lblResponse.AutoSize = true;
            lblResponse.Location = new Point(x, host.ClientSize.Height - lblResponse.Height - 16);
        }

        private void AdminFacultyLoadingModule_Load(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                LoadDepartments();
                loading = false;
                LoadFaculty();
                LayoutToolbar();
                LayoutDetails();
                ShowSelectedFaculty(DGList.CurrentRow == null ? null : DGList.CurrentRow.DataBoundItem as User);
            }
            catch (Exception ex)
            {
                loading = false;
                MessageBox.Show("Unable to load faculty.\n\n" + ex.Message,
                    "Faculty Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDepartments()
        {
            departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
            cmbDeparament.Items.Clear();
            cmbDeparament.Items.Add("All departments");
            foreach (Department department in departments)
                cmbDeparament.Items.Add(department.Name);
            cmbDeparament.SelectedIndex = 0;
        }

        private void LoadFaculty()
        {
            UserStatus? status = SelectedStatus();
            string department = cmbDeparament.SelectedIndex > 0
                ? Convert.ToString(cmbDeparament.SelectedItem)
                : "";

            faculty = userRepository.Search(txtSearch.Text.Trim(), UserRole.Faculty, status)
                .Where(user => string.IsNullOrEmpty(department) ||
                               string.Equals(user.DepartmentName, department, StringComparison.OrdinalIgnoreCase))
                .ToList();

            DGList.DataSource = null;
            DGList.DataSource = faculty;
            lblResponse.Text = faculty.Count + (faculty.Count == 1 ? " faculty found" : " faculty members found");
            ShowSelectedFaculty(DGList.CurrentRow == null ? null : DGList.CurrentRow.DataBoundItem as User);
        }

        private UserStatus? SelectedStatus()
        {
            string value = Convert.ToString(cmbStatus.SelectedItem);
            if (string.IsNullOrEmpty(value) || value == "All statuses") return null;
            return (UserStatus)Enum.Parse(typeof(UserStatus), value);
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (loading || !IsHandleCreated) return;
            try { LoadFaculty(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Faculty Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            loading = true;
            txtSearch.Clear();
            cmbDeparament.SelectedIndex = cmbDeparament.Items.Count > 0 ? 0 : -1;
            cmbStatus.SelectedIndex = cmbStatus.Items.Count > 0 ? 0 : -1;
            loading = false;
            LoadFaculty();
        }

        private void DGList_SelectionChanged(object sender, EventArgs e)
        {
            ShowSelectedFaculty(DGList.CurrentRow == null ? null : DGList.CurrentRow.DataBoundItem as User);
        }

        private void ShowSelectedFaculty(User user)
        {
            btnAssign.Enabled = user != null && user.Status == UserStatus.Active;
            btnSetMaxLoad.Enabled = user != null;
            if (user == null)
            {
                lblName.Text = "No faculty selected";
                lblSubject.Text = "Faculty account details";
                lblSubject1.Text = "Department";
                lblSchedule1.Text = "-";
                lblSubject2.Text = "Assigned classes";
                lblSchedule2.Text = "-";
                lblSubject3.Text = "Weekly hours";
                lblSchedule3.Text = "-";
                lblSubject4.Text = "Status";
                lblSchedule4.Text = "-";
                lblSchedule4.BackColor = Color.Transparent;
                lblSchedule4.ForeColor = Color.FromArgb(24, 39, 61);
                lblTotalUnits.Text = "Select faculty to view assigned load";
                pnlLoadTrack.Visible = false;
                return;
            }

            List<Schedule> facultySchedules = scheduleRepository.GetAll()
                .Where(schedule => schedule.FacultyId == user.UserId).ToList();
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            Dictionary<int, int> unitsBySubject = subjects.ToDictionary(subject => subject.SubjectId, subject => subject.Units);
            int currentUnits = facultySchedules.Sum(schedule =>
                unitsBySubject.ContainsKey(schedule.SubjectId) ? unitsBySubject[schedule.SubjectId] : 0);
            var settings = new SystemSettingsStore(DbConnectionFactory.Default);
            int defaultMax;
            if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMax)) defaultMax = 24;
            int maxUnits = facultyLoadRepository.GetMaxUnits(user.UserId, defaultMax);

            lblName.Text = user.FullName;
            lblSubject.Text = user.Username + "  |  " + user.Email;
            lblSubject1.Text = "Department";
            lblSchedule1.Text = string.IsNullOrEmpty(user.DepartmentName) ? "Unassigned" : user.DepartmentName;
            lblSubject2.Text = "Assigned classes";
            lblSchedule2.Text = facultySchedules.Count.ToString();
            lblSubject3.Text = "Weekly hours";
            double weeklyHours = facultySchedules.Sum(schedule =>
                Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) * Math.Max(1, schedule.DayTokens().Count()));
            lblSchedule3.Text = weeklyHours.ToString("0.0") + " hrs";
            lblSubject4.Text = "Status";

            // Status badge
            lblSchedule4.Text = user.Status.ToString();
            lblSchedule4.AutoSize = true;
            lblSchedule4.Padding = new Padding(8, 2, 8, 2);
            lblSchedule4.Font = new Font("Segoe UI Semibold", 9.5F);
            if (user.Status == UserStatus.Active)
            {
                lblSchedule4.BackColor = Color.FromArgb(220, 252, 231);
                lblSchedule4.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else if (user.Status == UserStatus.Locked)
            {
                lblSchedule4.BackColor = Color.FromArgb(254, 226, 226);
                lblSchedule4.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else
            {
                lblSchedule4.BackColor = Color.FromArgb(229, 231, 235);
                lblSchedule4.ForeColor = Color.FromArgb(75, 85, 99);
            }

            lblTotalUnits.Text = "Assigned load: " + currentUnits + " / " + maxUnits + " units";
            UpdateLoadBar(currentUnits, maxUnits);
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            User selected = DGList.CurrentRow == null ? null : DGList.CurrentRow.DataBoundItem as User;
            if (selected == null || selected.Status != UserStatus.Active) return;
            try
            {
                int selectedId = selected.UserId;
                if (AdminScheduleManagementControl.AddClassForFaculty(selected, FindForm()))
                {
                    LoadFaculty();
                    foreach (DataGridViewRow row in DGList.Rows)
                    {
                        User user = row.DataBoundItem as User;
                        if (user != null && user.UserId == selectedId)
                        {
                            row.Selected = true;
                            DGList.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to assign faculty load.\n\n" + ex.Message,
                    "Faculty Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetMaxLoad_Click(object sender, EventArgs e)
        {
            User selected = DGList.CurrentRow == null ? null : DGList.CurrentRow.DataBoundItem as User;
            if (selected == null) return;
            try
            {
                var settings = new SystemSettingsStore(DbConnectionFactory.Default);
                int defaultMax;
                if (!int.TryParse(settings.Get("FullTimeMaxUnits", "24"), out defaultMax)) defaultMax = 24;
                int currentMax = facultyLoadRepository.GetMaxUnits(selected.UserId, defaultMax);
                using (var dialog = new MaxLoadDialog(selected.FullName, currentMax))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    facultyLoadRepository.SetMaxUnits(selected.UserId, dialog.MaxUnits);
                }
                ShowSelectedFaculty(selected);
                MessageBox.Show("Maximum load updated for " + selected.FullName + ".", "Faculty Loading",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update the maximum load.\n\n" + ex.Message,
                    "Faculty Loading", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class MaxLoadDialog : Form
        {
            private readonly NumericUpDown nudUnits = new NumericUpDown();
            public int MaxUnits { get { return (int)nudUnits.Value; } }

            public MaxLoadDialog(string facultyName, int currentMax)
            {
                Text = "Set Maximum Load";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(360, 140);
                Controls.Add(new Label { Text = facultyName, Location = new Point(16, 14), AutoSize = true });
                Controls.Add(new Label { Text = "Maximum units per term", Location = new Point(16, 48), AutoSize = true });
                nudUnits.Location = new Point(190, 44);
                nudUnits.Minimum = 1;
                nudUnits.Maximum = 60;
                nudUnits.Value = Math.Max(nudUnits.Minimum, Math.Min(nudUnits.Maximum, currentMax));
                Controls.Add(nudUnits);
                var save = new Button { Text = "Save", Location = new Point(170, 90), Size = new Size(78, 30), DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Cancel", Location = new Point(260, 90), Size = new Size(78, 30), DialogResult = DialogResult.Cancel };
                Controls.Add(save);
                Controls.Add(cancel);
                AcceptButton = save;
                CancelButton = cancel;
            }
        }

        private void AddColumn(string property, string header, float fillWeight)
        {
            DGList.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = fillWeight,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }
    }
}
