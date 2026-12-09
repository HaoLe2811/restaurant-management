using System.Collections.Generic;
using System.Windows.Forms;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class NhapMonForm : Form
    {
        public NhapMonForm()
        {
            InitializeComponent();
        }

        public NhapMonForm(List<MonAnDTO> danhSach, ChiTietDonDTO mon) : this()
        {
            if (mon == null)
            {
                comboMon.DisplayMember = nameof(MonAnDTO.TenMon);
                comboMon.DataSource = danhSach;
                return;
            }

            Text = "Sửa món";
            comboMon.Items.Add(mon.TenMon);
            comboMon.SelectedIndex = 0;
            comboMon.Enabled = false;
            numericSoLuong.Value = mon.SoLuong;
            textGhiChu.Text = mon.GhiChu;
            textGhiChu.ReadOnly = mon.TrangThaiMon != "Chưa gửi";
        }

        public int SoLuong => (int)numericSoLuong.Value;
        public string GhiChu => textGhiChu.Text.Trim();
        public ChiTietDonDTO MonMoi
        {
            get
            {
                var mon = (MonAnDTO)comboMon.SelectedItem;
                return new ChiTietDonDTO
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    DonGiaLucGoi = mon.GiaBan,
                    SoLuong = SoLuong,
                    GhiChu = GhiChu,
                    TrangThaiMon = "Chưa gửi"
                };
            }
        }
    }
}
