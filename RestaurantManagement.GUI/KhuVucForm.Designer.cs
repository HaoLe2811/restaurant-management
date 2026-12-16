using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class KhuVucForm
    {
        private ListBox listKhuVuc;
        private TextBox textTenKhuVuc;
        private Button buttonSua;
        private Button buttonXoa;

        private Label labelTen;
        private Button buttonThem;
        private Button buttonDong;
        private void InitializeComponent()
        {
            this.listKhuVuc = new ListBox();
            this.textTenKhuVuc = new TextBox();
            this.buttonSua = new Button();
            this.buttonXoa = new Button();
            this.labelTen = new Label();
            this.buttonThem = new Button();
            this.buttonDong = new Button();
            this.SuspendLayout();

            this.labelTen.Text = "Tên khu vực";
            this.labelTen.AutoSize = true;
            this.labelTen.Location = new Point(12, 14);
            this.textTenKhuVuc.Name = "textTenKhuVuc";
            this.textTenKhuVuc.Location = new Point(103, 12);
            this.textTenKhuVuc.Size = new Size(333, 24);
            this.textTenKhuVuc.MaxLength = 60;
            this.textTenKhuVuc.TabIndex = 0;

            this.buttonThem.Text = "Thêm";
            this.buttonThem.Location = new Point(12, 44);
            this.buttonThem.Size = new Size(85, 29);
            this.buttonThem.TabIndex = 1;
            this.buttonThem.Click += this.buttonThem_Click;
            this.buttonSua.Text = "Đổi tên";
            this.buttonSua.Location = new Point(103, 44);
            this.buttonSua.Size = new Size(85, 29);
            this.buttonSua.Enabled = false;
            this.buttonSua.TabIndex = 2;
            this.buttonSua.Click += this.buttonSua_Click;
            this.buttonXoa.Text = "Xóa";
            this.buttonXoa.Location = new Point(194, 44);
            this.buttonXoa.Size = new Size(85, 29);
            this.buttonXoa.Enabled = false;
            this.buttonXoa.TabIndex = 3;
            this.buttonXoa.Click += this.buttonXoa_Click;
            this.buttonDong.Text = "Đóng";
            this.buttonDong.Location = new Point(351, 44);
            this.buttonDong.Size = new Size(85, 29);
            this.buttonDong.TabIndex = 4;
            this.buttonDong.DialogResult = DialogResult.Cancel;

            this.listKhuVuc.Name = "listKhuVuc";
            this.listKhuVuc.Location = new Point(12, 82);
            this.listKhuVuc.Size = new Size(424, 202);
            this.listKhuVuc.DisplayMember = "Value";
            this.listKhuVuc.IntegralHeight = false;
            this.listKhuVuc.TabIndex = 5;
            this.listKhuVuc.SelectedIndexChanged += this.listKhuVuc_SelectedIndexChanged;

            this.Controls.Add(this.labelTen);
            this.Controls.Add(this.textTenKhuVuc);
            this.Controls.Add(this.buttonThem);
            this.Controls.Add(this.buttonSua);
            this.Controls.Add(this.buttonXoa);
            this.Controls.Add(this.buttonDong);
            this.Controls.Add(this.listKhuVuc);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = buttonDong;
            this.ClientSize = new Size(448, 296);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Quản lý khu vực";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
