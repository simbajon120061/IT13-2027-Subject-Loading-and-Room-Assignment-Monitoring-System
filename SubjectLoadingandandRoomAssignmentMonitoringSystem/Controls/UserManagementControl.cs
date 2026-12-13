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
        private static readonly Font RowActionFont = new Font("Segoe UI", 8F, FontStyle.Bold);
        private readonly IUserAdministrationService manager =
            ApplicationServices.CreateDefault().CreateUserAdministrationService();
        private List<User> users = new List<User>();
        private User selected;
        private bool isNew;
        private bool loading;   // blocks events while the screen is being filled in code
        private readonly Label[] metricValues = new Label[4];
        private readonly Action<string> navigate;
        private readonly Dictionary<int, int> facultyMaxUnits = new Dictionary<int, int>();
        private bool facultyLimitsLoaded;

        public UserManagementControl() : this(null) { }

        public UserManagementControl(Action<string> navigate)
        {
            this.navigate = navigate;
            InitializeComponent();

            BuildAdminMetrics();
            pnlDetails.Visible = false;
            Resize += (s, e) => LayoutAdminUserManagement();
            LayoutAdminUserManagement();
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
            btnCancel.Click += (s, e) => { ShowSelected(); pnlDetails.Visible = false; LayoutAdminUserManagement(); };
            dgvUsers.SelectionChanged += OnGridSelection;
            dgvUsers.CellFormatting += OnCellFormatting;
            dgvUsers.CellPainting += OnPillCellPainting;
            dgvUsers.CellContentClick += OnUserActionClick;
            dgvUsers.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    DataGridView.HitTestInfo hit = dgvUsers.HitTest(e.X, e.Y);
                    if (hit.RowIndex >= 0) { dgvUsers.ClearSelection(); dgvUsers.Rows[hit.RowIndex].Selected = true; dgvUsers.CurrentCell = dgvUsers.Rows[hit.RowIndex].Cells[0]; }
                }
            };
            menuEdit.Click += (s, e) => EditSelectedUser();
            menuResetPassword.Click += OnResetPassword;
            menuDelete.Click += OnDelete;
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
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                // Search textbox placeholder
                SendMessage(txtSearch.Handle, 0x1501, (IntPtr)1, "Search name, email, or employee ID");

                loading = true;

                cboRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
                cboRoleFilter.Items.Add("All Roles");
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
                UpdateAdminMetrics();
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

            dgvUsers.Columns.Clear();
            AddColumn("colId", "Employee ID", "DisplayId", 12);
            AddColumn("colName", "User", "FullName", 22);
            AddColumn("colRole", "Role", "RoleName", 11);
            AddColumn("colDept", "Department", "DepartmentName", 19);
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLoadLimit", HeaderText = "Load Limit", FillWeight = 13, SortMode = DataGridViewColumnSortMode.NotSortable });
            AddColumn("colStatus", "Status", "Status", 10);
            dgvUsers.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colActions", HeaderText = "Actions", UseColumnTextForButtonValue = false,
                SortMode = DataGridViewColumnSortMode.NotSortable, FillWeight = 16,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = { BackColor = Color.White, ForeColor = AdminPageStyle.Teal, Font = new Font("Segoe UI", 8F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvUsers.RowTemplate.Height = 60;
            dgvUsers.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvUsers.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgvUsers.ColumnHeadersHeight = 40;
        }

        private void AddColumn(string name, string header, string property, int width)
        {
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
                FillWeight = width,
                SortMode = DataGridViewColumnSortMode.Automatic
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

                string query = txtSearch.Text.Trim();
                users = manager.Search("", role, status);
                if (!string.IsNullOrWhiteSpace(query))
                    users = users.Where(user => (user.FullName + " " + user.Username + " " + user.Email + " " + user.DisplayId)
                        .IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                if (!facultyLimitsLoaded)
                {
                    int defaultUnits;
                    if (!int.TryParse(new SystemSettingsStore(DbConnectionFactory.Default).Get("FullTimeMaxUnits", "24"), out defaultUnits)) defaultUnits = 24;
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

        private void OnUserActionClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvUsers.Columns[e.ColumnIndex].Name != "colActions") return;
            dgvUsers.ClearSelection(); dgvUsers.Rows[e.RowIndex].Selected = true;
            if (dgvUsers.Columns.Count > 0) dgvUsers.CurrentCell = dgvUsers.Rows[e.RowIndex].Cells[0];
            OnGridSelection(null, EventArgs.Empty);
            if (selected == null) return;
            switch (selected.GetRole())
            {
                case UserRole.Registrar: OnResetPassword(this, EventArgs.Empty); break;
                case UserRole.Faculty: EditSelectedUser(); break;
                case UserRole.Admin:
                    if (navigate != null) navigate("Audit Logs");
                    else MessageBox.Show("Open Audit Logs from the Admin navigation to review system activity.", "Audit Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void EditSelectedUser()
        {
            if (selected == null) return;
            pnlDetails.Visible = true;
            LayoutAdminUserManagement();
            txtFullName.Focus();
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
            pnlDetails.Visible = true;
            LayoutAdminUserManagement();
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
                UpdateAdminMetrics();
                pnlDetails.Visible = false;
                LayoutAdminUserManagement();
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
                UpdateAdminMetrics();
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
            if (e.ColumnIndex < 0) return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            string value = e.Value == null ? "" : e.Value.ToString();

            User rowUser = e.RowIndex >= 0 && e.RowIndex < dgvUsers.Rows.Count
                ? dgvUsers.Rows[e.RowIndex].DataBoundItem as User : null;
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
                else e.Value = "—";
                e.FormattingApplied = true;
            }
            else if (rowUser != null && column == "colDept" && string.IsNullOrWhiteSpace(value))
            {
                e.Value = "—";
                e.FormattingApplied = true;
            }
            else if (rowUser != null && column == "colActions")
            {
                e.Value = rowUser.GetRole() == UserRole.Registrar ? "Reset Password" :
                    rowUser.GetRole() == UserRole.Faculty ? "Edit Role" : "Audit Log";
                e.FormattingApplied = true;
            }
        }

        private void OnPillCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            if (column == "colActions")
            {
                string actionText = Convert.ToString(e.FormattedValue);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                Rectangle button = new Rectangle(e.CellBounds.X + 10,
                    e.CellBounds.Y + Math.Max(4, (e.CellBounds.Height - 32) / 2),
                    Math.Max(40, e.CellBounds.Width - 20), 32);
                int radius = 8;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                using (var fill = new SolidBrush(Color.White))
                using (var border = new Pen(cardTotalUsers.BorderColor, 1F))
                {
                    path.AddArc(button.Left, button.Top, radius * 2, radius * 2, 180, 90);
                    path.AddArc(button.Right - radius * 2, button.Top, radius * 2, radius * 2, 270, 90);
                    path.AddArc(button.Right - radius * 2, button.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                    path.AddArc(button.Left, button.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                    path.CloseFigure();
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(border, path);
                }
                TextRenderer.DrawText(e.Graphics, actionText, RowActionFont, button,
                    AdminPageStyle.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }
            if (column != "colRole" && column != "colStatus") return;
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(text)) return;

            Color back = column == "colRole"
                ? (text == "Admin" ? Color.FromArgb(255, 243, 199) : text == "Registrar" ? Color.FromArgb(222, 237, 234) : Color.FromArgb(236, 239, 238))
                : (text == "Active" ? Color.FromArgb(220, 252, 231) : text == "Inactive" ? Color.FromArgb(229, 231, 235) : Color.FromArgb(254, 226, 226));
            Color fore = column == "colRole"
                ? (text == "Admin" ? Color.FromArgb(146, 64, 14) : AdminPageStyle.Teal)
                : (text == "Active" ? Color.FromArgb(22, 101, 52) : text == "Inactive" ? Color.FromArgb(75, 85, 99) : Color.FromArgb(153, 27, 27));

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Size textSize = TextRenderer.MeasureText(text, dgvUsers.Font);
            int pillWidth = Math.Min(e.CellBounds.Width - 12, textSize.Width + 18);
            int pillHeight = 23;
            Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2, pillWidth, pillHeight);
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            using (var brush = new SolidBrush(back))
            {
                int radius = pillHeight / 2;
                path.AddArc(pill.Left, pill.Top, radius * 2, radius * 2, 90, 180);
                path.AddArc(pill.Right - radius * 2, pill.Top, radius * 2, radius * 2, 270, 180);
                path.CloseFigure();
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
            }
            TextRenderer.DrawText(e.Graphics, text, dgvUsers.Font, pill, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Something went wrong.\n\n" + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void BuildAdminMetrics()
        {
            metricValues[0] = lblTotalUsersValue;
            metricValues[1] = lblFacultyMembersValue;
            metricValues[2] = lblDepartmentsValue;
            metricValues[3] = lblActiveTermsValue;
            lblTitle.Text = "Admin Dashboard & User Management";
            lblTitle.Visible = false;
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
                if (metricValues[0] == null) return;
                metricValues[0].Text = manager.CountAll().ToString();
                metricValues[1].Text = manager.Search("", UserRole.Faculty, null).Count.ToString();
                metricValues[2].Text = new DepartmentRepository(DbConnectionFactory.Default).GetAll().Count.ToString();
                string status = new SystemSettingsStore(DbConnectionFactory.Default).Get("TermStatus", "Active");
                metricValues[3].Text = string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) ? "1" : "0";
            }
            catch
            {
                foreach (Label value in metricValues) if (value != null) value.Text = "—";
            }
        }

        private void LayoutAdminUserManagement()
        {
            if (pnlToolbar == null || pnlDetails == null || dgvUsers == null) return;
            int margin = 16;
            int width = Math.Max(320, ClientSize.Width - margin * 2);
            bool narrow = width < 780;
            int cardColumns = narrow ? 2 : 4;
            int cardAreaHeight = narrow ? 284 : 134;
            int toolbarTop = cardAreaHeight + 20;
            int toolbarHeight = width < 850 ? 104 : 66;
            lblTitle.Visible = false;
            lblCount.Visible = false;
            Control[] children = { cardTotalUsers, cardFacultyMembers, cardDepartments, cardActiveTerms };
            int gap = 16;
            int cardWidth = Math.Max(120, (width - gap * (cardColumns - 1)) / cardColumns);
            for (int i = 0; i < children.Length; i++)
            {
                int col = i % cardColumns;
                int row = i / cardColumns;
                children[i].SetBounds(margin + col * (cardWidth + gap), row * 142, cardWidth, 134);
                RoundedPanel card = children[i] as RoundedPanel;
                if (card != null)
                {
                    Label icon = card.Controls.OfType<Label>().FirstOrDefault(c => c == lblTotalUsersIcon || c == lblFacultyMembersIcon || c == lblDepartmentsIcon || c == lblActiveTermsIcon);
                    if (icon != null) icon.SetBounds(Math.Max(16, card.ClientSize.Width - 56), 14, 40, 40);
                }
            }

            pnlToolbar.SetBounds(margin, toolbarTop, width, toolbarHeight);
            pnlToolbar.BorderStyle = BorderStyle.None;
            pnlToolbar.BorderColor = cardTotalUsers.BorderColor;
            pnlToolbar.CornerRadius = cardTotalUsers.CornerRadius;
            pnlToolbar.BackColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.BackColor = Color.White;
            btnClear.ForeColor = AdminPageStyle.Ink;
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.BorderColor = cardTotalUsers.BorderColor;
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 245, 243);
            if (width < 850)
            {
                txtSearch.SetBounds(12, 8, Math.Max(180, width - 202), 36);
                btnAdd.SetBounds(width - 176, 8, 164, 36);
                cboRoleFilter.SetBounds(12, 55, 120, 36);
                cboStatusFilter.SetBounds(142, 55, 124, 36);
                btnClear.SetBounds(276, 55, 76, 36);
            }
            else
            {
                const int y1 = 14;
                int searchWidth = Math.Min(300, Math.Max(220, width - 650));
                txtSearch.SetBounds(12, y1, searchWidth, 36);
                cboRoleFilter.SetBounds(txtSearch.Right + 12, y1, 120, 36);
                cboStatusFilter.SetBounds(cboRoleFilter.Right + 10, y1, 124, 36);
                btnClear.SetBounds(cboStatusFilter.Right + 8, y1, 76, 36);
                btnAdd.SetBounds(width - 176, y1, 164, 36);
            }
            btnAdd.Text = "＋   Add User Account";
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtSearch.Font = new Font("Segoe UI", 9F);
            cboRoleFilter.Font = new Font("Segoe UI", 9F);
            cboStatusFilter.Font = new Font("Segoe UI", 9F);
            if (width < 850)
            {
                CenterVertically(txtSearch, 8, 36);
                CenterVertically(btnAdd, 8, 36);
                CenterVertically(cboRoleFilter, 55, 36);
                CenterVertically(cboStatusFilter, 55, 36);
                CenterVertically(btnClear, 55, 36);
            }
            else
            {
                foreach (Control control in new Control[] { txtSearch, cboRoleFilter, cboStatusFilter, btnClear, btnAdd })
                    CenterVertically(control, 0, toolbarHeight);
            }
            btnEdit.Visible = false; btnResetPassword.Visible = false; btnDelete.Visible = false;
            int gridTop = toolbarTop + toolbarHeight + 12;
            int gridHeight = Math.Max(140, ClientSize.Height - gridTop - margin);
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            if (pnlDetails.Visible)
            {
                int detailWidth = Math.Min(380, Math.Max(360, width / 2));
                dgvUsers.SetBounds(margin, gridTop, Math.Max(420, width - detailWidth - 16), gridHeight);
                pnlDetails.SetBounds(dgvUsers.Right + 16, gridTop, detailWidth, gridHeight);
            }
            else
            {
                dgvUsers.SetBounds(margin, gridTop, width, gridHeight);
                pnlDetails.SetBounds(ClientSize.Width + 8, gridTop, 360, gridHeight);
            }
            pnlDetails.AutoScroll = true;
        }

        private static void CenterVertically(Control control, int rowTop, int rowHeight)
        {
            control.Top = rowTop + Math.Max(0, (rowHeight - control.Height) / 2);
        }
    }
}
