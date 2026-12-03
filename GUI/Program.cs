using System.Windows.Forms;

namespace QLCuaHangSuaVinamilk.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var loginForm = new frmDangNhap();
                if (loginForm.ShowDialog() != DialogResult.OK)
                    break;

                using var mainForm = new frmMain();
                Application.Run(mainForm);

                if (!mainForm.IsLogoutRequested)
                    break;

                SessionManager.Clear();
            }
        }
    }
}
