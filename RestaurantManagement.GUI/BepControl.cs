using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class BepControl : UserControl
    {
        private readonly BepBLL bep;

        public BepControl()
        {
            InitializeComponent();
            gridMon.AutoGenerateColumns = false;
            gridMon_SelectionChanged(this, EventArgs.Empty);
        }

        public BepControl(PhienDangNhap phien) : this()
        {
            bep = new BepBLL(phien);
        }

        private MonBepDTO MonDangChon()
        {
            if (gridMon.SelectedRows.Count == 0) return null;
            return gridMon.SelectedRows[0].DataBoundItem as MonBepDTO;
        }

        private void TaiDanhSach()
        {
            gridMon.DataSource = null;
            try
            {
                gridMon.DataSource = bep.LayDanhSach();
                gridMon.ClearSelection();
                labelTieuDe.Text = gridMon.Rows.Count == 0 ? "Chưa có món cần chế biến" : gridMon.Rows.Count + " món cần xử lý";
            }
            catch (Exception loi)
            {
                labelTieuDe.Text = "Chưa tải được danh sách món";
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void SauCapNhat(bool thanhCong)
        {
            if (!thanhCong)
                MessageBox.Show(this, "Món đã thay đổi hoặc đơn đã đóng. Vui lòng kiểm tra lại danh sách.", "Bếp");
            TaiDanhSach();
        }

        private void gridMon_SelectionChanged(object sender, EventArgs e)
        {
            MonBepDTO mon = MonDangChon();
            buttonBatDau.Enabled = mon != null && mon.TrangThaiMon == "Đã gửi bếp";
            buttonHoanThanh.Enabled = mon != null && mon.TrangThaiMon == "Đang chế biến";
            textLyDo.Clear();
            textLyDo.Enabled = buttonTuChoi.Enabled = buttonBatDau.Enabled;
        }

        private void BepControl_Load(object sender, EventArgs e)
        {
            if (bep != null)
                TaiDanhSach();
        }

        private void buttonLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void buttonBatDau_Click(object sender, EventArgs e)
        {
            try
            {
                SauCapNhat(bep.BatDau(MonDangChon()));
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonHoanThanh_Click(object sender, EventArgs e)
        {
            try
            {
                SauCapNhat(bep.HoanThanh(MonDangChon()));
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonTuChoi_Click(object sender, EventArgs e)
        {
            try
            {
                SauCapNhat(bep.TuChoi(MonDangChon(), textLyDo.Text));
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
