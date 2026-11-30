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

            try
            {
                // Creates admin / Admin@123 the first time, when the Users table is empty.
                new UserManager(new UserRepository(DbConnectionFactory.Default)).EnsureDefaultAdmin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to the database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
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
