using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class TaoTaiKhoanForm
    {
        private Label labelTen;
        private TextBox textTen;
        private Label labelHoTen;
        private TextBox textHoTen;
        private Label labelLienHe;
        private TextBox textLienHe;
        private Label labelVaiTro;
        private ComboBox comboVaiTro;
        private Label labelMatKhau;
        private TextBox textMatKhau;
        private Label labelXacNhan;
        private TextBox textXacNhan;
        private Button buttonTao;
        private Button buttonHuy;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.labelTen = new Label();
            this.labelTen.Name = "labelTen";
            this.labelTen.Location = new Point(18, 20);
            this.labelTen.Size = new Size(145, 24);
            this.labelTen.TabIndex = 0;
            this.labelTen.Text = "Tên đăng nhập";
            this.Controls.Add(this.labelTen);

            this.textTen = new TextBox();
            this.textTen.Name = "textTen";
            this.textTen.Location = new Point(165, 17);
            this.textTen.Size = new Size(295, 26);
            this.textTen.TabIndex = 1;
            this.Controls.Add(this.textTen);

            this.labelHoTen = new Label();
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Location = new Point(18, 58);
            this.labelHoTen.Size = new Size(145, 24);
            this.labelHoTen.TabIndex = 2;
            this.labelHoTen.Text = "Họ và tên";
            this.Controls.Add(this.labelHoTen);

            this.textHoTen = new TextBox();
            this.textHoTen.Name = "textHoTen";
            this.textHoTen.Location = new Point(165, 55);
            this.textHoTen.Size = new Size(295, 26);
            this.textHoTen.TabIndex = 3;
            this.Controls.Add(this.textHoTen);

            this.labelLienHe = new Label();
            this.labelLienHe.Name = "labelLienHe";
            this.labelLienHe.Location = new Point(18, 96);
            this.labelLienHe.Size = new Size(145, 24);
            this.labelLienHe.TabIndex = 4;
            this.labelLienHe.Text = "Liên hệ (tùy chọn)";
            this.Controls.Add(this.labelLienHe);

            this.textLienHe = new TextBox();
            this.textLienHe.Name = "textLienHe";
            this.textLienHe.Location = new Point(165, 93);
            this.textLienHe.Size = new Size(295, 26);
            this.textLienHe.TabIndex = 5;
            this.Controls.Add(this.textLienHe);

            this.labelVaiTro = new Label();
            this.labelVaiTro.Name = "labelVaiTro";
            this.labelVaiTro.Location = new Point(18, 134);
            this.labelVaiTro.Size = new Size(145, 24);
            this.labelVaiTro.TabIndex = 6;
            this.labelVaiTro.Text = "Vai trò";
            this.Controls.Add(this.labelVaiTro);

            this.comboVaiTro = new ComboBox();
            this.comboVaiTro.Name = "comboVaiTro";
            this.comboVaiTro.Location = new Point(165, 131);
            this.comboVaiTro.Size = new Size(295, 26);
            this.comboVaiTro.TabIndex = 7;
            this.Controls.Add(this.comboVaiTro);

            this.labelMatKhau = new Label();
            this.labelMatKhau.Name = "labelMatKhau";
            this.labelMatKhau.Location = new Point(18, 96);
            this.labelMatKhau.Size = new Size(145, 24);
            this.labelMatKhau.TabIndex = 8;
            this.labelMatKhau.Text = "Mật khẩu";
            this.Controls.Add(this.labelMatKhau);

            this.textMatKhau = new TextBox();
            this.textMatKhau.Name = "textMatKhau";
            this.textMatKhau.Location = new Point(165, 93);
            this.textMatKhau.Size = new Size(295, 26);
            this.textMatKhau.TabIndex = 9;
            this.Controls.Add(this.textMatKhau);

            this.labelXacNhan = new Label();
            this.labelXacNhan.Name = "labelXacNhan";
            this.labelXacNhan.Location = new Point(18, 134);
            this.labelXacNhan.Size = new Size(145, 24);
            this.labelXacNhan.TabIndex = 10;
            this.labelXacNhan.Text = "Nhập lại mật khẩu";
            this.Controls.Add(this.labelXacNhan);

            this.textXacNhan = new TextBox();
            this.textXacNhan.Name = "textXacNhan";
            this.textXacNhan.Location = new Point(165, 131);
            this.textXacNhan.Size = new Size(295, 26);
            this.textXacNhan.TabIndex = 11;
            this.Controls.Add(this.textXacNhan);

            this.buttonTao = new Button();
            this.buttonTao.Name = "buttonTao";
            this.buttonTao.Location = new Point(265, 178);
            this.buttonTao.Size = new Size(100, 32);
            this.buttonTao.TabIndex = 12;
            this.buttonTao.Text = "Tạo tài khoản";
            this.Controls.Add(this.buttonTao);

            this.buttonHuy = new Button();
            this.buttonHuy.Name = "buttonHuy";
            this.buttonHuy.Location = new Point(375, 178);
            this.buttonHuy.Size = new Size(85, 32);
            this.buttonHuy.TabIndex = 13;
            this.buttonHuy.Text = "Hủy";
            this.Controls.Add(this.buttonHuy);
            this.textTen.MaxLength = 50;
            this.textHoTen.MaxLength = 100;
            this.textLienHe.MaxLength = 100;
            this.comboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboVaiTro.Items.AddRange(new object[] { "Phục vụ", "Thu ngân", "Quản lý" });
            this.textMatKhau.UseSystemPasswordChar = true;
            this.textXacNhan.UseSystemPasswordChar = true;
            this.labelMatKhau.Visible = this.textMatKhau.Visible = false;
            this.labelXacNhan.Visible = this.textXacNhan.Visible = false;
            this.buttonTao.Click += this.buttonTao_Click;
            this.buttonHuy.DialogResult = DialogResult.Cancel;
            this.AcceptButton = this.buttonTao;
            this.CancelButton = this.buttonHuy;
            this.ClientSize = new Size(480, 228);
            this.Font = new Font("Segoe UI", 10F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.Text = "Thêm tài khoản";
            this.ResumeLayout(false);
        }
    }
}
