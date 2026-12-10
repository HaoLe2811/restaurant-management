using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class BaoCaoControl
    {
        private Label labelTuNgay;
        private DateTimePicker dateTuNgay;
        private Label labelDenNgay;
        private DateTimePicker dateDenNgay;
        private Button buttonXemBaoCao;
        private Button buttonQuayLai;
        private Label labelKetQua;

        private void InitializeComponent()
        {
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.dateTuNgay = new System.Windows.Forms.DateTimePicker();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.dateDenNgay = new System.Windows.Forms.DateTimePicker();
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
            this.labelTuNgay.Size = new System.Drawing.Size(62, 24);
            this.labelTuNgay.TabIndex = 0;
            this.labelTuNgay.Text = "Từ ngày";
            //
            // dateTuNgay
            //
            this.dateTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dateTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTuNgay.Location = new System.Drawing.Point(82, 17);
            this.dateTuNgay.Name = "dateTuNgay";
            this.dateTuNgay.Size = new System.Drawing.Size(137, 26);
            this.dateTuNgay.TabIndex = 1;
            //
            // labelDenNgay
            //
            this.labelDenNgay.Location = new System.Drawing.Point(237, 20);
            this.labelDenNgay.Name = "labelDenNgay";
            this.labelDenNgay.Size = new System.Drawing.Size(66, 24);
            this.labelDenNgay.TabIndex = 2;
            this.labelDenNgay.Text = "Đến ngày";
            //
            // dateDenNgay
            //
            this.dateDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dateDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDenNgay.Location = new System.Drawing.Point(308, 17);
            this.dateDenNgay.Name = "dateDenNgay";
            this.dateDenNgay.Size = new System.Drawing.Size(137, 26);
            this.dateDenNgay.TabIndex = 3;
            //
            // buttonXemBaoCao
            //
            this.buttonXemBaoCao.Location = new System.Drawing.Point(463, 15);
            this.buttonXemBaoCao.Name = "buttonXemBaoCao";
            this.buttonXemBaoCao.Size = new System.Drawing.Size(134, 32);
            this.buttonXemBaoCao.TabIndex = 4;
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            //
            // buttonQuayLai
            //
            this.buttonQuayLai.Location = new System.Drawing.Point(615, 15);
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Size = new System.Drawing.Size(188, 32);
            this.buttonQuayLai.TabIndex = 5;
            this.buttonQuayLai.Text = "Danh sách báo cáo";
            //
            // labelKetQua
            //
            this.labelKetQua.Location = new System.Drawing.Point(16, 56);
            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Size = new System.Drawing.Size(650, 24);
            this.labelKetQua.TabIndex = 6;
            //
            // reportViewer1
            //
            this.reportViewer1.Location = new System.Drawing.Point(16, 88);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.reportViewer1.Size = new System.Drawing.Size(818, 435);
            this.reportViewer1.TabIndex = 7;
            this.reportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.DoanhThuTheoNgay.rdlc";
            this.buttonXemBaoCao.Click += this.buttonXemBaoCao_Click;
            this.buttonQuayLai.Click += this.buttonQuayLai_Click;
            //
            // BaoCaoControl
            //
            this.Controls.Add(this.labelTuNgay);
            this.Controls.Add(this.dateTuNgay);
            this.Controls.Add(this.labelDenNgay);
            this.Controls.Add(this.dateDenNgay);
            this.Controls.Add(this.buttonXemBaoCao);
            this.Controls.Add(this.buttonQuayLai);
            this.Controls.Add(this.labelKetQua);
            this.Controls.Add(this.reportViewer1);
            this.Name = "BaoCaoControl";
            this.Size = new System.Drawing.Size(850, 540);
            this.ResumeLayout(false);

        }

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}
