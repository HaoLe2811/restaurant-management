using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class DanhSachBaoCaoControl
    {
        private Button buttonDoanhThu;
        private Button buttonMonBanChay;
        private Button buttonLuotPhucVu;
        private Button buttonDatBan;
        private Button buttonThuNgan;
        private Label labelTienDo;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.buttonDoanhThu = new Button();
            this.buttonDoanhThu.Name = "buttonDoanhThu";
            this.buttonDoanhThu.Location = new Point(16, 16);
            this.buttonDoanhThu.Size = new Size(245, 43);
            this.buttonDoanhThu.TabIndex = 0;
            this.buttonDoanhThu.Text = "Doanh thu theo ngày";
            this.buttonDoanhThu.UseVisualStyleBackColor = true;
            this.buttonDoanhThu.Click += this.buttonDoanhThu_Click;
            this.Controls.Add(this.buttonDoanhThu);

            this.buttonMonBanChay = new Button();
            this.buttonMonBanChay.Name = "buttonMonBanChay";
            this.buttonMonBanChay.Location = new Point(277, 16);
            this.buttonMonBanChay.Size = new Size(245, 43);
            this.buttonMonBanChay.TabIndex = 1;
            this.buttonMonBanChay.Text = "Món bán chạy";
            this.buttonMonBanChay.UseVisualStyleBackColor = true;
            this.buttonMonBanChay.Click += this.buttonMonBanChay_Click;
            this.Controls.Add(this.buttonMonBanChay);

            this.buttonLuotPhucVu = new Button();
            this.buttonLuotPhucVu.Name = "buttonLuotPhucVu";
            this.buttonLuotPhucVu.Location = new Point(16, 71);
            this.buttonLuotPhucVu.Size = new Size(245, 43);
            this.buttonLuotPhucVu.TabIndex = 2;
            this.buttonLuotPhucVu.Text = "Lượt phục vụ theo bàn";
            this.buttonLuotPhucVu.UseVisualStyleBackColor = true;
            this.buttonLuotPhucVu.Click += this.buttonLuotPhucVu_Click;
            this.Controls.Add(this.buttonLuotPhucVu);

            this.buttonDatBan = new Button();
            this.buttonDatBan.Name = "buttonDatBan";
            this.buttonDatBan.Location = new Point(277, 71);
            this.buttonDatBan.Size = new Size(245, 43);
            this.buttonDatBan.TabIndex = 3;
            this.buttonDatBan.Text = "Tình hình đặt bàn";
            this.buttonDatBan.UseVisualStyleBackColor = true;
            this.buttonDatBan.Enabled = true;
            this.buttonDatBan.Click += this.buttonDatBan_Click;
            this.Controls.Add(this.buttonDatBan);

            this.buttonThuNgan = new Button();
            this.buttonThuNgan.Name = "buttonThuNgan";
            this.buttonThuNgan.Location = new Point(16, 126);
            this.buttonThuNgan.Size = new Size(245, 43);
            this.buttonThuNgan.TabIndex = 4;
            this.buttonThuNgan.Text = "Thu tiền theo thu ngân";
            this.buttonThuNgan.UseVisualStyleBackColor = true;
            this.buttonThuNgan.Click += this.buttonThuNgan_Click;
            this.Controls.Add(this.buttonThuNgan);
            this.labelTienDo = new Label();
            this.labelTienDo.Location = new Point(16, 183);
            this.labelTienDo.AutoSize = true;
            this.labelTienDo.Text = "Các báo cáo đang làm sẽ được mở khi ghép vào chương trình.";
            this.Controls.Add(this.labelTienDo);
            this.Name = "DanhSachBaoCaoControl";
            this.Size = new Size(850, 540);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
