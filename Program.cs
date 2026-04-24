using System;
using System.Windows.Forms;
using RestaurantOtomasyon.Data;

namespace RestaurantOtomasyon
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanı bağlantısını doğrula
            using (var context = new ApplicationDbContext())
            {
                // Mevcut veritabanına bağlan, EnsureCreated çağırma
                // çünkü veritabanı .bak dosyasından restore edildi
                if (!context.Database.CanConnect())
                {
                    MessageBox.Show("Veritabanına bağlanılamadı! Lütfen SQL Server'ın çalıştığından emin olun.",
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            Application.Run(new frmGiris());
        }
    }
}
