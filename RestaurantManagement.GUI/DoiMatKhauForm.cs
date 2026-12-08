using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class DoiMatKhauForm : Form
    {
        private readonly PhienDangNhap phien;
        public DoiMatKhauForm()
        {
            InitializeComponent();
        }
        public DoiMatKhauForm(PhienDangNhap phien) : this()
        {
            this.phien = phien;
        }
        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                new TaiKhoanBLL(phien).DoiMatKhau(textCu.Text, textMoi.Text, textXacNhan.Text);
                DialogResult = DialogResult.OK;
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
