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
            ThemCot(nameof(PhieuDatBanDTO.TenKhach), "Tên khách");
            ThemCot(nameof(PhieuDatBanDTO.SoDienThoai), "Số điện thoại");
            ThemCot(nameof(PhieuDatBanDTO.GioHen), "Ngày giờ hẹn").DefaultCellStyle.Format = dateGioHen.CustomFormat;
            ThemCot(nameof(PhieuDatBanDTO.SoKhach), "Số khách");
            ThemCot(nameof(PhieuDatBanDTO.TenBan), "Bàn");
            gridPhieu.DataSource = datBan.DanhSachPhieu;
        }

        private DataGridViewTextBoxColumn ThemCot(string thuocTinh, string tieuDe)
        {
            var cot = new DataGridViewTextBoxColumn { DataPropertyName = thuocTinh, HeaderText = tieuDe };
            gridPhieu.Columns.Add(cot);
            return cot;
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

            textTenKhach.Clear();
            textSoDienThoai.Clear();
            textTenKhach.Focus();
        }

        private void DatBanControl_Load(object sender, EventArgs e)
        {

        }
    }
}
