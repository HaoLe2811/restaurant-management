using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class TaiKhoanForm
    {
        private TabControl tabTaiKhoan;
        private TabPage tabCaNhan;
        private TabPage tabQuanLy;
        private Label labelTenDangNhap;
        private Label labelTen;
        private Label labelTenVaiTro;
        private Label labelVaiTro;
        private Button buttonDoiMatKhau;
        private Button buttonDangXuat;
        private Label labelKetQua;
        private Panel panelMatKhau;
        private Label labelCu;
        private TextBox textCu;
        private Label labelMoi;
        private TextBox textMoi;
        private Label labelXacNhan;
        private TextBox textXacNhan;
        private Button buttonLuu;
        private Button buttonHuy;
        private Button buttonDong;

        private void InitializeComponent()
        {
            this.tabTaiKhoan = new TabControl();
            this.tabCaNhan = new TabPage();
            this.tabQuanLy = new TabPage();
            this.labelTenDangNhap = new Label();
            this.labelTen = new Label();
            this.labelTenVaiTro = new Label();
            this.labelVaiTro = new Label();
            this.buttonDoiMatKhau = new Button();
            this.buttonDangXuat = new Button();
            this.labelKetQua = new Label();
            this.panelMatKhau = new Panel();
            this.labelCu = new Label();
            this.textCu = new TextBox();
            this.labelMoi = new Label();
            this.textMoi = new TextBox();
            this.labelXacNhan = new Label();
            this.textXacNhan = new TextBox();
            this.buttonLuu = new Button();
            this.buttonHuy = new Button();
            this.buttonDong = new Button();
            this.SuspendLayout();
            this.ClientSize = new Size(890, 658);
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.Location = new Point(12, 12);
            this.tabTaiKhoan.Size = new Size(866, 590);
            this.tabTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tabCaNhan.Text = "Tài khoản của tôi";
            this.tabCaNhan.UseVisualStyleBackColor = true;
            this.tabQuanLy.Text = "Quản lý tài khoản";
            this.tabQuanLy.UseVisualStyleBackColor = true;
            this.tabTaiKhoan.TabPages.AddRange(new TabPage[] { this.tabCaNhan, this.tabQuanLy });
            this.labelTenDangNhap.Name = "labelTenDangNhap";
            this.labelTenDangNhap.Location = new Point(20, 23);
            this.labelTenDangNhap.Size = new Size(132, 22);
            this.labelTenDangNhap.Text = "Tên đăng nhập";
            this.tabCaNhan.Controls.Add(this.labelTenDangNhap);

            this.labelTen.Name = "labelTen";
            this.labelTen.Location = new Point(162, 23);
            this.labelTen.Size = new Size(340, 22);
            this.tabCaNhan.Controls.Add(this.labelTen);

            this.labelTenVaiTro.Name = "labelTenVaiTro";
            this.labelTenVaiTro.Location = new Point(20, 55);
            this.labelTenVaiTro.Size = new Size(132, 22);
            this.labelTenVaiTro.Text = "Vai trò";
            this.tabCaNhan.Controls.Add(this.labelTenVaiTro);

            this.labelVaiTro.Name = "labelVaiTro";
            this.labelVaiTro.Location = new Point(162, 55);
            this.labelVaiTro.Size = new Size(340, 22);
            this.tabCaNhan.Controls.Add(this.labelVaiTro);

            this.buttonDoiMatKhau.Name = "buttonDoiMatKhau";
            this.buttonDoiMatKhau.Location = new Point(20, 91);
            this.buttonDoiMatKhau.Size = new Size(132, 32);
            this.buttonDoiMatKhau.Text = "Đổi mật khẩu";
            this.buttonDoiMatKhau.Click += this.buttonDoiMatKhau_Click;
            this.tabCaNhan.Controls.Add(this.buttonDoiMatKhau);

            this.buttonDangXuat.Name = "buttonDangXuat";
            this.buttonDangXuat.Location = new Point(162, 91);
            this.buttonDangXuat.Size = new Size(112, 32);
            this.buttonDangXuat.Text = "Đăng xuất";
            this.buttonDangXuat.Click += this.buttonDangXuat_Click;
            this.tabCaNhan.Controls.Add(this.buttonDangXuat);

            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Location = new Point(20, 134);
            this.labelKetQua.Size = new Size(480, 24);
            this.tabCaNhan.Controls.Add(this.labelKetQua);

            this.panelMatKhau.Name = "panelMatKhau";
            this.panelMatKhau.Location = new Point(20, 130);
            this.panelMatKhau.Size = new Size(504, 155);
            this.tabCaNhan.Controls.Add(this.panelMatKhau);

            this.labelCu.Name = "labelCu";
            this.labelCu.Location = new Point(0, 4);
            this.labelCu.Size = new Size(150, 22);
            this.labelCu.Text = "Mật khẩu hiện tại";
            this.panelMatKhau.Controls.Add(this.labelCu);

            this.textCu.Name = "textCu";
            this.textCu.Location = new Point(150, 1);
            this.textCu.Size = new Size(280, 24);
            this.panelMatKhau.Controls.Add(this.textCu);

            this.labelMoi.Name = "labelMoi";
            this.labelMoi.Location = new Point(0, 40);
            this.labelMoi.Size = new Size(150, 22);
            this.labelMoi.Text = "Mật khẩu mới";
            this.panelMatKhau.Controls.Add(this.labelMoi);

            this.textMoi.Name = "textMoi";
            this.textMoi.Location = new Point(150, 37);
            this.textMoi.Size = new Size(280, 24);
            this.panelMatKhau.Controls.Add(this.textMoi);

            this.labelXacNhan.Name = "labelXacNhan";
            this.labelXacNhan.Location = new Point(0, 76);
            this.labelXacNhan.Size = new Size(150, 22);
            this.labelXacNhan.Text = "Nhập lại mật khẩu";
            this.panelMatKhau.Controls.Add(this.labelXacNhan);

            this.textXacNhan.Name = "textXacNhan";
            this.textXacNhan.Location = new Point(150, 73);
            this.textXacNhan.Size = new Size(280, 24);
            this.panelMatKhau.Controls.Add(this.textXacNhan);

            this.buttonLuu.Name = "buttonLuu";
            this.buttonLuu.Location = new Point(150, 111);
            this.buttonLuu.Size = new Size(107, 31);
            this.buttonLuu.Text = "Lưu mật khẩu";
            this.buttonLuu.Click += this.buttonLuu_Click;
            this.panelMatKhau.Controls.Add(this.buttonLuu);

            this.buttonHuy.Name = "buttonHuy";
            this.buttonHuy.Location = new Point(266, 111);
            this.buttonHuy.Size = new Size(85, 31);
            this.buttonHuy.Text = "Hủy";
            this.buttonHuy.Click += this.buttonHuy_Click;
            this.panelMatKhau.Controls.Add(this.buttonHuy);

            this.buttonDong.Name = "buttonDong";
            this.buttonDong.Location = new Point(784, 614);
            this.buttonDong.Size = new Size(94, 32);
            this.buttonDong.Text = "Đóng";
            this.Controls.Add(this.buttonDong);
            this.panelMatKhau.Visible = false;
            this.textCu.UseSystemPasswordChar = true;
            this.textMoi.UseSystemPasswordChar = true;
            this.textXacNhan.UseSystemPasswordChar = true;
            this.buttonDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.buttonDong.DialogResult = DialogResult.Cancel;
            this.CancelButton = this.buttonDong;
            this.Controls.Add(this.tabTaiKhoan);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ShowInTaskbar = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Tài khoản";
            this.ResumeLayout(false);
        }
    }
}
