using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class MainForm
    {
        private Label textTieuDe;
        private Panel panelNoiDung;

        private void InitializeComponent()
        {
            this.textTieuDe = new System.Windows.Forms.Label();
            this.panelNoiDung = new System.Windows.Forms.Panel();
            this.textTenUngDung = new System.Windows.Forms.Label();
            this.panelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonTaiKhoan = new System.Windows.Forms.Button();
            this.buttonBaoCao = new System.Windows.Forms.Button();
            this.buttonThanhToan = new System.Windows.Forms.Button();
            this.buttonBep = new System.Windows.Forms.Button();
            this.buttonGoiMon = new System.Windows.Forms.Button();
            this.buttonThucDon = new System.Windows.Forms.Button();
            this.buttonDatBan = new System.Windows.Forms.Button();
            this.buttonBanAn = new System.Windows.Forms.Button();
            this.buttonMonCho = new System.Windows.Forms.Button();
            this.timerMonCho = new System.Windows.Forms.Timer();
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
            this.textTenUngDung.Margin = Padding.Empty;
            this.textTenUngDung.Location = new System.Drawing.Point(16, 15);
            this.textTenUngDung.Name = "textTenUngDung";
            this.textTenUngDung.Size = new System.Drawing.Size(190, 50);
            this.textTenUngDung.TabIndex = 0;
            this.textTenUngDung.Text = "Quản lý nhà hàng";
            // 
            // panelMenu
            // 
            this.panelMenu.AutoScroll = true;
            this.panelMenu.FlowDirection = FlowDirection.TopDown;
            this.panelMenu.WrapContents = false;
            this.panelMenu.Padding = new Padding(16, 15, 0, 0);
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
            this.panelMenu.Controls.Add(this.buttonMonCho);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(224, 850);
            this.panelMenu.TabIndex = 2;
            // 
            // buttonTaiKhoan
            // 
            this.buttonTaiKhoan.Margin = new Padding(0, 0, 0, 4);
            this.buttonTaiKhoan.Location = new System.Drawing.Point(16, 366);
            this.buttonTaiKhoan.Name = "buttonTaiKhoan";
            this.buttonTaiKhoan.Size = new System.Drawing.Size(181, 39);
            this.buttonTaiKhoan.TabIndex = 7;
            this.buttonTaiKhoan.Text = "Tài khoản";
            this.buttonTaiKhoan.UseVisualStyleBackColor = true;
            this.buttonTaiKhoan.Click += new System.EventHandler(this.buttonTaiKhoan_Click);
            // 
            // buttonBaoCao
            // 
            this.buttonBaoCao.Margin = new Padding(0, 0, 0, 4);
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
            this.buttonThanhToan.Margin = new Padding(0, 0, 0, 4);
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
            this.buttonBep.Margin = new Padding(0, 0, 0, 4);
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
            this.buttonGoiMon.Margin = new Padding(0, 0, 0, 4);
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
            this.buttonThucDon.Margin = new Padding(0, 0, 0, 4);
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
            this.buttonDatBan.Margin = new Padding(0, 0, 0, 4);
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
            this.buttonBanAn.Margin = new Padding(0, 0, 0, 4);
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
            // buttonMonCho
            //
            this.buttonMonCho.AutoSize = true;
            this.buttonMonCho.BackColor = System.Drawing.Color.Gold;
            this.buttonMonCho.Margin = new Padding(0, 12, 0, 4);
            this.buttonMonCho.MaximumSize = new System.Drawing.Size(181, 0);
            this.buttonMonCho.MinimumSize = new System.Drawing.Size(181, 39);
            this.buttonMonCho.Name = "buttonMonCho";
            this.buttonMonCho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonMonCho.UseMnemonic = false;
            this.buttonMonCho.Visible = false;
            this.buttonMonCho.Click += new System.EventHandler(this.buttonMonCho_Click);
            //
            // timerMonCho
            //
            this.timerMonCho.Interval = 3000;
            this.timerMonCho.Tick += new System.EventHandler(this.timerMonCho_Tick);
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
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label textTenUngDung;
        private FlowLayoutPanel panelMenu;
        private Button buttonBanAn;
        private Button buttonDatBan;
        private Button buttonThucDon;
        private Button buttonGoiMon;
        private Button buttonBep;
        private Button buttonThanhToan;
        private Button buttonBaoCao;
        private Button buttonTaiKhoan;
        private Button buttonMonCho;
        private System.Windows.Forms.Timer timerMonCho;
    }
}
