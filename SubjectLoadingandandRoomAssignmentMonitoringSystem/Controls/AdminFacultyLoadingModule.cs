using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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

        public AdminFacultyLoadingModule()
        {
            InitializeComponent();
            ConfigureControls();
            WireEvents();
            Load += AdminFacultyLoadingModule_Load;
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

        private void AdminFacultyLoadingModule_Load(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                LoadDepartments();
                loading = false;
                LoadFaculty();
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
                lblSubject1.Text = "Department";
                lblSchedule1.Text = "-";
                lblSubject2.Text = "Email";
                lblSchedule2.Text = "-";
                lblSubject3.Text = "Username";
                lblSchedule3.Text = "-";
                lblSubject4.Text = "Status";
                lblSchedule4.Text = "-";
                lblTotalUnits.Text = "Select faculty to view assigned load";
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
            lblTotalUnits.Text = "Assigned load: " + currentUnits + " / " + maxUnits + " units";
            lblName.Text = user.FullName;
            lblSubject1.Text = "Department";
            lblSchedule1.Text = string.IsNullOrEmpty(user.DepartmentName) ? "Unassigned" : user.DepartmentName;
            lblSubject2.Text = "Assigned classes";
            lblSchedule2.Text = facultySchedules.Count.ToString();
            lblSubject3.Text = "Weekly hours";
            double weeklyHours = facultySchedules.Sum(schedule =>
                Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) * Math.Max(1, schedule.DayTokens().Count()));
            lblSchedule3.Text = weeklyHours.ToString("0.0") + " hrs";
            lblSubject4.Text = "Status";
            lblSchedule4.Text = user.Status.ToString();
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
