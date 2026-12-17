namespace RestaurantManagement.GUI
{
    partial class BanAnControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupTimKiem;
        private System.Windows.Forms.Label labelTimBan;
        private System.Windows.Forms.TextBox textTimBan;
        private System.Windows.Forms.Label labelLocKhuVuc;
        private System.Windows.Forms.ComboBox comboLocKhuVuc;
        private System.Windows.Forms.Button buttonTimBan;

        private System.Windows.Forms.GroupBox groupKhuVuc;
        private System.Windows.Forms.Label labelTenKhuVuc;
        private System.Windows.Forms.TextBox textTenKhuVuc;
        private System.Windows.Forms.Button buttonThemKhuVuc;
        private System.Windows.Forms.Button buttonSuaKhuVuc;
        private System.Windows.Forms.Button buttonXoaKhuVuc;
        private System.Windows.Forms.DataGridView gridKhuVuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKhuVuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenKhuVuc;

        private System.Windows.Forms.GroupBox groupBanAn;
        private System.Windows.Forms.Label labelTenBan;
        private System.Windows.Forms.TextBox textTenBan;
        private System.Windows.Forms.Label labelKhuVuc;
        private System.Windows.Forms.ComboBox comboKhuVuc;
        private System.Windows.Forms.Label labelSucChua;
        private System.Windows.Forms.NumericUpDown numericSucChua;
        private System.Windows.Forms.Button buttonThemBan;
        private System.Windows.Forms.Button buttonSuaBan;
        private System.Windows.Forms.Button buttonXoaBan;
        private System.Windows.Forms.Button buttonNhanKhach;
        private System.Windows.Forms.Label labelSoKhach;
        private System.Windows.Forms.NumericUpDown numericSoKhach;
        private System.Windows.Forms.DataGridView gridBanAn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhuVuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSucChua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;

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
            this.labelTimBan = new System.Windows.Forms.Label();
            this.textTimBan = new System.Windows.Forms.TextBox();
            this.labelLocKhuVuc = new System.Windows.Forms.Label();
            this.comboLocKhuVuc = new System.Windows.Forms.ComboBox();
            this.buttonTimBan = new System.Windows.Forms.Button();

            this.groupKhuVuc = new System.Windows.Forms.GroupBox();
            this.labelTenKhuVuc = new System.Windows.Forms.Label();
            this.textTenKhuVuc = new System.Windows.Forms.TextBox();
            this.buttonThemKhuVuc = new System.Windows.Forms.Button();
            this.buttonSuaKhuVuc = new System.Windows.Forms.Button();
            this.buttonXoaKhuVuc = new System.Windows.Forms.Button();
            this.gridKhuVuc = new System.Windows.Forms.DataGridView();
            this.colMaKhuVuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenKhuVuc = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.groupBanAn = new System.Windows.Forms.GroupBox();
            this.labelTenBan = new System.Windows.Forms.Label();
            this.textTenBan = new System.Windows.Forms.TextBox();
            this.labelKhuVuc = new System.Windows.Forms.Label();
            this.comboKhuVuc = new System.Windows.Forms.ComboBox();
            this.labelSucChua = new System.Windows.Forms.Label();
            this.numericSucChua = new System.Windows.Forms.NumericUpDown();
            this.buttonThemBan = new System.Windows.Forms.Button();
            this.buttonSuaBan = new System.Windows.Forms.Button();
            this.buttonXoaBan = new System.Windows.Forms.Button();
            this.buttonNhanKhach = new System.Windows.Forms.Button();
            this.labelSoKhach = new System.Windows.Forms.Label();
            this.numericSoKhach = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)this.numericSoKhach).BeginInit();
            this.gridBanAn = new System.Windows.Forms.DataGridView();
            this.colKhuVuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSucChua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.groupTimKiem.SuspendLayout();
            this.groupKhuVuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKhuVuc)).BeginInit();
            this.groupBanAn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericSucChua)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBanAn)).BeginInit();
            this.SuspendLayout();

            // groupTimKiem
            this.groupTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupTimKiem.Controls.Add(this.buttonTimBan);
            this.groupTimKiem.Controls.Add(this.comboLocKhuVuc);
            this.groupTimKiem.Controls.Add(this.labelLocKhuVuc);
            this.groupTimKiem.Controls.Add(this.textTimBan);
            this.groupTimKiem.Controls.Add(this.labelTimBan);
            this.groupTimKiem.Location = new System.Drawing.Point(12, 10);
            this.groupTimKiem.Name = "groupTimKiem";
            this.groupTimKiem.Size = new System.Drawing.Size(760, 58);
            this.groupTimKiem.TabIndex = 0;
            this.groupTimKiem.TabStop = false;
            this.groupTimKiem.Text = "Tìm kiếm bàn";

            this.labelTimBan.AutoSize = true;
            this.labelTimBan.Location = new System.Drawing.Point(14, 26);
            this.labelTimBan.Name = "labelTimBan";
            this.labelTimBan.Size = new System.Drawing.Size(55, 13);
            this.labelTimBan.TabIndex = 0;
            this.labelTimBan.Text = "Tên bàn:";

            this.textTimBan.Location = new System.Drawing.Point(75, 22);
            this.textTimBan.Name = "textTimBan";
            this.textTimBan.Size = new System.Drawing.Size(210, 20);
            this.textTimBan.TabIndex = 1;
            this.textTimBan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textTimBan_KeyDown);

            this.labelLocKhuVuc.AutoSize = true;
            this.labelLocKhuVuc.Location = new System.Drawing.Point(302, 26);
            this.labelLocKhuVuc.Name = "labelLocKhuVuc";
            this.labelLocKhuVuc.Size = new System.Drawing.Size(64, 13);
            this.labelLocKhuVuc.TabIndex = 2;
            this.labelLocKhuVuc.Text = "Khu vực:";

            this.comboLocKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLocKhuVuc.FormattingEnabled = true;
            this.comboLocKhuVuc.Location = new System.Drawing.Point(372, 22);
            this.comboLocKhuVuc.Name = "comboLocKhuVuc";
            this.comboLocKhuVuc.Size = new System.Drawing.Size(180, 21);
            this.comboLocKhuVuc.TabIndex = 3;
            this.comboLocKhuVuc.SelectedIndexChanged += new System.EventHandler(this.comboLocKhuVuc_SelectedIndexChanged);

            this.buttonTimBan.Location = new System.Drawing.Point(568, 20);
            this.buttonTimBan.Name = "buttonTimBan";
            this.buttonTimBan.Size = new System.Drawing.Size(85, 25);
            this.buttonTimBan.TabIndex = 4;
            this.buttonTimBan.Text = "Tìm";
            this.buttonTimBan.UseVisualStyleBackColor = true;
            this.buttonTimBan.Click += new System.EventHandler(this.buttonTimBan_Click);

            // groupKhuVuc
            this.groupKhuVuc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.groupKhuVuc.Controls.Add(this.gridKhuVuc);
            this.groupKhuVuc.Controls.Add(this.buttonXoaKhuVuc);
            this.groupKhuVuc.Controls.Add(this.buttonSuaKhuVuc);
            this.groupKhuVuc.Controls.Add(this.buttonThemKhuVuc);
            this.groupKhuVuc.Controls.Add(this.textTenKhuVuc);
            this.groupKhuVuc.Controls.Add(this.labelTenKhuVuc);
            this.groupKhuVuc.Location = new System.Drawing.Point(12, 74);
            this.groupKhuVuc.Name = "groupKhuVuc";
            this.groupKhuVuc.Size = new System.Drawing.Size(240, 414);
            this.groupKhuVuc.TabIndex = 1;
            this.groupKhuVuc.TabStop = false;
            this.groupKhuVuc.Text = "Khu vực";

            this.labelTenKhuVuc.AutoSize = true;
            this.labelTenKhuVuc.Location = new System.Drawing.Point(12, 24);
            this.labelTenKhuVuc.Name = "labelTenKhuVuc";
            this.labelTenKhuVuc.Size = new System.Drawing.Size(58, 13);
            this.labelTenKhuVuc.TabIndex = 0;
            this.labelTenKhuVuc.Text = "Tên khu vực:";

            this.textTenKhuVuc.Location = new System.Drawing.Point(12, 42);
            this.textTenKhuVuc.Name = "textTenKhuVuc";
            this.textTenKhuVuc.Size = new System.Drawing.Size(214, 20);
            this.textTenKhuVuc.MaxLength = 60;
            this.textTenKhuVuc.TabIndex = 1;

            this.buttonThemKhuVuc.Location = new System.Drawing.Point(12, 70);
            this.buttonThemKhuVuc.Name = "buttonThemKhuVuc";
            this.buttonThemKhuVuc.Size = new System.Drawing.Size(66, 26);
            this.buttonThemKhuVuc.TabIndex = 2;
            this.buttonThemKhuVuc.Text = "Thêm";
            this.buttonThemKhuVuc.UseVisualStyleBackColor = true;
            this.buttonThemKhuVuc.Click += new System.EventHandler(this.buttonThemKhuVuc_Click);

            this.buttonSuaKhuVuc.Location = new System.Drawing.Point(86, 70);
            this.buttonSuaKhuVuc.Name = "buttonSuaKhuVuc";
            this.buttonSuaKhuVuc.Size = new System.Drawing.Size(66, 26);
            this.buttonSuaKhuVuc.TabIndex = 3;
            this.buttonSuaKhuVuc.Text = "Sửa";
            this.buttonSuaKhuVuc.UseVisualStyleBackColor = true;
            this.buttonSuaKhuVuc.Click += new System.EventHandler(this.buttonSuaKhuVuc_Click);

            this.buttonXoaKhuVuc.Location = new System.Drawing.Point(160, 70);
            this.buttonXoaKhuVuc.Name = "buttonXoaKhuVuc";
            this.buttonXoaKhuVuc.Size = new System.Drawing.Size(66, 26);
            this.buttonXoaKhuVuc.TabIndex = 4;
            this.buttonXoaKhuVuc.Text = "Xóa";
            this.buttonXoaKhuVuc.UseVisualStyleBackColor = true;
            this.buttonXoaKhuVuc.Click += new System.EventHandler(this.buttonXoaKhuVuc_Click);

            this.gridKhuVuc.AllowUserToAddRows = false;
            this.gridKhuVuc.AllowUserToDeleteRows = false;
            this.gridKhuVuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.gridKhuVuc.AutoGenerateColumns = false;
            this.gridKhuVuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridKhuVuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridKhuVuc.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colMaKhuVuc, this.colTenKhuVuc });
            this.gridKhuVuc.Location = new System.Drawing.Point(12, 118);
            this.gridKhuVuc.RowHeadersVisible = false;
            this.gridKhuVuc.MultiSelect = false;
            this.gridKhuVuc.Name = "gridKhuVuc";
            this.gridKhuVuc.ReadOnly = true;
            this.gridKhuVuc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridKhuVuc.Size = new System.Drawing.Size(214, 284);
            this.gridKhuVuc.TabIndex = 5;
            this.gridKhuVuc.SelectionChanged += new System.EventHandler(this.gridKhuVuc_SelectionChanged);

            this.colMaKhuVuc.DataPropertyName = "Key";
            this.colMaKhuVuc.HeaderText = "Mã khu vực";
            this.colMaKhuVuc.Name = "colMaKhuVuc";
            this.colMaKhuVuc.ReadOnly = true;
            this.colMaKhuVuc.DefaultCellStyle.Format = "'KV'000";
            this.colMaKhuVuc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTenKhuVuc.DataPropertyName = "Value";
            this.colTenKhuVuc.HeaderText = "Tên khu vực";
            this.colTenKhuVuc.Name = "colTenKhuVuc";
            this.colTenKhuVuc.ReadOnly = true;

            // groupBanAn
            this.groupBanAn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBanAn.Controls.Add(this.gridBanAn);
            this.groupBanAn.Controls.Add(this.buttonXoaBan);
            this.groupBanAn.Controls.Add(this.buttonNhanKhach);
            this.groupBanAn.Controls.Add(this.labelSoKhach);
            this.groupBanAn.Controls.Add(this.numericSoKhach);
            this.groupBanAn.Controls.Add(this.buttonSuaBan);
            this.groupBanAn.Controls.Add(this.buttonThemBan);
            this.groupBanAn.Controls.Add(this.numericSucChua);
            this.groupBanAn.Controls.Add(this.labelSucChua);
            this.groupBanAn.Controls.Add(this.comboKhuVuc);
            this.groupBanAn.Controls.Add(this.labelKhuVuc);
            this.groupBanAn.Controls.Add(this.textTenBan);
            this.groupBanAn.Controls.Add(this.labelTenBan);
            this.groupBanAn.Location = new System.Drawing.Point(260, 74);
            this.groupBanAn.Name = "groupBanAn";
            this.groupBanAn.Size = new System.Drawing.Size(512, 414);
            this.groupBanAn.TabIndex = 2;
            this.groupBanAn.TabStop = false;
            this.groupBanAn.Text = "Bàn";

            this.labelTenBan.AutoSize = true;
            this.labelTenBan.Location = new System.Drawing.Point(14, 24);
            this.labelTenBan.Name = "labelTenBan";
            this.labelTenBan.Size = new System.Drawing.Size(55, 13);
            this.labelTenBan.TabIndex = 0;
            this.labelTenBan.Text = "Tên bàn:";

            this.textTenBan.Location = new System.Drawing.Point(84, 20);
            this.textTenBan.Name = "textTenBan";
            this.textTenBan.Size = new System.Drawing.Size(170, 20);
            this.textTenBan.MaxLength = 60;
            this.textTenBan.TabIndex = 1;

            this.labelKhuVuc.AutoSize = true;
            this.labelKhuVuc.Location = new System.Drawing.Point(268, 24);
            this.labelKhuVuc.Name = "labelKhuVuc";
            this.labelKhuVuc.Size = new System.Drawing.Size(64, 13);
            this.labelKhuVuc.TabIndex = 2;
            this.labelKhuVuc.Text = "Khu vực:";

            this.comboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKhuVuc.FormattingEnabled = true;
            this.comboKhuVuc.Location = new System.Drawing.Point(338, 20);
            this.comboKhuVuc.Name = "comboKhuVuc";
            this.comboKhuVuc.Size = new System.Drawing.Size(160, 21);
            this.comboKhuVuc.TabIndex = 3;

            this.labelSucChua.AutoSize = true;
            this.labelSucChua.Location = new System.Drawing.Point(14, 54);
            this.labelSucChua.Name = "labelSucChua";
            this.labelSucChua.Size = new System.Drawing.Size(48, 13);
            this.labelSucChua.TabIndex = 4;
            this.labelSucChua.Text = "Sức chứa:";

            this.numericSucChua.Location = new System.Drawing.Point(84, 50);
            this.numericSucChua.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numericSucChua.Name = "numericSucChua";
            this.numericSucChua.Size = new System.Drawing.Size(170, 20);
            this.numericSucChua.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericSucChua.TabIndex = 5;



            this.buttonThemBan.Location = new System.Drawing.Point(14, 82);
            this.buttonThemBan.Name = "buttonThemBan";
            this.buttonThemBan.Size = new System.Drawing.Size(80, 26);
            this.buttonThemBan.TabIndex = 8;
            this.buttonThemBan.Text = "Thêm bàn";
            this.buttonThemBan.UseVisualStyleBackColor = true;
            this.buttonThemBan.Click += new System.EventHandler(this.buttonThemBan_Click);

            this.buttonSuaBan.Location = new System.Drawing.Point(102, 82);
            this.buttonSuaBan.Name = "buttonSuaBan";
            this.buttonSuaBan.Size = new System.Drawing.Size(80, 26);
            this.buttonSuaBan.TabIndex = 9;
            this.buttonSuaBan.Text = "Sửa bàn";
            this.buttonSuaBan.UseVisualStyleBackColor = true;
            this.buttonSuaBan.Click += new System.EventHandler(this.buttonSuaBan_Click);

            this.buttonXoaBan.Location = new System.Drawing.Point(190, 82);
            this.buttonXoaBan.Name = "buttonXoaBan";
            this.buttonXoaBan.Size = new System.Drawing.Size(80, 26);
            this.buttonXoaBan.TabIndex = 10;
            this.buttonXoaBan.Text = "Xóa bàn";
            this.buttonXoaBan.UseVisualStyleBackColor = true;
            this.buttonXoaBan.Click += new System.EventHandler(this.buttonXoaBan_Click);
            this.labelSoKhach.Name = "labelSoKhach";
            this.labelSoKhach.Text = "Số khách";
            this.labelSoKhach.AutoSize = true;
            this.labelSoKhach.Location = new System.Drawing.Point(268, 54);
            this.numericSoKhach.Name = "numericSoKhach";
            this.numericSoKhach.Location = new System.Drawing.Point(338, 50);
            this.numericSoKhach.Size = new System.Drawing.Size(80, 20);
            this.numericSoKhach.Minimum = 1;
            this.numericSoKhach.Maximum = int.MaxValue;
            this.numericSoKhach.TabIndex = 6;
            this.buttonNhanKhach.Name = "buttonNhanKhach";
            this.buttonNhanKhach.Text = "Nhận khách vãng lai";
            this.buttonNhanKhach.Location = new System.Drawing.Point(278, 82);
            this.buttonNhanKhach.Size = new System.Drawing.Size(155, 26);
            this.buttonNhanKhach.TabIndex = 11;
            this.buttonNhanKhach.UseVisualStyleBackColor = true;
            this.buttonNhanKhach.Click += this.buttonNhanKhach_Click;
            ((System.ComponentModel.ISupportInitialize)this.numericSoKhach).EndInit();


            this.gridBanAn.AllowUserToAddRows = false;
            this.gridBanAn.AllowUserToDeleteRows = false;
            this.gridBanAn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.gridBanAn.AutoGenerateColumns = false;
            this.gridBanAn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBanAn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridBanAn.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaBan,
                this.colTenBan,
                this.colKhuVuc,
                this.colSucChua,
                this.colTrangThai
            });
            this.gridBanAn.Location = new System.Drawing.Point(14, 118);
            this.gridBanAn.RowHeadersVisible = false;
            this.gridBanAn.MultiSelect = false;
            this.gridBanAn.Name = "gridBanAn";
            this.gridBanAn.ReadOnly = true;
            this.gridBanAn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridBanAn.Size = new System.Drawing.Size(484, 284);
            this.gridBanAn.TabIndex = 12;
            this.gridBanAn.SelectionChanged += new System.EventHandler(this.gridBanAn_SelectionChanged);

            this.colKhuVuc.DataPropertyName = "TenKhuVuc";
            this.colKhuVuc.HeaderText = "Khu vực";
            this.colKhuVuc.Name = "colKhuVuc";
            this.colKhuVuc.ReadOnly = true;

            this.colMaBan.DataPropertyName = "MaHienThi";
            this.colMaBan.HeaderText = "Mã bàn";
            this.colMaBan.Name = "colMaBan";
            this.colMaBan.ReadOnly = true;
            this.colMaBan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTenBan.DataPropertyName = "TenBan";
            this.colTenBan.HeaderText = "Tên bàn";
            this.colTenBan.Name = "colTenBan";
            this.colTenBan.ReadOnly = true;

            this.colSucChua.DataPropertyName = "SucChua";
            this.colSucChua.HeaderText = "Sức chứa";
            this.colSucChua.Name = "colSucChua";
            this.colSucChua.ReadOnly = true;

            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;

            // BanAnControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBanAn);
            this.Controls.Add(this.groupKhuVuc);
            this.Controls.Add(this.groupTimKiem);
            this.Name = "BanAnControl";
            this.Size = new System.Drawing.Size(784, 500);

            this.groupTimKiem.ResumeLayout(false);
            this.groupTimKiem.PerformLayout();
            this.groupKhuVuc.ResumeLayout(false);
            this.groupKhuVuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKhuVuc)).EndInit();
            this.groupBanAn.ResumeLayout(false);
            this.groupBanAn.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericSucChua)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridBanAn)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
