using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class ThuTienTheoThuNganControl
    {
        private Label labelTuNgay;
        private DateTimePicker dateTuNgay;
        private Label labelDenNgay;
        private DateTimePicker dateDenNgay;
        private Label labelNhanVien;
        private ComboBox comboNhanVien;
        private Button buttonXemBaoCao;
        private Button buttonQuayLai;
        private Label labelKetQua;

        private void InitializeComponent()
        {
            this.labelTuNgay = new System.Windows.Forms.Label();
            this.dateTuNgay = new System.Windows.Forms.DateTimePicker();
            this.labelDenNgay = new System.Windows.Forms.Label();
            this.dateDenNgay = new System.Windows.Forms.DateTimePicker();
            this.labelNhanVien = new System.Windows.Forms.Label();
            this.comboNhanVien = new System.Windows.Forms.ComboBox();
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
            // labelNhanVien
            //
            this.labelNhanVien.Location = new System.Drawing.Point(16, 58);
            this.labelNhanVien.Name = "labelNhanVien";
            this.labelNhanVien.Size = new System.Drawing.Size(80, 24);
            this.labelNhanVien.Text = "Nhân viên";
            //
            // comboNhanVien
            //
            this.comboNhanVien.DisplayMember = "HoTen";
            this.comboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNhanVien.FormattingEnabled = true;
            this.comboNhanVien.Location = new System.Drawing.Point(100, 54);
            this.comboNhanVien.Name = "comboNhanVien";
            this.comboNhanVien.Size = new System.Drawing.Size(345, 28);
            this.comboNhanVien.TabIndex = 4;
            this.comboNhanVien.ValueMember = "MaTaiKhoan";
            //
            // buttonXemBaoCao
            //
            this.buttonXemBaoCao.Location = new System.Drawing.Point(489, 15);
            this.buttonXemBaoCao.Name = "buttonXemBaoCao";
            this.buttonXemBaoCao.Size = new System.Drawing.Size(134, 32);
            this.buttonXemBaoCao.TabIndex = 5;
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            this.buttonXemBaoCao.Click += new System.EventHandler(this.buttonXemBaoCao_Click);
            //
            // buttonQuayLai
            //
            this.buttonQuayLai.Location = new System.Drawing.Point(641, 15);
            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Size = new System.Drawing.Size(188, 32);
            this.buttonQuayLai.TabIndex = 6;
            this.buttonQuayLai.Text = "Danh sách báo cáo";
            this.buttonQuayLai.Click += new System.EventHandler(this.buttonQuayLai_Click);
            //
            // labelKetQua
            //
            this.labelKetQua.Location = new System.Drawing.Point(16, 94);
            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Size = new System.Drawing.Size(650, 24);
            this.labelKetQua.TabIndex = 7;
            //
            // reportViewer1
            //
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.Location = new System.Drawing.Point(16, 122);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(818, 401);
            this.reportViewer1.TabIndex = 8;
            this.reportViewer1.Visible = false;
            //
            // ThuTienTheoThuNganControl
            //
            this.Controls.Add(this.labelTuNgay);
            this.Controls.Add(this.dateTuNgay);
            this.Controls.Add(this.labelDenNgay);
            this.Controls.Add(this.dateDenNgay);
            this.Controls.Add(this.labelNhanVien);
            this.Controls.Add(this.comboNhanVien);
            this.Controls.Add(this.buttonXemBaoCao);
            this.Controls.Add(this.buttonQuayLai);
            this.Controls.Add(this.labelKetQua);
            this.Controls.Add(this.reportViewer1);
            this.Name = "ThuTienTheoThuNganControl";
            this.Size = new System.Drawing.Size(850, 540);
            this.ResumeLayout(false);

        }

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}
