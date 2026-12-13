using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    public partial class LoginForm : Form
    {
        private readonly IAuthenticationService authentication;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public User AuthenticatedUser { get; private set; }

        // Used by the WinForms designer. The application supplies authentication through the overload below.
        public LoginForm()
        {
            InitializeComponent();
            InitializeLoginAppearance();
        }

        public LoginForm(IAuthenticationService authentication) : this()
        {
            this.authentication = authentication ?? throw new ArgumentNullException(nameof(authentication));
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string error;
                if (authentication == null)
                    throw new InvalidOperationException("An authentication service must be supplied to the login form.");
                User user = authentication.Authenticate(txtUsername.Text.Trim().ToLowerInvariant(), txtPassword.Text, out error);
                if (user == null)
                {
                    lblError.Text = error;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not sign in.\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbShowHide_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !cbShowHide.Checked;
        }
    }
}
