using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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
            buttonBep.Visible = vaiTro == "Quản lý";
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
            if (!CoQuyen("Quản lý"))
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
            HienThiTrangCho("Báo cáo");
        }

        private void buttonTaiKhoan_Click(object sender, EventArgs e)
        {
            if (phien == null) return;
            menuQuanLyTaiKhoan.Available = phien.TaiKhoan.TenVaiTro == "Quản lý";
            menuTaiKhoan.Show(buttonTaiKhoan, new Point(0, buttonTaiKhoan.Height));
        }

        private void menuQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!CoQuyen("Quản lý"))
                return;
            DoiTrang("Tài khoản", new TaiKhoanControl(phien) { Dock = DockStyle.Fill });
        }

        private void MainForm_Shown(object sender, System.EventArgs e)
        {
            HienThiBanAn();
        }

        private void DoiTrang(string ten, Control trang)
        {
            textTieuDe.Text = ten;
            while (panelNoiDung.Controls.Count > 0)
                panelNoiDung.Controls[0].Dispose();
            panelNoiDung.Controls.Add(trang);
        }

        private void HienThiTrangCho(string ten)
        {
            DoiTrang(ten, new Label
            {
                Dock = DockStyle.Fill,
                Text = "Chức năng đang được xây dựng.",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(70, 90, 98)
            });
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
        private void menuDangXuat_Click(object sender, System.EventArgs e)
        {
            phien.DangXuat();
            YeuCauDangNhapLai = true;
            Close();
        }
        private void menuDoiMatKhau_Click(object sender, System.EventArgs e)
        {
            using (var f = new DoiMatKhauForm(phien))
                f.ShowDialog(this);
        }
    }
}
