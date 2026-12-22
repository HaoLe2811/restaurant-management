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
            this.labelTuNgay.Size = new System.Drawing.Size(76, 24);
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
            this.labelDenNgay.Size = new System.Drawing.Size(76, 24);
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
            // buttonXemBaoCao
            //
            this.buttonXemBaoCao.Location = new System.Drawing.Point(489, 15);
            this.buttonXemBaoCao.Name = "buttonXemBaoCao";
            this.buttonXemBaoCao.BackColor = System.Drawing.Color.FromArgb(188, 215, 250);
            this.buttonXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonXemBaoCao.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.buttonXemBaoCao.Size = new System.Drawing.Size(134, 32);
            this.buttonXemBaoCao.TabIndex = 4;
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            this.buttonXemBaoCao.Click += new System.EventHandler(this.buttonXemBaoCao_Click);
            //
            // buttonQuayLai
            //
            this.buttonQuayLai.Location = new System.Drawing.Point(641, 15);
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.BackColor = System.Drawing.Color.White;
            this.buttonQuayLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuayLai.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.buttonQuayLai.Size = new System.Drawing.Size(188, 32);
            this.buttonQuayLai.TabIndex = 5;
            this.buttonQuayLai.Text = "Danh sách báo cáo";
            this.buttonQuayLai.Click += new System.EventHandler(this.buttonQuayLai_Click);
            //
            // labelKetQua
            //
            this.labelKetQua.Location = new System.Drawing.Point(16, 56);
            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Size = new System.Drawing.Size(650, 24);
            this.labelKetQua.TabIndex = 6;
            this.labelKetQua.ForeColor = System.Drawing.Color.DimGray;
            this.labelKetQua.Text = "Chọn khoảng ngày rồi bấm Xem báo cáo.";
            //
            // reportViewer1
            //
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.Location = new System.Drawing.Point(16, 88);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(818, 436);
            this.reportViewer1.TabIndex = 7;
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
