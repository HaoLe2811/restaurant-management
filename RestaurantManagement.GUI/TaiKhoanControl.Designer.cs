using System.Drawing;
using System.Windows.Forms;
namespace RestaurantManagement.GUI
{
    partial class TaiKhoanControl
    {
        private Label labelTen;
        private TextBox textTen;
        private Label labelHoTen;
        private TextBox textHoTen;
        private Label labelLienHe;
        private TextBox textLienHe;
        private Label labelVaiTro;
        private ComboBox comboVaiTro;
        private Button buttonMoi;
        private Button buttonLuu;
        private Button buttonKhoa;
        private Button buttonDatLai;
        private DataGridView gridTaiKhoan;
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Timer timerCapNhat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timerCapNhat = new System.Windows.Forms.Timer(this.components);
            this.timerCapNhat.Interval = 5000;
            this.timerCapNhat.Tick += new System.EventHandler(this.timerCapNhat_Tick);
            this.SuspendLayout();
            this.labelTen = new Label();
            this.labelTen.Name = "labelTen";
            this.labelTen.Location = new Point(12, 12);
            this.labelTen.Size = new Size(180, 25);
            this.labelTen.Text = "Tên đăng nhập";
            this.Controls.Add(this.labelTen);
            this.textTen = new TextBox();
            this.textTen.Name = "textTen";
            this.textTen.Location = new Point(190, 12);
            this.textTen.Size = new Size(280, 25);
            this.textTen.ReadOnly = true;
            this.Controls.Add(this.textTen);
            this.labelHoTen = new Label();
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Location = new Point(12, 48);
            this.labelHoTen.Size = new Size(180, 25);
            this.labelHoTen.Text = "Họ tên";
            this.Controls.Add(this.labelHoTen);
            this.textHoTen = new TextBox();
            this.textHoTen.Name = "textHoTen";
            this.textHoTen.Location = new Point(190, 48);
            this.textHoTen.Size = new Size(280, 25);
            this.textHoTen.MaxLength = 100;
            this.Controls.Add(this.textHoTen);
            this.labelLienHe = new Label();
            this.labelLienHe.Name = "labelLienHe";
            this.labelLienHe.Location = new Point(12, 84);
            this.labelLienHe.Size = new Size(180, 25);
            this.labelLienHe.Text = "Liên hệ";
            this.Controls.Add(this.labelLienHe);
            this.textLienHe = new TextBox();
            this.textLienHe.Name = "textLienHe";
            this.textLienHe.Location = new Point(190, 84);
            this.textLienHe.Size = new Size(280, 25);
            this.textLienHe.MaxLength = 100;
            this.Controls.Add(this.textLienHe);
            this.labelVaiTro = new Label();
            this.labelVaiTro.Name = "labelVaiTro";
            this.labelVaiTro.Location = new Point(12, 120);
            this.labelVaiTro.Size = new Size(180, 25);
            this.labelVaiTro.Text = "Vai trò";
            this.Controls.Add(this.labelVaiTro);
            this.comboVaiTro = new ComboBox();
            this.comboVaiTro.Name = "comboVaiTro";
            this.comboVaiTro.Location = new Point(190, 120);
            this.comboVaiTro.Size = new Size(280, 28);
            this.comboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList; this.comboVaiTro.Items.AddRange(new object[] { "Quản lý", "Phục vụ", "Thu ngân", "Bếp" }); this.comboVaiTro.SelectedIndex = 1;
            this.Controls.Add(this.comboVaiTro);
            this.buttonMoi = new Button();
            this.buttonMoi.Name = "buttonMoi";
            this.buttonMoi.Location = new Point(490, 12);
            this.buttonMoi.Size = new Size(130, 32);
            this.buttonMoi.Text = "Thêm tài khoản";
            this.buttonMoi.UseVisualStyleBackColor = true;
            this.buttonMoi.Click += new System.EventHandler(this.buttonMoi_Click);
            this.Controls.Add(this.buttonMoi);
            this.buttonLuu = new Button();
            this.buttonLuu.Name = "buttonLuu";
            this.buttonLuu.Location = new Point(630, 12);
            this.buttonLuu.Size = new Size(130, 32);
            this.buttonLuu.Text = "Lưu chỉnh sửa";
            this.buttonLuu.UseVisualStyleBackColor = true;
            this.buttonLuu.Click += new System.EventHandler(this.buttonLuu_Click);
            this.Controls.Add(this.buttonLuu);
            this.buttonKhoa = new Button();
            this.buttonKhoa.Name = "buttonKhoa";
            this.buttonKhoa.Location = new Point(490, 52);
            this.buttonKhoa.Size = new Size(180, 32);
            this.buttonKhoa.Text = "Khóa / Mở khóa";
            this.buttonKhoa.UseVisualStyleBackColor = true;
            this.buttonKhoa.Click += new System.EventHandler(this.buttonKhoa_Click);
            this.Controls.Add(this.buttonKhoa);
            this.buttonDatLai = new Button();
            this.buttonDatLai.Name = "buttonDatLai";
            this.buttonDatLai.Location = new Point(490, 92);
            this.buttonDatLai.Size = new Size(180, 32);
            this.buttonDatLai.Text = "Đặt lại mật khẩu";
            this.buttonDatLai.UseVisualStyleBackColor = true;
            this.buttonDatLai.Click += new System.EventHandler(this.buttonDatLai_Click);
            this.Controls.Add(this.buttonDatLai);
            this.gridTaiKhoan = new DataGridView();
            this.gridTaiKhoan.Name = "gridTaiKhoan";
            this.gridTaiKhoan.Location = new Point(12, 170);
            this.gridTaiKhoan.Size = new Size(826, 358);
            this.gridTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; this.gridTaiKhoan.ReadOnly = true; this.gridTaiKhoan.AllowUserToAddRows = false; this.gridTaiKhoan.AllowUserToDeleteRows = false; this.gridTaiKhoan.AutoGenerateColumns = false; this.gridTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.gridTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect; this.gridTaiKhoan.MultiSelect = false; this.gridTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn { Name = "cotTenDangNhap", DataPropertyName = "TenDangNhap", HeaderText = "Tên đăng nhập" }); this.gridTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn { Name = "cotHoTen", DataPropertyName = "HoTen", HeaderText = "Họ tên" }); this.gridTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn { Name = "cotLienHe", DataPropertyName = "LienHe", HeaderText = "Liên hệ" }); this.gridTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn { Name = "cotTenVaiTro", DataPropertyName = "TenVaiTro", HeaderText = "Vai trò" }); this.gridTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn { Name = "cotDangHoatDong", DataPropertyName = "DangHoatDong", HeaderText = "Hoạt động" }); this.gridTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn { Name = "cotPhaiDoiMatKhau", DataPropertyName = "PhaiDoiMatKhau", HeaderText = "Cần đổi mật khẩu" });
            this.gridTaiKhoan.SelectionChanged += new System.EventHandler(this.gridTaiKhoan_SelectionChanged);
            this.Controls.Add(this.gridTaiKhoan);
            this.Size = new Size(850, 540);
            this.Name = "TaiKhoanControl";
            this.AutoScaleMode = AutoScaleMode.Font;

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
