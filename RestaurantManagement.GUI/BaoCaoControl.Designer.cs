namespace RestaurantManagement.GUI
{
    partial class BaoCaoControl
    {
        private System.Windows.Forms.ComboBox comboLoaiBaoCao;
        private System.Windows.Forms.ComboBox comboKhuVuc;
        private System.Windows.Forms.DateTimePicker dateTuNgay;
        private System.Windows.Forms.DateTimePicker dateDenNgay;
        private System.Windows.Forms.Button buttonXemBaoCao;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Label labelTuNgay, labelDenNgay, labelKhuVuc;

        private void InitializeComponent()
        {
            this.comboLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.comboKhuVuc = new System.Windows.Forms.ComboBox();
            this.dateTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dateDenNgay = new System.Windows.Forms.DateTimePicker();
            this.buttonXemBaoCao = new System.Windows.Forms.Button();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.labelKhuVuc = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.comboLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLoaiBaoCao.Items.AddRange(new object[] { "Lượt phục vụ theo bàn" });
            this.comboLoaiBaoCao.Location = new System.Drawing.Point(12, 12);
            this.comboLoaiBaoCao.Size = new System.Drawing.Size(230, 26);
            this.labelTuNgay.Text = "Từ ngày";
            this.labelTuNgay.Location = new System.Drawing.Point(12, 51);
            this.labelTuNgay.AutoSize = true;
            this.dateTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTuNgay.Location = new System.Drawing.Point(12, 73);
            this.dateTuNgay.Size = new System.Drawing.Size(125, 26);
            this.labelDenNgay.Text = "Đến ngày";
            this.labelDenNgay.Location = new System.Drawing.Point(150, 51);
            this.labelDenNgay.AutoSize = true;
            this.dateDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateDenNgay.Location = new System.Drawing.Point(150, 73);
            this.dateDenNgay.Size = new System.Drawing.Size(125, 26);
            this.labelKhuVuc.Text = "Khu vực";
            this.labelKhuVuc.Location = new System.Drawing.Point(288, 51);
            this.labelKhuVuc.AutoSize = true;
            this.comboKhuVuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboKhuVuc.Location = new System.Drawing.Point(288, 73);
            this.comboKhuVuc.Size = new System.Drawing.Size(166, 26);
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            this.buttonXemBaoCao.Location = new System.Drawing.Point(468, 71);
            this.buttonXemBaoCao.Size = new System.Drawing.Size(120, 30);
            this.buttonXemBaoCao.Click += this.buttonXemBaoCao_Click;
            this.reportViewer1.Location = new System.Drawing.Point(12, 112);
            this.reportViewer1.Size = new System.Drawing.Size(708, 388);
            this.reportViewer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.comboLoaiBaoCao, this.labelTuNgay, this.dateTuNgay, this.labelDenNgay, this.dateDenNgay, this.labelKhuVuc, this.comboKhuVuc, this.buttonXemBaoCao, this.reportViewer1 });
            this.Name = "BaoCaoControl";
            this.Size = new System.Drawing.Size(732, 512);
            this.Load += this.BaoCaoControl_Load;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
