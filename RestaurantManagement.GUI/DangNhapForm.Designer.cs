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
        private Button buttonDangNhap;
        private Button buttonKhoiTao;
        private Button buttonQuenMatKhau;
        private void InitializeComponent()
        {
            this.labelTen = new System.Windows.Forms.Label();
            this.textTen = new System.Windows.Forms.TextBox();
            this.labelMatKhau = new System.Windows.Forms.Label();
            this.textMatKhau = new System.Windows.Forms.TextBox();
            this.buttonDangNhap = new System.Windows.Forms.Button();
            this.buttonKhoiTao = new System.Windows.Forms.Button();
            this.buttonQuenMatKhau = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTen
            // 
            this.labelTen.Location = new System.Drawing.Point(25, 25);
            this.labelTen.Name = "labelTen";
            this.labelTen.Size = new System.Drawing.Size(180, 25);
            this.labelTen.TabIndex = 0;
            this.labelTen.Text = "Tên đăng nhập";
            // 
            // textTen
            // 
            this.textTen.Location = new System.Drawing.Point(205, 25);
            this.textTen.MaxLength = 100;
            this.textTen.Name = "textTen";
            this.textTen.Size = new System.Drawing.Size(280, 26);
            this.textTen.TabIndex = 1;
            // 
            // labelMatKhau
            // 
            this.labelMatKhau.Location = new System.Drawing.Point(25, 65);
            this.labelMatKhau.Name = "labelMatKhau";
            this.labelMatKhau.Size = new System.Drawing.Size(180, 25);
            this.labelMatKhau.TabIndex = 2;
            this.labelMatKhau.Text = "Mật khẩu";
            // 
            // textMatKhau
            // 
            this.textMatKhau.Location = new System.Drawing.Point(205, 65);
            this.textMatKhau.Name = "textMatKhau";
            this.textMatKhau.Size = new System.Drawing.Size(280, 26);
            this.textMatKhau.TabIndex = 3;
            this.textMatKhau.UseSystemPasswordChar = true;
            // 
            // 
            // 
            // buttonDangNhap
            // 
            this.buttonDangNhap.Location = new System.Drawing.Point(205, 111);
            this.buttonDangNhap.Name = "buttonDangNhap";
            this.buttonDangNhap.Size = new System.Drawing.Size(130, 32);
            this.buttonDangNhap.TabIndex = 6;
            this.buttonDangNhap.Text = "Đăng nhập";
            this.buttonDangNhap.UseVisualStyleBackColor = true;
            this.buttonDangNhap.Click += new System.EventHandler(this.buttonDangNhap_Click);
            // 
            // buttonKhoiTao
            // 
            this.buttonKhoiTao.Location = new System.Drawing.Point(25, 158);
            this.buttonKhoiTao.Name = "buttonKhoiTao";
            this.buttonKhoiTao.Size = new System.Drawing.Size(210, 32);
            this.buttonKhoiTao.TabIndex = 7;
            this.buttonKhoiTao.Visible = false;
            this.buttonKhoiTao.Text = "Tạo quản lý đầu tiên";
            this.buttonKhoiTao.UseVisualStyleBackColor = true;
            this.buttonKhoiTao.Click += new System.EventHandler(this.buttonKhoiTao_Click);
            // 
            // buttonQuenMatKhau
            // 
            this.buttonQuenMatKhau.Location = new System.Drawing.Point(345, 111);
            this.buttonQuenMatKhau.Name = "buttonQuenMatKhau";
            this.buttonQuenMatKhau.Size = new System.Drawing.Size(140, 32);
            this.buttonQuenMatKhau.TabIndex = 8;
            this.buttonQuenMatKhau.Text = "Quên mật khẩu";
            this.buttonQuenMatKhau.UseVisualStyleBackColor = true;
            this.buttonQuenMatKhau.Click += new System.EventHandler(this.buttonQuenMatKhau_Click);
            // 
            // 
            // DangNhapForm
            // 
            this.AcceptButton = this.buttonDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(508, 210);
            this.Controls.Add(this.labelTen);
            this.Controls.Add(this.textTen);
            this.Controls.Add(this.labelMatKhau);
            this.Controls.Add(this.textMatKhau);
            this.Controls.Add(this.buttonDangNhap);
            this.Controls.Add(this.buttonKhoiTao);
            this.Controls.Add(this.buttonQuenMatKhau);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DangNhapForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đăng nhập nhà hàng";
            this.Load += new System.EventHandler(this.DangNhapForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
