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
        private bool coQuyenDonBan;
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
            coQuyenDonBan = quanLy || phien.TaiKhoan.TenVaiTro == "Phục vụ";
            buttonThemBan.Enabled = buttonSuaBan.Enabled = buttonXoaBan.Enabled = quanLy;
            buttonThemKhuVuc.Enabled = buttonSuaKhuVuc.Enabled = buttonXoaKhuVuc.Enabled = quanLy;
            textTenBan.ReadOnly = textTenKhuVuc.ReadOnly = !quanLy;
            numericSucChua.Enabled = comboKhuVuc.Enabled = quanLy;
            XuLy(TaiLaiKhuVuc);
            LocBan();
        }

        private void TaiLaiKhuVuc()
        {
            int maLoc = comboLocKhuVuc.SelectedValue is int ma ? ma : 0;
            var khuVuc = banAnBLL.LayKhuVuc();
            gridKhuVuc.DataSource = khuVuc;
            if (khuVuc.Count == 0) textTenKhuVuc.Clear();

            // Ba danh sách có lựa chọn độc lập để thao tác sửa không đổi bộ lọc.
            comboKhuVuc.DisplayMember = "Value";
            comboKhuVuc.ValueMember = "Key";
            comboKhuVuc.DataSource = new List<KeyValuePair<int, string>>(khuVuc);

            var boLoc = new List<KeyValuePair<int, string>>(khuVuc);
            boLoc.Insert(0, new KeyValuePair<int, string>(0, "Tất cả khu vực"));
            comboLocKhuVuc.DisplayMember = "Value";
            comboLocKhuVuc.ValueMember = "Key";
            comboLocKhuVuc.DataSource = boLoc;
            comboLocKhuVuc.SelectedValue = khuVuc.Exists(k => k.Key == maLoc) ? maLoc : 0;
        }

        private void LocBan()
        {
            if (danhSachBan == null) return;
            int maLoc = comboLocKhuVuc.SelectedValue is int ma ? ma : 0;
            string ten = textTimBan.Text.Trim();
            // Giữ nguyên danh sách đầy đủ mà MainForm dùng cho trang Đặt bàn.
            var ketQua = danhSachBan.FindAll(ban =>
                (maLoc == 0 || ban.MaKhuVuc == maLoc) &&
                ban.TenBan.IndexOf(ten, StringComparison.CurrentCultureIgnoreCase) >= 0);
            gridBanAn.DataSource = ketQua;
            if (ketQua.Count == 0)
            {
                textTenBan.Clear();
                numericSucChua.Value = 1;
                if (maLoc > 0) comboKhuVuc.SelectedValue = maLoc;
                else comboKhuVuc.SelectedIndex = -1;
            }
        }

        private void buttonTimBan_Click(object sender, EventArgs e)
        {
            LocBan();
        }

        private void textTimBan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            LocBan();
        }

        private void comboLocKhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocBan();
        }

        private void gridKhuVuc_SelectionChanged(object sender, EventArgs e)
        {
            if (gridKhuVuc.CurrentRow?.DataBoundItem is KeyValuePair<int, string> khuVuc)
                textTenKhuVuc.Text = khuVuc.Value;
        }

        private KeyValuePair<int, string> KhuVucDangChon()
        {
            if (gridKhuVuc.CurrentRow?.DataBoundItem is KeyValuePair<int, string> khuVuc)
                return khuVuc;
            throw new InvalidOperationException("Vui lòng chọn khu vực trong bảng.");
        }

        private void buttonThemKhuVuc_Click(object sender, EventArgs e)
        {
            XuLy(() => LuuKhuVuc(0), true);
        }

        private void buttonSuaKhuVuc_Click(object sender, EventArgs e)
        {
            XuLy(() => LuuKhuVuc(KhuVucDangChon().Key), true);
        }

        private void LuuKhuVuc(int maKhuVuc)
        {
            if (!banAnBLL.LuuKhuVuc(maKhuVuc, textTenKhuVuc.Text))
                throw new InvalidOperationException("Khu vực đã bị xóa.");
            TaiLaiKhuVuc();
            TaiLaiBang();
        }

        private void buttonXoaKhuVuc_Click(object sender, EventArgs e)
        {
            XuLy(() =>
            {
                var khuVuc = KhuVucDangChon();
                if (MessageBox.Show(this, "Xóa khu vực " + khuVuc.Value + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
                if (!banAnBLL.XoaKhuVuc(khuVuc.Key))
                    throw new InvalidOperationException("Khu vực đã bị xóa.");
                TaiLaiKhuVuc();
                TaiLaiBang();
            }, true);
        }

        private BanAnDTO BanDangChon()
        {
            return gridBanAn.CurrentRow?.DataBoundItem as BanAnDTO;
        }

        private void gridBanAn_CurrentCellChanged(object sender, EventArgs e)
        {
            BanAnDTO ban = BanDangChon();
            buttonDaDon.Visible = coQuyenDonBan && ban?.TrangThai == "Chờ dọn";
            buttonTraBan.Visible = coQuyenDonBan && ban?.TrangThai == "Đang phục vụ";
            if (ban == null) return;
            textTenBan.Text = ban.TenBan;
            numericSucChua.Value = ban.SucChua;
            comboKhuVuc.SelectedValue = ban.MaKhuVuc;
        }

        private void buttonDaDon_Click(object sender, EventArgs e)
        {
            XuLy(() =>
            {
                var ban = BanDangChon();
                if (ban == null) return;

                string trangThai = banAnBLL.XacNhanDaDon(ban.MaBan);
                TaiLaiBang();
                string thongBao = trangThai == "Đã đặt"
                    ? ban.TenBan + " đã dọn xong và được giữ cho phiếu đặt gần giờ."
                    : ban.TenBan + " đã dọn xong và sẵn sàng đón khách.";
                MessageBox.Show(this, thongBao, "Quản lý bàn");
            });
        }

        // Khách nhận bàn rồi về mà không gọi món.
        private void buttonTraBan_Click(object sender, EventArgs e)
        {
            XuLy(() =>
            {
                var ban = BanDangChon();
                if (ban == null) return;
                if (MessageBox.Show(this, "Khách ở " + ban.TenBan + " đã về và không gọi món?", "Quản lý bàn",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                banAnBLL.TraBan(ban.MaBan);
                TaiLaiBang();
            });
        }

        private void buttonThemBan_Click(object sender, EventArgs e)
        {
            XuLy(() => LuuBan(0));
        }

        private void buttonSuaBan_Click(object sender, EventArgs e)
        {
            XuLy(() => LuuBan(LayBanCoTheSuaXoa().MaBan));
        }

        private void buttonXoaBan_Click(object sender, EventArgs e)
        {
            XuLy(() =>
            {
                BanAnDTO ban = LayBanCoTheSuaXoa();
                if (MessageBox.Show("Xóa bàn " + ban.TenBan + "?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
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
                throw new InvalidOperationException("Không thể sửa. Kiểm tra bàn còn sẵn sàng và sức chứa đủ cho các phiếu đã đặt.");
            TaiLaiBang();
        }

        private void TaiLaiBang()
        {
            List<BanAnDTO> danhSachMoi = banAnBLL.LayDanhSachBan();
            gridBanAn.DataSource = null;
            danhSachBan.Clear();
            danhSachBan.AddRange(danhSachMoi);
            LocBan();
        }

        private void XuLy(Action thaoTac, bool laKhuVuc = false)
        {
            try { thaoTac(); }
            catch (SqlException ex)
            {
                string loi = "Không thể cập nhật dữ liệu. Hãy kiểm tra kết nối SQL Server.";
                if (ex.Number == 547)
                    loi = laKhuVuc ? "Hãy chuyển các bàn sang khu vực khác trước khi xóa khu vực này."
                                    : "Bàn hoặc khu vực đang được dữ liệu khác sử dụng.";
                if (ex.Number == 2601 || ex.Number == 2627)
                    loi = laKhuVuc ? "Tên khu vực đã tồn tại." : "Tên bàn đã tồn tại.";
                MessageBox.Show(loi, "Quản lý bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, "Quản lý bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
