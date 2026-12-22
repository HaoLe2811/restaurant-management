using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class ThanhToanControl : UserControl
    {
        private ThanhToanBLL bll;
        private HoaDonDTO hoaDon;
        private DonThanhToanDTO donChon;
        // Danh sách bàn đang hiển thị, chỉ vẽ lại khi có thay đổi.
        private string duLieuBan;
        // Tắt bộ gõ tiếng Việt cho ô tiền, nếu không số gõ vào bị giữ ở khung nổi.
        [System.Runtime.InteropServices.DllImport("imm32.dll")]
        private static extern IntPtr ImmAssociateContext(IntPtr hWnd, IntPtr hIMC);
        public ThanhToanControl() { InitializeComponent(); }
        private void numericTien_Enter(object sender, EventArgs e)
        {
            foreach (Control o in numericTien.Controls)
                ImmAssociateContext(o.Handle, IntPtr.Zero);
        }
        // Tính tiền thừa ngay khi đang gõ (không đọc Value để con trỏ không bị nhảy).
        private void numericTien_KeyUp(object sender, KeyEventArgs e)
        {
            if (bll == null) return;
            decimal tien;
            decimal.TryParse(numericTien.Text, out tien);
            textThua.Text = Tien(bll.TinhTienThua(hoaDon, tien));
        }
        public ThanhToanControl(int maTaiKhoan) : this()
        {
            bll = new ThanhToanBLL(maTaiKhoan);
            try
            {
                string vaiTro = bll.VaiTro;
                if (vaiTro != "Thu ngân" && vaiTro != "Quản lý") { tabChinh.Enabled = false; BaoLoi(new InvalidOperationException("Chưa có tài khoản Thu ngân hoặc Quản lý. Xem HUONG_DAN_THANH_TOAN.md.")); return; }
                dateTu.Value = DateTime.Today.AddDays(-7);
                dateDen.Value = DateTime.Today;
                TaiDanhSach(); timerCapNhat.Start();
                TaiLichSu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }
        private void BaoLoi(Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(ex.Message, "Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private string Tien(decimal n) { return n.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN")) + " đ"; }
        private void TaiDanhSach()
        {
            donChon = null; hoaDon = null; HienThiHoaDon();
            duLieuBan = null;
            CapNhatDanhSach();
        }
        // Mỗi bàn đang phục vụ là một nút.
        private void CapNhatDanhSach()
        {
            var danhSach = bll.LayDonDangMo();
            string duLieu = "";
            foreach (DonThanhToanDTO d in danhSach) duLieu += d.MaDon + "|" + d.HienThi + ";";
            if (duLieu == duLieuBan) return;
            duLieuBan = duLieu;

            while (flowBan.Controls.Count > 0) flowBan.Controls[0].Dispose();
            bool conDonChon = false;
            foreach (DonThanhToanDTO d in danhSach)
            {
                var nut = new Button();
                nut.Name = "buttonBan" + d.MaDon;
                nut.Size = new Size(120, 52);
                nut.Text = d.TenBan + "\n" + d.TenKhuVuc;
                nut.Tag = d;
                nut.Click += buttonBan_Click;
                flowBan.Controls.Add(nut);
                if (donChon != null && d.MaDon == donChon.MaDon) conDonChon = true;
            }
            if (danhSach.Count == 0)
                flowBan.Controls.Add(new Label { Text = "Chưa có bàn đang phục vụ.", AutoSize = true });
            if (!conDonChon && donChon != null) { donChon = null; hoaDon = null; HienThiHoaDon(); }
            ToMauBan();
        }
        // Bàn đang chọn màu xanh dương nhạt, các bàn khác màu đỏ nhạt.
        private void ToMauBan()
        {
            foreach (Control c in flowBan.Controls)
            {
                var d = c.Tag as DonThanhToanDTO;
                if (d == null) continue;
                c.BackColor = donChon != null && d.MaDon == donChon.MaDon
                    ? Color.FromArgb(188, 215, 250) : Color.FromArgb(250, 214, 214);
            }
        }
        private void buttonBan_Click(object sender, EventArgs e)
        {
            if (bll == null) return;
            donChon = (DonThanhToanDTO)((Button)sender).Tag;
            ToMauBan();
            try { TaiHoaDon(); } catch (Exception ex) { BaoLoi(ex); }
        }
        private void TaiHoaDon()
        {
            var don = donChon;
            hoaDon = null; HienThiHoaDon();
            if (don == null) return;
            hoaDon = bll.MoHoaDon(don.MaDon);
            numericTien.Value = 0; HienThiHoaDon();
        }
        private void HienThiHoaDon()
        {
            gridMon.DataSource = hoaDon == null ? null : hoaDon.DanhSachMon;
            HienThiTieuDe();
            textCanThu.Text = Tien(hoaDon == null ? 0 : hoaDon.CanThu);
            CapNhatNut();
        }
        // Dòng tiêu đề cho biết bàn nào, đã thanh toán được chưa.
        private void HienThiTieuDe()
        {
            textHoaDon.ForeColor = Color.Black;
            if (hoaDon == null) { textHoaDon.Text = "Bấm vào một bàn để xem hóa đơn."; return; }
            if (hoaDon.MaHoaDon > 0) { textHoaDon.Text = hoaDon.TenBan + " · Hóa đơn HD" + hoaDon.MaHoaDon.ToString("D3"); return; }
            int chuaXong = 0;
            foreach (MonThanhToanDTO mon in hoaDon.DanhSachMon)
                if (mon.BepChuaXong) chuaXong++;
            textHoaDon.Text = hoaDon.TenBan + (chuaXong == 0 ? " · Chưa có món" : " · Còn " + chuaXong + " món bếp chưa làm xong");
            textHoaDon.ForeColor = Color.FromArgb(190, 90, 0);
        }
        // Món bếp chưa làm xong được tô vàng nhạt.
        private void gridMon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow dong in gridMon.Rows)
            {
                var mon = dong.DataBoundItem as MonThanhToanDTO;
                if (mon != null && mon.BepChuaXong) dong.DefaultCellStyle.BackColor = Color.FromArgb(255, 242, 190);
            }
            gridMon.ClearSelection();
        }
        private void CapNhatNut()
        {
            bool hopLe = hoaDon != null && hoaDon.MaHoaDon > 0;
            buttonTienMat.Enabled = hopLe;
            buttonTienMat.BackColor = buttonTienMat.Enabled ? Color.FromArgb(214, 240, 214) : Color.Gainsboro;
            numericTien.Enabled = hopLe && hoaDon.CanThu > 0;
            textThua.Text = Tien(bll == null ? 0 : bll.TinhTienThua(hoaDon, numericTien.Value));
        }
        // Tự cập nhật danh sách bàn và hóa đơn đang xem.
        private void timerCapNhat_Tick(object sender, EventArgs e)
        {
            try
            {
                CapNhatDanhSach();
                if (donChon == null) return;
                HoaDonDTO moi = bll.MoHoaDon(donChon.MaDon);
                if (NoiDung(moi) == NoiDung(hoaDon)) return;
                hoaDon = moi;
                HienThiHoaDon();
            }
            catch (Exception)
            {
                // Lần sau Timer thử lại, không hiện hộp thoại liên tục.
            }
        }
        private string NoiDung(HoaDonDTO h)
        {
            if (h == null) return "";
            string s = h.MaHoaDon + "|" + h.TrangThai + "|" + h.TongTien + "|" + h.TienCoc + ";";
            foreach (var mon in h.DanhSachMon)
                s += mon.TenMon + "|" + mon.SoLuong + "|" + mon.DonGia + "|" + mon.TrangThai + ";";
            return s;
        }
        private void numericTien_ValueChanged(object sender, EventArgs e) { CapNhatNut(); }
        private void buttonTienMat_Click(object sender, EventArgs e)
        {
            try
            {
                if (hoaDon == null) return;
                decimal tien = hoaDon.CanThu == 0 ? 0 : numericTien.Value;
                // Không tự cập nhật trong lúc thu ngân đang xác nhận số tiền.
                timerCapNhat.Stop();
                if (MessageBox.Show("Xác nhận đã nhận đủ tiền và trả lại tiền thừa (nếu có)?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                int ma = bll.ThanhToanTienMat(hoaDon, tien);
                MessageBox.Show("Đã thanh toán hóa đơn HD" + ma.ToString("D3") + ". Bàn chuyển sang Chờ dọn."); TaiDanhSach();
            }
            catch (Exception ex) { BaoLoi(ex); }
            finally { if (!IsDisposed) timerCapNhat.Start(); }
        }
        private void TaiLichSu()
        {
            int? tim = null;
            string tuKhoa = textTimMa.Text.Trim();
            if (tuKhoa.Length > 0)
            {
                if (tuKhoa.StartsWith("HD", StringComparison.OrdinalIgnoreCase))
                    tuKhoa = tuKhoa.Substring(2);
                if (!int.TryParse(tuKhoa, NumberStyles.None, CultureInfo.InvariantCulture, out int ma) || ma <= 0)
                    throw new InvalidOperationException("Nhập mã hóa đơn như HD001 hoặc 1.");
                tim = ma;
            }
            gridLichSu.DataSource = bll.LichSu(dateTu.Value, dateDen.Value, tim);
            HienThiChiTietLichSu();
        }
        private void buttonTim_Click(object sender, EventArgs e) { try { TaiLichSu(); } catch (Exception ex) { BaoLoi(ex); } }
        private void HienThiChiTietLichSu()
        {
            var h = gridLichSu.CurrentRow == null ? null : gridLichSu.CurrentRow.DataBoundItem as HoaDonDTO;
            gridLichSuMon.DataSource = h == null ? null : h.DanhSachMon;
            textChiTietLichSu.Text = h == null ? "Chưa chọn hóa đơn" : "HD" + h.MaHoaDon.ToString("D3") + " | " + h.PhuongThuc + " | Khách đưa: " + Tien(h.TienKhachDua);
        }
        private void gridLichSu_SelectionChanged(object sender, EventArgs e) { HienThiChiTietLichSu(); }
    }
}
