using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class DatBanControl : UserControl
    {
        private DatBanBLL datBan;
        // Dữ liệu đang hiển thị, chỉ vẽ lại khi có thay đổi.
        private string duLieuCu = "";
        public event Action<int> DaNhanBan;

        // Tắt bộ gõ tiếng Việt cho ô số, nếu không số gõ vào bị giữ ở khung nổi.
        [System.Runtime.InteropServices.DllImport("imm32.dll")]
        private static extern IntPtr ImmAssociateContext(IntPtr hWnd, IntPtr hIMC);
        private void OSo_Enter(object sender, EventArgs e)
        {
            Control o = (Control)sender;
            ImmAssociateContext(o.Handle, IntPtr.Zero);
            foreach (Control con in o.Controls) ImmAssociateContext(con.Handle, IntPtr.Zero);
        }
        public DatBanControl()
        {
            InitializeComponent();
        }

        public DatBanControl(DatBanBLL datBan, List<BanAnDTO> danhSachBan) : this()
        {
            this.datBan = datBan;
            dateGioHen.Value = DateTime.Now.AddHours(1);
            comboBan.DisplayMember = nameof(BanAnDTO.TenBan);
            comboBan.DataSource = danhSachBan;

            gridPhieu.AutoGenerateColumns = false;
            comboLoc.SelectedIndex = 0;
            TaiPhieu();
            timerCapNhat.Start();
        }

        private void TaiPhieu()
        {
            try { VeDanhSachPhieu(); }
            catch (Exception loi) { ThongBao.HienThiLoi(this, loi); }
        }

        private void VeDanhSachPhieu()
        {
            // Tra cứu theo tên khách hoặc số điện thoại, lọc theo trạng thái phiếu.
            string tuKhoa = textTim.Text.Trim();
            List<PhieuDatBanDTO> danhSach = new List<PhieuDatBanDTO>();
            foreach (PhieuDatBanDTO p in datBan.LayDanhSach())
            {
                bool dungTuKhoa = tuKhoa == "" || CoChua(p.TenKhach, tuKhoa) || p.SoDienThoai.Contains(tuKhoa);
                bool dungTrangThai = comboLoc.SelectedIndex <= 0 || p.TrangThai == comboLoc.Text;
                if (dungTuKhoa && dungTrangThai)
                    danhSach.Add(p);
            }
            string duLieu = "";
            foreach (PhieuDatBanDTO p in danhSach)
                duLieu += p.MaPhieu + "|" + p.TenKhach + "|" + p.GioHen + "|" + p.SoKhach + "|" + p.TenBan + "|" + p.TrangThai + ";";
            if (duLieu == duLieuCu) return;
            duLieuCu = duLieu;

            // Giữ phiếu và bàn đang chọn sau khi cập nhật.
            var phieuCu = gridPhieu.CurrentRow?.DataBoundItem as PhieuDatBanDTO;
            object banCu = comboBan.SelectedItem;
            gridPhieu.DataSource = danhSach;
            if (phieuCu == null) return;
            foreach (DataGridViewRow hang in gridPhieu.Rows)
            {
                if (((PhieuDatBanDTO)hang.DataBoundItem).MaPhieu == phieuCu.MaPhieu)
                {
                    gridPhieu.CurrentCell = hang.Cells[gridPhieu.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index];
                    comboBan.SelectedItem = banCu;
                }
            }
        }

        // Thu ngân: chỉ xem và tra cứu, ẩn phần nhập phiếu.
        public void ChiTraCuu()
        {
            Control[] phanNhap = { nhan0, nhan1, nhan2, nhan3, nhan4, textTenKhach, textSoDienThoai, dateGioHen,
                numericSoKhach, comboBan, buttonLuu, buttonNhanBan, buttonXacNhanPhieu,
                buttonHuyPhieu, buttonKhongDen };
            foreach (Control o in phanNhap) o.Visible = false;
            int dich = textTim.Top - nhan0.Top;
            labelTim.Top -= dich; textTim.Top -= dich; comboLoc.Top -= dich;
            gridPhieu.Top -= dich; gridPhieu.Height += dich;
        }

        // So tên không phân biệt hoa thường và dấu: gõ "tran" vẫn ra "Trần".
        private bool CoChua(string ten, string tuKhoa)
        {
            var boQua = System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace;
            ten = ten.Replace('Đ', 'D').Replace('đ', 'd');
            tuKhoa = tuKhoa.Replace('Đ', 'D').Replace('đ', 'd');
            return System.Globalization.CultureInfo.InvariantCulture.CompareInfo.IndexOf(ten, tuKhoa, boQua) >= 0;
        }

        private void comboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (datBan != null) TaiPhieu();
        }

        private void textTim_TextChanged(object sender, EventArgs e)
        {
            TaiPhieu();
        }

        private void timerCapNhat_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!comboBan.DroppedDown && !comboLoc.DroppedDown) VeDanhSachPhieu();
            }
            catch (Exception)
            {
                // Lần sau Timer thử lại, không hiện hộp thoại liên tục.
            }
        }

        private void gridPhieu_CurrentCellChanged(object sender, EventArgs e)
        {
            var phieu = gridPhieu.CurrentRow?.DataBoundItem as PhieuDatBanDTO;
            buttonXacNhanPhieu.Enabled = phieu?.TrangThai == "Chờ xác nhận";
            buttonNhanBan.Enabled = phieu?.TrangThai == "Đã đặt";
            buttonKhongDen.Enabled = phieu?.TrangThai == "Đã đặt";
            buttonHuyPhieu.Enabled = phieu?.TrangThai == "Chờ xác nhận" || phieu?.TrangThai == "Đã đặt";
            if (buttonXacNhanPhieu.Enabled)
                comboBan.SelectedIndex = -1;
        }

        private void buttonXacNhanPhieu_Click(object sender, EventArgs e)
        {
            var phieu = gridPhieu.CurrentRow?.DataBoundItem as PhieuDatBanDTO;
            var ban = comboBan.SelectedItem as BanAnDTO;
            try
            {
                datBan.XacNhanPhieu(phieu, ban);
                TaiPhieu();
                MessageBox.Show(this, "Đã xác nhận phiếu và gán " + ban.TenBan + ".", "Đặt bàn");
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonNhanBan_Click(object sender, EventArgs e)
        {
            var phieu = gridPhieu.CurrentRow?.DataBoundItem as PhieuDatBanDTO;
            try { datBan.NhanBan(phieu); }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
                return;
            }

            DaNhanBan?.Invoke(phieu.MaBan.Value);
        }

        private void buttonHuyPhieu_Click(object sender, EventArgs e)
        {
            var phieu = gridPhieu.CurrentRow?.DataBoundItem as PhieuDatBanDTO;
            if (phieu == null || !HoiLai("Hủy phiếu của " + phieu.TenKhach + "?")) return;
            try { datBan.HuyPhieu(phieu); }
            catch (Exception loi) { ThongBao.HienThiLoi(this, loi); }
            TaiPhieu();
        }

        private void buttonKhongDen_Click(object sender, EventArgs e)
        {
            var phieu = gridPhieu.CurrentRow?.DataBoundItem as PhieuDatBanDTO;
            if (phieu == null || !HoiLai(phieu.TenKhach + " không đến?")) return;
            try { datBan.DanhDauKhongDen(phieu); }
            catch (Exception loi) { ThongBao.HienThiLoi(this, loi); }
            TaiPhieu();
        }

        private bool HoiLai(string cauHoi)
        {
            return MessageBox.Show(this, cauHoi, "Đặt bàn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void ButtonLuu_Click(object sender, EventArgs e)
        {
            DateTime hen = dateGioHen.Value;
            hen = new DateTime(hen.Year, hen.Month, hen.Day, hen.Hour, hen.Minute, 0);
            string loi = null;
            try
            {
                loi = datBan.DatBan(textTenKhach.Text, textSoDienThoai.Text, hen,
                    (int)numericSoKhach.Value, comboBan.SelectedItem as BanAnDTO);
            }
            catch (Exception ngoaiLe)
            {
                ThongBao.HienThiLoi(this, ngoaiLe);
                return;
            }
            if (loi != null)
            {
                MessageBox.Show(loi);
                return;
            }

            TaiPhieu();
            textTenKhach.Clear();
            textSoDienThoai.Clear();
            textTenKhach.Focus();
        }

        private void DatBanControl_Load(object sender, EventArgs e)
        {

        }
    }
}
