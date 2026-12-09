namespace RestaurantManagement.GUI
{
    partial class BepForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gridMon = new System.Windows.Forms.DataGridView();
            this.labelTieuDe = new System.Windows.Forms.Label();
            this.buttonLamMoi = new System.Windows.Forms.Button();
            this.buttonBatDau = new System.Windows.Forms.Button();
            this.buttonHoanThanh = new System.Windows.Forms.Button();
            this.labelLyDo = new System.Windows.Forms.Label();
            this.textLyDo = new System.Windows.Forms.TextBox();
            this.buttonTuChoi = new System.Windows.Forms.Button();
            this.cotThoiDiemGuiBep = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTenBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTrangThaiMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridMon)).BeginInit();
            this.SuspendLayout();
            this.gridMon.Name = "gridMon";
            this.gridMon.Location = new System.Drawing.Point(18, 64);
            this.gridMon.Size = new System.Drawing.Size(942, 448);
            this.gridMon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.gridMon.ReadOnly = true;
            this.gridMon.AllowUserToAddRows = false;
            this.gridMon.AllowUserToDeleteRows = false;
            this.gridMon.RowHeadersVisible = false;
            this.gridMon.MultiSelect = false;
            this.gridMon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMon.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.gridMon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.cotThoiDiemGuiBep,
                this.cotTenBan,
                this.cotTenMon,
                this.cotSoLuong,
                this.cotGhiChu,
                this.cotTrangThaiMon });
            this.gridMon.SelectionChanged += new System.EventHandler(this.gridMon_SelectionChanged);
            this.cotThoiDiemGuiBep.Name = "cotThoiDiemGuiBep";
            this.cotThoiDiemGuiBep.DataPropertyName = "ThoiDiemGuiBep";
            this.cotThoiDiemGuiBep.HeaderText = "Giờ gửi";
            this.cotThoiDiemGuiBep.FillWeight = 135F;
            this.cotThoiDiemGuiBep.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cotTenBan.Name = "cotTenBan";
            this.cotTenBan.DataPropertyName = "TenBan";
            this.cotTenBan.HeaderText = "Bàn";
            this.cotTenBan.FillWeight = 80F;
            this.cotTenBan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cotTenMon.Name = "cotTenMon";
            this.cotTenMon.DataPropertyName = "TenMon";
            this.cotTenMon.HeaderText = "Món";
            this.cotTenMon.FillWeight = 190F;
            this.cotTenMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cotSoLuong.Name = "cotSoLuong";
            this.cotSoLuong.DataPropertyName = "SoLuong";
            this.cotSoLuong.HeaderText = "SL";
            this.cotSoLuong.FillWeight = 50F;
            this.cotSoLuong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cotGhiChu.Name = "cotGhiChu";
            this.cotGhiChu.DataPropertyName = "GhiChu";
            this.cotGhiChu.HeaderText = "Ghi chú";
            this.cotGhiChu.FillWeight = 210F;
            this.cotGhiChu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cotTrangThaiMon.Name = "cotTrangThaiMon";
            this.cotTrangThaiMon.DataPropertyName = "TrangThaiMon";
            this.cotTrangThaiMon.HeaderText = "Trạng thái";
            this.cotTrangThaiMon.FillWeight = 145F;
            this.cotTrangThaiMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cotThoiDiemGuiBep.DefaultCellStyle.Format = "dd/MM HH:mm:ss";
            this.cotGhiChu.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.cotTenMon.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.labelTieuDe.Name = "labelTieuDe";
            this.labelTieuDe.Text = "Bếp";
            this.labelTieuDe.Location = new System.Drawing.Point(18, 20);
            this.labelTieuDe.Size = new System.Drawing.Size(640, 38);
            this.buttonLamMoi.Name = "buttonLamMoi";
            this.buttonLamMoi.Text = "Làm mới";
            this.buttonLamMoi.Location = new System.Drawing.Point(820, 12);
            this.buttonLamMoi.Size = new System.Drawing.Size(140, 38);
            this.buttonLamMoi.Click += new System.EventHandler(this.buttonLamMoi_Click);
            this.buttonBatDau.Name = "buttonBatDau";
            this.buttonBatDau.Text = "Bắt đầu chế biến";
            this.buttonBatDau.Location = new System.Drawing.Point(18, 528);
            this.buttonBatDau.Size = new System.Drawing.Size(165, 38);
            this.buttonBatDau.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.buttonBatDau.Enabled = false;
            this.buttonBatDau.Click += new System.EventHandler(this.buttonBatDau_Click);
            this.buttonHoanThanh.Name = "buttonHoanThanh";
            this.buttonHoanThanh.Text = "Hoàn thành";
            this.buttonHoanThanh.Location = new System.Drawing.Point(193, 528);
            this.buttonHoanThanh.Size = new System.Drawing.Size(130, 38);
            this.buttonHoanThanh.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.buttonHoanThanh.Enabled = false;
            this.buttonHoanThanh.Click += new System.EventHandler(this.buttonHoanThanh_Click);
            this.labelLyDo.Name = "labelLyDo";
            this.labelLyDo.Text = "Lý do từ chối";
            this.labelLyDo.Location = new System.Drawing.Point(352, 535);
            this.labelLyDo.Size = new System.Drawing.Size(120, 38);
            this.labelLyDo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.textLyDo.Name = "textLyDo";
            this.textLyDo.Text = "";
            this.textLyDo.Location = new System.Drawing.Point(472, 532);
            this.textLyDo.Size = new System.Drawing.Size(350, 38);
            this.textLyDo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.textLyDo.Enabled = false;
            this.buttonTuChoi.Name = "buttonTuChoi";
            this.buttonTuChoi.Text = "Từ chối";
            this.buttonTuChoi.Location = new System.Drawing.Point(832, 528);
            this.buttonTuChoi.Size = new System.Drawing.Size(128, 38);
            this.buttonTuChoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.buttonTuChoi.Enabled = false;
            this.buttonTuChoi.Click += new System.EventHandler(this.buttonTuChoi_Click);
            this.textLyDo.MaxLength = 250;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(978, 584);
            this.MinimumSize = new System.Drawing.Size(996, 630);
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.Controls.Add(this.gridMon);
            this.Controls.Add(this.labelTieuDe);
            this.Controls.Add(this.buttonLamMoi);
            this.Controls.Add(this.buttonBatDau);
            this.Controls.Add(this.buttonHoanThanh);
            this.Controls.Add(this.labelLyDo);
            this.Controls.Add(this.textLyDo);
            this.Controls.Add(this.buttonTuChoi);
            this.Name = "BepForm";
            this.Text = "Bếp – Món cần chế biến";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Shown += new System.EventHandler(this.BepForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.gridMon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView gridMon;
        private System.Windows.Forms.Label labelTieuDe;
        private System.Windows.Forms.Button buttonLamMoi;
        private System.Windows.Forms.Button buttonBatDau;
        private System.Windows.Forms.Button buttonHoanThanh;
        private System.Windows.Forms.Label labelLyDo;
        private System.Windows.Forms.TextBox textLyDo;
        private System.Windows.Forms.Button buttonTuChoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotThoiDiemGuiBep;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTenBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotGhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTrangThaiMon;
    }
}
