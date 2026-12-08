using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class TaiKhoanControl : UserControl
    {
        private TaiKhoanBLL taiKhoanBLL;
        private int maTaiKhoan;
        public TaiKhoanControl()
        {
            InitializeComponent();
        }
        public TaiKhoanControl(PhienDangNhap phien) : this()
        {
            taiKhoanBLL = new TaiKhoanBLL(phien);
            TaiLai();
        }
        private void TaiLai()
        {
            try
            {
                gridTaiKhoan.DataSource = taiKhoanBLL.LayDanhSach();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private TaiKhoanDTO DangChon
        {
            get
            {
                if (gridTaiKhoan.CurrentRow == null)
                {
                    return null;
                }
                return gridTaiKhoan.CurrentRow.DataBoundItem as TaiKhoanDTO;
            }
        }
        private void gridTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            TaiKhoanDTO taiKhoan = DangChon;
            if (taiKhoan == null)
                return;
            maTaiKhoan = taiKhoan.MaTaiKhoan;
            textTen.Text = taiKhoan.TenDangNhap;
            textTen.ReadOnly = true;
            textHoTen.Text = taiKhoan.HoTen;
            textLienHe.Text = taiKhoan.LienHe;
            comboVaiTro.SelectedItem = taiKhoan.TenVaiTro;
        }
        private void buttonMoi_Click(object sender, EventArgs e)
        {
            maTaiKhoan = 0;
            textTen.Clear();
            textHoTen.Clear();
            textLienHe.Clear();
            textTen.ReadOnly = false;
            comboVaiTro.SelectedIndex = 1;
            textTen.Focus();
        }
        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string matKhauTam = taiKhoanBLL.Luu(new TaiKhoanDTO
                {
                    MaTaiKhoan = maTaiKhoan,
                    TenDangNhap = textTen.Text.Trim(),
                    HoTen = textHoTen.Text.Trim(),
                    LienHe = textLienHe.Text.Trim(),
                    TenVaiTro = comboVaiTro.SelectedItem as string
                });
                TaiLai();
                if (matKhauTam == null)
                {
                    MessageBox.Show(this, "Đã lưu tài khoản.");
                }
                else
                {
                    MessageBox.Show(this, "Mật khẩu tạm của tài khoản mới: " + matKhauTam + "\nYêu cầu nhân viên đổi khi đăng nhập.");
                }
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonKhoa_Click(object sender, EventArgs e)
        {
            TaiKhoanDTO taiKhoan = DangChon;
            if (taiKhoan == null)
                return;
            if (MessageBox.Show(this, (taiKhoan.DangHoatDong ? "Khóa " : "Mở khóa ") + taiKhoan.TenDangNhap + "?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                taiKhoanBLL.DatHoatDong(taiKhoan.MaTaiKhoan, !taiKhoan.DangHoatDong);
                TaiLai();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonDatLai_Click(object sender, EventArgs e)
        {
            TaiKhoanDTO taiKhoan = DangChon;
            if (taiKhoan == null)
                return;
            if (MessageBox.Show(this, "Đã xác minh yêu cầu của " + taiKhoan.TenDangNhap + " và đặt lại mật khẩu?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                string matKhauTam = taiKhoanBLL.DatLaiMatKhau(taiKhoan.MaTaiKhoan);
                TaiLai();
                MessageBox.Show(this, "Mật khẩu tạm (chỉ hiện lần này):\n" + matKhauTam);
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonTaiLai_Click(object sender, EventArgs e)
        {
            TaiLai();
        }
    }
}
