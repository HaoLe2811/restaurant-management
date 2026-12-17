using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class MoDonForm : Form
    {
        private GoiMonBLL goiMon;
        private List<BanAnDTO> danhSachBan;
        public DonGoiMonDTO Don { get; private set; }

        public MoDonForm()
        {
            InitializeComponent();
        }

        public MoDonForm(GoiMonBLL goiMon, int maBan) : this()
        {
            this.goiMon = goiMon;
            danhSachBan = goiMon.LayBanDeMoDon();
            radioBanTrong.Checked = !danhSachBan.Exists(ban => ban.TrangThai == "Đang phục vụ");
            var banChon = danhSachBan.Find(item => item.MaBan == maBan);
            if (banChon != null)
                radioBanTrong.Checked = banChon.TrangThai == "Sẵn sàng";
            radioDangPhucVu.Checked = !radioBanTrong.Checked;
            LocBan();
            if (comboBan.Items.Count > 0 && maBan > 0)
            {
                var ban = danhSachBan.Find(item => item.MaBan == maBan);
                if (ban != null && comboBan.Items.Contains(ban))
                    comboBan.SelectedItem = ban;
            }
        }

        private void LocBan()
        {
            if (danhSachBan == null) return;
            bool luotMoi = radioBanTrong.Checked;
            numericSoKhach.Enabled = textTenKhach.Enabled = luotMoi;
            comboBan.DataSource = danhSachBan.FindAll(ban => luotMoi
                ? ban.TrangThai == "Sẵn sàng" && ban.SucChua >= numericSoKhach.Value
                : ban.TrangThai == "Đang phục vụ");
            buttonXacNhan.Enabled = comboBan.Items.Count > 0;
        }

        private void CapNhatDanhSach(object sender, EventArgs e)
        {
            LocBan();
        }

        private void comboBan_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is BanAnDTO ban)
                e.Value = ban.TenBan + " | " + ban.TenKhuVuc + " | " + ban.SucChua + " chỗ";
        }

        private void buttonXacNhan_Click(object sender, EventArgs e)
        {
            if (!(comboBan.SelectedItem is BanAnDTO ban)) return;
            try
            {
                Don = radioBanTrong.Checked
                    ? goiMon.MoLuotMoi(ban.MaBan, (int)numericSoKhach.Value, textTenKhach.Text)
                    : goiMon.MoDon(ban.MaBan);
                DialogResult = DialogResult.OK;
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
