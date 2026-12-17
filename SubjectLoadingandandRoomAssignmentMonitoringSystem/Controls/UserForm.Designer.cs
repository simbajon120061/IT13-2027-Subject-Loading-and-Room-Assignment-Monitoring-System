using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class UserForm
    {
        private System.ComponentModel.IContainer components = null;
        private RoundedPanel card;
        private Label lblHeader;
        private Label lblSubtitle;
        private Label lblFirstName;
        private Label lblMiddleName;
        private Label lblLastName;
        private Label lblUsername;
        private Label lblEmail;
        private Label lblRole;
        private Label lblDepartment;
        private Label lblLoadLimit;
        private Label lblStatus;
        private Label lblPassword;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtLastName;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private ComboBox cboRole;
        private ComboBox cboDepartment;
        private NumericUpDown nudLoadLimit;
        private ComboBox cboStatus;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            card = new RoundedPanel();
            lblHeader = new Label();
            lblSubtitle = new Label();
            lblFirstName = MakeLabel("First Name", 24, 92);
            lblMiddleName = MakeLabel("Middle Name", 204, 92);
            lblLastName = MakeLabel("Last Name", 384, 92);
            lblUsername = MakeLabel("Username", 24, 160);
            lblEmail = MakeLabel("Email", 24, 228);
            lblRole = MakeLabel("Role", 24, 296);
            lblDepartment = MakeLabel("Department", 282, 296);
            lblLoadLimit = MakeLabel("Load Limit (units max)", 24, 364);
            lblStatus = MakeLabel("Status", 24, 432);
            lblPassword = MakeLabel("Password", 24, 500);
            txtFirstName = MakeTextBox(24, 114, 168);
            txtMiddleName = MakeTextBox(204, 114, 168);
            txtLastName = MakeTextBox(384, 114, 192);
            txtUsername = MakeTextBox(24, 182, 552);
            txtEmail = MakeTextBox(24, 250, 552);
            cboRole = MakeComboBox(24, 318, 240);
            cboDepartment = MakeComboBox(282, 318, 294);
            nudLoadLimit = new NumericUpDown();
            cboStatus = MakeComboBox(24, 454, 552);
            txtPassword = MakeTextBox(24, 522, 552);
            chkShowPassword = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();

            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 247);
            ClientSize = new Size(600, 690);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add User Account";

            card.BackColor = Color.White;
            card.BorderColor = Color.FromArgb(190, 204, 201);
            card.CornerRadius = 9;
            card.Dock = DockStyle.Fill;
            card.Margin = Padding.Empty;
            card.Padding = Padding.Empty;

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(28, 36, 35);
            lblHeader.Location = new Point(24, 20);
            lblHeader.Text = "Add User Account";
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(77, 91, 89);
            lblSubtitle.Location = new Point(25, 53);
            lblSubtitle.Size = new Size(540, 24);

            nudLoadLimit.Font = new Font("Segoe UI", 9F);
            nudLoadLimit.Location = new Point(24, 386);
            nudLoadLimit.Maximum = 60;
            nudLoadLimit.Minimum = 1;
            nudLoadLimit.Size = new Size(552, 27);
            nudLoadLimit.Value = 24;

            txtPassword.UseSystemPasswordChar = true;
            txtPassword.MaxLength = 128;
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(24, 553);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;

            btnSave.BackColor = Color.FromArgb(11, 83, 69);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(462, 630);
            btnSave.Size = new Size(114, 38);
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;

            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(190, 204, 201);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(48, 62, 59);
            btnCancel.Location = new Point(366, 630);
            btnCancel.Size = new Size(88, 38);
            btnCancel.Text = "Cancel";

            card.Controls.Add(lblHeader);
            card.Controls.Add(lblSubtitle);
            card.Controls.Add(lblFirstName);
            card.Controls.Add(lblMiddleName);
            card.Controls.Add(lblLastName);
            card.Controls.Add(txtFirstName);
            card.Controls.Add(txtMiddleName);
            card.Controls.Add(txtLastName);
            card.Controls.Add(lblUsername);
            card.Controls.Add(txtUsername);
            card.Controls.Add(lblEmail);
            card.Controls.Add(txtEmail);
            card.Controls.Add(lblRole);
            card.Controls.Add(cboRole);
            card.Controls.Add(lblDepartment);
            card.Controls.Add(cboDepartment);
            card.Controls.Add(lblLoadLimit);
            card.Controls.Add(nudLoadLimit);
            card.Controls.Add(lblStatus);
            card.Controls.Add(cboStatus);
            card.Controls.Add(lblPassword);
            card.Controls.Add(txtPassword);
            card.Controls.Add(chkShowPassword);
            card.Controls.Add(btnSave);
            card.Controls.Add(btnCancel);
            Controls.Add(card);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ResumeLayout(false);
        }

        private static Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 58, 55),
                Location = new Point(x, y),
                Text = text
            };
        }

        private static TextBox MakeTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(x, y),
                Size = new Size(width, 27)
            };
        }

        private static ComboBox MakeComboBox(int x, int y, int width)
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(x, y),
                Size = new Size(width, 28)
            };
        }
    }
}
