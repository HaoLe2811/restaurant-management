using System;
using System.Windows.Forms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class TaiKhoanForm : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL;
        public bool YeuCauDangXuat { get; private set; }

        public TaiKhoanForm()
        {
            InitializeComponent();
        }

        public TaiKhoanForm(PhienDangNhap phien) : this()
        {
            taiKhoanBLL = new TaiKhoanBLL(phien);
            labelTen.Text = phien.TaiKhoan.TenDangNhap;
            labelVaiTro.Text = phien.TaiKhoan.TenVaiTro;
            if (phien.TaiKhoan.TenVaiTro == "Quản lý")
            {
                tabQuanLy.Controls.Add(new TaiKhoanControl(phien) { Dock = DockStyle.Fill });
            }
            else
            {
                tabTaiKhoan.TabPages.Remove(tabQuanLy);
                ClientSize = new System.Drawing.Size(560, 395);
            }
        }

        private void buttonDoiMatKhau_Click(object sender, EventArgs e)
        {
            labelKetQua.Text = "";
            panelMatKhau.Visible = true;
            textCu.Focus();
        }

        private void buttonLuu_Click(object sender, EventArgs e)
        {
            try
            {
                taiKhoanBLL.DoiMatKhau(textCu.Text, textMoi.Text, textXacNhan.Text);
                AnMatKhau();
                labelKetQua.Text = "Đã đổi mật khẩu.";
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonHuy_Click(object sender, EventArgs e)
        {
            AnMatKhau();
        }

        private void AnMatKhau()
        {
            textCu.Clear();
            textMoi.Clear();
            textXacNhan.Clear();
            panelMatKhau.Visible = false;
            buttonDoiMatKhau.Focus();
        }

        private void buttonDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Đăng xuất khỏi tài khoản hiện tại?", "Tài khoản",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            YeuCauDangXuat = true;
            Close();
        }
    }
}
