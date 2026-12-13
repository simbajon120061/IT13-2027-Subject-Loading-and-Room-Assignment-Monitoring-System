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
            AcceptButton = btnLogin;
            txtPassword.UseSystemPasswordChar = true;
            lblError.Text = "";
            ApplyRoundedRegion(card, 16);
            ApplyRoundedRegion(btnLogin, 8);
            ApplyRoundedRegion(brandMark, 14);
            lblEmailIcon.BringToFront();
            lblPasswordIcon.BringToFront();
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
                User user = authentication.Authenticate(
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

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not sign in.\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbShowHide_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !cbShowHide.Checked;
        }

        private void card_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(210, 222, 218), 1F))
            using (var path = RoundedPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 16))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void card_Resize(object sender, EventArgs e)
        {
            ApplyRoundedRegion(card, 16);
            card.Invalidate();
        }

        private void brandPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var wash = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(wash, 250, -90, 260, 260);
                e.Graphics.FillEllipse(wash, -145, 405, 310, 310);
            }
            using (var line = new Pen(Color.FromArgb(65, 211, 234, 228), 1F))
                e.Graphics.DrawLine(line, 43, 356, 325, 356);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width < 2 || control.Height < 2) return;
            using (var path = RoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                if (control.Region != null) control.Region.Dispose();
                control.Region = new Region(path);
            }
        }

        private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

    }
}
