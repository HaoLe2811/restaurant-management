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
        private GoiMonBLL goiMonBLL;
        private Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot;
        private DonGoiMonDTO donHienTai;
        private BindingList<ChiTietDonDTO> luotChuaGui;
        private List<ChiTietDonDTO> monDaGui = new List<ChiTietDonDTO>();

        public GoiMonControl()
        {
            InitializeComponent();
        }

        public GoiMonControl(PhienDangNhap phien, Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot, int maBan = 0) : this()
        {
            goiMonBLL = new GoiMonBLL(phien);
            this.cacLuot = cacLuot;
            ThucHien(() => TaiBan(maBan));
        }

        private BanAnDTO BanDangChon => listBan.SelectedItem as BanAnDTO;
        private ChiTietDonDTO MonDangChon => gridChiTiet.CurrentRow?.DataBoundItem as ChiTietDonDTO;

        private void TaiBan(int maBan)
        {
            List<BanAnDTO> danhSach = goiMonBLL.LayBan();
            listBan.BeginUpdate();
            listBan.Items.Clear();
            listBan.Items.AddRange(danhSach.ToArray());
            listBan.SelectedItem = danhSach.Find(ban => ban.MaBan == maBan);
            listBan.EndUpdate();
            if (BanDangChon == null) TaiDonCuaBan();
        }

        private void listBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (goiMonBLL != null) ThucHien(TaiDonCuaBan);
        }

        private void TaiDonCuaBan()
        {
            donHienTai = null;
            luotChuaGui = null;
            monDaGui = new List<ChiTietDonDTO>();
            HienThiDon();
            if (BanDangChon == null) return;

            DonGoiMonDTO don = goiMonBLL.TimDonMo(BanDangChon.MaBan);
            if (don != null) GanDon(don);
        }

        private void GanDon(DonGoiMonDTO don)
        {
            List<ChiTietDonDTO> chiTiet = goiMonBLL.LayChiTiet(don.MaDon);
            donHienTai = don;
            monDaGui = chiTiet;
            if (!cacLuot.TryGetValue(don.MaDon, out luotChuaGui))
            {
                luotChuaGui = new BindingList<ChiTietDonDTO>();
                cacLuot.Add(don.MaDon, luotChuaGui);
            }
            HienThiDon();
        }

        private void HienThiDon()
        {
            var dong = new List<ChiTietDonDTO>();
            if (luotChuaGui != null) dong.AddRange(luotChuaGui);
            dong.AddRange(monDaGui);
            gridChiTiet.DataSource = dong;
            labelDon.Text = donHienTai != null
                ? $"{donHienTai.TenBan} | Đơn D{donHienTai.MaDon:000}"
                : BanDangChon != null ? $"{BanDangChon.TenBan} chưa có đơn"
                : listBan.Items.Count == 0 ? "Chưa có bàn đang phục vụ" : "Chọn bàn để xem đơn";
            if (!string.IsNullOrWhiteSpace(donHienTai?.TenKhach))
                labelDon.Text += " | " + donHienTai.TenKhach;
            decimal tong = dong.Where(mon => mon.TrangThaiMon != "Đã hủy" && mon.TrangThaiMon != "Bị từ chối")
                .Sum(mon => mon.ThanhTien);
            labelTong.Text = "Tạm tính: " + tong.ToString("N0") + " đ";
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool dangMo = donHienTai != null && !donHienTai.ThoiDiemDong.HasValue;
            var mon = MonDangChon;
            bool suaDuoc = dangMo && mon != null &&
                (mon.TrangThaiMon == "Chưa gửi" || mon.TrangThaiMon == "Đã gửi bếp");
            buttonMoDon.Enabled = goiMonBLL != null;
            buttonThem.Enabled = dangMo;
            buttonSua.Enabled = buttonXoa.Enabled = suaDuoc;
            buttonXoa.Text = mon?.TrangThaiMon == "Đã gửi bếp" ? "Hủy món" : "Xóa món";
            buttonGui.Enabled = dangMo && luotChuaGui != null && luotChuaGui.Count > 0;
            buttonPhucVu.Enabled = dangMo && mon?.TrangThaiMon == "Sẵn sàng phục vụ";
        }

        private void gridChiTiet_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void buttonMoDon_Click(object sender, EventArgs e)
        {
            ThucHien(() =>
            {
                using (var form = new MoDonForm(goiMonBLL, BanDangChon?.MaBan ?? 0))
                {
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    TaiBan(form.Don.MaBan);
                }
            });
        }

        private void buttonTaiLai_Click(object sender, EventArgs e)
        {
            ThucHien(() =>
            {
                int maBan = BanDangChon?.MaBan ?? 0;
                // Chọn lại bàn sẽ đọc đơn và các trạng thái mới nhất.
                TaiBan(maBan);
            });
        }

        private void buttonThem_Click(object sender, EventArgs e)
        {
            ThucHien(() =>
            {
                var monDangBan = goiMonBLL.LayMon().FindAll(mon => mon.TinhTrangBan == "Đang bán");
                if (monDangBan.Count == 0)
                    throw new InvalidOperationException("Chưa có món đang bán.");
                using (var form = new NhapMonForm(monDangBan, null))
                {
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    luotChuaGui.Add(form.MonMoi);
                    HienThiDon();
                }
            });
        }

        private void buttonSua_Click(object sender, EventArgs e)
        {
            var mon = MonDangChon;
            if (mon == null) return;
            ThucHien(() =>
            {
                using (var form = new NhapMonForm(null, mon))
                {
                    if (form.ShowDialog(this) != DialogResult.OK) return;
                    if (mon.TrangThaiMon == "Chưa gửi")
                    {
                        mon.SoLuong = form.SoLuong;
                        mon.GhiChu = form.GhiChu;
                        HienThiDon();
                    }
                    else
                    {
                        goiMonBLL.SuaSoLuong(donHienTai.MaDon, mon.MaChiTiet, form.SoLuong);
                        TaiDonCuaBan();
                    }
                }
            });
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            var mon = MonDangChon;
            if (mon == null) return;
            if (mon.TrangThaiMon == "Chưa gửi")
            {
                luotChuaGui.Remove(mon);
                HienThiDon();
                return;
            }

            if (MessageBox.Show(this, "Hủy món " + mon.TenMon + "?", "Gọi món",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ThucHien(() =>
            {
                goiMonBLL.HuyMon(donHienTai.MaDon, mon.MaChiTiet);
                TaiDonCuaBan();
            });
        }

        private void buttonGui_Click(object sender, EventArgs e)
        {
            ThucHien(() =>
            {
                goiMonBLL.GuiBep(donHienTai.MaDon, new List<ChiTietDonDTO>(luotChuaGui));
                luotChuaGui.Clear();
                TaiDonCuaBan();
            });
        }

        private void buttonPhucVu_Click(object sender, EventArgs e)
        {
            var mon = MonDangChon;
            if (mon == null) return;
            ThucHien(() =>
            {
                goiMonBLL.XacNhanPhucVu(donHienTai.MaDon, mon.MaChiTiet);
                TaiDonCuaBan();
            });
        }

        private void ThucHien(Action thaoTac)
        {
            try { thaoTac(); }
            catch (Exception loi) { ThongBao.HienThiLoi(this, loi); }
        }
    }
}
