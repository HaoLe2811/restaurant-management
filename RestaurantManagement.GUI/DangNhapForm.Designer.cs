using System.Drawing;
using System.Windows.Forms;
namespace RestaurantManagement.GUI
{
    partial class DangNhapForm
    {
        private Label labelTen;
        private TextBox textTen;
        private Label labelMatKhau;
        private TextBox textMatKhau;
        private Label labelHoTen;
        private TextBox textHoTen;
        private Button buttonDangNhap;
        private Button buttonKhoiTao;
        private Button buttonQuenMatKhau;
        private Label labelHuongDan;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.labelTen = new Label();
            this.labelTen.Name = "labelTen";
            this.labelTen.Location = new Point(25, 25);
            this.labelTen.Size = new Size(180, 25);
            this.labelTen.Text = "Tên đăng nhập";
            this.Controls.Add(this.labelTen);
            this.textTen = new TextBox();
            this.textTen.Name = "textTen";
            this.textTen.Location = new Point(205, 25);
            this.textTen.Size = new Size(280, 25);
            this.textTen.MaxLength = 100;
            this.Controls.Add(this.textTen);
            this.labelMatKhau = new Label();
            this.labelMatKhau.Name = "labelMatKhau";
            this.labelMatKhau.Location = new Point(25, 65);
            this.labelMatKhau.Size = new Size(180, 25);
            this.labelMatKhau.Text = "Mật khẩu";
            this.Controls.Add(this.labelMatKhau);
            this.textMatKhau = new TextBox();
            this.textMatKhau.Name = "textMatKhau";
            this.textMatKhau.Location = new Point(205, 65);
            this.textMatKhau.Size = new Size(280, 25);
            this.textMatKhau.UseSystemPasswordChar = true;
            this.Controls.Add(this.textMatKhau);
            this.labelHoTen = new Label();
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Location = new Point(25, 105);
            this.labelHoTen.Size = new Size(180, 25);
            this.labelHoTen.Text = "Họ tên";
            this.Controls.Add(this.labelHoTen);
            this.textHoTen = new TextBox();
            this.textHoTen.Name = "textHoTen";
            this.textHoTen.Location = new Point(205, 105);
            this.textHoTen.Size = new Size(280, 25);
            this.textHoTen.MaxLength = 100;
            this.Controls.Add(this.textHoTen);
            this.buttonDangNhap = new Button();
            this.buttonDangNhap.Name = "buttonDangNhap";
            this.buttonDangNhap.Location = new Point(205, 150);
            this.buttonDangNhap.Size = new Size(130, 32);
            this.buttonDangNhap.Text = "Đăng nhập";
            this.buttonDangNhap.UseVisualStyleBackColor = true;
            this.buttonDangNhap.Click += new System.EventHandler(this.buttonDangNhap_Click);
            this.Controls.Add(this.buttonDangNhap);
            this.buttonKhoiTao = new Button();
            this.buttonKhoiTao.Name = "buttonKhoiTao";
            this.buttonKhoiTao.Location = new Point(25, 200);
            this.buttonKhoiTao.Size = new Size(210, 32);
            this.buttonKhoiTao.Text = "Tạo quản lý đầu tiên";
            this.buttonKhoiTao.UseVisualStyleBackColor = true;
            this.buttonKhoiTao.Click += new System.EventHandler(this.buttonKhoiTao_Click);
            this.Controls.Add(this.buttonKhoiTao);
            this.buttonQuenMatKhau = new Button();
            this.buttonQuenMatKhau.Name = "buttonQuenMatKhau";
            this.buttonQuenMatKhau.Location = new Point(250, 200);
            this.buttonQuenMatKhau.Size = new Size(230, 32);
            this.buttonQuenMatKhau.Text = "Quên mật khẩu";
            this.buttonQuenMatKhau.UseVisualStyleBackColor = true;
            this.buttonQuenMatKhau.Click += new System.EventHandler(this.buttonQuenMatKhau_Click);
            this.Controls.Add(this.buttonQuenMatKhau);
            this.labelHuongDan = new Label();
            this.labelHuongDan.Name = "labelHuongDan";
            this.labelHuongDan.Location = new Point(25, 250);
            this.labelHuongDan.Size = new Size(460, 80);
            this.labelHuongDan.Text = "Chạy script database trước khi sử dụng.\nChỉ tạo quản lý đầu tiên khi database chưa có tài khoản.\nMật khẩu từ 8 ký tự, tối đa 72 byte UTF-8.";
            this.Controls.Add(this.labelHuongDan);
            this.Size = new Size(530, 390);
            this.Name = "DangNhapForm";
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Đăng nhập nhà hàng";
            this.AcceptButton = this.buttonDangNhap;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
