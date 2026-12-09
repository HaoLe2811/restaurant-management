using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class MainForm
    {
        private Label textTieuDe;
        private Panel panelNoiDung;

        private System.ComponentModel.IContainer components;
        private ContextMenuStrip menuTaiKhoan;
        private ToolStripMenuItem menuQuanLyTaiKhoan;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem menuDangXuat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textTieuDe = new System.Windows.Forms.Label();
            this.panelNoiDung = new System.Windows.Forms.Panel();
            this.textTenUngDung = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.buttonTaiKhoan = new System.Windows.Forms.Button();
            this.components = new System.ComponentModel.Container();
            this.menuTaiKhoan = new ContextMenuStrip(this.components);
            this.menuQuanLyTaiKhoan = new ToolStripMenuItem();
            this.menuDoiMatKhau = new ToolStripMenuItem();
            this.menuDangXuat = new ToolStripMenuItem();
            this.buttonBaoCao = new System.Windows.Forms.Button();
            this.buttonThanhToan = new System.Windows.Forms.Button();
            this.buttonBep = new System.Windows.Forms.Button();
            this.buttonGoiMon = new System.Windows.Forms.Button();
            this.buttonThucDon = new System.Windows.Forms.Button();
            this.buttonDatBan = new System.Windows.Forms.Button();
            this.buttonBanAn = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // textTieuDe
            // 
            this.textTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textTieuDe.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.textTieuDe.Location = new System.Drawing.Point(244, 20);
            this.textTieuDe.Name = "textTieuDe";
            this.textTieuDe.Size = new System.Drawing.Size(732, 58);
            this.textTieuDe.TabIndex = 1;
            this.textTieuDe.Text = "Quản lý bàn";
            this.textTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.textTieuDe.Click += new System.EventHandler(this.tieuDe_Click);
            // 
            // panelNoiDung
            // 
            this.panelNoiDung.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelNoiDung.BackColor = System.Drawing.Color.White;
            this.panelNoiDung.Location = new System.Drawing.Point(244, 84);
            this.panelNoiDung.Name = "panelNoiDung";
            this.panelNoiDung.Size = new System.Drawing.Size(932, 742);
            this.panelNoiDung.TabIndex = 0;
            // 
            // textTenUngDung
            // 
            this.textTenUngDung.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.textTenUngDung.ForeColor = System.Drawing.Color.White;
            this.textTenUngDung.Location = new System.Drawing.Point(16, 15);
            this.textTenUngDung.Name = "textTenUngDung";
            this.textTenUngDung.Size = new System.Drawing.Size(190, 50);
            this.textTenUngDung.TabIndex = 0;
            this.textTenUngDung.Text = "Quản lý nhà hàng";
            // 
            // panelMenu
            // 
            this.panelMenu.AutoScroll = true;
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(44)))), ((int)(((byte)(49)))));
            this.panelMenu.Controls.Add(this.textTenUngDung);
            this.panelMenu.Controls.Add(this.buttonBanAn);
            this.panelMenu.Controls.Add(this.buttonDatBan);
            this.panelMenu.Controls.Add(this.buttonThucDon);
            this.panelMenu.Controls.Add(this.buttonGoiMon);
            this.panelMenu.Controls.Add(this.buttonBep);
            this.panelMenu.Controls.Add(this.buttonThanhToan);
            this.panelMenu.Controls.Add(this.buttonBaoCao);
            this.panelMenu.Controls.Add(this.buttonTaiKhoan);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(224, 850);
            this.panelMenu.TabIndex = 2;
            // 
            // buttonTaiKhoan
            // 
            this.buttonTaiKhoan.Location = new System.Drawing.Point(16, 366);
            this.buttonTaiKhoan.Name = "buttonTaiKhoan";
            this.buttonTaiKhoan.Size = new System.Drawing.Size(181, 39);
            this.buttonTaiKhoan.TabIndex = 7;
            this.buttonTaiKhoan.Text = "Tài khoản ▾";
            this.buttonTaiKhoan.UseVisualStyleBackColor = true;
            this.buttonTaiKhoan.Click += new System.EventHandler(this.buttonTaiKhoan_Click);
            this.menuTaiKhoan.Name = "menuTaiKhoan";
            this.menuQuanLyTaiKhoan.Name = "menuQuanLyTaiKhoan";
            this.menuQuanLyTaiKhoan.Text = "Quản lý tài khoản";
            this.menuQuanLyTaiKhoan.Click += this.menuQuanLyTaiKhoan_Click;
            this.menuDoiMatKhau.Name = "menuDoiMatKhau";
            this.menuDoiMatKhau.Text = "Đổi mật khẩu";
            this.menuDoiMatKhau.Click += this.menuDoiMatKhau_Click;
            this.menuDangXuat.Name = "menuDangXuat";
            this.menuDangXuat.Text = "Đăng xuất";
            this.menuDangXuat.Click += this.menuDangXuat_Click;
            this.menuTaiKhoan.Items.AddRange(new ToolStripItem[]
            {
                this.menuQuanLyTaiKhoan,
                this.menuDoiMatKhau,
                this.menuDangXuat
            });
            // 
            // buttonBaoCao
            // 
            this.buttonBaoCao.Location = new System.Drawing.Point(16, 323);
            this.buttonBaoCao.Name = "buttonBaoCao";
            this.buttonBaoCao.Size = new System.Drawing.Size(181, 39);
            this.buttonBaoCao.TabIndex = 6;
            this.buttonBaoCao.Text = "Báo cáo";
            this.buttonBaoCao.UseVisualStyleBackColor = true;
            this.buttonBaoCao.Click += new System.EventHandler(this.buttonBaoCao_Click);
            // 
            // buttonThanhToan
            // 
            this.buttonThanhToan.Location = new System.Drawing.Point(16, 280);
            this.buttonThanhToan.Name = "buttonThanhToan";
            this.buttonThanhToan.Size = new System.Drawing.Size(181, 39);
            this.buttonThanhToan.TabIndex = 5;
            this.buttonThanhToan.Text = "Thanh toán";
            this.buttonThanhToan.UseVisualStyleBackColor = true;
            this.buttonThanhToan.Click += new System.EventHandler(this.buttonThanhToan_Click);
            // 
            // buttonBep
            // 
            this.buttonBep.Location = new System.Drawing.Point(16, 237);
            this.buttonBep.Name = "buttonBep";
            this.buttonBep.Size = new System.Drawing.Size(181, 39);
            this.buttonBep.TabIndex = 4;
            this.buttonBep.Text = "Bếp";
            this.buttonBep.UseVisualStyleBackColor = true;
            this.buttonBep.Click += new System.EventHandler(this.buttonBep_Click);
            // 
            // buttonGoiMon
            // 
            this.buttonGoiMon.Location = new System.Drawing.Point(16, 194);
            this.buttonGoiMon.Name = "buttonGoiMon";
            this.buttonGoiMon.Size = new System.Drawing.Size(181, 39);
            this.buttonGoiMon.TabIndex = 3;
            this.buttonGoiMon.Text = "Gọi món";
            this.buttonGoiMon.UseVisualStyleBackColor = true;
            this.buttonGoiMon.Click += new System.EventHandler(this.buttonGoiMon_Click);
            // 
            // buttonThucDon
            // 
            this.buttonThucDon.Location = new System.Drawing.Point(16, 151);
            this.buttonThucDon.Name = "buttonThucDon";
            this.buttonThucDon.Size = new System.Drawing.Size(181, 39);
            this.buttonThucDon.TabIndex = 2;
            this.buttonThucDon.Text = "Thực đơn";
            this.buttonThucDon.UseVisualStyleBackColor = true;
            this.buttonThucDon.Click += new System.EventHandler(this.buttonThucDon_Click);
            // 
            // buttonDatBan
            // 
            this.buttonDatBan.Location = new System.Drawing.Point(16, 108);
            this.buttonDatBan.Name = "buttonDatBan";
            this.buttonDatBan.Size = new System.Drawing.Size(181, 39);
            this.buttonDatBan.TabIndex = 1;
            this.buttonDatBan.Text = "Đặt bàn";
            this.buttonDatBan.UseVisualStyleBackColor = true;
            this.buttonDatBan.Click += new System.EventHandler(this.buttonDatBan_Click);
            // 
            // buttonBanAn
            // 
            this.buttonBanAn.Location = new System.Drawing.Point(16, 65);
            this.buttonBanAn.Name = "buttonBanAn";
            this.buttonBanAn.Size = new System.Drawing.Size(181, 39);
            this.buttonBanAn.TabIndex = 0;
            this.buttonBanAn.Text = "Bàn";
            this.buttonBanAn.UseVisualStyleBackColor = true;
            this.buttonBanAn.Click += new System.EventHandler(this.buttonBanAn_Click);
            // 
            // 
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(247)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1200, 850);
            this.Controls.Add(this.panelNoiDung);
            this.Controls.Add(this.textTieuDe);
            this.Controls.Add(this.panelMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1200, 850);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý nhà hàng";
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label textTenUngDung;
        private Panel panelMenu;
        private Button buttonBanAn;
        private Button buttonDatBan;
        private Button buttonThucDon;
        private Button buttonGoiMon;
        private Button buttonBep;
        private Button buttonThanhToan;
        private Button buttonBaoCao;
        private Button buttonTaiKhoan;
    }
}
