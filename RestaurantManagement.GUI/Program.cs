using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var dangNhap = new DangNhapForm())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK) break;
                    using (var main = new MainForm(dangNhap.Phien)) Application.Run(main);
                    dangNhap.Phien.DangXuat();
                    if (!MainForm.YeuCauDangNhapLai) break;
                }
            }
        }
    }
}
