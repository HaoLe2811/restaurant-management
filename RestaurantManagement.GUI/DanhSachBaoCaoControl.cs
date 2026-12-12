using System;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    public partial class DanhSachBaoCaoControl : UserControl
    {
        public event EventHandler MoDoanhThu;
        public event EventHandler MoLuotPhucVu;
        public event EventHandler MoThuTienTheoThuNgan;
        public event EventHandler MoMonBanChay;
        public event EventHandler MoDatBan;

        private void buttonDatBan_Click(object sender, EventArgs e) { MoDatBan?.Invoke(this, EventArgs.Empty); }

        public DanhSachBaoCaoControl()
        {
            InitializeComponent();
        }

        private void buttonMonBanChay_Click(object sender, EventArgs e)
        {
            MoMonBanChay?.Invoke(this, EventArgs.Empty);
        }

        private void buttonLuotPhucVu_Click(object sender, EventArgs e)
        {
            MoLuotPhucVu?.Invoke(this, EventArgs.Empty);
        }

        private void buttonDoanhThu_Click(object sender, EventArgs e)
        {
            MoDoanhThu?.Invoke(this, EventArgs.Empty);
        }

        private void buttonThuNgan_Click(object sender, EventArgs e)
        {
            MoThuTienTheoThuNgan?.Invoke(this, EventArgs.Empty);
        }
    }
}
