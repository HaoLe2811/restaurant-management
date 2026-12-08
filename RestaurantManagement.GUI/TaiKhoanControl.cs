using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class TaiKhoanControl : UserControl
    {
        private TaiKhoanBLL bll;
        private int ma;
        public TaiKhoanControl() { InitializeComponent(); }
        public TaiKhoanControl(PhienDangNhap phien) : this() { bll = new TaiKhoanBLL(phien); TaiLai(); }
        private void TaiLai() { ThongBao.ThucHien(this, () => { gridTaiKhoan.DataSource = bll.LayDanhSach(); }); }
        private TaiKhoanDTO DangChon { get { return gridTaiKhoan.CurrentRow == null ? null : gridTaiKhoan.CurrentRow.DataBoundItem as TaiKhoanDTO; } }
        private void gridTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            var t = DangChon;
            if (t == null) return;
            ma = t.MaTaiKhoan; textTen.Text = t.TenDangNhap; textTen.ReadOnly = true;
            textHoTen.Text = t.HoTen; textLienHe.Text = t.LienHe; comboVaiTro.SelectedItem = t.TenVaiTro;
        }
        private void buttonMoi_Click(object sender, EventArgs e)
        { ma = 0; textTen.Clear(); textHoTen.Clear(); textLienHe.Clear(); textTen.ReadOnly = false; comboVaiTro.SelectedIndex = 1; textTen.Focus(); }
        private void buttonLuu_Click(object sender, EventArgs e)
        {
            ThongBao.ThucHien(this, () =>
            {
                string tam = bll.Luu(new TaiKhoanDTO { MaTaiKhoan = ma, TenDangNhap = textTen.Text.Trim(),
                    HoTen = textHoTen.Text.Trim(), LienHe = textLienHe.Text.Trim(), TenVaiTro = comboVaiTro.SelectedItem as string });
                TaiLai();
                MessageBox.Show(this, tam == null ? "Đã lưu tài khoản." : "Đã tạo tài khoản. Mật khẩu tạm (chỉ hiện lần này):\n" + tam + "\nYêu cầu nhân viên đổi khi đăng nhập.");
            });
        }
        private void buttonKhoa_Click(object sender, EventArgs e)
        {
            var t = DangChon; if (t == null) return;
            if (MessageBox.Show(this, (t.DangHoatDong ? "Khóa " : "Mở khóa ") + t.TenDangNhap + "?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            ThongBao.ThucHien(this, () => { bll.DatHoatDong(t.MaTaiKhoan, !t.DangHoatDong); TaiLai(); });
        }
        private void buttonDatLai_Click(object sender, EventArgs e)
        {
            var t = DangChon; if (t == null) return;
            if (MessageBox.Show(this, "Đã xác minh yêu cầu của " + t.TenDangNhap + " và đặt lại mật khẩu?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            ThongBao.ThucHien(this, () => { string tam = bll.DatLaiMatKhau(t.MaTaiKhoan); TaiLai(); MessageBox.Show(this, "Mật khẩu tạm (chỉ hiện lần này):\n" + tam); });
        }
        private void buttonTaiLai_Click(object sender, EventArgs e) { TaiLai(); }
    }
}
