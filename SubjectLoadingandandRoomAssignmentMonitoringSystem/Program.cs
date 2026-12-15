using SubjectLoadingandandRoomAssignmentMonitoringSystem;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ApplicationServices services;
            try
            {
                var factory = DbConnectionFactory.Default;
                factory.EnsureSchema();
                services = new ApplicationServices(factory);
                // Ensures the first Admin account only when the Users table is empty.
                services.CreateUserAdministrationService().EnsureDefaultAdmin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot initialize the MySQL database. Check the connection settings in App.config.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new LoginForm(services.CreateAuthenticationService()))
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    Session.CurrentUser = login.AuthenticatedUser;
                }

                using (var main = new MainForm())
                {
                    Application.Run(main);
                }

                // Still signed in means the window was closed with X, so exit.
                // Log out clears the session, so the loop shows the login again.
                if (Session.IsLoggedIn) return;
            }
        }
    }
}
