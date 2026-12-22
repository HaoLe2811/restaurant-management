using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class DanhSachBaoCaoControl
    {
        private Label labelHuongDan;
        private Button buttonDoanhThu;
        private Button buttonMonBanChay;
        private Button buttonLuotPhucVu;
        private Button buttonDatBan;
        private Button buttonThuNgan;

        private void InitializeComponent()
        {
            this.labelHuongDan = new Label();
            this.buttonDoanhThu = new Button();
            this.buttonMonBanChay = new Button();
            this.buttonLuotPhucVu = new Button();
            this.buttonDatBan = new Button();
            this.buttonThuNgan = new Button();
            this.SuspendLayout();
            //
            // labelHuongDan
            //
            this.labelHuongDan.ForeColor = Color.DimGray;
            this.labelHuongDan.Location = new Point(34, 24);
            this.labelHuongDan.Name = "labelHuongDan";
            this.labelHuongDan.Size = new Size(864, 28);
            this.labelHuongDan.Text = "Chọn báo cáo cần xem";
            //
            // buttonDoanhThu
            //
            this.buttonDoanhThu.BackColor = Color.FromArgb(225, 237, 253);
            this.buttonDoanhThu.FlatAppearance.BorderColor = Color.Silver;
            this.buttonDoanhThu.FlatStyle = FlatStyle.Flat;
            this.buttonDoanhThu.Font = new Font("Segoe UI", 12F);
            this.buttonDoanhThu.Location = new Point(34, 60);
            this.buttonDoanhThu.Name = "buttonDoanhThu";
            this.buttonDoanhThu.Padding = new Padding(16, 0, 0, 0);
            this.buttonDoanhThu.Size = new Size(420, 100);
            this.buttonDoanhThu.TabIndex = 0;
            this.buttonDoanhThu.Text = "Doanh thu theo ngày\r\nTiền thu được từng ngày";
            this.buttonDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
            this.buttonDoanhThu.UseVisualStyleBackColor = false;
            this.buttonDoanhThu.Click += this.buttonDoanhThu_Click;
            //
            // buttonMonBanChay
            //
            this.buttonMonBanChay.BackColor = Color.FromArgb(222, 242, 222);
            this.buttonMonBanChay.FlatAppearance.BorderColor = Color.Silver;
            this.buttonMonBanChay.FlatStyle = FlatStyle.Flat;
            this.buttonMonBanChay.Font = new Font("Segoe UI", 12F);
            this.buttonMonBanChay.Location = new Point(478, 60);
            this.buttonMonBanChay.Name = "buttonMonBanChay";
            this.buttonMonBanChay.Padding = new Padding(16, 0, 0, 0);
            this.buttonMonBanChay.Size = new Size(420, 100);
            this.buttonMonBanChay.TabIndex = 1;
            this.buttonMonBanChay.Text = "Món bán chạy\r\nMón được gọi nhiều nhất";
            this.buttonMonBanChay.TextAlign = ContentAlignment.MiddleLeft;
            this.buttonMonBanChay.UseVisualStyleBackColor = false;
            this.buttonMonBanChay.Click += this.buttonMonBanChay_Click;
            //
            // buttonLuotPhucVu
            //
            this.buttonLuotPhucVu.BackColor = Color.FromArgb(255, 244, 204);
            this.buttonLuotPhucVu.FlatAppearance.BorderColor = Color.Silver;
            this.buttonLuotPhucVu.FlatStyle = FlatStyle.Flat;
            this.buttonLuotPhucVu.Font = new Font("Segoe UI", 12F);
            this.buttonLuotPhucVu.Location = new Point(34, 180);
            this.buttonLuotPhucVu.Name = "buttonLuotPhucVu";
            this.buttonLuotPhucVu.Padding = new Padding(16, 0, 0, 0);
            this.buttonLuotPhucVu.Size = new Size(420, 100);
            this.buttonLuotPhucVu.TabIndex = 2;
            this.buttonLuotPhucVu.Text = "Lượt phục vụ theo bàn\r\nSố lượt khách của từng bàn";
            this.buttonLuotPhucVu.TextAlign = ContentAlignment.MiddleLeft;
            this.buttonLuotPhucVu.UseVisualStyleBackColor = false;
            this.buttonLuotPhucVu.Click += this.buttonLuotPhucVu_Click;
            //
            // buttonDatBan
            //
            this.buttonDatBan.BackColor = Color.FromArgb(252, 226, 226);
            this.buttonDatBan.FlatAppearance.BorderColor = Color.Silver;
            this.buttonDatBan.FlatStyle = FlatStyle.Flat;
            this.buttonDatBan.Font = new Font("Segoe UI", 12F);
            this.buttonDatBan.Location = new Point(478, 180);
            this.buttonDatBan.Name = "buttonDatBan";
            this.buttonDatBan.Padding = new Padding(16, 0, 0, 0);
            this.buttonDatBan.Size = new Size(420, 100);
            this.buttonDatBan.TabIndex = 3;
            this.buttonDatBan.Text = "Tình hình đặt bàn\r\nCác phiếu đặt bàn theo ngày hẹn";
            this.buttonDatBan.TextAlign = ContentAlignment.MiddleLeft;
            this.buttonDatBan.UseVisualStyleBackColor = false;
            this.buttonDatBan.Click += this.buttonDatBan_Click;
            //
            // buttonThuNgan
            //
            this.buttonThuNgan.BackColor = Color.FromArgb(236, 230, 250);
            this.buttonThuNgan.FlatAppearance.BorderColor = Color.Silver;
            this.buttonThuNgan.FlatStyle = FlatStyle.Flat;
            this.buttonThuNgan.Font = new Font("Segoe UI", 12F);
            this.buttonThuNgan.Location = new Point(34, 300);
            this.buttonThuNgan.Name = "buttonThuNgan";
            this.buttonThuNgan.Padding = new Padding(16, 0, 0, 0);
            this.buttonThuNgan.Size = new Size(420, 100);
            this.buttonThuNgan.TabIndex = 4;
            this.buttonThuNgan.Text = "Thu tiền theo thu ngân\r\nSố tiền mỗi thu ngân đã thu";
            this.buttonThuNgan.TextAlign = ContentAlignment.MiddleLeft;
            this.buttonThuNgan.UseVisualStyleBackColor = false;
            this.buttonThuNgan.Click += this.buttonThuNgan_Click;
            //
            // DanhSachBaoCaoControl
            //
            this.Controls.Add(this.labelHuongDan);
            this.Controls.Add(this.buttonDoanhThu);
            this.Controls.Add(this.buttonMonBanChay);
            this.Controls.Add(this.buttonLuotPhucVu);
            this.Controls.Add(this.buttonDatBan);
            this.Controls.Add(this.buttonThuNgan);
            this.Name = "DanhSachBaoCaoControl";
            this.Size = new Size(932, 742);
            this.ResumeLayout(false);
        }
    }
}
