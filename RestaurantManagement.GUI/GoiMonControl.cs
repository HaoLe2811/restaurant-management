using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class GoiMonControl : UserControl
    {
        private GoiMonBLL goiMonBLL;
        private DatBanBLL datBanBLL;
        private BanAnBLL banAnBLL;
        // Giờ khách hẹn của các bàn đã đặt trong ngày.
        private readonly Dictionary<int, DateTime> gioDat = new Dictionary<int, DateTime>();
        private Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot;
        private BanAnDTO banDangChon;
        private DonGoiMonDTO donHienTai;
        private BindingList<ChiTietDonDTO> luotChuaGui;
        private List<ChiTietDonDTO> monDaGui = new List<ChiTietDonDTO>();
        // Dữ liệu đang hiển thị, chỉ vẽ lại khi có thay đổi.
        private string duLieuBan = "";
        private string duLieuMenu = "";
        private string duLieuDon = "";

        public GoiMonControl()
        {
            InitializeComponent();
        }

        public GoiMonControl(PhienDangNhap phien, Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot, int maBan = 0) : this()
        {
            goiMonBLL = new GoiMonBLL(phien);
            datBanBLL = new DatBanBLL(phien);
            banAnBLL = new BanAnBLL(phien);
            this.cacLuot = cacLuot;
            ThucHien(() =>
            {
                TaiBan();
                if (maBan <= 0) return;
                foreach (BanAnDTO ban in goiMonBLL.LayTatCaBan())
                {
                    if (ban.MaBan == maBan && ban.TrangThai == "Đang phục vụ")
                        MoMenu(ban);
                }
            });
            timerCapNhat.Start();
        }

        private ChiTietDonDTO MonDangChon
        {
            get
            {
                if (gridChiTiet.CurrentRow == null) return null;
                return gridChiTiet.CurrentRow.DataBoundItem as ChiTietDonDTO;
            }
        }

        // ----- Chọn bàn theo khu vực -----
        private void TaiBan()
        {
            List<BanAnDTO> danhSach = goiMonBLL.LayTatCaBan();
            danhSach.Sort(SoSanhTenBan);
            DanhDauBanDaDat(danhSach);

            string duLieu = "";
            foreach (BanAnDTO ban in danhSach)
                duLieu += ban.TenKhuVuc + "|" + ban.TenBan + "|" + ban.SucChua + "|" + ban.TrangThai + "|" + GioHienThi(ban) + ";";
            if (duLieu == duLieuBan) return;
            duLieuBan = duLieu;

            XoaHet(flowKhu);
            Dictionary<string, FlowLayoutPanel> cacKhu = new Dictionary<string, FlowLayoutPanel>();
            foreach (BanAnDTO ban in danhSach)
            {
                if (!cacKhu.ContainsKey(ban.TenKhuVuc))
                    cacKhu.Add(ban.TenKhuVuc, TaoKhung(flowKhu, ban.TenKhuVuc, 860, FlowDirection.LeftToRight));

                cacKhu[ban.TenKhuVuc].Controls.Add(TaoNutBan(ban));
            }
        }

        private Button TaoNutBan(BanAnDTO ban)
        {
            Button nut = new Button();
            nut.Name = "buttonBan" + ban.MaBan;
            nut.Size = new Size(134, 62);
            nut.Text = ban.TenBan + " · " + ban.SucChua + " chỗ\n" + ban.TrangThai + GioHienThi(ban);
            nut.BackColor = MauBan(ban.TrangThai);
            nut.Tag = ban;
            nut.Click += buttonBan_Click;
            return nut;
        }

        // Mỗi trạng thái bàn một màu.
        private Color MauBan(string trangThai)
        {
            if (trangThai == "Sẵn sàng") return Color.FromArgb(214, 240, 214);     // xanh: bàn trống
            if (trangThai == "Đã đặt") return Color.FromArgb(255, 242, 190);       // vàng
            if (trangThai == "Đang phục vụ") return Color.FromArgb(250, 214, 214); // đỏ
            return Color.Gainsboro;                                                // xám: chờ dọn
        }

        // Database không đổi trạng thái bàn lúc khách đặt, nên phải xét các phiếu đặt:
        // bàn đang trống mà có phiếu còn hiệu lực thì hiện là Đã đặt.
        private void DanhDauBanDaDat(List<BanAnDTO> danhSach)
        {
            // gioDat lưu giờ hẹn sớm nhất của từng bàn.
            gioDat.Clear();
            foreach (PhieuDatBanDTO phieu in datBanBLL.LayDanhSach())
            {
                if (!PhieuConHieuLuc(phieu)) continue;
                int maBan = phieu.MaBan.Value;
                if (!gioDat.ContainsKey(maBan) || phieu.GioHen < gioDat[maBan])
                    gioDat[maBan] = phieu.GioHen;
            }
            foreach (BanAnDTO ban in danhSach)
            {
                if (ban.TrangThai == "Sẵn sàng" && gioDat.ContainsKey(ban.MaBan))
                    ban.TrangThai = "Đã đặt";
            }
        }

        private bool PhieuConHieuLuc(PhieuDatBanDTO phieu)
        {
            DateTime bayGio = DateTime.Now;
            bool daGiuBan = phieu.TrangThai == "Đã đặt" && phieu.MaBan.HasValue;
            bool chuaTreQua15Phut = phieu.GioHen >= bayGio.AddMinutes(-15);
            bool homNayHoacSapToi = phieu.GioHen.Date == bayGio.Date || phieu.GioHen < bayGio.AddHours(2);
            return daGiuBan && chuaTreQua15Phut && homNayHoacSapToi;
        }

        private string GioHienThi(BanAnDTO ban)
        {
            if (ban.TrangThai != "Đã đặt" || !gioDat.ContainsKey(ban.MaBan)) return "";
            return " " + gioDat[ban.MaBan].ToString("HH:mm");
        }

        private static int SoSanhTenBan(BanAnDTO ban1, BanAnDTO ban2)
        {
            return string.Compare(ban1.TenBan, ban2.TenBan);
        }

        private void buttonBan_Click(object sender, EventArgs e)
        {
            BanAnDTO ban = (BanAnDTO)((Button)sender).Tag;
            if (ban.TrangThai == "Chờ dọn")
            {
                XacNhanDaDon(ban);
                return;
            }
            // Còn hơn 2 tiếng mới tới giờ hẹn thì bàn vẫn nhận khách vãng lai được.
            bool conSom = gioDat.ContainsKey(ban.MaBan) && gioDat[ban.MaBan] >= DateTime.Now.AddHours(2);
            if (ban.TrangThai == "Đã đặt" && !conSom)
            {
                MessageBox.Show(this, ban.TenBan + " đã được đặt trước. Khi khách tới, vào mục Đặt bàn và bấm Nhận bàn.", "Gọi món");
                return;
            }
            ThucHien(() => MoMenu(ban));
        }

        private void XacNhanDaDon(BanAnDTO ban)
        {
            if (MessageBox.Show(this, ban.TenBan + " đã dọn xong?", "Gọi món",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ThucHien(() =>
            {
                banAnBLL.XacNhanDaDon(ban.MaBan);
                TaiBan();
            });
        }

        // ----- Menu và đơn của bàn đang chọn -----
        private void MoMenu(BanAnDTO ban)
        {
            banDangChon = ban;
            donHienTai = null;
            luotChuaGui = null;
            monDaGui = new List<ChiTietDonDTO>();
            duLieuDon = "";
            TaiMenu();
            TaiDonCuaBan();
            panelChonBan.Visible = false;
            panelGoiMon.Visible = true;
        }

        private void TaiMenu()
        {
            List<MonAnDTO> danhSach = goiMonBLL.LayMon();
            string duLieu = "";
            foreach (MonAnDTO mon in danhSach)
                duLieu += mon.MaMon + "|" + mon.TenNhom + "|" + mon.TenMon + "|" + mon.GiaBan + "|" + mon.TinhTrangBan + "|" + mon.LaNuocUong + ";";
            if (duLieu == duLieuMenu) return;
            duLieuMenu = duLieu;

            XoaHet(flowMenu);
            ThemKhungMenu(danhSach, false, "THỨC ĂN");
            ThemKhungMenu(danhSach, true, "NƯỚC UỐNG");
        }

        private void ThemKhungMenu(List<MonAnDTO> danhSach, bool laNuocUong, string tieuDe)
        {
            FlowLayoutPanel khung = TaoKhung(flowMenu, tieuDe, 310, FlowDirection.TopDown);
            string tenNhom = "";
            foreach (MonAnDTO mon in danhSach)
            {
                if (mon.LaNuocUong != laNuocUong || mon.TinhTrangBan != "Đang bán") continue;
                if (mon.TenNhom != tenNhom)
                {
                    tenNhom = mon.TenNhom;
                    Label nhan = new Label();
                    nhan.Text = tenNhom;
                    nhan.Size = new Size(300, 28);
                    nhan.BackColor = Color.Gainsboro;
                    nhan.TextAlign = ContentAlignment.MiddleLeft;
                    nhan.Font = new Font(Font, FontStyle.Bold);
                    khung.Controls.Add(nhan);
                }
                Button nut = new Button();
                nut.Name = "buttonMon" + mon.MaMon;
                nut.Size = new Size(300, 38);
                nut.Text = mon.TenMon + "  -  " + mon.GiaBan.ToString("N0") + " đ";
                nut.TextAlign = ContentAlignment.MiddleLeft;
                nut.UseMnemonic = false;
                nut.UseVisualStyleBackColor = true;
                nut.Tag = mon;
                nut.Click += buttonMon_Click;
                khung.Controls.Add(nut);
            }
        }

        // Tạo một khung có tiêu đề, bên trong xếp các nút.
        private FlowLayoutPanel TaoKhung(FlowLayoutPanel cha, string tieuDe, int chieuRong, FlowDirection huong)
        {
            GroupBox khung = new GroupBox();
            khung.Text = tieuDe;
            khung.AutoSize = true;
            khung.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            FlowLayoutPanel ben = new FlowLayoutPanel();
            ben.Location = new Point(6, 24);
            ben.AutoSize = true;
            ben.MinimumSize = new Size(chieuRong, 0);
            ben.MaximumSize = new Size(chieuRong, 0);
            ben.FlowDirection = huong;
            ben.WrapContents = huong == FlowDirection.LeftToRight;

            khung.Controls.Add(ben);
            cha.Controls.Add(khung);
            return ben;
        }

        private static void XoaHet(FlowLayoutPanel flow)
        {
            while (flow.Controls.Count > 0)
                flow.Controls[0].Dispose();
        }

        private void TaiDonCuaBan()
        {
            DonGoiMonDTO don = goiMonBLL.TimDonMo(banDangChon.MaBan);
            List<ChiTietDonDTO> chiTiet = new List<ChiTietDonDTO>();
            if (don != null) chiTiet = goiMonBLL.LayChiTiet(don.MaDon);

            string duLieu = "don" + (don == null ? 0 : don.MaDon) + ";";
            foreach (ChiTietDonDTO mon in chiTiet)
                duLieu += mon.MaChiTiet + "|" + mon.SoLuong + "|" + mon.TrangThaiMon + "|" + mon.GhiChu + ";";
            if (duLieu == duLieuDon) return;
            duLieuDon = duLieu;

            donHienTai = don;
            monDaGui = chiTiet;
            GanLuotChuaGui();
            HienThiDon();
        }

        // Món chưa gửi được giữ theo mã đơn. Bàn chưa có đơn thì giữ theo số âm của mã bàn.
        private void GanLuotChuaGui()
        {
            int khoaBan = -banDangChon.MaBan;
            int khoa = donHienTai == null ? khoaBan : donHienTai.MaDon;
            if (!cacLuot.TryGetValue(khoa, out luotChuaGui))
            {
                luotChuaGui = new BindingList<ChiTietDonDTO>();
                cacLuot.Add(khoa, luotChuaGui);
            }

            BindingList<ChiTietDonDTO> monCuaBan;
            if (khoa != khoaBan && cacLuot.TryGetValue(khoaBan, out monCuaBan))
            {
                foreach (ChiTietDonDTO mon in monCuaBan)
                    luotChuaGui.Add(mon);
                cacLuot.Remove(khoaBan);
            }
        }

        private void HienThiDon()
        {
            ChiTietDonDTO dangChon = MonDangChon;
            var dong = new List<ChiTietDonDTO>();
            if (luotChuaGui != null) dong.AddRange(luotChuaGui);
            dong.AddRange(monDaGui);
            gridChiTiet.DataSource = dong;
            ChonLai(dangChon);

            if (donHienTai == null)
                labelDon.Text = banDangChon.TenBan + " chưa có đơn";
            else
                labelDon.Text = banDangChon.TenBan + " | Đơn D" + donHienTai.MaDon.ToString("000");
            if (donHienTai != null && !string.IsNullOrWhiteSpace(donHienTai.TenKhach))
                labelDon.Text += " | " + donHienTai.TenKhach;
            labelTong.Text = "Tạm tính: " + goiMonBLL.TongTamTinh(dong).ToString("N0") + " đ";
            CapNhatNut();
        }

        // Giữ dòng đang chọn sau khi vẽ lại bảng.
        private void ChonLai(ChiTietDonDTO monCu)
        {
            if (monCu == null) return;
            foreach (DataGridViewRow hang in gridChiTiet.Rows)
            {
                ChiTietDonDTO mon = (ChiTietDonDTO)hang.DataBoundItem;
                if (mon == monCu || (monCu.MaChiTiet > 0 && mon.MaChiTiet == monCu.MaChiTiet))
                {
                    gridChiTiet.CurrentCell = hang.Cells[0];
                    return;
                }
            }
        }

        private void CapNhatNut()
        {
            bool dangMo = donHienTai == null || !donHienTai.ThoiDiemDong.HasValue;
            ChiTietDonDTO mon = MonDangChon;
            bool suaDuoc = dangMo && mon != null &&
                (mon.TrangThaiMon == "Chưa gửi" || mon.TrangThaiMon == "Đã gửi bếp");
            buttonSua.Enabled = buttonXoa.Enabled = suaDuoc;
            buttonXoa.Text = mon != null && mon.TrangThaiMon == "Đã gửi bếp" ? "Hủy món" : "Xóa món";
            buttonGui.Enabled = dangMo && luotChuaGui != null && luotChuaGui.Count > 0;
            buttonPhucVu.Enabled = dangMo && mon != null && mon.TrangThaiMon == "Sẵn sàng phục vụ";
        }

        private void gridChiTiet_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        // Bấm một món trên menu: thêm 1 phần vào lượt chưa gửi.
        private void buttonMon_Click(object sender, EventArgs e)
        {
            MonAnDTO mon = (MonAnDTO)((Button)sender).Tag;
            ThucHien(() =>
            {
                foreach (ChiTietDonDTO dong in luotChuaGui)
                {
                    if (dong.MaMon == mon.MaMon && string.IsNullOrEmpty(dong.GhiChu))
                    {
                        dong.SoLuong = dong.SoLuong + 1;
                        HienThiDon();
                        return;
                    }
                }
                luotChuaGui.Add(new ChiTietDonDTO
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    DonGiaLucGoi = mon.GiaBan,
                    SoLuong = 1,
                    GhiChu = "",
                    TrangThaiMon = "Chưa gửi"
                });
                HienThiDon();
            });
        }

        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            panelGoiMon.Visible = false;
            panelChonBan.Visible = true;
            banDangChon = null;
            ThucHien(TaiBan);
        }

        // Tự cập nhật bàn, menu và trạng thái món.
        private void timerCapNhat_Tick(object sender, EventArgs e)
        {
            try
            {
                if (banDangChon == null)
                {
                    TaiBan();
                }
                else
                {
                    TaiMenu();
                    TaiDonCuaBan();
                }
            }
            catch (Exception)
            {
                // Lần sau Timer thử lại, không hiện hộp thoại liên tục.
            }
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
                if (donHienTai == null) MoDonKhiGui();
                goiMonBLL.GuiBep(donHienTai.MaDon, new List<ChiTietDonDTO>(luotChuaGui));
                luotChuaGui.Clear();
                TaiDonCuaBan();
            });
        }

        // Bàn chỉ chuyển sang Đang phục vụ khi gửi món đầu tiên, bấm nhầm bàn không bị giữ bàn.
        private void MoDonKhiGui()
        {
            bool banTrong = false;
            foreach (BanAnDTO ban in goiMonBLL.LayTatCaBan())
            {
                if (ban.MaBan == banDangChon.MaBan && ban.TrangThai == "Sẵn sàng")
                    banTrong = true;
            }
            donHienTai = banTrong
                ? goiMonBLL.MoLuotMoi(banDangChon.MaBan, 1)
                : goiMonBLL.MoDon(banDangChon.MaBan);
            GanLuotChuaGui();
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
