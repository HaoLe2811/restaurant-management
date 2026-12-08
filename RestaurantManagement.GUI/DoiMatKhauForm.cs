using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class DoiMatKhauForm : Form
    {
        private readonly PhienDangNhap phien;
        public DoiMatKhauForm() { InitializeComponent(); }
        public DoiMatKhauForm(PhienDangNhap phien) : this() { this.phien = phien; }
        private void buttonLuu_Click(object sender, EventArgs e)
        {
            ThongBao.ThucHien(this, () =>
            {
                new TaiKhoanBLL(phien).DoiMatKhau(textCu.Text, textMoi.Text, textXacNhan.Text);
                DialogResult = DialogResult.OK;
            });
        }
    }
}
