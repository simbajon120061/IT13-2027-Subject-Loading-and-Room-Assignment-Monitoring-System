using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using static System.Collections.Specialized.BitVector32;


namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    public partial class LoginForm : Form
    {
        private readonly UserManager userManager =
            new UserManager(new UserRepository(DbConnectionFactory.Default));

        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;            // Enter key signs in
            txtPassword.UseSystemPasswordChar = true;
            lblError.Text = "";

            btnExit.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            CenterLoginCard();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string error;
                User user = userManager.Authenticate(
                    txtUsername.Text.Trim().ToLowerInvariant(),
                    txtPassword.Text,
                    out error);
                if (user == null)
                {
                    lblError.Text = error;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Session.CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not sign in.\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {

        }

        private void lblQuote1_Click(object sender, EventArgs e)
        {

        }

        private void cbShowHide_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !cbShowHide.Checked;
        }

        private void LoginForm_Resize(object sender, EventArgs e)
        {
            CenterLoginCard();
        }

        private void CenterLoginCard()
        {
            if (card == null) return;
            card.Left = Math.Max(12, (ClientSize.Width - card.Width) / 2);
            card.Top = Math.Max(12, (ClientSize.Height - card.Height) / 2);
        }

        private void card_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(54, 155, 151), 1.5f))
            {
                pen.DashStyle = DashStyle.Dot;
                e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 3, card.Height - 3);
            }
        }

        private void Role_CheckedChanged(object sender, EventArgs e)
        {
            if (sender == rbRegistrar && rbRegistrar.Checked)
                btnLogin.Text = "↪   Sign In as Registrar";
            else if (sender == rbAdmin && rbAdmin.Checked)
                btnLogin.Text = "↪   Sign In as Admin";
            else if (sender == rbFaculty && rbFaculty.Checked)
                btnLogin.Text = "↪   Sign In as Faculty";
        }
    }
}
