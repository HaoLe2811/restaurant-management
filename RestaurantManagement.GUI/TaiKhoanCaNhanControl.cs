using System;
using System.Drawing;
using System.Windows.Forms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class TaiKhoanCaNhanControl : UserControl
    {
        private readonly PhienDangNhap phien;
        public event EventHandler YeuCauDangXuat;

        public TaiKhoanCaNhanControl()
        {
            InitializeComponent();
        }

        public TaiKhoanCaNhanControl(PhienDangNhap phien) : this()
        {
            this.phien = phien;
            labelTen.Text = phien.TaiKhoan.TenDangNhap;
            labelVaiTro.Text = phien.TaiKhoan.TenVaiTro;
            buttonQuanLy.Visible = phien.TaiKhoan.TenVaiTro == "Quản lý";
        }

        private void buttonDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (var form = new DoiMatKhauForm(phien))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    labelKetQua.Text = "Đã đổi mật khẩu.";
            }
        }

        private void buttonQuanLy_Click(object sender, EventArgs e)
        {
            try
            {
                phien.KiemTra("Quản lý");
                using (var form = new Form
                {
                    Text = "Quản lý tài khoản",
                    ClientSize = new Size(890, 575),
                    StartPosition = FormStartPosition.CenterParent,
                    ShowInTaskbar = false,
                    MinimizeBox = false
                })
                {
                    form.Controls.Add(new TaiKhoanControl(phien) { Dock = DockStyle.Fill });
                    form.ShowDialog(this);
                }
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Đăng xuất khỏi tài khoản hiện tại?", "Tài khoản",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                YeuCauDangXuat?.Invoke(this, EventArgs.Empty);
        }
    }
}
