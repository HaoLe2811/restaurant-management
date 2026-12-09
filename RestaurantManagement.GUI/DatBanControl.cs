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
        public event Action<int> DaNhanBan;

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
            TaiPhieu();
        }

        private void TaiPhieu()
        {
            try { gridPhieu.DataSource = datBan.LayDanhSach(); }
            catch (Exception loi) { ThongBao.HienThiLoi(this, loi); }
        }

        private void buttonTaiPhieu_Click(object sender, EventArgs e)
        {
            TaiPhieu();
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

            DaNhanBan?.Invoke(phieu.MaBan);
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
