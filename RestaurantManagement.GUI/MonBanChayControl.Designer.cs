namespace RestaurantManagement.GUI
{
    partial class MonBanChayControl
    {
        private System.Windows.Forms.Label labelTuNgay;
        private System.Windows.Forms.DateTimePicker dateTuNgay;
        private System.Windows.Forms.Label labelDenNgay;
        private System.Windows.Forms.DateTimePicker dateDenNgay;
        private System.Windows.Forms.Label labelNhomMon;
        private System.Windows.Forms.ComboBox comboNhomMon;
        private System.Windows.Forms.Button buttonXemBaoCao;
        private System.Windows.Forms.Button buttonQuayLai;
        private System.Windows.Forms.Label labelKetQua;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;

        private void InitializeComponent()
        {
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.dateTuNgay = new System.Windows.Forms.DateTimePicker();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.dateDenNgay = new System.Windows.Forms.DateTimePicker();
            this.labelNhomMon = new System.Windows.Forms.Label();
            this.comboNhomMon = new System.Windows.Forms.ComboBox();
            this.buttonXemBaoCao = new System.Windows.Forms.Button();
            this.buttonQuayLai = new System.Windows.Forms.Button();
            this.labelKetQua = new System.Windows.Forms.Label();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            //
            // labelTuNgay
            //
            this.labelTuNgay.Location = new System.Drawing.Point(16, 20);
            this.labelTuNgay.Name = "labelTuNgay";
            this.labelTuNgay.Size = new System.Drawing.Size(80, 24);
            this.labelTuNgay.TabIndex = 0;
            this.labelTuNgay.Text = "Từ ngày";
            //
            // dateTuNgay
            //
            this.dateTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dateTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTuNgay.Location = new System.Drawing.Point(100, 17);
            this.dateTuNgay.Name = "dateTuNgay";
            this.dateTuNgay.Size = new System.Drawing.Size(137, 26);
            this.dateTuNgay.TabIndex = 1;
            //
            // labelDenNgay
            //
            this.labelDenNgay.Location = new System.Drawing.Point(250, 20);
            this.labelDenNgay.Name = "labelDenNgay";
            this.labelDenNgay.Size = new System.Drawing.Size(80, 24);
            this.labelDenNgay.TabIndex = 2;
            this.labelDenNgay.Text = "Đến ngày";
            //
            // dateDenNgay
            //
            this.dateDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dateDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDenNgay.Location = new System.Drawing.Point(334, 17);
            this.dateDenNgay.Name = "dateDenNgay";
            this.dateDenNgay.Size = new System.Drawing.Size(137, 26);
            this.dateDenNgay.TabIndex = 3;
            //
            // labelNhomMon
            //
            this.labelNhomMon.Location = new System.Drawing.Point(16, 58);
            this.labelNhomMon.Name = "labelNhomMon";
            this.labelNhomMon.Size = new System.Drawing.Size(80, 24);
            this.labelNhomMon.TabIndex = 4;
            this.labelNhomMon.Text = "Nhóm món";
            //
            // comboNhomMon
            //
            this.comboNhomMon.DisplayMember = "TenNhom";
            this.comboNhomMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNhomMon.FormattingEnabled = true;
            this.comboNhomMon.Location = new System.Drawing.Point(100, 54);
            this.comboNhomMon.Name = "comboNhomMon";
            this.comboNhomMon.Size = new System.Drawing.Size(371, 28);
            this.comboNhomMon.TabIndex = 5;
            this.comboNhomMon.ValueMember = "MaNhomMon";
            //
            // buttonXemBaoCao
            //
            this.buttonXemBaoCao.Location = new System.Drawing.Point(489, 52);
            this.buttonXemBaoCao.Name = "buttonXemBaoCao";
            this.buttonXemBaoCao.Size = new System.Drawing.Size(134, 32);
            this.buttonXemBaoCao.TabIndex = 6;
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            this.buttonXemBaoCao.UseVisualStyleBackColor = true;
            this.buttonXemBaoCao.Click += new System.EventHandler(this.buttonXemBaoCao_Click);
            //
            // buttonQuayLai
            //
            this.buttonQuayLai.Location = new System.Drawing.Point(641, 52);
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Size = new System.Drawing.Size(188, 32);
            this.buttonQuayLai.TabIndex = 7;
            this.buttonQuayLai.Text = "Danh sách báo cáo";
            this.buttonQuayLai.UseVisualStyleBackColor = true;
            this.buttonQuayLai.Click += new System.EventHandler(this.buttonQuayLai_Click);
            //
            // labelKetQua
            //
            this.labelKetQua.Location = new System.Drawing.Point(16, 94);
            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Size = new System.Drawing.Size(650, 24);
            this.labelKetQua.TabIndex = 8;
            //
            // reportViewer1
            //
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.Location = new System.Drawing.Point(16, 122);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(818, 401);
            this.reportViewer1.TabIndex = 9;
            this.reportViewer1.Visible = false;
            //
            // MonBanChayControl
            //
            this.Controls.Add(this.labelTuNgay);
            this.Controls.Add(this.dateTuNgay);
            this.Controls.Add(this.labelDenNgay);
            this.Controls.Add(this.dateDenNgay);
            this.Controls.Add(this.labelNhomMon);
            this.Controls.Add(this.comboNhomMon);
            this.Controls.Add(this.buttonXemBaoCao);
            this.Controls.Add(this.buttonQuayLai);
            this.Controls.Add(this.labelKetQua);
            this.Controls.Add(this.reportViewer1);
            this.Name = "MonBanChayControl";
            this.Size = new System.Drawing.Size(850, 540);
            this.ResumeLayout(false);
        }
    }
}
