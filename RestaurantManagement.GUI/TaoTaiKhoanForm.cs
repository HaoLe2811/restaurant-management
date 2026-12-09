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
        public string MatKhauTam { get; private set; }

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
                labelMatKhau.Visible = textMatKhau.Visible = true;
                labelXacNhan.Visible = textXacNhan.Visible = true;
            }
        }

        private void buttonTao_Click(object sender, EventArgs e)
        {
            try
            {
                if (khoiTaoQuanLy)
                {
                    if (textMatKhau.Text != textXacNhan.Text)
                        throw new InvalidOperationException("Mật khẩu xác nhận chưa khớp.");
                    taiKhoanBLL.TaoQuanLyDauTien(TenDangNhap, textHoTen.Text, textMatKhau.Text);
                }
                else
                {
                    MatKhauTam = taiKhoanBLL.Luu(new TaiKhoanDTO
                    {
                        TenDangNhap = TenDangNhap,
                        HoTen = textHoTen.Text.Trim(),
                        LienHe = textLienHe.Text.Trim(),
                        TenVaiTro = comboVaiTro.SelectedItem as string
                    });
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
