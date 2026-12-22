using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class DanhSachBaoCaoControl
    {
        private GroupBox groupBanHang;
        private GroupBox groupBanAn;
        private Button buttonDoanhThu;
        private Button buttonThuNgan;
        private Button buttonMonBanChay;
        private Button buttonLuotPhucVu;
        private Button buttonDatBan;

        private void InitializeComponent()
        {
            this.groupBanHang = new GroupBox();
            this.groupBanAn = new GroupBox();
            this.buttonDoanhThu = new Button();
            this.buttonThuNgan = new Button();
            this.buttonMonBanChay = new Button();
            this.buttonLuotPhucVu = new Button();
            this.buttonDatBan = new Button();
            this.SuspendLayout();
            //
            // buttonDoanhThu
            //
            this.buttonDoanhThu.Location = new Point(24, 44);
            this.buttonDoanhThu.Name = "buttonDoanhThu";
            this.buttonDoanhThu.Size = new Size(352, 45);
            this.buttonDoanhThu.TabIndex = 0;
            this.buttonDoanhThu.Text = "Doanh thu theo ngày";
            this.buttonDoanhThu.UseVisualStyleBackColor = true;
            this.buttonDoanhThu.Click += this.buttonDoanhThu_Click;
            //
            // buttonThuNgan
            //
            this.buttonThuNgan.Location = new Point(24, 104);
            this.buttonThuNgan.Name = "buttonThuNgan";
            this.buttonThuNgan.Size = new Size(352, 45);
            this.buttonThuNgan.TabIndex = 1;
            this.buttonThuNgan.Text = "Doanh thu theo nhân viên";
            this.buttonThuNgan.UseVisualStyleBackColor = true;
            this.buttonThuNgan.Click += this.buttonThuNgan_Click;
            //
            // buttonMonBanChay
            //
            this.buttonMonBanChay.Location = new Point(24, 164);
            this.buttonMonBanChay.Name = "buttonMonBanChay";
            this.buttonMonBanChay.Size = new Size(352, 45);
            this.buttonMonBanChay.TabIndex = 2;
            this.buttonMonBanChay.Text = "Món ăn bán chạy";
            this.buttonMonBanChay.UseVisualStyleBackColor = true;
            this.buttonMonBanChay.Click += this.buttonMonBanChay_Click;
            //
            // buttonLuotPhucVu
            //
            this.buttonLuotPhucVu.Location = new Point(24, 44);
            this.buttonLuotPhucVu.Name = "buttonLuotPhucVu";
            this.buttonLuotPhucVu.Size = new Size(352, 45);
            this.buttonLuotPhucVu.TabIndex = 3;
            this.buttonLuotPhucVu.Text = "Tần suất sử dụng bàn";
            this.buttonLuotPhucVu.UseVisualStyleBackColor = true;
            this.buttonLuotPhucVu.Click += this.buttonLuotPhucVu_Click;
            //
            // buttonDatBan
            //
            this.buttonDatBan.Location = new Point(24, 104);
            this.buttonDatBan.Name = "buttonDatBan";
            this.buttonDatBan.Size = new Size(352, 45);
            this.buttonDatBan.TabIndex = 4;
            this.buttonDatBan.Text = "Danh sách đặt bàn";
            this.buttonDatBan.UseVisualStyleBackColor = true;
            this.buttonDatBan.Click += this.buttonDatBan_Click;
            //
            // groupBanHang
            //
            this.groupBanHang.Location = new Point(34, 24);
            this.groupBanHang.Name = "groupBanHang";
            this.groupBanHang.Size = new Size(400, 236);
            this.groupBanHang.TabStop = false;
            this.groupBanHang.Text = "Bán hàng";
            this.groupBanHang.Controls.Add(this.buttonDoanhThu);
            this.groupBanHang.Controls.Add(this.buttonThuNgan);
            this.groupBanHang.Controls.Add(this.buttonMonBanChay);
            //
            // groupBanAn
            //
            this.groupBanAn.Location = new Point(468, 24);
            this.groupBanAn.Name = "groupBanAn";
            this.groupBanAn.Size = new Size(400, 236);
            this.groupBanAn.TabStop = false;
            this.groupBanAn.Text = "Bàn ăn";
            this.groupBanAn.Controls.Add(this.buttonLuotPhucVu);
            this.groupBanAn.Controls.Add(this.buttonDatBan);
            //
            // DanhSachBaoCaoControl
            //
            this.Controls.Add(this.groupBanHang);
            this.Controls.Add(this.groupBanAn);
            this.Name = "DanhSachBaoCaoControl";
            this.Size = new Size(932, 742);
            this.ResumeLayout(false);
        }
    }
}
