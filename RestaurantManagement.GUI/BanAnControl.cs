using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class BanAnControl : UserControl
    {
        private BanAnBLL banAnBLL;
        private List<BanAnDTO> danhSachBan;

        public BanAnControl()
        {
            InitializeComponent();
        }

        public BanAnControl(List<BanAnDTO> danhSachBan, PhienDangNhap phien) : this()
        {
            this.danhSachBan = danhSachBan;
            banAnBLL = new BanAnBLL(phien);
            bool quanLy = phien.TaiKhoan.TenVaiTro == "Quản lý";
            buttonThem.Enabled = buttonSua.Enabled = buttonXoa.Enabled = quanLy;
            buttonKhuVuc.Visible = quanLy;
            gridBanAn.AutoGenerateColumns = false;
            XuLy(() =>
            {
                comboKhuVuc.DisplayMember = "Value";
                comboKhuVuc.ValueMember = "Key";
                TaiLaiKhuVuc();
            });
            gridBanAn.DataSource = danhSachBan;
        }

        private void buttonKhuVuc_Click(object sender, EventArgs e)
        {
            XuLy(() =>
            {
                using (var form = new KhuVucForm(banAnBLL))
                    form.ShowDialog(this);
                TaiLaiKhuVuc();
            });
        }

        private void TaiLaiKhuVuc()
        {
            var maDangChon = comboKhuVuc.SelectedValue;
            var danhSachKhuVuc = banAnBLL.LayKhuVuc();
            comboKhuVuc.DataSource = danhSachKhuVuc;
            if (maDangChon is int ma && danhSachKhuVuc.Exists(k => k.Key == ma))
                comboKhuVuc.SelectedValue = ma;
        }

        private BanAnDTO BanDangChon()
        {
            return gridBanAn.CurrentRow?.DataBoundItem as BanAnDTO;
        }

        private void gridBanAn_SelectionChanged(object sender, EventArgs e)
        {
            BanAnDTO ban = BanDangChon();
            if (ban == null) return;
            textTenBan.Text = ban.TenBan;
            numericSucChua.Value = ban.SucChua;
            comboKhuVuc.SelectedValue = ban.MaKhuVuc;
        }

        private void buttonThem_Click(object sender, EventArgs e)
        {
            XuLy(() => LuuBan(0));
        }

        private void buttonSua_Click(object sender, EventArgs e)
        {
            XuLy(() => LuuBan(LayBanCoTheSuaXoa().MaBan));
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            XuLy(() =>
            {
                BanAnDTO ban = LayBanCoTheSuaXoa();
                if (MessageBox.Show("Xóa bàn " + ban.TenBan + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                if (!banAnBLL.XoaBan(ban.MaBan))
                    throw new InvalidOperationException("Bàn không còn sẵn sàng hoặc đã bị xóa.");
                TaiLaiBang();
            });
        }

        private BanAnDTO LayBanCoTheSuaXoa()
        {
            BanAnDTO ban = BanDangChon();
            if (ban == null) throw new InvalidOperationException("Vui lòng chọn một bàn trong bảng.");
            return ban;
        }

        private void LuuBan(int maBan)
        {
            var ban = new BanAnDTO
            {
                MaBan = maBan,
                TenBan = textTenBan.Text,
                SucChua = (int)numericSucChua.Value,
                MaKhuVuc = comboKhuVuc.SelectedValue is int maKhuVuc ? maKhuVuc : 0
            };
            if (!banAnBLL.LuuBan(ban))
                throw new InvalidOperationException("Bàn không còn sẵn sàng hoặc đã bị xóa.");
            TaiLaiBang();
        }

        private void TaiLaiBang()
        {
            List<BanAnDTO> danhSachMoi = banAnBLL.LayDanhSachBan();
            gridBanAn.DataSource = null;
            danhSachBan.Clear();
            danhSachBan.AddRange(danhSachMoi);
            gridBanAn.DataSource = danhSachBan;
        }

        private void XuLy(Action thaoTac)
        {
            try { thaoTac(); }
            catch (SqlException ex)
            {
                string loi = ex.Number == 547 ? "Bàn hoặc khu vực đang được dữ liệu khác sử dụng." :
                    ex.Number == 2601 || ex.Number == 2627 ? "Tên bàn đã tồn tại." : ex.Message;
                MessageBox.Show(loi, "Quản lý bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, "Quản lý bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
