using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class MoDonForm
    {
        private RadioButton radioDangPhucVu;
        private RadioButton radioBanTrong;
        private Label labelSoKhach;
        private NumericUpDown numericSoKhach;
        private Label labelBan;
        private Label labelTenKhach;
        private TextBox textTenKhach;
        private ComboBox comboBan;
        private Button buttonXacNhan;
        private Button buttonHuy;

        private void InitializeComponent()
        {
            this.radioDangPhucVu = new RadioButton();
            this.radioBanTrong = new RadioButton();
            this.labelSoKhach = new Label();
            this.numericSoKhach = new NumericUpDown();
            this.labelBan = new Label();
            this.labelTenKhach = new Label();
            this.textTenKhach = new TextBox();
            this.comboBan = new ComboBox();
            this.buttonXacNhan = new Button();
            this.buttonHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)this.numericSoKhach).BeginInit();
            this.SuspendLayout();
            this.radioDangPhucVu.Name = "radioDangPhucVu";
            this.radioDangPhucVu.Text = "Bàn đang phục vụ";
            this.radioDangPhucVu.AutoSize = true;
            this.radioDangPhucVu.Location = new Point(16, 16);
            this.radioDangPhucVu.TabIndex = 0;
            this.radioDangPhucVu.CheckedChanged += this.CapNhatDanhSach;
            this.radioBanTrong.Name = "radioBanTrong";
            this.radioBanTrong.Text = "Lượt mới tại bàn trống";
            this.radioBanTrong.AutoSize = true;
            this.radioBanTrong.Location = new Point(16, 42);
            this.radioBanTrong.TabIndex = 1;
            this.radioBanTrong.CheckedChanged += this.CapNhatDanhSach;
            this.labelSoKhach.Text = "Số khách";
            this.labelSoKhach.AutoSize = true;
            this.labelSoKhach.Location = new Point(16, 76);
            this.numericSoKhach.Name = "numericSoKhach";
            this.numericSoKhach.Location = new Point(95, 72);
            this.numericSoKhach.Minimum = 1;
            this.numericSoKhach.Maximum = int.MaxValue;
            this.numericSoKhach.TabIndex = 2;
            this.numericSoKhach.ValueChanged += this.CapNhatDanhSach;
            this.labelBan.Text = "Bàn";
            this.labelBan.AutoSize = true;
            this.labelBan.Location = new Point(16, 110);
            this.comboBan.Name = "comboBan";
            this.comboBan.Location = new Point(95, 106);
            this.comboBan.Size = new Size(315, 25);
            this.comboBan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBan.FormattingEnabled = true;
            this.comboBan.TabIndex = 3;
            this.comboBan.Format += this.comboBan_Format;
            this.labelTenKhach.Text = "Tên khách";
            this.labelTenKhach.AutoSize = true;
            this.labelTenKhach.Location = new Point(16, 144);
            this.textTenKhach.Name = "textTenKhach";
            this.textTenKhach.Location = new Point(95, 140);
            this.textTenKhach.Size = new Size(315, 25);
            this.textTenKhach.MaxLength = 80;
            this.textTenKhach.TabIndex = 4;
            this.buttonXacNhan.Name = "buttonXacNhan";
            this.buttonXacNhan.Text = "Mở đơn";
            this.buttonXacNhan.Location = new Point(224, 182);
            this.buttonXacNhan.Size = new Size(90, 30);
            this.buttonXacNhan.TabIndex = 5;
            this.buttonXacNhan.Click += this.buttonXacNhan_Click;
            this.buttonHuy.Text = "Hủy";
            this.buttonHuy.Location = new Point(320, 182);
            this.buttonHuy.Size = new Size(90, 30);
            this.buttonHuy.TabIndex = 6;
            this.buttonHuy.DialogResult = DialogResult.Cancel;
            this.Controls.Add(this.radioDangPhucVu);
            this.Controls.Add(this.radioBanTrong);
            this.Controls.Add(this.labelSoKhach);
            this.Controls.Add(this.numericSoKhach);
            this.Controls.Add(this.labelBan);
            this.Controls.Add(this.comboBan);
            this.Controls.Add(this.labelTenKhach);
            this.Controls.Add(this.textTenKhach);
            this.Controls.Add(this.buttonXacNhan);
            this.Controls.Add(this.buttonHuy);
            this.AcceptButton = this.buttonXacNhan;
            this.CancelButton = this.buttonHuy;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(426, 228);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Mở đơn gọi món";
            ((System.ComponentModel.ISupportInitialize)this.numericSoKhach).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
