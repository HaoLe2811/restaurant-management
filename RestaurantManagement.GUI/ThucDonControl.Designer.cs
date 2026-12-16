namespace RestaurantManagement.GUI
{
    partial class ThucDonControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupTimKiem;
        private System.Windows.Forms.Label labelTimMon;
        private System.Windows.Forms.TextBox textTimMon;
        private System.Windows.Forms.Label labelLocNhom;
        private System.Windows.Forms.ComboBox comboLocNhom;
        private System.Windows.Forms.Button buttonTimMon;

        private System.Windows.Forms.GroupBox groupNhomMon;
        private System.Windows.Forms.Label labelTenNhom;
        private System.Windows.Forms.TextBox textTenNhom;
        private System.Windows.Forms.Button buttonThemNhom;
        private System.Windows.Forms.Button buttonSuaNhom;
        private System.Windows.Forms.Button buttonXoaNhom;
        private System.Windows.Forms.DataGridView gridNhomMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNhomMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNhom;

        private System.Windows.Forms.GroupBox groupMonAn;
        private System.Windows.Forms.Label labelTenMon;
        private System.Windows.Forms.TextBox textTenMon;
        private System.Windows.Forms.Label labelNhomMon;
        private System.Windows.Forms.ComboBox comboNhomMon;
        private System.Windows.Forms.Label labelGiaBan;
        private System.Windows.Forms.NumericUpDown numericGiaBan;
        private System.Windows.Forms.Label labelTinhTrang;
        private System.Windows.Forms.ComboBox comboTinhTrang;
        private System.Windows.Forms.Button buttonThemMon;
        private System.Windows.Forms.Button buttonSuaMon;
        private System.Windows.Forms.Button buttonXoaMon;
        private System.Windows.Forms.Button buttonCapNhatTrangThai;
        private System.Windows.Forms.DataGridView gridMonAn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonNhom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupTimKiem = new System.Windows.Forms.GroupBox();
            this.labelTimMon = new System.Windows.Forms.Label();
            this.textTimMon = new System.Windows.Forms.TextBox();
            this.labelLocNhom = new System.Windows.Forms.Label();
            this.comboLocNhom = new System.Windows.Forms.ComboBox();
            this.buttonTimMon = new System.Windows.Forms.Button();

            this.groupNhomMon = new System.Windows.Forms.GroupBox();
            this.labelTenNhom = new System.Windows.Forms.Label();
            this.textTenNhom = new System.Windows.Forms.TextBox();
            this.buttonThemNhom = new System.Windows.Forms.Button();
            this.buttonSuaNhom = new System.Windows.Forms.Button();
            this.buttonXoaNhom = new System.Windows.Forms.Button();
            this.gridNhomMon = new System.Windows.Forms.DataGridView();
            this.colMaNhomMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNhom = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.groupMonAn = new System.Windows.Forms.GroupBox();
            this.labelTenMon = new System.Windows.Forms.Label();
            this.textTenMon = new System.Windows.Forms.TextBox();
            this.labelNhomMon = new System.Windows.Forms.Label();
            this.comboNhomMon = new System.Windows.Forms.ComboBox();
            this.labelGiaBan = new System.Windows.Forms.Label();
            this.numericGiaBan = new System.Windows.Forms.NumericUpDown();
            this.labelTinhTrang = new System.Windows.Forms.Label();
            this.comboTinhTrang = new System.Windows.Forms.ComboBox();
            this.buttonThemMon = new System.Windows.Forms.Button();
            this.buttonSuaMon = new System.Windows.Forms.Button();
            this.buttonXoaMon = new System.Windows.Forms.Button();
            this.buttonCapNhatTrangThai = new System.Windows.Forms.Button();
            this.gridMonAn = new System.Windows.Forms.DataGridView();
            this.colMonNhom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.groupTimKiem.SuspendLayout();
            this.groupNhomMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridNhomMon)).BeginInit();
            this.groupMonAn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericGiaBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonAn)).BeginInit();
            this.SuspendLayout();

            // groupTimKiem
            this.groupTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupTimKiem.Controls.Add(this.buttonTimMon);
            this.groupTimKiem.Controls.Add(this.comboLocNhom);
            this.groupTimKiem.Controls.Add(this.labelLocNhom);
            this.groupTimKiem.Controls.Add(this.textTimMon);
            this.groupTimKiem.Controls.Add(this.labelTimMon);
            this.groupTimKiem.Location = new System.Drawing.Point(12, 10);
            this.groupTimKiem.Name = "groupTimKiem";
            this.groupTimKiem.Size = new System.Drawing.Size(760, 58);
            this.groupTimKiem.TabIndex = 0;
            this.groupTimKiem.TabStop = false;
            this.groupTimKiem.Text = "Tìm kiếm thực đơn";

            this.labelTimMon.AutoSize = true;
            this.labelTimMon.Location = new System.Drawing.Point(14, 26);
            this.labelTimMon.Name = "labelTimMon";
            this.labelTimMon.Size = new System.Drawing.Size(55, 13);
            this.labelTimMon.TabIndex = 0;
            this.labelTimMon.Text = "Tên món:";

            this.textTimMon.Location = new System.Drawing.Point(75, 22);
            this.textTimMon.Name = "textTimMon";
            this.textTimMon.Size = new System.Drawing.Size(210, 20);
            this.textTimMon.TabIndex = 1;
            this.textTimMon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textTimMon_KeyDown);

            this.labelLocNhom.AutoSize = true;
            this.labelLocNhom.Location = new System.Drawing.Point(302, 26);
            this.labelLocNhom.Name = "labelLocNhom";
            this.labelLocNhom.Size = new System.Drawing.Size(64, 13);
            this.labelLocNhom.TabIndex = 2;
            this.labelLocNhom.Text = "Nhóm món:";

            this.comboLocNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLocNhom.FormattingEnabled = true;
            this.comboLocNhom.Location = new System.Drawing.Point(372, 22);
            this.comboLocNhom.Name = "comboLocNhom";
            this.comboLocNhom.Size = new System.Drawing.Size(180, 21);
            this.comboLocNhom.TabIndex = 3;
            this.comboLocNhom.SelectedIndexChanged += new System.EventHandler(this.comboLocNhom_SelectedIndexChanged);

            this.buttonTimMon.Location = new System.Drawing.Point(568, 20);
            this.buttonTimMon.Name = "buttonTimMon";
            this.buttonTimMon.Size = new System.Drawing.Size(85, 25);
            this.buttonTimMon.TabIndex = 4;
            this.buttonTimMon.Text = "Tìm";
            this.buttonTimMon.UseVisualStyleBackColor = true;
            this.buttonTimMon.Click += new System.EventHandler(this.buttonTimMon_Click);

            // groupNhomMon
            this.groupNhomMon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.groupNhomMon.Controls.Add(this.gridNhomMon);
            this.groupNhomMon.Controls.Add(this.buttonXoaNhom);
            this.groupNhomMon.Controls.Add(this.buttonSuaNhom);
            this.groupNhomMon.Controls.Add(this.buttonThemNhom);
            this.groupNhomMon.Controls.Add(this.textTenNhom);
            this.groupNhomMon.Controls.Add(this.labelTenNhom);
            this.groupNhomMon.Location = new System.Drawing.Point(12, 74);
            this.groupNhomMon.Name = "groupNhomMon";
            this.groupNhomMon.Size = new System.Drawing.Size(240, 414);
            this.groupNhomMon.TabIndex = 1;
            this.groupNhomMon.TabStop = false;
            this.groupNhomMon.Text = "Nhóm món";

            this.labelTenNhom.AutoSize = true;
            this.labelTenNhom.Location = new System.Drawing.Point(12, 24);
            this.labelTenNhom.Name = "labelTenNhom";
            this.labelTenNhom.Size = new System.Drawing.Size(58, 13);
            this.labelTenNhom.TabIndex = 0;
            this.labelTenNhom.Text = "Tên nhóm:";

            this.textTenNhom.Location = new System.Drawing.Point(12, 42);
            this.textTenNhom.Name = "textTenNhom";
            this.textTenNhom.Size = new System.Drawing.Size(214, 20);
            this.textTenNhom.TabIndex = 1;

            this.buttonThemNhom.Location = new System.Drawing.Point(12, 70);
            this.buttonThemNhom.Name = "buttonThemNhom";
            this.buttonThemNhom.Size = new System.Drawing.Size(66, 26);
            this.buttonThemNhom.TabIndex = 2;
            this.buttonThemNhom.Text = "Thêm";
            this.buttonThemNhom.UseVisualStyleBackColor = true;
            this.buttonThemNhom.Click += new System.EventHandler(this.buttonThemNhom_Click);

            this.buttonSuaNhom.Location = new System.Drawing.Point(86, 70);
            this.buttonSuaNhom.Name = "buttonSuaNhom";
            this.buttonSuaNhom.Size = new System.Drawing.Size(66, 26);
            this.buttonSuaNhom.TabIndex = 3;
            this.buttonSuaNhom.Text = "Sửa";
            this.buttonSuaNhom.UseVisualStyleBackColor = true;
            this.buttonSuaNhom.Click += new System.EventHandler(this.buttonSuaNhom_Click);

            this.buttonXoaNhom.Location = new System.Drawing.Point(160, 70);
            this.buttonXoaNhom.Name = "buttonXoaNhom";
            this.buttonXoaNhom.Size = new System.Drawing.Size(66, 26);
            this.buttonXoaNhom.TabIndex = 4;
            this.buttonXoaNhom.Text = "Xóa";
            this.buttonXoaNhom.UseVisualStyleBackColor = true;
            this.buttonXoaNhom.Click += new System.EventHandler(this.buttonXoaNhom_Click);

            this.gridNhomMon.AllowUserToAddRows = false;
            this.gridNhomMon.AllowUserToDeleteRows = false;
            this.gridNhomMon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.gridNhomMon.AutoGenerateColumns = false;
            this.gridNhomMon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridNhomMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridNhomMon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMaNhomMon, this.colTenNhom });
            this.gridNhomMon.Location = new System.Drawing.Point(12, 118);
            this.gridNhomMon.RowHeadersVisible = false;
            this.gridNhomMon.MultiSelect = false;
            this.gridNhomMon.Name = "gridNhomMon";
            this.gridNhomMon.ReadOnly = true;
            this.gridNhomMon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridNhomMon.Size = new System.Drawing.Size(214, 284);
            this.gridNhomMon.TabIndex = 5;
            this.gridNhomMon.SelectionChanged += new System.EventHandler(this.gridNhomMon_SelectionChanged);

            this.colMaNhomMon.DataPropertyName = "MaNhomMon";
            this.colMaNhomMon.HeaderText = "Mã nhóm";
            this.colMaNhomMon.Name = "colMaNhomMon";
            this.colMaNhomMon.ReadOnly = true;
            this.colMaNhomMon.DefaultCellStyle.Format = "'NM'000";
            this.colMaNhomMon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTenNhom.DataPropertyName = "TenNhom";
            this.colTenNhom.HeaderText = "Tên nhóm";
            this.colTenNhom.Name = "colTenNhom";
            this.colTenNhom.ReadOnly = true;

            // groupMonAn
            this.groupMonAn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupMonAn.Controls.Add(this.gridMonAn);
            this.groupMonAn.Controls.Add(this.buttonCapNhatTrangThai);
            this.groupMonAn.Controls.Add(this.buttonXoaMon);
            this.groupMonAn.Controls.Add(this.buttonSuaMon);
            this.groupMonAn.Controls.Add(this.buttonThemMon);
            this.groupMonAn.Controls.Add(this.comboTinhTrang);
            this.groupMonAn.Controls.Add(this.labelTinhTrang);
            this.groupMonAn.Controls.Add(this.numericGiaBan);
            this.groupMonAn.Controls.Add(this.labelGiaBan);
            this.groupMonAn.Controls.Add(this.comboNhomMon);
            this.groupMonAn.Controls.Add(this.labelNhomMon);
            this.groupMonAn.Controls.Add(this.textTenMon);
            this.groupMonAn.Controls.Add(this.labelTenMon);
            this.groupMonAn.Location = new System.Drawing.Point(260, 74);
            this.groupMonAn.Name = "groupMonAn";
            this.groupMonAn.Size = new System.Drawing.Size(512, 414);
            this.groupMonAn.TabIndex = 2;
            this.groupMonAn.TabStop = false;
            this.groupMonAn.Text = "Món ăn";

            this.labelTenMon.AutoSize = true;
            this.labelTenMon.Location = new System.Drawing.Point(14, 24);
            this.labelTenMon.Name = "labelTenMon";
            this.labelTenMon.Size = new System.Drawing.Size(55, 13);
            this.labelTenMon.TabIndex = 0;
            this.labelTenMon.Text = "Tên món:";

            this.textTenMon.Location = new System.Drawing.Point(84, 20);
            this.textTenMon.Name = "textTenMon";
            this.textTenMon.Size = new System.Drawing.Size(170, 20);
            this.textTenMon.TabIndex = 1;

            this.labelNhomMon.AutoSize = true;
            this.labelNhomMon.Location = new System.Drawing.Point(268, 24);
            this.labelNhomMon.Name = "labelNhomMon";
            this.labelNhomMon.Size = new System.Drawing.Size(64, 13);
            this.labelNhomMon.TabIndex = 2;
            this.labelNhomMon.Text = "Nhóm món:";

            this.comboNhomMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNhomMon.FormattingEnabled = true;
            this.comboNhomMon.Location = new System.Drawing.Point(338, 20);
            this.comboNhomMon.Name = "comboNhomMon";
            this.comboNhomMon.Size = new System.Drawing.Size(160, 21);
            this.comboNhomMon.TabIndex = 3;

            this.labelGiaBan.AutoSize = true;
            this.labelGiaBan.Location = new System.Drawing.Point(14, 54);
            this.labelGiaBan.Name = "labelGiaBan";
            this.labelGiaBan.Size = new System.Drawing.Size(48, 13);
            this.labelGiaBan.TabIndex = 4;
            this.labelGiaBan.Text = "Giá bán:";

            this.numericGiaBan.Location = new System.Drawing.Point(84, 50);
            this.numericGiaBan.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numericGiaBan.Name = "numericGiaBan";
            this.numericGiaBan.Size = new System.Drawing.Size(170, 20);
            this.numericGiaBan.TabIndex = 5;
            this.numericGiaBan.ThousandsSeparator = true;

            this.labelTinhTrang.AutoSize = true;
            this.labelTinhTrang.Location = new System.Drawing.Point(268, 54);
            this.labelTinhTrang.Name = "labelTinhTrang";
            this.labelTinhTrang.Size = new System.Drawing.Size(60, 13);
            this.labelTinhTrang.TabIndex = 6;
            this.labelTinhTrang.Text = "Tình trạng:";

            this.comboTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTinhTrang.FormattingEnabled = true;
            this.comboTinhTrang.Items.AddRange(new object[] { "Đang bán", "Tạm hết", "Ngừng bán" });
            this.comboTinhTrang.Location = new System.Drawing.Point(338, 50);
            this.comboTinhTrang.Name = "comboTinhTrang";
            this.comboTinhTrang.Size = new System.Drawing.Size(160, 21);
            this.comboTinhTrang.TabIndex = 7;

            this.buttonThemMon.Location = new System.Drawing.Point(14, 82);
            this.buttonThemMon.Name = "buttonThemMon";
            this.buttonThemMon.Size = new System.Drawing.Size(80, 26);
            this.buttonThemMon.TabIndex = 8;
            this.buttonThemMon.Text = "Thêm món";
            this.buttonThemMon.UseVisualStyleBackColor = true;
            this.buttonThemMon.Click += new System.EventHandler(this.buttonThemMon_Click);

            this.buttonSuaMon.Location = new System.Drawing.Point(102, 82);
            this.buttonSuaMon.Name = "buttonSuaMon";
            this.buttonSuaMon.Size = new System.Drawing.Size(80, 26);
            this.buttonSuaMon.TabIndex = 9;
            this.buttonSuaMon.Text = "Sửa món";
            this.buttonSuaMon.UseVisualStyleBackColor = true;
            this.buttonSuaMon.Click += new System.EventHandler(this.buttonSuaMon_Click);

            this.buttonXoaMon.Location = new System.Drawing.Point(190, 82);
            this.buttonXoaMon.Name = "buttonXoaMon";
            this.buttonXoaMon.Size = new System.Drawing.Size(80, 26);
            this.buttonXoaMon.TabIndex = 10;
            this.buttonXoaMon.Text = "Xóa món";
            this.buttonXoaMon.UseVisualStyleBackColor = true;
            this.buttonXoaMon.Click += new System.EventHandler(this.buttonXoaMon_Click);

            this.buttonCapNhatTrangThai.Location = new System.Drawing.Point(278, 82);
            this.buttonCapNhatTrangThai.Name = "buttonCapNhatTrangThai";
            this.buttonCapNhatTrangThai.Size = new System.Drawing.Size(130, 26);
            this.buttonCapNhatTrangThai.TabIndex = 11;
            this.buttonCapNhatTrangThai.Text = "Cập nhật tình trạng";
            this.buttonCapNhatTrangThai.UseVisualStyleBackColor = true;
            this.buttonCapNhatTrangThai.Click += new System.EventHandler(this.buttonCapNhatTrangThai_Click);

            this.gridMonAn.AllowUserToAddRows = false;
            this.gridMonAn.AllowUserToDeleteRows = false;
            this.gridMonAn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.gridMonAn.AutoGenerateColumns = false;
            this.gridMonAn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMonAn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMonAn.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaMon,
                this.colTenMon,
                this.colMonNhom,
                this.colGiaBan,
                this.colTinhTrang
            });
            this.gridMonAn.Location = new System.Drawing.Point(14, 118);
            this.gridMonAn.RowHeadersVisible = false;
            this.gridMonAn.MultiSelect = false;
            this.gridMonAn.Name = "gridMonAn";
            this.gridMonAn.ReadOnly = true;
            this.gridMonAn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMonAn.Size = new System.Drawing.Size(484, 284);
            this.gridMonAn.TabIndex = 12;
            this.gridMonAn.SelectionChanged += new System.EventHandler(this.gridMonAn_SelectionChanged);

            this.colMonNhom.DataPropertyName = "TenNhom";
            this.colMonNhom.HeaderText = "Nhóm món";
            this.colMonNhom.Name = "colMonNhom";
            this.colMonNhom.ReadOnly = true;

            this.colMaMon.DataPropertyName = "MaMon";
            this.colMaMon.HeaderText = "Mã món";
            this.colMaMon.Name = "colMaMon";
            this.colMaMon.ReadOnly = true;
            this.colMaMon.DefaultCellStyle.Format = "'M'000";
            this.colMaMon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTenMon.DataPropertyName = "TenMon";
            this.colTenMon.HeaderText = "Tên món";
            this.colTenMon.Name = "colTenMon";
            this.colTenMon.ReadOnly = true;

            this.colGiaBan.DataPropertyName = "GiaBan";
            this.colGiaBan.DefaultCellStyle.Format = "N0";
            this.colGiaBan.HeaderText = "Giá bán";
            this.colGiaBan.Name = "colGiaBan";
            this.colGiaBan.ReadOnly = true;

            this.colTinhTrang.DataPropertyName = "TinhTrangBan";
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;

            // ThucDonControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupMonAn);
            this.Controls.Add(this.groupNhomMon);
            this.Controls.Add(this.groupTimKiem);
            this.Name = "ThucDonControl";
            this.Size = new System.Drawing.Size(784, 500);

            this.groupTimKiem.ResumeLayout(false);
            this.groupTimKiem.PerformLayout();
            this.groupNhomMon.ResumeLayout(false);
            this.groupNhomMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridNhomMon)).EndInit();
            this.groupMonAn.ResumeLayout(false);
            this.groupMonAn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericGiaBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonAn)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
