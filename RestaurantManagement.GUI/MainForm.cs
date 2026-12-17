using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Windows.Forms;
using RestaurantManagement.DTO;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class MainForm : Form
    {
        private DatBanBLL datBan;
        private PhienDangNhap phien;
        private readonly Dictionary<int, BindingList<ChiTietDonDTO>> cacLuot = new Dictionary<int, BindingList<ChiTietDonDTO>>();
        public static bool YeuCauDangNhapLai
        {
            get; private set;
        }
        private List<BanAnDTO> danhSachBan = new List<BanAnDTO>();
        private readonly List<int> monDaBao = new List<int>();
        private int maBanCoMonCho;

        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonBanAn_Click(object sender, System.EventArgs e)
        {
            HienThiBanAn();
        }

        public MainForm(PhienDangNhap phien) : this()
        {
            this.phien = phien;
            datBan = new DatBanBLL(phien);
            YeuCauDangNhapLai = false;
            string vaiTro = phien.TaiKhoan.TenVaiTro;
            bool coQuyenPhucVu = vaiTro == "Phục vụ" || vaiTro == "Quản lý";
            buttonDatBan.Visible = coQuyenPhucVu;
            buttonGoiMon.Visible = coQuyenPhucVu;
            buttonThanhToan.Visible = vaiTro == "Thu ngân" || vaiTro == "Quản lý";
            buttonBaoCao.Visible = buttonThucDon.Visible = vaiTro == "Quản lý";
            buttonBanAn.Visible = vaiTro != "Bếp";
            buttonBep.Visible = vaiTro == "Quản lý" || vaiTro == "Bếp";
            Text += " - " + phien.TaiKhoan.HoTen + " (" + vaiTro + ")";
        }

        private void buttonDatBan_Click(object sender, System.EventArgs e)
        {
            if (!CoQuyen("Phục vụ", "Quản lý"))
                return;
            var trangDatBan = new DatBanControl(datBan, danhSachBan);
            trangDatBan.DaNhanBan += HienThiGoiMon;
            trangDatBan.Dock = DockStyle.Fill;
            DoiTrang("Đặt bàn", trangDatBan);
        }

        private void buttonThucDon_Click(object sender, System.EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;
            DoiTrang("Thực đơn", new ThucDonControl { Dock = DockStyle.Fill });
        }

        private void buttonGoiMon_Click(object sender, System.EventArgs e)
        {
            if (!CoQuyen("Phục vụ", "Quản lý"))
                return;
            HienThiGoiMon(0);
        }

        private void HienThiGoiMon(int maBan)
        {
            DoiTrang("Gọi món", new GoiMonControl(phien, cacLuot, maBan) { Dock = DockStyle.Fill });
        }

        private void buttonBep_Click(object sender, System.EventArgs e)
        {
            if (!CoQuyen("Quản lý", "Bếp"))
                return;

            DoiTrang("Bếp", new BepControl(phien) { Dock = DockStyle.Fill });
        }

        private void buttonThanhToan_Click(object sender, System.EventArgs e)
        {
            if (!CoQuyen("Thu ngân", "Quản lý"))
                return;
            DoiTrang("Thanh toán", new ThanhToanControl(phien.TaiKhoan.MaTaiKhoan) { Dock = DockStyle.Fill });
        }

        private void buttonBaoCao_Click(object sender, System.EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;
            var danhSach = new DanhSachBaoCaoControl { Dock = DockStyle.Fill };
            danhSach.MoDoanhThu += MoBaoCaoDoanhThu;
            danhSach.MoLuotPhucVu += MoBaoCaoLuotPhucVu;
            danhSach.MoThuTienTheoThuNgan += MoBaoCaoThuTienTheoThuNgan;
            danhSach.MoMonBanChay += MoBaoCaoMonBanChay;
             danhSach.MoDatBan += MoBaoCaoDatBan;
            DoiTrang("Báo cáo", danhSach);
        }

        private void MoBaoCaoMonBanChay(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;

            var trang = new MonBanChayControl(phien) { Dock = DockStyle.Fill };
            trang.QuayLai += buttonBaoCao_Click;
            DoiTrang("Món bán chạy", trang);
        }

        private void MoBaoCaoDoanhThu(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;

            var trang = new BaoCaoControl(phien) { Dock = DockStyle.Fill };
            trang.QuayLai += buttonBaoCao_Click;
            DoiTrang("Doanh thu theo ngày", trang);
        }

        private void MoBaoCaoLuotPhucVu(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;

            var trang = new LuotPhucVuControl(phien) { Dock = DockStyle.Fill };
            trang.QuayLai += buttonBaoCao_Click;
            DoiTrang("Lượt phục vụ theo bàn", trang);
        }

        private void MoBaoCaoThuTienTheoThuNgan(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;

            var trang = new ThuTienTheoThuNganControl(phien) { Dock = DockStyle.Fill };
            trang.QuayLai += buttonBaoCao_Click;
            DoiTrang("Thu tiền theo thu ngân", trang);
        }

        private void MoBaoCaoDatBan(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý")) return;
            var trang = new DatBanBaoCaoControl(phien) { Dock = DockStyle.Fill };
            trang.QuayLai += buttonBaoCao_Click;
            DoiTrang("Tình hình đặt bàn", trang);
        }

        private void buttonTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý", "Phục vụ", "Thu ngân", "Bếp"))
                return;

            var trang = new TaiKhoanCaNhanControl(phien) { Dock = DockStyle.Fill };
            trang.YeuCauDangXuat += DangXuat;
            DoiTrang("Tài khoản", trang);
        }

        private void DangXuat(object sender, EventArgs e)
        {
            phien.DangXuat();
            YeuCauDangNhapLai = true;
            Close();
        }

        private void MainForm_Shown(object sender, System.EventArgs e)
        {
            if (phien.TaiKhoan.TenVaiTro == "Bếp")
                buttonBep_Click(sender, e);
            else
                HienThiBanAn();

            string vaiTro = phien.TaiKhoan.TenVaiTro;
            if (vaiTro == "Phục vụ" || vaiTro == "Quản lý")
            {
                CapNhatMonCho();
                timerMonCho.Start();
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerMonCho.Stop();
        }

        private void timerMonCho_Tick(object sender, EventArgs e)
        {
            CapNhatMonCho();
        }

        // Báo cho phục vụ các món bếp đã làm xong.
        private void CapNhatMonCho()
        {
            List<MonBepDTO> danhSach;
            try
            {
                danhSach = new BepBLL(phien).LayMonSanSang();
            }
            catch (Exception)
            {
                // Lần sau Timer thử lại, không hiện hộp thoại liên tục.
                return;
            }

            buttonMonCho.Visible = danhSach.Count > 0;
            if (danhSach.Count == 0) return;

            maBanCoMonCho = danhSach[0].MaBan;
            string noiDung = "MÓN CHỜ BƯNG: " + danhSach.Count;
            foreach (MonBepDTO mon in danhSach.GetRange(0, Math.Min(8, danhSach.Count)))
                noiDung += "\n" + mon.TenBan + ": " + mon.SoLuong + " × " + mon.TenMon
                    + (mon.ChoTraDon ? "" : " (xong đơn)");
            if (danhSach.Count > 8)
                noiDung += "\n...";
            buttonMonCho.Text = noiDung;

            bool coMonMoi = false;
            foreach (MonBepDTO mon in danhSach)
            {
                if (!monDaBao.Contains(mon.MaChiTiet))
                {
                    monDaBao.Add(mon.MaChiTiet);
                    coMonMoi = true;
                }
            }
            if (coMonMoi)
                System.Media.SystemSounds.Exclamation.Play();
        }

        private void buttonMonCho_Click(object sender, EventArgs e)
        {
            if (!CoQuyen("Phục vụ", "Quản lý"))
                return;
            HienThiGoiMon(maBanCoMonCho);
        }

        private void DoiTrang(string ten, Control trang)
        {
            textTieuDe.Text = ten;
            while (panelNoiDung.Controls.Count > 0)
                panelNoiDung.Controls[0].Dispose();
            panelNoiDung.Controls.Add(trang);
        }

        private void HienThiBanAn()
        {
            if (!CoQuyen("Quản lý", "Phục vụ", "Thu ngân"))
                return;
            string tenTrang = "Quản lý bàn";
            try
            {
                danhSachBan = new BanAnBLL(phien).LayDanhSachBan();
            }
            catch (SqlException ex)
            {
                tenTrang += " (ngoại tuyến)";
                danhSachBan = new List<BanAnDTO>();
                MessageBox.Show("Không đọc được danh sách bàn từ SQL Server.\n\n" + ex.Message,
                    "Kết nối SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            var trangBanAn = new BanAnControl(danhSachBan, phien);
            trangBanAn.DaNhanKhach += maBan =>
                DoiTrang("Gọi món", new GoiMonControl(phien, cacLuot, maBan, moDonNgay: true) { Dock = DockStyle.Fill });
            trangBanAn.Dock = DockStyle.Fill;
            DoiTrang(tenTrang, trangBanAn);
        }

        private void tieuDe_Click(object sender, System.EventArgs e)
        {

        }

        private bool CoQuyen(params string[] vaiTro)
        {
            try
            {
                phien.KiemTra(vaiTro);
                return true;
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
                return false;
            }
        }
    }
}
