using System;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    public partial class DanhSachBaoCaoControl : UserControl
    {
        public event EventHandler MoDoanhThu;

        public DanhSachBaoCaoControl()
        {
            InitializeComponent();
        }

        private void buttonDoanhThu_Click(object sender, EventArgs e)
        {
            MoDoanhThu?.Invoke(this, EventArgs.Empty);
        }
    }
}
