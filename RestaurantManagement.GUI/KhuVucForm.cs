using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class KhuVucForm : Form
    {
        private readonly BanAnBLL banAnBLL;

        public KhuVucForm()
        {
            InitializeComponent();
        }

        public KhuVucForm(BanAnBLL banAnBLL) : this()
        {
            this.banAnBLL = banAnBLL;
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            listKhuVuc.DataSource = banAnBLL.LayKhuVuc();
            listKhuVuc.ClearSelected();
            textTenKhuVuc.Clear();
            textTenKhuVuc.Focus();
        }

        private void listKhuVuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool daChon = listKhuVuc.SelectedItem is KeyValuePair<int, string>;
            buttonSua.Enabled = buttonXoa.Enabled = daChon;
            if (listKhuVuc.SelectedItem is KeyValuePair<int, string> khuVuc)
                textTenKhuVuc.Text = khuVuc.Value;
        }

        private void buttonThem_Click(object sender, EventArgs e)
        {
            LuuKhuVuc(0);
        }

        private void buttonSua_Click(object sender, EventArgs e)
        {
            if (listKhuVuc.SelectedItem is KeyValuePair<int, string> khuVuc)
                LuuKhuVuc(khuVuc.Key);
        }

        private void LuuKhuVuc(int maKhuVuc)
        {
            XuLy(() =>
            {
                if (!banAnBLL.LuuKhuVuc(maKhuVuc, textTenKhuVuc.Text))
                    throw new InvalidOperationException("Khu vực đã bị xóa.");
                TaiDanhSach();
            });
        }

        private void buttonXoa_Click(object sender, EventArgs e)
        {
            if (!(listKhuVuc.SelectedItem is KeyValuePair<int, string> khuVuc))
                return;
            if (MessageBox.Show(this, "Xóa khu vực " + khuVuc.Value + "?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            XuLy(() =>
            {
                if (!banAnBLL.XoaKhuVuc(khuVuc.Key))
                    throw new InvalidOperationException("Khu vực đã bị xóa.");
                TaiDanhSach();
            });
        }

        private void XuLy(Action thaoTac)
        {
            try
            {
                thaoTac();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show(this, "Tên khu vực đã tồn tại.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textTenKhuVuc.Focus();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(this, "Khu vực đang có bàn. Hãy chuyển các bàn sang khu vực khác trước khi xóa.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ThongBao.HienThiLoi(this, ex);
            }
        }
    }
}
