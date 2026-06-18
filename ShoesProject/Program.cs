using System;
using System.Windows.Forms;

namespace ShoesProject
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Заменяем ApplicationConfiguration на стандартную инициализацию:
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FormLogin formLogin = new FormLogin())
            {
                if (formLogin.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                Application.Run(new FormProducts(formLogin.CurrentUser, formLogin.IsGuest, null));
            }
        }
    }
}