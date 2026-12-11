using System.Collections.Generic;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;
using RestaurantManagement.DTO;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class MainForm : Form
    {
        private readonly DatBanBLL datBan = new DatBanBLL();
        private List<BanAnDTO> danhSachBan = new List<BanAnDTO>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonBanAn_Click(object sender, System.EventArgs e)
        {
            HienThiBanAn();
        }

        private void buttonDatBan_Click(object sender, System.EventArgs e)
        {
            var trangDatBan = new DatBanControl(datBan, danhSachBan);
            trangDatBan.Dock = DockStyle.Fill;
            DoiTrang("Đặt bàn", trangDatBan);
        }

        private void buttonThucDon_Click(object sender, System.EventArgs e)
        {
            var trangThucDon = new ThucDonControl();
            trangThucDon.Dock = DockStyle.Fill;
            DoiTrang("Thực đơn", trangThucDon);
        }

        private void buttonGoiMon_Click(object sender, System.EventArgs e)
        {
            HienThiTrangCho("Gọi món");
        }

        private void buttonBep_Click(object sender, System.EventArgs e)
        {
            HienThiTrangCho("Bếp");
        }

        private void buttonThanhToan_Click(object sender, System.EventArgs e)
        {
            HienThiTrangCho("Thanh toán");
        }

        private void buttonBaoCao_Click(object sender, System.EventArgs e)
        {
            var trangBaoCao = new BaoCaoControl();
            trangBaoCao.Dock = DockStyle.Fill;
            DoiTrang("Báo cáo", trangBaoCao);
        }

        private void buttonTaiKhoan_Click(object sender, System.EventArgs e)
        {
            HienThiTrangCho("Tài khoản");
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
            string tenTrang = "Quản lý bàn";
            try
            {
                danhSachBan = new BanAnBLL().LayDanhSachBan();
            }
            catch (SqlException ex)
            {
                tenTrang += " (ngoại tuyến)";
                danhSachBan = new List<BanAnDTO>();
                MessageBox.Show("Không đọc được danh sách bàn từ SQL Server.\n\n" + ex.Message,
                    "Kết nối SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            var trangBanAn = new BanAnControl(danhSachBan, datBan);
            trangBanAn.Dock = DockStyle.Fill;
            DoiTrang(tenTrang, trangBanAn);
        }

        private void tieuDe_Click(object sender, System.EventArgs e)
        {

        }
    }
}
