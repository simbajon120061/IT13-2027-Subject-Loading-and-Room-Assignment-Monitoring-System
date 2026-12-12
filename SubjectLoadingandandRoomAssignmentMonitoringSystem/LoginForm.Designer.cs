namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblQuote2 = new System.Windows.Forms.Label();
            this.lblQuote1 = new System.Windows.Forms.Label();
            this.cbShowHide = new System.Windows.Forms.CheckBox();
            this.card = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.roleSelector = new System.Windows.Forms.Panel();
            this.rbRegistrar = new System.Windows.Forms.RadioButton();
            this.rbAdmin = new System.Windows.Forms.RadioButton();
            this.rbFaculty = new System.Windows.Forms.RadioButton();
            this.lblAccessHint = new System.Windows.Forms.Label();
            this.lblEmailIcon = new System.Windows.Forms.Label();
            this.lblPasswordIcon = new System.Windows.Forms.Label();
            this.lblForgotPassword = new System.Windows.Forms.Label();
            this.cbKeepSession = new System.Windows.Forms.CheckBox();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.card.SuspendLayout();
            this.roleSelector.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(43)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(38, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(404, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sign in to your workspace";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(57)))), ((int)(((byte)(56)))));
            this.label3.Location = new System.Drawing.Point(40, 235);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "University Email or ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(57)))), ((int)(((byte)(56)))));
            this.label4.Location = new System.Drawing.Point(40, 307);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "Password";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.Location = new System.Drawing.Point(72, 261);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(368, 29);
            this.txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(72, 331);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(368, 29);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(42, 449);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(398, 42);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "↪   Sign In as Registrar";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(0, 0);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 23);
            this.btnExit.TabIndex = 11;
            this.btnExit.Visible = false;
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblError.ForeColor = System.Drawing.Color.Firebrick;
            this.lblError.Location = new System.Drawing.Point(42, 421);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(398, 22);
            this.lblError.TabIndex = 10;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 0;
            // 
            // lblQuote2
            // 
            this.lblQuote2.Location = new System.Drawing.Point(0, 0);
            this.lblQuote2.Name = "lblQuote2";
            this.lblQuote2.Size = new System.Drawing.Size(100, 23);
            this.lblQuote2.TabIndex = 0;
            // 
            // lblQuote1
            // 
            this.lblQuote1.Location = new System.Drawing.Point(0, 0);
            this.lblQuote1.Name = "lblQuote1";
            this.lblQuote1.Size = new System.Drawing.Size(100, 23);
            this.lblQuote1.TabIndex = 0;
            // 
            // cbShowHide
            // 
            this.cbShowHide.AutoSize = true;
            this.cbShowHide.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cbShowHide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.cbShowHide.Location = new System.Drawing.Point(42, 365);
            this.cbShowHide.Name = "cbShowHide";
            this.cbShowHide.Size = new System.Drawing.Size(126, 23);
            this.cbShowHide.TabIndex = 2;
            this.cbShowHide.Text = "Show password";
            this.cbShowHide.CheckedChanged += new System.EventHandler(this.cbShowHide_CheckedChanged);
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.Controls.Add(this.lblTitle);
            this.card.Controls.Add(this.lblSubtitle);
            this.card.Controls.Add(this.lblRole);
            this.card.Controls.Add(this.roleSelector);
            this.card.Controls.Add(this.lblAccessHint);
            this.card.Controls.Add(this.label3);
            this.card.Controls.Add(this.lblEmailIcon);
            this.card.Controls.Add(this.txtUsername);
            this.card.Controls.Add(this.label4);
            this.card.Controls.Add(this.lblPasswordIcon);
            this.card.Controls.Add(this.txtPassword);
            this.card.Controls.Add(this.lblForgotPassword);
            this.card.Controls.Add(this.cbShowHide);
            this.card.Controls.Add(this.cbKeepSession);
            this.card.Controls.Add(this.lblError);
            this.card.Controls.Add(this.btnLogin);
            this.card.Controls.Add(this.btnExit);
            this.card.Controls.Add(this.lblFooter);
            this.card.Controls.Add(this.lblVersion);
            this.card.Location = new System.Drawing.Point(260, 52);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(480, 650);
            this.card.TabIndex = 0;
            this.card.Paint += new System.Windows.Forms.PaintEventHandler(this.card_Paint);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(398, 38);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Select your institutional role and enter your university credentials to continue." +
    "";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(57)))), ((int)(((byte)(56)))));
            this.lblRole.Location = new System.Drawing.Point(40, 125);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(91, 20);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "Access Role";
            // 
            // roleSelector
            // 
            this.roleSelector.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.roleSelector.Controls.Add(this.rbRegistrar);
            this.roleSelector.Controls.Add(this.rbAdmin);
            this.roleSelector.Controls.Add(this.rbFaculty);
            this.roleSelector.Location = new System.Drawing.Point(40, 147);
            this.roleSelector.Name = "roleSelector";
            this.roleSelector.Size = new System.Drawing.Size(400, 38);
            this.roleSelector.TabIndex = 3;
            // 
            // rbRegistrar
            // 
            this.rbRegistrar.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbRegistrar.Checked = true;
            this.rbRegistrar.FlatAppearance.BorderSize = 0;
            this.rbRegistrar.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.rbRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbRegistrar.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.rbRegistrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(43)))), ((int)(((byte)(42)))));
            this.rbRegistrar.Location = new System.Drawing.Point(2, 2);
            this.rbRegistrar.Name = "rbRegistrar";
            this.rbRegistrar.Size = new System.Drawing.Size(132, 34);
            this.rbRegistrar.TabIndex = 0;
            this.rbRegistrar.TabStop = true;
            this.rbRegistrar.Text = "Registrar";
            this.rbRegistrar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbRegistrar.CheckedChanged += new System.EventHandler(this.Role_CheckedChanged);
            // 
            // rbAdmin
            // 
            this.rbAdmin.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbAdmin.FlatAppearance.BorderSize = 0;
            this.rbAdmin.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.rbAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbAdmin.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.rbAdmin.Location = new System.Drawing.Point(134, 2);
            this.rbAdmin.Name = "rbAdmin";
            this.rbAdmin.Size = new System.Drawing.Size(132, 34);
            this.rbAdmin.TabIndex = 1;
            this.rbAdmin.Text = "Admin";
            this.rbAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbAdmin.CheckedChanged += new System.EventHandler(this.Role_CheckedChanged);
            // 
            // rbFaculty
            // 
            this.rbFaculty.Appearance = System.Windows.Forms.Appearance.Button;
            this.rbFaculty.FlatAppearance.BorderSize = 0;
            this.rbFaculty.FlatAppearance.CheckedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.rbFaculty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbFaculty.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.rbFaculty.Location = new System.Drawing.Point(266, 2);
            this.rbFaculty.Name = "rbFaculty";
            this.rbFaculty.Size = new System.Drawing.Size(132, 34);
            this.rbFaculty.TabIndex = 2;
            this.rbFaculty.Text = "Faculty";
            this.rbFaculty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbFaculty.CheckedChanged += new System.EventHandler(this.Role_CheckedChanged);
            // 
            // lblAccessHint
            // 
            this.lblAccessHint.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblAccessHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.lblAccessHint.Location = new System.Drawing.Point(40, 190);
            this.lblAccessHint.Name = "lblAccessHint";
            this.lblAccessHint.Size = new System.Drawing.Size(400, 30);
            this.lblAccessHint.TabIndex = 4;
            this.lblAccessHint.Text = "Operational access: subject offerings, faculty loading, room assignment, and conf" +
    "lict monitoring.";
            // 
            // lblEmailIcon
            // 
            this.lblEmailIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 11F);
            this.lblEmailIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblEmailIcon.Location = new System.Drawing.Point(42, 261);
            this.lblEmailIcon.Name = "lblEmailIcon";
            this.lblEmailIcon.Size = new System.Drawing.Size(28, 30);
            this.lblEmailIcon.TabIndex = 6;
            this.lblEmailIcon.Text = "✉";
            this.lblEmailIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPasswordIcon
            // 
            this.lblPasswordIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 11F);
            this.lblPasswordIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblPasswordIcon.Location = new System.Drawing.Point(43, 331);
            this.lblPasswordIcon.Name = "lblPasswordIcon";
            this.lblPasswordIcon.Size = new System.Drawing.Size(28, 30);
            this.lblPasswordIcon.TabIndex = 8;
            this.lblPasswordIcon.Text = "🔒";
            this.lblPasswordIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblForgotPassword
            // 
            this.lblForgotPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblForgotPassword.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblForgotPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(79)))), ((int)(((byte)(72)))));
            this.lblForgotPassword.Location = new System.Drawing.Point(317, 305);
            this.lblForgotPassword.Name = "lblForgotPassword";
            this.lblForgotPassword.Size = new System.Drawing.Size(123, 20);
            this.lblForgotPassword.TabIndex = 9;
            this.lblForgotPassword.Text = "Forgot password?";
            this.lblForgotPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbKeepSession
            // 
            this.cbKeepSession.AutoSize = true;
            this.cbKeepSession.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cbKeepSession.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.cbKeepSession.Location = new System.Drawing.Point(42, 395);
            this.cbKeepSession.Name = "cbKeepSession";
            this.cbKeepSession.Size = new System.Drawing.Size(248, 23);
            this.cbKeepSession.TabIndex = 3;
            this.cbKeepSession.Text = "Keep session active on this terminal";
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.lblFooter.Location = new System.Drawing.Point(42, 525);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(310, 26);
            this.lblFooter.TabIndex = 12;
            this.lblFooter.Text = "Need an account? Contact System Admin.";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVersion
            // 
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(105)))), ((int)(((byte)(103)))));
            this.lblVersion.Location = new System.Drawing.Point(354, 525);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(86, 26);
            this.lblVersion.TabIndex = 13;
            this.lblVersion.Text = "v2.4.8";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LoginForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.card);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(720, 700);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign in | Class Scheduler";
            this.Resize += new System.EventHandler(this.LoginForm_Resize);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.roleSelector.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Label lblTitle, label2, label3, label4;
        private System.Windows.Forms.TextBox txtUsername, txtPassword;
        private System.Windows.Forms.Button btnLogin, btnExit;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblQuote1, lblQuote2;
        private System.Windows.Forms.CheckBox cbShowHide;
        private System.Windows.Forms.Panel card, roleSelector;
        private System.Windows.Forms.Label lblSubtitle, lblRole, lblAccessHint, lblEmailIcon, lblPasswordIcon;
        private System.Windows.Forms.RadioButton rbRegistrar, rbAdmin, rbFaculty;
        private System.Windows.Forms.Label lblForgotPassword, lblFooter, lblVersion;
        private System.Windows.Forms.CheckBox cbKeepSession;
    }
}
