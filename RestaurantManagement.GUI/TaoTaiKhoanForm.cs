using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class TaoTaiKhoanForm : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL;
        private readonly bool khoiTaoQuanLy;

        public string TenDangNhap => textTen.Text.Trim();

        public TaoTaiKhoanForm()
        {
            InitializeComponent();
        }

        public TaoTaiKhoanForm(TaiKhoanBLL taiKhoanBLL, bool khoiTaoQuanLy = false) : this()
        {
            this.taiKhoanBLL = taiKhoanBLL;
            this.khoiTaoQuanLy = khoiTaoQuanLy;
            comboVaiTro.SelectedItem = "Phục vụ";

            if (khoiTaoQuanLy)
            {
                Text = "Tạo quản lý đầu tiên";
                labelLienHe.Visible = textLienHe.Visible = false;
                labelVaiTro.Visible = comboVaiTro.Visible = false;
                int khoangCach = textLienHe.Top - textMatKhau.Top;
                buttonTao.Top -= khoangCach;
                buttonHuy.Top -= khoangCach;
                Height -= khoangCach;
            }
        }

        private void buttonTao_Click(object sender, EventArgs e)
        {
            try
            {
                if (textMatKhau.Text != textXacNhan.Text)
                    throw new InvalidOperationException("Mật khẩu xác nhận chưa khớp.");

                if (khoiTaoQuanLy)
                {
                    taiKhoanBLL.TaoQuanLyDauTien(TenDangNhap, textHoTen.Text, textMatKhau.Text);
                }
                else
                {
                    taiKhoanBLL.Luu(new TaiKhoanDTO
                    {
                        TenDangNhap = TenDangNhap,
                        HoTen = textHoTen.Text.Trim(),
                        LienHe = textLienHe.Text.Trim(),
                        TenVaiTro = comboVaiTro.SelectedItem as string
                    }, textMatKhau.Text);
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
