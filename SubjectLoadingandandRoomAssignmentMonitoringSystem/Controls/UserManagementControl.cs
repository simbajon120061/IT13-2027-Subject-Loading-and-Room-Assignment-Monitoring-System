using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class UserManagementControl : UserControl
    {
        private readonly IUserAdministrationService manager = ApplicationServices.CreateDefault().CreateUserAdministrationService();
        private readonly Action<string> navigate;
        private readonly Dictionary<int, int> facultyMaxUnits = new Dictionary<int, int>();
        private List<User> users = new List<User>();
        private User selected;
        private bool loading;
        private bool facultyLimitsLoaded;
        private int defaultFacultyMaxUnits = 24;
        private readonly Label[] metricValues = new Label[4];

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public UserManagementControl() : this(null) { }

        public UserManagementControl(Action<string> navigate)
        {
            this.navigate = navigate;
            InitializeComponent();
            SetupGrid();
            InitializeUserManagementAppearance();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                PopulateDesignerPreview();

            Load += OnLoad;
            txtSearch.TextChanged += (sender, args) => LoadUsers(null);
            cboRoleFilter.SelectedIndexChanged += (sender, args) => LoadUsers(null);
            cboStatusFilter.SelectedIndexChanged += (sender, args) => LoadUsers(null);
            btnClear.Click += OnClear;
            btnAdd.Click += OnAdd;
            dgvUsers.SelectionChanged += OnGridSelection;
            dgvUsers.CellFormatting += OnCellFormatting;
            dgvUsers.CellPainting += OnPillCellPainting;
            dgvUsers.CellContentClick += OnUserActionClick;
            dgvUsers.MouseDown += UsersGrid_MouseDown;
            menuEdit.Click += (sender, args) => EditSelectedUser();
            menuResetPassword.Click += OnResetPassword;
            menuDelete.Click += OnDelete;
        }

        private void OnLoad(object sender, EventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            try
            {
                if (txtSearch.IsHandleCreated)
                    SendMessage(txtSearch.Handle, 0x1501, (IntPtr)1, "Search name, email, or employee ID");
                loading = true;
                cboRoleFilter.Items.Clear();
                cboRoleFilter.Items.Add("All Roles");
                foreach (string role in Enum.GetNames(typeof(UserRole)))
                    cboRoleFilter.Items.Add(role);
                cboRoleFilter.SelectedIndex = 0;
                cboStatusFilter.Items.Clear();
                cboStatusFilter.Items.Add("All statuses");
                cboStatusFilter.Items.Add(UserStatus.Active.ToString());
                cboStatusFilter.Items.Add(UserStatus.Inactive.ToString());
                cboStatusFilter.SelectedIndex = 0;
                int.TryParse(new SystemSettingsStore(DbConnectionFactory.Default).Get("FullTimeMaxUnits", "24"), out defaultFacultyMaxUnits);
                if (defaultFacultyMaxUnits <= 0)
                    defaultFacultyMaxUnits = 24;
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

        private void LoadUsers(int? selectId)
        {
            if (loading)
                return;
            try
            {
                UserRole? role = cboRoleFilter.SelectedIndex > 0
                    ? (UserRole?)Enum.Parse(typeof(UserRole), cboRoleFilter.Text) : null;
                UserStatus? status = cboStatusFilter.SelectedIndex > 0
                    ? (UserStatus?)Enum.Parse(typeof(UserStatus), cboStatusFilter.Text) : null;
                string query = (txtSearch.Text ?? "").Trim();
                users = manager.Search("", role, status);
                if (!string.IsNullOrWhiteSpace(query))
                {
                    users = users.Where(user => string.Join(" ", new[]
                    {
                        user.FirstName, user.MiddleName, user.LastName, user.Username, user.Email, user.DisplayId
                    }).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }

                if (!facultyLimitsLoaded)
                {
                    var loadRepository = new FacultyLoadRepository(DbConnectionFactory.Default);
                    Dictionary<int, int> savedLimits = loadRepository.GetAllMaxUnits();
                    foreach (User faculty in manager.Search("", UserRole.Faculty, null))
                    {
                        int limit;
                        facultyMaxUnits[faculty.UserId] = savedLimits.TryGetValue(faculty.UserId, out limit) ? limit : defaultFacultyMaxUnits;
                    }
                    facultyLimitsLoaded = true;
                }

                loading = true;
                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;
                lblCount.Text = users.Count + " of " + manager.CountAll() + " accounts shown";
                loading = false;
                if (selectId.HasValue)
                {
                    foreach (DataGridViewRow row in dgvUsers.Rows)
                    {
                        User rowUser = row.DataBoundItem as User;
                        if (rowUser != null && rowUser.UserId == selectId.Value)
                        {
                            row.Selected = true;
                            dgvUsers.CurrentCell = row.Cells[0];
                            break;
                        }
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

        private void OnGridSelection(object sender, EventArgs e)
        {
            if (!loading)
                selected = dgvUsers.CurrentRow == null ? null : dgvUsers.CurrentRow.DataBoundItem as User;
        }

        private void UsersGrid_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;
            DataGridView.HitTestInfo hit = dgvUsers.HitTest(e.X, e.Y);
            if (hit.RowIndex < 0)
                return;
            dgvUsers.ClearSelection();
            dgvUsers.Rows[hit.RowIndex].Selected = true;
            dgvUsers.CurrentCell = dgvUsers.Rows[hit.RowIndex].Cells[0];
        }

        private void OnUserActionClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvUsers.Columns[e.ColumnIndex].Name != "colActions")
                return;
            dgvUsers.ClearSelection();
            dgvUsers.Rows[e.RowIndex].Selected = true;
            dgvUsers.CurrentCell = dgvUsers.Rows[e.RowIndex].Cells[0];
            OnGridSelection(null, EventArgs.Empty);
            if (selected == null)
                return;
            if (string.Equals(selected.Username, "campus.registrar", StringComparison.OrdinalIgnoreCase))
            {
                if (navigate != null)
                    navigate("Audit Logs");
                else
                    MessageBox.Show("Open Audit Logs from the Admin navigation to review system activity.", "Audit Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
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

        private void OnAdd(object sender, EventArgs e)
        {
            OpenUserForm(null);
        }

        private void EditSelectedUser()
        {
            if (selected != null)
                OpenUserForm(selected);
        }

        private void OpenUserForm(User user)
        {
            int loadLimit = defaultFacultyMaxUnits;
            if (user != null && user.GetRole() == UserRole.Faculty)
                facultyMaxUnits.TryGetValue(user.UserId, out loadLimit);
            if (loadLimit <= 0)
                loadLimit = defaultFacultyMaxUnits;
            User current = Session.CurrentUser;
            using (var dialog = new UserForm(user, loadLimit, current == null ? 0 : current.UserId))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                if (user != null && user.GetRole() == UserRole.Faculty)
                    facultyLimitsLoaded = false;
                LoadUsers(dialog.SavedUserId);
                UpdateAdminMetrics();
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
                User current = Session.CurrentUser;
                manager.DeleteUser(selected.UserId, current == null ? 0 : current.UserId);
                selected = null;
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

        private void SetupGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Columns.Clear();
            AddColumn("colId", "Employee ID", "DisplayId", 12);
            AddColumn("colName", "User", "GridName", 22);
            AddColumn("colRole", "Role", "RoleName", 11);
            AddColumn("colDept", "Department", "DepartmentName", 19);
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLoadLimit", HeaderText = "Load Limit", FillWeight = 13, SortMode = DataGridViewColumnSortMode.NotSortable, ReadOnly = true });
            AddColumn("colStatus", "Status", "Status", 10);
            dgvUsers.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "colActions", HeaderText = "Actions", UseColumnTextForButtonValue = false,
                SortMode = DataGridViewColumnSortMode.NotSortable, FillWeight = 16, FlatStyle = FlatStyle.Flat,
                ReadOnly = true, DefaultCellStyle = { BackColor = Color.White, ForeColor = Color.FromArgb(0, 79, 73), Font = new Font("Segoe UI", 8F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvUsers.RowTemplate.Height = 60;
            dgvUsers.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersHeight = 40;
        }

        private void AddColumn(string name, string header, string property, int width)
        {
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = name, HeaderText = header, DataPropertyName = property, FillWeight = width, SortMode = DataGridViewColumnSortMode.Automatic, ReadOnly = true });
        }

        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0)
                return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            string value = e.Value == null ? "" : e.Value.ToString();
            User rowUser = e.RowIndex >= 0 && e.RowIndex < dgvUsers.Rows.Count ? dgvUsers.Rows[e.RowIndex].DataBoundItem as User : null;
            if (rowUser != null && column == "colName")
            {
                e.Value = rowUser.GridName + Environment.NewLine + rowUser.Email;
                e.FormattingApplied = true;
            }
            else if (rowUser != null && column == "colLoadLimit")
            {
                if (rowUser.GetRole() == UserRole.Faculty)
                {
                    int maxUnits;
                    e.Value = facultyMaxUnits.TryGetValue(rowUser.UserId, out maxUnits) ? maxUnits + " units max" : defaultFacultyMaxUnits + " units max";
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
                e.Value = string.Equals(rowUser.Username, "campus.registrar", StringComparison.OrdinalIgnoreCase) ? "Audit Log" : rowUser.GetRole() == UserRole.Registrar ? "Reset Password" : rowUser.GetRole() == UserRole.Faculty ? "Edit Role" : "Audit Log";
                e.FormattingApplied = true;
            }
        }

        private void OnPillCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string column = dgvUsers.Columns[e.ColumnIndex].Name;
            if (column == "colActions")
            {
                string actionText = Convert.ToString(e.FormattedValue);
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                Rectangle button = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y + Math.Max(4, (e.CellBounds.Height - 32) / 2), Math.Max(40, e.CellBounds.Width - 20), 32);
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                using (var fill = new SolidBrush(Color.White))
                using (var border = new Pen(Color.FromArgb(190, 204, 201), 1F))
                {
                    int radius = 8;
                    path.AddArc(button.Left, button.Top, radius * 2, radius * 2, 180, 90);
                    path.AddArc(button.Right - radius * 2, button.Top, radius * 2, radius * 2, 270, 90);
                    path.AddArc(button.Right - radius * 2, button.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                    path.AddArc(button.Left, button.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                    path.CloseFigure();
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(fill, path);
                    e.Graphics.DrawPath(border, path);
                }
                TextRenderer.DrawText(e.Graphics, actionText, new Font("Segoe UI", 8F, FontStyle.Bold), button, Color.FromArgb(0, 79, 73), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }
            if (column != "colRole" && column != "colStatus")
                return;
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(text))
                return;
            Color back = column == "colRole" ? (text == "Admin" ? Color.FromArgb(255, 243, 199) : text == "Registrar" ? Color.FromArgb(222, 237, 234) : Color.FromArgb(236, 239, 238)) : (text == "Active" ? Color.FromArgb(220, 252, 231) : text == "Inactive" ? Color.FromArgb(229, 231, 235) : Color.FromArgb(254, 226, 226));
            Color fore = column == "colRole" ? (text == "Admin" ? Color.FromArgb(146, 64, 14) : Color.FromArgb(0, 79, 73)) : (text == "Active" ? Color.FromArgb(22, 101, 52) : text == "Inactive" ? Color.FromArgb(75, 85, 99) : Color.FromArgb(153, 27, 27));
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Size textSize = TextRenderer.MeasureText(text, dgvUsers.Font);
            int pillWidth = Math.Min(e.CellBounds.Width - 12, textSize.Width + 18);
            int pillHeight = 23;
            Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2, e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2, pillWidth, pillHeight);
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
            TextRenderer.DrawText(e.Graphics, text, dgvUsers.Font, pill, fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        private void PopulateDesignerPreview()
        {
            lblTotalUsersValue.Text = "128";
            lblFacultyMembersValue.Text = "45";
            lblDepartmentsValue.Text = "5";
            lblActiveTermsValue.Text = "1";
            dgvUsers.Rows.Add("USR-004", "Clarissa Ramos\nregistrar@stclaire.edu", "Registrar", "Registrar Office", "—", "Active", "Reset Password");
            dgvUsers.Rows.Add("USR-019", "Elena M. Reyes\ne.reyes@stclaire.edu", "Faculty", "Computer Science", "24 units max", "Active", "Edit Role");
            dgvUsers.Rows.Add("USR-042", "Marco Villanueva\nm.villanueva@stclaire.edu", "Faculty", "Information Technology", "24 units max", "Active", "Edit Role");
            dgvUsers.Rows.Add("USR-002", "Arthur Dizon\nsysadmin@stclaire.edu", "Admin", "—", "—", "Active", "Audit Log");
        }

        private void UpdateAdminMetrics()
        {
            try
            {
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

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Something went wrong.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void InitializeUserManagementAppearance()
        {
            metricValues[0] = lblTotalUsersValue;
            metricValues[1] = lblFacultyMembersValue;
            metricValues[2] = lblDepartmentsValue;
            metricValues[3] = lblActiveTermsValue;
            lblTitle.Visible = false;
            lblCount.Visible = true;
            Resize += (sender, args) => LayoutAdminUserManagement();
            LayoutAdminUserManagement();
        }

        private void LayoutAdminUserManagement()
        {
            int margin = 16;
            int width = Math.Max(320, ClientSize.Width - margin * 2);
            bool narrow = width < 780;
            int cardColumns = narrow ? 2 : 4;
            int cardAreaHeight = narrow ? 284 : 134;
            int toolbarTop = cardAreaHeight + 20;
            int toolbarHeight = width < 850 ? 104 : 66;
            int gap = 16;
            int cardWidth = Math.Max(120, (width - gap * (cardColumns - 1)) / cardColumns);
            Control[] cards = { cardTotalUsers, cardFacultyMembers, cardDepartments, cardActiveTerms };
            for (int index = 0; index < cards.Length; index++)
            {
                int column = index % cardColumns;
                int row = index / cardColumns;
                cards[index].SetBounds(margin + column * (cardWidth + gap), row * 142, cardWidth, 134);
                RoundedPanel card = cards[index] as RoundedPanel;
                Label icon = card.Controls.OfType<Label>().LastOrDefault();
                if (icon != null)
                    icon.SetBounds(Math.Max(16, card.ClientSize.Width - 56), 14, 40, 40);
            }
            pnlToolbar.SetBounds(margin, toolbarTop, width, toolbarHeight);
            if (width < 850)
            {
                txtSearch.SetBounds(12, 8, Math.Max(180, width - 202), 36);
                btnAdd.SetBounds(width - 188, 8, 176, 36);
                cboRoleFilter.SetBounds(12, 55, 120, 36);
                cboStatusFilter.SetBounds(142, 55, 124, 36);
                btnClear.SetBounds(276, 55, 76, 36);
            }
            else
            {
                const int y = 15;
                int searchWidth = Math.Min(300, Math.Max(220, width - 670));
                txtSearch.SetBounds(12, y, searchWidth, 36);
                cboRoleFilter.SetBounds(txtSearch.Right + 12, y, 120, 36);
                cboStatusFilter.SetBounds(cboRoleFilter.Right + 10, y, 124, 36);
                btnClear.SetBounds(cboStatusFilter.Right + 8, y, 76, 36);
                btnAdd.SetBounds(width - 188, y, 176, 36);
            }
            int gridTop = toolbarTop + toolbarHeight + 30;
            lblCount.SetBounds(margin, gridTop - 23, width, 18);
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            dgvUsers.SetBounds(margin, gridTop, width, Math.Max(140, ClientSize.Height - gridTop - margin));
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        }
    }
}
