using System;
using System.Windows.Forms;

namespace SporSalonuTakip
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Önce giriş ekranı açılır. Giriş başarılıysa ana menü açılır.
            using (var giris = new FrmGiris())
            {
                if (giris.ShowDialog() != DialogResult.OK) return;
            }
            Application.Run(new FrmAnaMenu());
        }
    }
}
