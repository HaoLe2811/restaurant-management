using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class GoiMonControl : UserControl
    {
        private GoiMonBLL bll;
        private Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot;
        private List<MonAnDTO> danhSachMon = new List<MonAnDTO>();
        private DonGoiMonDTO don;
        private BindingList<ChiTietDonDTO> luot;
        public GoiMonControl() { InitializeComponent(); }
        public GoiMonControl(PhienDangNhap phien, Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot) : this()
        {
            bll = new GoiMonBLL(phien); this.cacLuot = cacLuot;
            ThongBao.ThucHien(this, () => { TaiDanhMuc(); });
            CapNhatNut();
        }

        private void TaiDanhMuc()
        {
            int? maBan = (comboBan.SelectedItem as BanAnDTO)?.MaBan;
            comboBan.DisplayMember = "TenBan";
            comboBan.DataSource = bll.LayBan();
            if (maBan.HasValue)
                foreach (BanAnDTO ban in comboBan.Items) if (ban.MaBan == maBan) { comboBan.SelectedItem = ban; break; }
            danhSachMon = bll.LayMon();
            string nhom = comboNhom.SelectedItem as string;
            comboNhom.Items.Clear(); comboNhom.Items.Add("Tất cả nhóm");
            foreach (string ten in danhSachMon.Select(m => m.TenNhom).Distinct()) comboNhom.Items.Add(ten);
            comboNhom.SelectedItem = nhom != null && comboNhom.Items.Contains(nhom) ? nhom : "Tất cả nhóm";
            LocMon();
        }

        private void buttonMoDon_Click(object sender, EventArgs e)
        {
            var ban = comboBan.SelectedItem as BanAnDTO;
            if (ban == null) { MessageBox.Show(this, "Chưa có bàn Đang phục vụ. Hãy bố trí khách tại màn hình Bàn ăn trước."); return; }
            ThongBao.ThucHien(this, () =>
            {
                var moi = bll.MoDon(ban.MaBan);
                don = moi;
                if (!cacLuot.TryGetValue(don.MaDon, out luot))
                { luot = new BindingList<ChiTietDonDTO>(); cacLuot.Add(don.MaDon, luot); }
                gridLuot.DataSource = luot;
                TaiChiTiet();
            });
        }

        private void TaiChiTiet()
        {
            if (don == null) return;
            don = bll.LayDon(don.MaDon);
            var ds = bll.LayChiTiet(don.MaDon);
            gridChiTiet.DataSource = ds;
            labelDon.Text = "Đơn " + don.MaDon + " - " + don.TenBan + (don.ThoiDiemDong.HasValue ? " (Đã đóng)" : " (Đang mở)");
            labelTong.Text = "Tạm tính đã gửi: " + bll.TongTamTinh(ds).ToString("N0") + " đ";
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool mo = don != null && !don.ThoiDiemDong.HasValue;
            buttonThem.Enabled = buttonBo.Enabled = buttonGui.Enabled = mo;
            var ct = gridChiTiet.CurrentRow?.DataBoundItem as ChiTietDonDTO;
            buttonSua.Enabled = buttonHuy.Enabled = mo && ct != null && ct.TrangThaiMon == "Đã gửi bếp";
            buttonPhucVu.Enabled = mo && ct != null && ct.TrangThaiMon == "Sẵn sàng phục vụ";
        }

        private void LocMon()
        {
            string nhom = comboNhom.SelectedItem as string;
            gridMon.DataSource = danhSachMon.Where(m => (nhom == null || nhom == "Tất cả nhóm" || m.TenNhom == nhom)
                && m.TenMon.IndexOf(textTim.Text.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();
        }
        private void textTim_TextChanged(object sender, EventArgs e) { LocMon(); }
        private void comboNhom_SelectedIndexChanged(object sender, EventArgs e) { LocMon(); }
        private void gridChiTiet_SelectionChanged(object sender, EventArgs e) { CapNhatNut(); }
        private void buttonThem_Click(object sender, EventArgs e)
        {
            var mon = gridMon.CurrentRow?.DataBoundItem as MonAnDTO;
            if (don == null || don.ThoiDiemDong.HasValue || mon == null) return;
            if (mon.TinhTrangBan != "Đang bán") { MessageBox.Show(this, "Món này hiện " + mon.TinhTrangBan + ". Hãy chọn món khác."); return; }
            luot.Add(new ChiTietDonDTO { MaMon = mon.MaMon, TenMon = mon.TenMon, SoLuong = (int)numericSoLuong.Value,
                DonGiaLucGoi = mon.GiaBan, GhiChu = textGhiChu.Text.Trim(), TrangThaiMon = "Chưa gửi" });
            textGhiChu.Clear();
        }
        private void buttonBo_Click(object sender, EventArgs e)
        {
            var dong = gridLuot.CurrentRow?.DataBoundItem as ChiTietDonDTO;
            if (dong != null) luot.Remove(dong);
        }
        private void buttonGui_Click(object sender, EventArgs e)
        {
            if (don == null) return;
            ThongBao.ThucHien(this, () =>
            {
                bll.GuiBep(don.MaDon, luot.ToList());
                luot.Clear();
                TaiChiTiet();
                MessageBox.Show(this, "Đã gửi lượt gọi xuống bếp.");
            });
        }
        private void buttonSua_Click(object sender, EventArgs e)
        {
            var ct = gridChiTiet.CurrentRow?.DataBoundItem as ChiTietDonDTO;
            if (don == null || ct == null) return;
            ThongBao.ThucHien(this, () => { bll.SuaSoLuong(don.MaDon, ct.MaChiTiet, (int)numericSua.Value); TaiChiTiet(); });
        }
        private void buttonHuy_Click(object sender, EventArgs e)
        {
            var ct = gridChiTiet.CurrentRow?.DataBoundItem as ChiTietDonDTO;
            if (don == null || ct == null) return;
            if (MessageBox.Show(this, "Hủy món " + ct.TenMon + "?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            ThongBao.ThucHien(this, () => { bll.HuyMon(don.MaDon, ct.MaChiTiet); TaiChiTiet(); });
        }
        private void buttonPhucVu_Click(object sender, EventArgs e)
        {
            var ct = gridChiTiet.CurrentRow?.DataBoundItem as ChiTietDonDTO;
            if (don == null || ct == null) return;
            ThongBao.ThucHien(this, () => { bll.XacNhanPhucVu(don.MaDon, ct.MaChiTiet); TaiChiTiet(); });
        }
        private void buttonTaiLai_Click(object sender, EventArgs e)
        { ThongBao.ThucHien(this, () => { TaiDanhMuc(); TaiChiTiet(); }); }
    }
}
