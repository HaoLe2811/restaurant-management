using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class TaiKhoanCaNhanControl
    {
        private Label labelTenDangNhap;
        private Label labelTen;
        private Label labelTenVaiTro;
        private Label labelVaiTro;
        private Button buttonDoiMatKhau;
        private Button buttonQuanLy;
        private Button buttonDangXuat;
        private Label labelKetQua;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.labelTenDangNhap = new Label();
            this.labelTenDangNhap.Name = "labelTenDangNhap";
            this.labelTenDangNhap.Location = new Point(20, 22);
            this.labelTenDangNhap.Size = new Size(142, 25);
            this.labelTenDangNhap.Text = "Tên đăng nhập";
            this.Controls.Add(this.labelTenDangNhap);

            this.labelTen = new Label();
            this.labelTen.Name = "labelTen";
            this.labelTen.Location = new Point(175, 22);
            this.labelTen.Size = new Size(350, 25);
            this.Controls.Add(this.labelTen);

            this.labelTenVaiTro = new Label();
            this.labelTenVaiTro.Name = "labelTenVaiTro";
            this.labelTenVaiTro.Location = new Point(20, 60);
            this.labelTenVaiTro.Size = new Size(142, 25);
            this.labelTenVaiTro.Text = "Vai trò";
            this.Controls.Add(this.labelTenVaiTro);

            this.labelVaiTro = new Label();
            this.labelVaiTro.Name = "labelVaiTro";
            this.labelVaiTro.Location = new Point(175, 60);
            this.labelVaiTro.Size = new Size(350, 25);
            this.Controls.Add(this.labelVaiTro);

            this.buttonDoiMatKhau = new Button();
            this.buttonDoiMatKhau.Name = "buttonDoiMatKhau";
            this.buttonDoiMatKhau.Location = new Point(20, 111);
            this.buttonDoiMatKhau.Size = new Size(134, 34);
            this.buttonDoiMatKhau.Text = "Đổi mật khẩu";
            this.buttonDoiMatKhau.Click += this.buttonDoiMatKhau_Click;
            this.Controls.Add(this.buttonDoiMatKhau);

            this.buttonQuanLy = new Button();
            this.buttonQuanLy.Name = "buttonQuanLy";
            this.buttonQuanLy.Location = new Point(164, 111);
            this.buttonQuanLy.Size = new Size(154, 34);
            this.buttonQuanLy.Text = "Quản lý tài khoản";
            this.buttonQuanLy.Click += this.buttonQuanLy_Click;
            this.Controls.Add(this.buttonQuanLy);

            this.buttonDangXuat = new Button();
            this.buttonDangXuat.Name = "buttonDangXuat";
            this.buttonDangXuat.Location = new Point(328, 111);
            this.buttonDangXuat.Size = new Size(108, 34);
            this.buttonDangXuat.Text = "Đăng xuất";
            this.buttonDangXuat.Click += this.buttonDangXuat_Click;
            this.Controls.Add(this.buttonDangXuat);

            this.labelKetQua = new Label();
            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Location = new Point(20, 157);
            this.labelKetQua.Size = new Size(420, 25);
            this.Controls.Add(this.labelKetQua);
            this.Size = new Size(620, 220);
            this.ResumeLayout(false);
        }
    }
}
