using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class DangNhapForm : Form
    {
        public PhienDangNhap Phien
        {
            get; private set;
        }
        public DangNhapForm()
        {
            InitializeComponent();
        }
        private void buttonDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                Phien = new TaiKhoanBLL().DangNhap(textTen.Text, textMatKhau.Text);
                if (Phien.TaiKhoan.PhaiDoiMatKhau)
                {
                    using (var f = new DoiMatKhauForm(Phien))
                    {
                        if (f.ShowDialog(this) != DialogResult.OK)
                        {
                            Phien.DangXuat();
                            Phien = null;
                            return;
                        }
                    }
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonKhoiTao_Click(object sender, EventArgs e)
        {
            try
            {
                new TaiKhoanBLL().TaoQuanLyDauTien(textTen.Text, textHoTen.Text, textMatKhau.Text);
                MessageBox.Show(this, "Đã tạo quản lý đầu tiên. Hãy đăng nhập.");
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonQuenMatKhau_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this, "Liên hệ Quản lý để xác minh và đặt lại mật khẩu. Sau đó đăng nhập bằng mật khẩu tạm và đổi mật khẩu.");
        }

        private void DangNhapForm_Load(object sender, EventArgs e)
        {

        }
    }
}
