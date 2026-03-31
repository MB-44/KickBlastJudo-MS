using KickBlastJudo.Forms;
using KickBlastJudo.Data;

namespace KickBlastJudo
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                var initializer = new DatabaseInitializer();
                initializer.EnsureDatabaseCreated();

                var dbManager = new DatabaseManager();
                dbManager.EnableWAL();

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during startup: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
