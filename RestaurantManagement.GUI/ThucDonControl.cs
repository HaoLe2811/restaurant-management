using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class ThucDonControl : UserControl
    {
        private readonly ThucDonBLL thucDonBll = new ThucDonBLL();
        private bool dangTaiDuLieu = false;

        public ThucDonControl()
        {
            InitializeComponent();
            if (!DesignMode)
            {
                comboTinhTrang.SelectedIndex = 0;
                TaiDuLieuBanDau();
            }
        }

        private void TaiDuLieuBanDau()
        {
            try
            {
                TaiDanhSachNhomMon();
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không đọc được dữ liệu thực đơn từ SQL Server.\n\n" + ex.Message,
                    "Kết nối SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TaiDanhSachNhomMon()
        {
            int maLoc = comboLocNhom.SelectedValue is int ma ? ma : 0;
            dangTaiDuLieu = true;
            try
            {
                List<NhomMonDTO> danhSachNhom = thucDonBll.LayDanhSachNhomMon();

                gridNhomMon.DataSource = null;
                gridNhomMon.DataSource = danhSachNhom;
                if (danhSachNhom.Count == 0) textTenNhom.Clear();

                comboNhomMon.DataSource = null;
                comboNhomMon.DisplayMember = "TenNhom";
                comboNhomMon.ValueMember = "MaNhomMon";
                comboNhomMon.DataSource = new List<NhomMonDTO>(danhSachNhom);

                var danhSachLoc = new List<NhomMonDTO>
                {
                    new NhomMonDTO { MaNhomMon = 0, TenNhom = "Tất cả nhóm" }
                };
                danhSachLoc.AddRange(danhSachNhom);

                comboLocNhom.DataSource = null;
                comboLocNhom.DisplayMember = "TenNhom";
                comboLocNhom.ValueMember = "MaNhomMon";
                comboLocNhom.DataSource = danhSachLoc;
                comboLocNhom.SelectedValue = danhSachNhom.Exists(n => n.MaNhomMon == maLoc) ? maLoc : 0;
            }
            finally
            {
                dangTaiDuLieu = false;
            }
        }

        private void TaiDanhSachMonAn()
        {
            int? maNhomLoc = null;
            if (comboLocNhom.SelectedValue is int maNhom && maNhom > 0)
                maNhomLoc = maNhom;

            List<MonAnDTO> danhSachMon = thucDonBll.LayDanhSachMonAn(textTimMon.Text, maNhomLoc);
            gridMonAn.DataSource = null;
            gridMonAn.DataSource = danhSachMon;
            if (danhSachMon.Count == 0)
            {
                textTenMon.Clear();
                numericGiaBan.Value = 0;
                comboTinhTrang.SelectedIndex = 0;
                if (maNhomLoc.HasValue)
                    comboNhomMon.SelectedValue = maNhomLoc.Value;
                else
                    comboNhomMon.SelectedIndex = -1;
            }
        }

        private void textTimMon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            buttonTimMon.PerformClick();
        }

        private void buttonTimMon_Click(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tìm kiếm món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboLocNhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDuLieu)
                return;

            try
            {
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi lọc món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridNhomMon_SelectionChanged(object sender, EventArgs e)
        {
            if (gridNhomMon.CurrentRow?.DataBoundItem is NhomMonDTO nhom)
            {
                textTenNhom.Text = nhom.TenNhom;
            }
        }

        private void buttonThemNhom_Click(object sender, EventArgs e)
        {
            try
            {
                string loi = thucDonBll.ThemNhomMon(textTenNhom.Text);
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                textTenNhom.Clear();
                TaiDanhSachNhomMon();
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi thêm nhóm món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSuaNhom_Click(object sender, EventArgs e)
        {
            if (!(gridNhomMon.CurrentRow?.DataBoundItem is NhomMonDTO nhom))
            {
                MessageBox.Show("Vui lòng chọn nhóm món cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string loi = thucDonBll.SuaNhomMon(nhom.MaNhomMon, textTenNhom.Text);
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiDanhSachNhomMon();
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi sửa nhóm món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonXoaNhom_Click(object sender, EventArgs e)
        {
            if (!(gridNhomMon.CurrentRow?.DataBoundItem is NhomMonDTO nhom))
            {
                MessageBox.Show("Vui lòng chọn nhóm món cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(this, "Xóa nhóm " + nhom.TenNhom + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                string loi = thucDonBll.XoaNhomMon(nhom.MaNhomMon);
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                textTenNhom.Clear();
                TaiDanhSachNhomMon();
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi xóa nhóm món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridMonAn_SelectionChanged(object sender, EventArgs e)
        {
            if (gridMonAn.CurrentRow?.DataBoundItem is MonAnDTO mon)
            {
                textTenMon.Text = mon.TenMon;
                comboNhomMon.SelectedValue = mon.MaNhomMon;
                numericGiaBan.Value = mon.GiaBan;
                comboTinhTrang.SelectedItem = mon.TinhTrangBan;
            }
        }

        private MonAnDTO TaoMonTuForm(int maMon = 0)
        {
            int maNhom = comboNhomMon.SelectedValue is int value ? value : 0;
            string tinhTrang = comboTinhTrang.SelectedItem?.ToString() ?? "Đang bán";

            return new MonAnDTO
            {
                MaMon = maMon,
                MaNhomMon = maNhom,
                TenMon = textTenMon.Text,
                GiaBan = numericGiaBan.Value,
                TinhTrangBan = tinhTrang
            };
        }

        private void buttonThemMon_Click(object sender, EventArgs e)
        {
            try
            {
                string loi = thucDonBll.ThemMonAn(TaoMonTuForm());
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                textTenMon.Clear();
                numericGiaBan.Value = 0;
                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi thêm món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSuaMon_Click(object sender, EventArgs e)
        {
            if (!(gridMonAn.CurrentRow?.DataBoundItem is MonAnDTO mon))
            {
                MessageBox.Show("Vui lòng chọn món ăn cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string loi = thucDonBll.SuaMonAn(TaoMonTuForm(mon.MaMon));
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi sửa món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonXoaMon_Click(object sender, EventArgs e)
        {
            if (!(gridMonAn.CurrentRow?.DataBoundItem is MonAnDTO mon))
            {
                MessageBox.Show("Vui lòng chọn món ăn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cauHoi = "Xóa món " + mon.TenMon + "? Nếu đã có trong đơn, món sẽ được chuyển sang Ngừng bán.";
            if (MessageBox.Show(this, cauHoi, "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                bool daChuyenNgungBan;
                string loi = thucDonBll.XoaHoacNgungBanMon(mon.MaMon, out daChuyenNgungBan);
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (daChuyenNgungBan)
                {
                    MessageBox.Show("Món đã có trong đơn gọi món nên đã được chuyển sang trạng thái Ngừng bán.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi xóa món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            if (!(gridMonAn.CurrentRow?.DataBoundItem is MonAnDTO mon))
            {
                MessageBox.Show("Vui lòng chọn món ăn cần cập nhật tình trạng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tinhTrang = comboTinhTrang.SelectedItem?.ToString() ?? string.Empty;
                string loi = thucDonBll.CapNhatTinhTrangBan(mon.MaMon, tinhTrang);
                if (!string.IsNullOrEmpty(loi))
                {
                    MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiDanhSachMonAn();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cập nhật tình trạng món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
