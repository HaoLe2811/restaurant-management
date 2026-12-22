namespace RestaurantManagement.GUI
{
    partial class LuotPhucVuControl
    {
        private System.Windows.Forms.ComboBox comboKhuVuc;
        private System.Windows.Forms.DateTimePicker dateTuNgay;
        private System.Windows.Forms.DateTimePicker dateDenNgay;
        private System.Windows.Forms.Button buttonXemBaoCao;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Button buttonQuayLai;
        private System.Windows.Forms.Label labelTuNgay, labelDenNgay, labelKhuVuc;

        private void InitializeComponent()
        {
            this.comboKhuVuc = new System.Windows.Forms.ComboBox();
            this.dateTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dateDenNgay = new System.Windows.Forms.DateTimePicker();
            this.buttonXemBaoCao = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.labelKhuVuc = new System.Windows.Forms.Label();
            this.buttonQuayLai = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.labelTuNgay.Text = "Từ ngày";
            this.labelTuNgay.Name = "labelTuNgay";
            this.labelTuNgay.Location = new System.Drawing.Point(16, 20);
            this.labelTuNgay.AutoSize = true;
            this.dateTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dateTuNgay.Name = "dateTuNgay";
            this.dateTuNgay.Location = new System.Drawing.Point(100, 17);
            this.dateTuNgay.Size = new System.Drawing.Size(137, 26);
            this.labelDenNgay.Text = "Đến ngày";
            this.labelDenNgay.Name = "labelDenNgay";
            this.labelDenNgay.Location = new System.Drawing.Point(250, 20);
            this.labelDenNgay.AutoSize = true;
            this.dateDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dateDenNgay.Name = "dateDenNgay";
            this.dateDenNgay.Location = new System.Drawing.Point(334, 17);
            this.dateDenNgay.Size = new System.Drawing.Size(137, 26);
            this.labelKhuVuc.Text = "Khu vực";
            this.labelKhuVuc.Name = "labelKhuVuc";
            this.labelKhuVuc.Location = new System.Drawing.Point(288, 16);
            this.labelKhuVuc.AutoSize = true;
            this.comboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKhuVuc.Name = "comboKhuVuc";
            this.comboKhuVuc.Location = new System.Drawing.Point(288, 38);
            this.comboKhuVuc.Size = new System.Drawing.Size(166, 26);
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            this.buttonXemBaoCao.Name = "buttonXemBaoCao";
            this.buttonXemBaoCao.Location = new System.Drawing.Point(489, 15);
            this.buttonXemBaoCao.Size = new System.Drawing.Size(134, 32);
            this.buttonXemBaoCao.Click += this.buttonXemBaoCao_Click;
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Location = new System.Drawing.Point(16, 122);
            this.reportViewer1.Size = new System.Drawing.Size(818, 401);
            this.reportViewer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.buttonQuayLai.Text = "Danh sách báo cáo";
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Location = new System.Drawing.Point(641, 15);
            this.buttonQuayLai.Size = new System.Drawing.Size(188, 32);
            this.buttonQuayLai.Click += this.buttonQuayLai_Click;
            this.Controls.Add(this.labelTuNgay);
            this.Controls.Add(this.dateTuNgay);
            this.Controls.Add(this.labelDenNgay);
            this.Controls.Add(this.dateDenNgay);
            this.Controls.Add(this.labelKhuVuc);
            this.Controls.Add(this.comboKhuVuc);
            this.Controls.Add(this.buttonXemBaoCao);
            this.Controls.Add(this.buttonQuayLai);
            this.Controls.Add(this.reportViewer1);
            this.Name = "LuotPhucVuControl";
            this.Size = new System.Drawing.Size(850, 540);
            this.Load += this.LuotPhucVuControl_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
