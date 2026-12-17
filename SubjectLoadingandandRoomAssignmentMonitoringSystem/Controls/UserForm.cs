using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class UserForm : Form
    {
        private readonly IUserAdministrationService manager;
        private readonly FacultyLoadRepository facultyLoadRepository;
        private readonly User userBeingEdited;
        private readonly int currentUserId;

        public int SavedUserId { get; private set; }

        public UserForm(User existingUser, int loadLimit, int currentUserId)
        {
            InitializeComponent();
            manager = ApplicationServices.CreateDefault().CreateUserAdministrationService();
            facultyLoadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
            userBeingEdited = existingUser;
            this.currentUserId = currentUserId;

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.DataSource = Enum.GetValues(typeof(UserRole));
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { UserStatus.Active, UserStatus.Inactive });
            if (existingUser != null && !cboStatus.Items.Contains(existingUser.Status))
                cboStatus.Items.Add(existingUser.Status);
            LoadDepartments();
            cboRole.SelectedIndexChanged += (sender, args) => ApplyRoleLayout();
            btnSave.Click += Save_Click;
            btnCancel.Click += (sender, args) => DialogResult = DialogResult.Cancel;
            chkShowPassword.CheckedChanged += (sender, args) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            bool editing = userBeingEdited != null;
            Text = editing ? "Edit User" : "Add User Account";
            lblHeader.Text = Text;
            lblSubtitle.Text = editing ? userBeingEdited.DisplayId : "Create an account for an administrator, registrar, or faculty member.";
            cboStatus.SelectedItem = editing ? userBeingEdited.Status : UserStatus.Active;
            nudLoadLimit.Value = Math.Max(nudLoadLimit.Minimum, Math.Min(nudLoadLimit.Maximum, loadLimit));
            if (editing)
            {
                txtFirstName.Text = userBeingEdited.FirstName;
                txtMiddleName.Text = userBeingEdited.MiddleName;
                txtLastName.Text = userBeingEdited.LastName;
                txtUsername.Text = userBeingEdited.Username;
                txtEmail.Text = userBeingEdited.Email;
                cboRole.SelectedItem = userBeingEdited.GetRole();
                SelectDepartment(userBeingEdited.DepartmentId);
            }
            ApplyRoleLayout();
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void LoadDepartments()
        {
            var departments = new DepartmentRepository(DbConnectionFactory.Default).GetAll();
            departments.Insert(0, new Department { DepartmentId = 0, Name = "(None)" });
            cboDepartment.DisplayMember = "Name";
            cboDepartment.ValueMember = "DepartmentId";
            cboDepartment.DataSource = departments;
            cboDepartment.SelectedIndex = 0;
        }

        private void SelectDepartment(int? departmentId)
        {
            int id = departmentId ?? 0;
            for (int index = 0; index < cboDepartment.Items.Count; index++)
            {
                Department department = cboDepartment.Items[index] as Department;
                if (department != null && department.DepartmentId == id)
                {
                    cboDepartment.SelectedIndex = index;
                    return;
                }
            }
            cboDepartment.SelectedIndex = 0;
        }

        private void ApplyRoleLayout()
        {
            bool faculty = cboRole.SelectedItem is UserRole && (UserRole)cboRole.SelectedItem == UserRole.Faculty;
            lblDepartment.Visible = cboDepartment.Visible = true;
            cboDepartment.Enabled = faculty;
            if (!faculty)
                SelectDepartment(null);
            lblLoadLimit.Visible = nudLoadLimit.Visible = faculty;

            lblStatus.Top = faculty ? 432 : 364;
            cboStatus.Top = faculty ? 454 : 386;
            lblPassword.Top = faculty ? 500 : 432;
            txtPassword.Top = faculty ? 522 : 454;
            chkShowPassword.Top = txtPassword.Bottom + 8;
            btnSave.Top = btnCancel.Top = faculty ? 630 : 560;
            ClientSize = new System.Drawing.Size(600, faculty ? 690 : 620);
        }

        private void Save_Click(object sender, EventArgs e)
        {
            string firstName = (txtFirstName.Text ?? "").Trim();
            string middleName = (txtMiddleName.Text ?? "").Trim();
            string lastName = (txtLastName.Text ?? "").Trim();
            string username = (txtUsername.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim();
            string password = txtPassword.Text ?? "";

            if (firstName.Length == 0 || lastName.Length == 0)
            {
                MessageBox.Show("First Name and Last Name are required.", "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (firstName.Length == 0 ? txtFirstName : txtLastName).Focus();
                return;
            }
            if (username.Length == 0)
            {
                MessageBox.Show("Username is required.", "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }
            if (email.Length == 0 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address.", "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            if (userBeingEdited == null && password.Length == 0)
            {
                MessageBox.Show("Password is required when creating a user account.", "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            if (!string.IsNullOrEmpty(password))
            {
                int minimumLength = new DatabaseSecurityPolicy(DbConnectionFactory.Default).MinimumPasswordLength;
                if (password.Length < minimumLength)
                {
                    MessageBox.Show("Password must be at least " + minimumLength + " characters.", "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }
            }

            UserRole role = (UserRole)cboRole.SelectedItem;
            Department department = cboDepartment.SelectedItem as Department;
            if (role == UserRole.Faculty && (department == null || department.DepartmentId == 0))
            {
                MessageBox.Show("Select a department for the faculty member.", "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDepartment.Focus();
                return;
            }

            try
            {
                User user = UserFactory.Create(role);
                user.UserId = userBeingEdited == null ? 0 : userBeingEdited.UserId;
                user.FirstName = firstName;
                user.MiddleName = middleName;
                user.LastName = lastName;
                user.Username = username;
                user.Email = email;
                user.Status = (UserStatus)cboStatus.SelectedItem;
                user.DepartmentId = role == UserRole.Faculty ? department.DepartmentId : (int?)null;

                if (userBeingEdited == null)
                {
                    SavedUserId = manager.CreateUser(user, password);
                    user.UserId = SavedUserId;
                }
                else
                {
                    manager.UpdateUser(user, password, currentUserId);
                    SavedUserId = user.UserId;
                }

                if (role == UserRole.Faculty)
                    facultyLoadRepository.SetMaxUnits(user.UserId, (int)nudLoadLimit.Value);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The user could not be saved.\n\n" + ex.Message, "User Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
