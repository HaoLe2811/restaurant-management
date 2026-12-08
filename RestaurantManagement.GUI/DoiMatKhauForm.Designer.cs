using System.Drawing;
using System.Windows.Forms;
namespace RestaurantManagement.GUI
{
    partial class DoiMatKhauForm
    {
        private Label labelCu;
        private TextBox textCu;
        private Label labelMoi;
        private TextBox textMoi;
        private Label labelXacNhan;
        private TextBox textXacNhan;
        private Button buttonLuu;
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.labelCu = new Label();
            this.labelCu.Name = "labelCu";
            this.labelCu.Location = new Point(25, 25);
            this.labelCu.Size = new Size(180, 25);
            this.labelCu.Text = "Mật khẩu hiện tại";
            this.Controls.Add(this.labelCu);
            this.textCu = new TextBox();
            this.textCu.Name = "textCu";
            this.textCu.Location = new Point(205, 25);
            this.textCu.Size = new Size(280, 25);
            this.textCu.UseSystemPasswordChar = true;
            this.Controls.Add(this.textCu);
            this.labelMoi = new Label();
            this.labelMoi.Name = "labelMoi";
            this.labelMoi.Location = new Point(25, 65);
            this.labelMoi.Size = new Size(180, 25);
            this.labelMoi.Text = "Mật khẩu mới";
            this.Controls.Add(this.labelMoi);
            this.textMoi = new TextBox();
            this.textMoi.Name = "textMoi";
            this.textMoi.Location = new Point(205, 65);
            this.textMoi.Size = new Size(280, 25);
            this.textMoi.UseSystemPasswordChar = true;
            this.Controls.Add(this.textMoi);
            this.labelXacNhan = new Label();
            this.labelXacNhan.Name = "labelXacNhan";
            this.labelXacNhan.Location = new Point(25, 105);
            this.labelXacNhan.Size = new Size(180, 25);
            this.labelXacNhan.Text = "Nhập lại mật khẩu mới";
            this.Controls.Add(this.labelXacNhan);
            this.textXacNhan = new TextBox();
            this.textXacNhan.Name = "textXacNhan";
            this.textXacNhan.Location = new Point(205, 105);
            this.textXacNhan.Size = new Size(280, 25);
            this.textXacNhan.UseSystemPasswordChar = true;
            this.Controls.Add(this.textXacNhan);
            this.buttonLuu = new Button();
            this.buttonLuu.Name = "buttonLuu";
            this.buttonLuu.Location = new Point(205, 150);
            this.buttonLuu.Size = new Size(180, 32);
            this.buttonLuu.Text = "Lưu";
            this.buttonLuu.UseVisualStyleBackColor = true;
            this.buttonLuu.Click += new System.EventHandler(this.buttonLuu_Click);
            this.Controls.Add(this.buttonLuu);
            this.Size = new Size(530, 255);
            this.Name = "DoiMatKhauForm";
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Đổi mật khẩu";
            this.AcceptButton = this.buttonLuu;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
