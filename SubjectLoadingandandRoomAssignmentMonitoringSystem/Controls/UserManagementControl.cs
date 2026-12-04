using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class UserManagementControl : UserControl
    {
        private readonly UserManager manager = new UserManager(new UserRepository(DbConnectionFactory.Default));
        private List<User> users = new List<User>();
        private User selected;
        private bool isNew;
        private bool loading;   // blocks events while the screen is being filled in code

        public UserManagementControl()
        {
            InitializeComponent();

            Load += OnLoad;
            txtSearch.TextChanged += (s, e) => LoadUsers(null);
            cboRoleFilter.SelectedIndexChanged += (s, e) => LoadUsers(null);
            cboStatusFilter.SelectedIndexChanged += (s, e) => LoadUsers(null);
            btnClear.Click += OnClear;
            btnAdd.Click += OnAdd;
            btnEdit.Click += (s, e) => txtFullName.Focus();
            btnResetPassword.Click += OnResetPassword;
            btnDelete.Click += OnDelete;
            btnSave.Click += OnSave;
            btnCancel.Click += (s, e) => ShowSelected();
            dgvUsers.SelectionChanged += OnGridSelection;
            dgvUsers.CellFormatting += OnCellFormatting;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(
            IntPtr hWnd,
            int msg,
            IntPtr wParam,
            string lParam);

        // ---------- setup ----------

        private void OnLoad(object sender, EventArgs e)
        {
            if (DesignMode) return;
            try
            {
                // Search textbox placeholder
                SendMessage(
                    txtSearch.Handle,
                    0x1501,
                    (IntPtr)1,
                    "Search name, username or email"
                );

                loading = true;

                cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
                cboRoleFilter.Items.Add("All roles");
                foreach (string name in Enum.GetNames(typeof(UserRole))) cboRoleFilter.Items.Add(name);
                cboRoleFilter.SelectedIndex = 0;

                cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
                cboStatusFilter.Items.Add("All statuses");
                foreach (string name in Enum.GetNames(typeof(UserStatus))) cboStatusFilter.Items.Add(name);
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
            }
            catch (Exception ex) { loading = false; ShowError(ex); }
        }

        private void SetupGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 241, 245);

            AddColumn("colId", "ID", "DisplayId", 80);
            AddColumn("colUsername", "Username", "Username", 120);
            AddColumn("colName", "Full Name", "FullName", 160);
            AddColumn("colRole", "Role", "RoleName", 100);
            AddColumn("colDept", "Department", "DepartmentName", 140);
            AddColumn("colStatus", "Status", "Status", 90);
            AddColumn("colLogin", "Last Login", "LastLoginText", 120);
        }

        private void AddColumn(string name, string header, string property, int width)
        {
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
                Width = width
            });
        }

        // ---------- loading and filtering ----------

        private void LoadUsers(int? selectId)
        {
            if (loading) return;
            try
            {
                UserRole? role = null;
                if (cboRoleFilter.SelectedIndex > 0)
                    role = (UserRole)Enum.Parse(typeof(UserRole), cboRoleFilter.Text);
                UserStatus? status = null;
                if (cboStatusFilter.SelectedIndex > 0)
                    status = (UserStatus)Enum.Parse(typeof(UserStatus), cboStatusFilter.Text);

                users = manager.Search(txtSearch.Text.Trim(), role, status);
                lblCount.Text = users.Count + " of " + manager.CountAll() + " accounts shown";

                loading = true;
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;
                loading = false;

                if (selectId.HasValue)
                {
                    foreach (DataGridViewRow row in dgvUsers.Rows)
                        if (((User)row.DataBoundItem).UserId == selectId.Value) { row.Selected = true; dgvUsers.CurrentCell = row.Cells[0]; }
                }
                OnGridSelection(null, EventArgs.Empty);
            }
            catch (Exception ex) { loading = false; ShowError(ex); }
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
            if (loading) return;
            selected = dgvUsers.CurrentRow == null ? null : dgvUsers.CurrentRow.DataBoundItem as User;
            isNew = false;
            ShowSelected();
        }

        private void ShowSelected()
        {
            isNew = false;
            if (selected == null) { ClearForm(); lblFormTitle.Text = "No user selected"; return; }

            lblFormTitle.Text = "Edit User";
            lblFormId.Text = selected.DisplayId;
            txtFullName.Text = selected.FullName;
            txtUsername.Text = selected.Username;
            txtEmail.Text = selected.Email;
            cboRole.SelectedItem = selected.GetRole();
            cboStatus.SelectedItem = selected.Status;
            cboDepartment.SelectedIndex = 0;
            foreach (Department d in cboDepartment.Items)
                if (d.DepartmentId == (selected.DepartmentId ?? 0)) cboDepartment.SelectedItem = d;
            txtPassword.Clear();
        }

        private void ClearForm()
        {
            lblFormId.Text = "";
            txtFullName.Clear(); txtUsername.Clear(); txtEmail.Clear(); txtPassword.Clear();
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
            txtFullName.Focus();
        }

        // ---------- actions ----------

        private void OnSave(object sender, EventArgs e)
        {
            if (!isNew && selected == null) return;
            try
            {
                User u = UserFactory.Create((UserRole)cboRole.SelectedItem);
                u.FullName = txtFullName.Text.Trim();
                u.Username = txtUsername.Text.Trim();
                u.Email = txtEmail.Text.Trim();
                u.Status = (UserStatus)cboStatus.SelectedItem;
                var dept = (Department)cboDepartment.SelectedItem;
                u.DepartmentId = dept.DepartmentId == 0 ? (int?)null : dept.DepartmentId;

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
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void OnResetPassword(object sender, EventArgs e)
        {
            if (selected == null) return;
            if (MessageBox.Show("Reset the password of " + selected.FullName + "?", "Reset Password",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                string temporary = manager.ResetPassword(selected.UserId);
                MessageBox.Show("Temporary password for " + selected.Username + ":\n\n" + temporary +
                    "\n\nGive it to the user and ask them to change it.", "Password reset");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void OnDelete(object sender, EventArgs e)
        {
            if (selected == null) return;
            if (MessageBox.Show("Delete " + selected.FullName + "? This cannot be undone.", "Delete User",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                manager.DeleteUser(selected.UserId, Session.CurrentUser.UserId);
                LoadUsers(null);
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ---------- look ----------

        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.ColumnIndex < 0) return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            string value = e.Value.ToString();

            if (column == "colRole")
            {
                if (value == "Admin") PaintCell(e, 234, 217, 247, 91, 42, 134);
                else if (value == "Registrar") PaintCell(e, 214, 235, 247, 31, 90, 133);
                else PaintCell(e, 220, 240, 214, 44, 107, 36);
            }
            else if (column == "colStatus")
            {
                if (value == "Active") PaintCell(e, 220, 240, 214, 44, 107, 36);
                else if (value == "Inactive") PaintCell(e, 227, 229, 232, 75, 85, 99);
                else PaintCell(e, 249, 217, 214, 161, 42, 34);
            }
        }

        private static void PaintCell(DataGridViewCellFormattingEventArgs e, int br, int bg, int bb, int fr, int fg, int fb)
        {
            e.CellStyle.BackColor = Color.FromArgb(br, bg, bb);
            e.CellStyle.ForeColor = Color.FromArgb(fr, fg, fb);
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Something went wrong.\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


    }
}
