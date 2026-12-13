using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class UserManagementControl : UserControl
    {
        private readonly IUserAdministrationService manager = ApplicationServices.CreateDefault().CreateUserAdministrationService();
        private List<User> users = new List<User>();
        private User selected;
        private bool isNew;
        private bool loading; // blocks events while the screen is being filled in code
        private readonly Action<string> navigate;
        private readonly Dictionary<int, int> facultyMaxUnits = new Dictionary<int, int>();
        private bool facultyLimitsLoaded;
        public UserManagementControl() : this(null)
        {
        }

        public UserManagementControl(Action<string> navigate)
        {
            this.navigate = navigate;
            InitializeComponent();
            InitializeUserManagementAppearance();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();
            Load += OnLoad;
            txtSearch.TextChanged += (s, e) => LoadUsers(null);
            cboRoleFilter.SelectedIndexChanged += (s, e) => LoadUsers(null);
            cboStatusFilter.SelectedIndexChanged += (s, e) => LoadUsers(null);
            btnClear.Click += OnClear;
            btnAdd.Click += OnAdd;
            btnEdit.Click += (s, e) => EditSelectedUser();
            btnResetPassword.Click += OnResetPassword;
            btnDelete.Click += OnDelete;
            btnSave.Click += OnSave;
            btnCancel.Click += (s, e) =>
            {
                ShowSelected();
                pnlDetails.Visible = false;
                LayoutAdminUserManagement();
            };
            dgvUsers.SelectionChanged += OnGridSelection;
            dgvUsers.CellFormatting += OnCellFormatting;
            dgvUsers.CellPainting += OnPillCellPainting;
            dgvUsers.CellContentClick += OnUserActionClick;
            dgvUsers.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    DataGridView.HitTestInfo hit = dgvUsers.HitTest(e.X, e.Y);
                    if (hit.RowIndex >= 0)
                    {
                        dgvUsers.ClearSelection();
                        dgvUsers.Rows[hit.RowIndex].Selected = true;
                        dgvUsers.CurrentCell = dgvUsers.Rows[hit.RowIndex].Cells[0];
                    }
                }
            };
            menuEdit.Click += (s, e) => EditSelectedUser();
            menuResetPassword.Click += OnResetPassword;
            menuDelete.Click += OnDelete;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        // ---------- setup ----------
        private void OnLoad(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            try
            {
                // Search textbox placeholder
                SendMessage(txtSearch.Handle, 0x1501, (IntPtr)1, "Search name, email, or employee ID");
                loading = true;
                cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
                cboRoleFilter.Items.Add("All Roles");
                foreach (string name in Enum.GetNames(typeof(UserRole)))
                    cboRoleFilter.Items.Add(name);
                cboRoleFilter.SelectedIndex = 0;
                cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
                cboStatusFilter.Items.Add("All statuses");
                foreach (string name in Enum.GetNames(typeof(UserStatus)))
                    cboStatusFilter.Items.Add(name);
                cboStatusFilter.SelectedIndex = 0;
                cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
                cboRole.DataSource = Enum.GetValues(typeof(UserRole));
                cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
                cboStatus.DataSource = Enum.GetValues(typeof(UserStatus));
                List<Department> departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
                departments.Insert(0, new Department { DepartmentId = 0, Name = "(None)" });
                cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
                cboDepartment.DataSource = departments;
                cboDepartment.DisplayMember = "Name";
                txtPassword.UseSystemPasswordChar = true;
                SetupGrid();
                loading = false;
                LoadUsers(null);
                UpdateAdminMetrics();
            }
            catch (Exception ex)
            {
                loading = false;
                ShowError(ex);
            }
        }

        // ---------- loading and filtering ----------
        private void LoadUsers(int? selectId)
        {
            if (loading)
                return;
            try
            {
                UserRole? role = null;
                if (cboRoleFilter.SelectedIndex > 0)
                    role = (UserRole)Enum.Parse(typeof(UserRole), cboRoleFilter.Text);
                UserStatus? status = null;
                if (cboStatusFilter.SelectedIndex > 0)
                    status = (UserStatus)Enum.Parse(typeof(UserStatus), cboStatusFilter.Text);
                string query = txtSearch.Text.Trim();
                users = manager.Search("", role, status);
                if (!string.IsNullOrWhiteSpace(query))
                    users = users.Where(user => (user.FullName + " " + user.Username + " " + user.Email + " " + user.DisplayId).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                if (!facultyLimitsLoaded)
                {
                    int defaultUnits;
                    if (!int.TryParse(new SystemSettingsStore(DbConnectionFactory.Default).Get("FullTimeMaxUnits", "24"), out defaultUnits))
                        defaultUnits = 24;
                    var loadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
                    Dictionary<int, int> savedLimits = loadRepository.GetAllMaxUnits();
                    foreach (User faculty in manager.Search("", UserRole.Faculty, null))
                    {
                        int limit;
                        facultyMaxUnits[faculty.UserId] = savedLimits.TryGetValue(faculty.UserId, out limit) ? limit : defaultUnits;
                    }

                    facultyLimitsLoaded = true;
                }

                lblCount.Text = users.Count + " of " + manager.CountAll() + " accounts shown";
                loading = true;
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;
                loading = false;
                if (selectId.HasValue)
                {
                    foreach (DataGridViewRow row in dgvUsers.Rows)
                        if (((User)row.DataBoundItem).UserId == selectId.Value)
                        {
                            row.Selected = true;
                            dgvUsers.CurrentCell = row.Cells[0];
                        }
                }

                OnGridSelection(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                loading = false;
                ShowError(ex);
            }
        }

        private void OnClear(object sender, EventArgs e)
        {
            loading = true;
            txtSearch.Clear();
            cboRoleFilter.SelectedIndex = 0;
            cboStatusFilter.SelectedIndex = 0;
            loading = false;
            LoadUsers(null);
        }

        // ---------- selection and form ----------
        private void OnGridSelection(object sender, EventArgs e)
        {
            if (loading)
                return;
            selected = dgvUsers.CurrentRow == null ? null : dgvUsers.CurrentRow.DataBoundItem as User;
            isNew = false;
            ShowSelected();
        }

        private void OnUserActionClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvUsers.Columns[e.ColumnIndex].Name != "colActions")
                return;
            dgvUsers.ClearSelection();
            dgvUsers.Rows[e.RowIndex].Selected = true;
            if (dgvUsers.Columns.Count > 0)
                dgvUsers.CurrentCell = dgvUsers.Rows[e.RowIndex].Cells[0];
            OnGridSelection(null, EventArgs.Empty);
            if (selected == null)
                return;
            switch (selected.GetRole())
            {
                case UserRole.Registrar:
                    OnResetPassword(this, EventArgs.Empty);
                    break;
                case UserRole.Faculty:
                    EditSelectedUser();
                    break;
                case UserRole.Admin:
                    if (navigate != null)
                        navigate("Audit Logs");
                    else
                        MessageBox.Show("Open Audit Logs from the Admin navigation to review system activity.", "Audit Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void EditSelectedUser()
        {
            if (selected == null)
                return;
            pnlDetails.Visible = true;
            LayoutAdminUserManagement();
            txtFullName.Focus();
        }

        private void ShowSelected()
        {
            isNew = false;
            if (selected == null)
            {
                ClearForm();
                lblFormTitle.Text = "No user selected";
                return;
            }

            lblFormTitle.Text = "Edit User";
            lblFormId.Text = selected.DisplayId;
            txtFullName.Text = selected.FullName;
            txtUsername.Text = selected.Username;
            txtEmail.Text = selected.Email;
            cboRole.SelectedItem = selected.GetRole();
            cboStatus.SelectedItem = selected.Status;
            cboDepartment.SelectedIndex = 0;
            foreach (Department d in cboDepartment.Items)
                if (d.DepartmentId == (selected.DepartmentId ?? 0))
                    cboDepartment.SelectedItem = d;
            txtPassword.Clear();
        }

        private void ClearForm()
        {
            lblFormId.Text = "";
            txtFullName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            cboDepartment.SelectedIndex = 0;
        }

        private void OnAdd(object sender, EventArgs e)
        {
            loading = true;
            dgvUsers.ClearSelection();
            loading = false;
            selected = null;
            isNew = true;
            ClearForm();
            lblFormTitle.Text = "Add User";
            lblFormId.Text = "New account";
            cboRole.SelectedItem = UserRole.Faculty;
            cboStatus.SelectedItem = UserStatus.Active;
            pnlDetails.Visible = true;
            LayoutAdminUserManagement();
            txtFullName.Focus();
        }

        // ---------- actions ----------
        private void OnSave(object sender, EventArgs e)
        {
            if (!isNew && selected == null)
                return;
            try
            {
                User u = UserFactory.Create((UserRole)cboRole.SelectedItem);
                u.FullName = txtFullName.Text.Trim();
                u.Username = txtUsername.Text.Trim();
                u.Email = txtEmail.Text.Trim();
                u.Status = (UserStatus)cboStatus.SelectedItem;
                var dept = (Department)cboDepartment.SelectedItem;
                u.DepartmentId = dept.DepartmentId == 0 ? (int? )null : dept.DepartmentId;
                int id;
                if (isNew)
                {
                    id = manager.CreateUser(u, txtPassword.Text);
                }
                else
                {
                    u.UserId = selected.UserId;
                    manager.UpdateUser(u, txtPassword.Text, Session.CurrentUser.UserId);
                    id = u.UserId;
                }

                MessageBox.Show("User saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers(id);
                UpdateAdminMetrics();
                pnlDetails.Visible = false;
                LayoutAdminUserManagement();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void OnResetPassword(object sender, EventArgs e)
        {
            if (selected == null)
                return;
            if (MessageBox.Show("Reset the password of " + selected.FullName + "?", "Reset Password", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                string temporary = manager.ResetPassword(selected.UserId);
                MessageBox.Show("Temporary password for " + selected.Username + ":\n\n" + temporary + "\n\nGive it to the user and ask them to change it.", "Password reset");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void OnDelete(object sender, EventArgs e)
        {
            if (selected == null)
                return;
            if (MessageBox.Show("Delete " + selected.FullName + "? This cannot be undone.", "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                manager.DeleteUser(selected.UserId, Session.CurrentUser.UserId);
                LoadUsers(null);
                UpdateAdminMetrics();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // ---------- look ----------
        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
                return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            string value = e.Value == null ? "" : e.Value.ToString();
            User rowUser = e.RowIndex >= 0 && e.RowIndex < dgvUsers.Rows.Count ? dgvUsers.Rows[e.RowIndex].DataBoundItem as User : null;
            if (rowUser != null && column == "colName")
            {
                e.Value = rowUser.FullName + Environment.NewLine + rowUser.Email;
                e.FormattingApplied = true;
            }
            else if (rowUser != null && column == "colLoadLimit")
            {
                if (rowUser.GetRole() == UserRole.Faculty)
                {
                    int maxUnits;
                    e.Value = facultyMaxUnits.TryGetValue(rowUser.UserId, out maxUnits) ? maxUnits + " units max" : "—";
                }
                else
                    e.Value = "—";
                e.FormattingApplied = true;
            }
            else if (rowUser != null && column == "colDept" && string.IsNullOrWhiteSpace(value))
            {
                e.Value = "—";
                e.FormattingApplied = true;
            }
            else if (rowUser != null && column == "colActions")
            {
                e.Value = rowUser.GetRole() == UserRole.Registrar ? "Reset Password" : rowUser.GetRole() == UserRole.Faculty ? "Edit Role" : "Audit Log";
                e.FormattingApplied = true;
            }
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Something went wrong.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void PopulateDesignerPreview()
        {
            lblTotalUsersValue.Text = "128";
            lblFacultyMembersValue.Text = "45";
            lblDepartmentsValue.Text = "5";
            lblActiveTermsValue.Text = "1";
            dgvUsers.Rows.Add("EMP-1004", "Clarissa Ramos\nregistrar@stclaire.edu", "Registrar", "Registrar Office", "Active", "Today", "Reset Password");
            dgvUsers.Rows.Add("FAC-2019", "Dr. Elena Reyes\ne.reyes@stclaire.edu", "Faculty", "Computer Science", "Active", "Dec 10", "Edit Role");
            dgvUsers.Rows.Add("FAC-2042", "Prof. Marco Villanueva\nm.villanueva@stclaire.edu", "Faculty", "Information Technology", "Active", "Dec 09", "Edit Role");
            dgvUsers.Rows.Add("ADM-0002", "Arthur Dizon\nsysadmin@stclaire.edu", "Admin", "IT & Systems", "Active", "Today", "Audit Log");
        }

        private void UpdateAdminMetrics()
        {
            try
            {
                if (metricValues[0] == null)
                    return;
                metricValues[0].Text = manager.CountAll().ToString();
                metricValues[1].Text = manager.Search("", UserRole.Faculty, null).Count.ToString();
                metricValues[2].Text = new DepartmentRepository(DbConnectionFactory.Default).GetAll().Count.ToString();
                string status = new SystemSettingsStore(DbConnectionFactory.Default).Get("TermStatus", "Active");
                metricValues[3].Text = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? "1" : "0";
            }
            catch
            {
                foreach (Label value in metricValues)
                    if (value != null)
                        value.Text = "—";
            }
        }
    }
}
