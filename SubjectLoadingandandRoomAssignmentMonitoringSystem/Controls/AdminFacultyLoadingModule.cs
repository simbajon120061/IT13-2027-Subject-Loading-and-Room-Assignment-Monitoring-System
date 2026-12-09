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
            lblTotalUnits.Text = "Faculty loading records are not configured";
            lblResponse.Text = "Use the filters to find faculty";
        }

        private void WireEvents()
        {
            txtSearch.TextChanged += FilterChanged;
            cmbDeparament.SelectedIndexChanged += FilterChanged;
            cmbStatus.SelectedIndexChanged += FilterChanged;
            btnClear.Click += btnClear_Click;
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
            lblResponse.Text = faculty.Count + (faculty.Count == 1 ? " faculty found" : " faculty found");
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
                return;
            }

            lblName.Text = user.FullName;
            lblSubject1.Text = "Department";
            lblSchedule1.Text = string.IsNullOrEmpty(user.DepartmentName) ? "Unassigned" : user.DepartmentName;
            lblSubject2.Text = "Email";
            lblSchedule2.Text = user.Email;
            lblSubject3.Text = "Username";
            lblSchedule3.Text = user.Username;
            lblSubject4.Text = "Status";
            lblSchedule4.Text = user.Status.ToString();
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
