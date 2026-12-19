using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class TaiKhoanControl : UserControl
    {
        private TaiKhoanBLL taiKhoanBLL;
        // Dữ liệu đang hiển thị, chỉ vẽ lại khi có thay đổi.
        private string duLieuCu = "";
        public TaiKhoanControl()
        {
            InitializeComponent();
        }
        public TaiKhoanControl(PhienDangNhap phien) : this()
        {
            taiKhoanBLL = new TaiKhoanBLL(phien);
            TaiLai();
            timerCapNhat.Start();
        }
        private void TaiLai()
        {
            try { VeDanhSach(); }
            catch (Exception loi) { ThongBao.HienThiLoi(this, loi); }
        }
        private void VeDanhSach()
        {
            var danhSach = taiKhoanBLL.LayDanhSach();
            string duLieu = "";
            foreach (TaiKhoanDTO tk in danhSach)
                duLieu += tk.MaTaiKhoan + "|" + tk.HoTen + "|" + tk.LienHe + "|" + tk.TenVaiTro + "|" + tk.DangHoatDong + ";";
            if (duLieu == duLieuCu) return;
            duLieuCu = duLieu;

            // Giữ tài khoản đang chọn và nội dung đang sửa sau khi cập nhật.
            TaiKhoanDTO cu = DangChon;
            string hoTen = textHoTen.Text;
            string lienHe = textLienHe.Text;
            object vaiTro = comboVaiTro.SelectedItem;
            gridTaiKhoan.DataSource = danhSach;
            if (cu == null) return;
            foreach (DataGridViewRow hang in gridTaiKhoan.Rows)
            {
                if (((TaiKhoanDTO)hang.DataBoundItem).MaTaiKhoan == cu.MaTaiKhoan)
                {
                    gridTaiKhoan.CurrentCell = hang.Cells[gridTaiKhoan.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index];
                    textHoTen.Text = hoTen;
                    textLienHe.Text = lienHe;
                    comboVaiTro.SelectedItem = vaiTro;
                }
            }
        }
        private void timerCapNhat_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!comboVaiTro.DroppedDown) VeDanhSach();
            }
            catch (Exception)
            {
                // Lần sau Timer thử lại, không hiện hộp thoại liên tục.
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
            textTen.Text = taiKhoan.TenDangNhap;
            textTen.ReadOnly = true;
            textHoTen.Text = taiKhoan.HoTen;
            textLienHe.Text = taiKhoan.LienHe;
            comboVaiTro.SelectedItem = taiKhoan.TenVaiTro;
        }
        private void buttonMoi_Click(object sender, EventArgs e)
        {
            using (var form = new TaoTaiKhoanForm(taiKhoanBLL))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                TaiLai();
                MessageBox.Show(this, "Đã tạo tài khoản " + form.TenDangNhap + ".", "Thêm tài khoản");
            }
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            var taiKhoan = DangChon;
            if (taiKhoan == null) return;
            try
            {
                taiKhoanBLL.Luu(new TaiKhoanDTO
                {
                    MaTaiKhoan = taiKhoan.MaTaiKhoan,
                    TenDangNhap = taiKhoan.TenDangNhap,
                    HoTen = textHoTen.Text.Trim(),
                    LienHe = textLienHe.Text.Trim(),
                    TenVaiTro = comboVaiTro.SelectedItem as string
                });
                TaiLai();
                MessageBox.Show(this, "Đã lưu chỉnh sửa.");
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
                MessageBox.Show(this, "Mật khẩu tạm của " + taiKhoan.TenDangNhap + " (chỉ hiện lần này)\n"
                    + matKhauTam + "\nHãy đổi mật khẩu ngay khi đăng nhập.", "Đặt lại mật khẩu");
                TaiLai();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
