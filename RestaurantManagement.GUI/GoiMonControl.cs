using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class GoiMonControl : UserControl
    {
        private GoiMonBLL goiMonBLL;
        private Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot;
        private List<MonAnDTO> danhSachMon = new List<MonAnDTO>();
        private DonGoiMonDTO donHienTai;
        private BindingList<ChiTietDonDTO> luotChuaGui;
        public GoiMonControl()
        {
            InitializeComponent();
        }
        public GoiMonControl(PhienDangNhap phien, Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot, int maBan = 0) : this()
        {
            goiMonBLL = new GoiMonBLL(phien);
            this.cacLuot = cacLuot;
            try
            {
                TaiDanhMuc(maBan);
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
            CapNhatNut();
        }

        private void TaiDanhMuc(int maBanChonSan = 0)
        {
            int maBan = maBanChonSan;
            BanAnDTO banDangChon = listBan.SelectedItem as BanAnDTO;
            if (banDangChon != null)
            {
                maBan = banDangChon.MaBan;
            }
            if (listBan.BindingContext == null)
                listBan.BindingContext = new BindingContext();
            listBan.DisplayMember = "TenBan";
            listBan.DataSource = goiMonBLL.LayBan();
            listBan.ClearSelected();
            foreach (BanAnDTO ban in listBan.Items)
            {
                if (ban.MaBan == maBan)
                {
                    listBan.SelectedItem = ban;
                    break;
                }
            }
            danhSachMon = goiMonBLL.LayMon();
            string nhom = comboNhom.SelectedItem as string;
            comboNhom.Items.Clear();
            comboNhom.Items.Add("Tất cả nhóm");
            foreach (MonAnDTO mon in danhSachMon)
            {
                if (!comboNhom.Items.Contains(mon.TenNhom))
                {
                    comboNhom.Items.Add(mon.TenNhom);
                }
            }
            comboNhom.SelectedIndex = 0;
            if (nhom != null && comboNhom.Items.Contains(nhom))
            {
                comboNhom.SelectedItem = nhom;
            }
            LocMon();
        }

        private void buttonMoDon_Click(object sender, EventArgs e)
        {
            BanAnDTO ban = listBan.SelectedItem as BanAnDTO;
            if (ban == null)
            {
                MessageBox.Show(this, listBan.Items.Count == 0 ? "Chưa có bàn đang phục vụ." : "Hãy chọn bàn để mở đơn.");
                return;
            }
            try
            {
                donHienTai = goiMonBLL.MoDon(ban.MaBan);
                // Mỗi mã đơn có một danh sách món chưa gửi riêng.
                if (!cacLuot.ContainsKey(donHienTai.MaDon))
                {
                    cacLuot.Add(donHienTai.MaDon, new BindingList<ChiTietDonDTO>());
                }
                luotChuaGui = cacLuot[donHienTai.MaDon];
                gridLuot.DataSource = luotChuaGui;
                TaiChiTiet();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void TaiChiTiet()
        {
            if (donHienTai == null)
                return;
            donHienTai = goiMonBLL.LayDon(donHienTai.MaDon);
            List<ChiTietDonDTO> danhSachChiTiet = goiMonBLL.LayChiTiet(donHienTai.MaDon);
            gridChiTiet.DataSource = danhSachChiTiet;
            string trangThaiDon = "Đang mở";
            if (donHienTai.ThoiDiemDong.HasValue)
            {
                trangThaiDon = "Đã đóng";
            }
            labelDon.Text = "Đơn " + donHienTai.MaDon + " - " + donHienTai.TenBan + " (" + trangThaiDon + ")";
            labelTong.Text = "Tạm tính đã gửi: " + goiMonBLL.TongTamTinh(danhSachChiTiet).ToString("N0") + " đ";
            CapNhatNut();
        }

        private ChiTietDonDTO LayDongDaGui()
        {
            if (gridChiTiet.CurrentRow == null)
            {
                return null;
            }
            return gridChiTiet.CurrentRow.DataBoundItem as ChiTietDonDTO;
        }

        private MonAnDTO LayMonDangChon()
        {
            if (gridMon.CurrentRow == null)
            {
                return null;
            }
            return gridMon.CurrentRow.DataBoundItem as MonAnDTO;
        }

        private void CapNhatNut()
        {
            bool donDangMo = donHienTai != null && !donHienTai.ThoiDiemDong.HasValue;
            buttonThem.Enabled = donDangMo;
            buttonBo.Enabled = donDangMo;
            buttonGui.Enabled = donDangMo;
            ChiTietDonDTO chiTiet = LayDongDaGui();
            buttonSua.Enabled = buttonHuy.Enabled = donDangMo && chiTiet != null && chiTiet.TrangThaiMon == "Đã gửi bếp";
            buttonPhucVu.Enabled = donDangMo && chiTiet != null && chiTiet.TrangThaiMon == "Sẵn sàng phục vụ";
        }

        private void LocMon()
        {
            string nhom = comboNhom.SelectedItem as string;
            List<MonAnDTO> ketQua = new List<MonAnDTO>();
            foreach (MonAnDTO mon in danhSachMon)
            {
                bool dungNhom = nhom == null || nhom == "Tất cả nhóm" || mon.TenNhom == nhom;
                bool dungTen = mon.TenMon.IndexOf(textTim.Text.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0;
                if (dungNhom && dungTen)
                {
                    ketQua.Add(mon);
                }
            }
            gridMon.DataSource = ketQua;
        }
        private void textTim_TextChanged(object sender, EventArgs e)
        {
            LocMon();
        }
        private void comboNhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocMon();
        }
        private void gridChiTiet_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }
        private void buttonThem_Click(object sender, EventArgs e)
        {
            MonAnDTO mon = LayMonDangChon();
            if (donHienTai == null || donHienTai.ThoiDiemDong.HasValue || mon == null)
                return;
            if (mon.TinhTrangBan != "Đang bán")
            {
                MessageBox.Show(this, "Món này hiện " + mon.TinhTrangBan + ". Hãy chọn món khác.");
                return;
            }
            luotChuaGui.Add(new ChiTietDonDTO
            {
                MaMon = mon.MaMon,
                TenMon = mon.TenMon,
                SoLuong = (int)numericSoLuong.Value,
                DonGiaLucGoi = mon.GiaBan,
                GhiChu = textGhiChu.Text.Trim(),
                TrangThaiMon = "Chưa gửi"
            });
            textGhiChu.Clear();
        }
        private void buttonBo_Click(object sender, EventArgs e)
        {
            if (gridLuot.CurrentRow == null)
            {
                return;
            }
            ChiTietDonDTO dong = gridLuot.CurrentRow.DataBoundItem as ChiTietDonDTO;
            if (dong != null)
                luotChuaGui.Remove(dong);
        }
        // Gửi thành công mới xóa danh sách tạm và đọc lại những dòng đã lưu trong SQL.
        private void buttonGui_Click(object sender, EventArgs e)
        {
            if (donHienTai == null)
                return;
            try
            {
                goiMonBLL.GuiBep(donHienTai.MaDon, new List<ChiTietDonDTO>(luotChuaGui));
                luotChuaGui.Clear();
                TaiChiTiet();
                MessageBox.Show(this, "Đã gửi lượt gọi xuống bếp.");
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonSua_Click(object sender, EventArgs e)
        {
            ChiTietDonDTO chiTiet = LayDongDaGui();
            if (donHienTai == null || chiTiet == null)
                return;
            try
            {
                goiMonBLL.SuaSoLuong(donHienTai.MaDon, chiTiet.MaChiTiet, (int)numericSua.Value);
                TaiChiTiet();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonHuy_Click(object sender, EventArgs e)
        {
            ChiTietDonDTO chiTiet = LayDongDaGui();
            if (donHienTai == null || chiTiet == null)
                return;
            if (MessageBox.Show(this, "Hủy món " + chiTiet.TenMon + "?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                goiMonBLL.HuyMon(donHienTai.MaDon, chiTiet.MaChiTiet);
                TaiChiTiet();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonPhucVu_Click(object sender, EventArgs e)
        {
            ChiTietDonDTO chiTiet = LayDongDaGui();
            if (donHienTai == null || chiTiet == null)
                return;
            try
            {
                goiMonBLL.XacNhanPhucVu(donHienTai.MaDon, chiTiet.MaChiTiet);
                TaiChiTiet();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
        private void buttonTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                TaiDanhMuc();
                TaiChiTiet();
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
