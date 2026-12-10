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
        private DataGridView gridBaoCao;
        private DataGridViewTextBoxColumn cotNgay;
        private DataGridViewTextBoxColumn cotSoHoaDon;
        private DataGridViewTextBoxColumn cotDoanhThu;

        private void InitializeComponent()
        {
            this.labelTuNgay = new Label();
            this.dateTuNgay = new DateTimePicker();
            this.labelDenNgay = new Label();
            this.dateDenNgay = new DateTimePicker();
            this.buttonXemBaoCao = new Button();
            this.buttonQuayLai = new Button();
            this.labelKetQua = new Label();
            this.gridBaoCao = new DataGridView();
            this.cotNgay = new DataGridViewTextBoxColumn();
            this.cotSoHoaDon = new DataGridViewTextBoxColumn();
            this.cotDoanhThu = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this.gridBaoCao).BeginInit();
            this.SuspendLayout();
            this.Size = new Size(850, 540);
            this.labelTuNgay.Name = "labelTuNgay";
            this.labelTuNgay.Location = new Point(16, 20);
            this.labelTuNgay.Size = new Size(62, 24);
            this.labelTuNgay.Text = "Từ ngày";
            this.Controls.Add(this.labelTuNgay);

            this.dateTuNgay.Name = "dateTuNgay";
            this.dateTuNgay.Location = new Point(82, 17);
            this.dateTuNgay.Size = new Size(137, 26);
            this.dateTuNgay.Format = DateTimePickerFormat.Custom;
            this.dateTuNgay.CustomFormat = "dd/MM/yyyy";
            this.Controls.Add(this.dateTuNgay);

            this.labelDenNgay.Name = "labelDenNgay";
            this.labelDenNgay.Location = new Point(237, 20);
            this.labelDenNgay.Size = new Size(66, 24);
            this.labelDenNgay.Text = "Đến ngày";
            this.Controls.Add(this.labelDenNgay);

            this.dateDenNgay.Name = "dateDenNgay";
            this.dateDenNgay.Location = new Point(308, 17);
            this.dateDenNgay.Size = new Size(137, 26);
            this.dateDenNgay.Format = DateTimePickerFormat.Custom;
            this.dateDenNgay.CustomFormat = "dd/MM/yyyy";
            this.Controls.Add(this.dateDenNgay);

            this.buttonXemBaoCao.Name = "buttonXemBaoCao";
            this.buttonXemBaoCao.Location = new Point(463, 15);
            this.buttonXemBaoCao.Size = new Size(134, 32);
            this.buttonXemBaoCao.Text = "Xem báo cáo";
            this.Controls.Add(this.buttonXemBaoCao);

            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Location = new Point(615, 15);
            this.buttonQuayLai.Size = new Size(188, 32);
            this.buttonQuayLai.Text = "Danh sách báo cáo";
            this.buttonQuayLai.Click += this.buttonQuayLai_Click;
            this.Controls.Add(this.buttonQuayLai);

            this.labelKetQua.Name = "labelKetQua";
            this.labelKetQua.Location = new Point(16, 56);
            this.labelKetQua.Size = new Size(650, 24);
            this.Controls.Add(this.labelKetQua);

            this.gridBaoCao.Name = "gridBaoCao";
            this.gridBaoCao.Location = new Point(16, 88);
            this.gridBaoCao.Size = new Size(818, 435);
            this.Controls.Add(this.gridBaoCao);
            this.buttonXemBaoCao.Click += this.buttonXemBaoCao_Click;
            this.gridBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.gridBaoCao.ReadOnly = true;
            this.gridBaoCao.RowHeadersVisible = false;
            this.gridBaoCao.AllowUserToAddRows = false;
            this.gridBaoCao.AutoGenerateColumns = false;
            this.gridBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.cotNgay.Name = "cotNgay";
            this.cotNgay.HeaderText = "Ngày";
            this.cotNgay.DataPropertyName = "Ngay";
            this.cotNgay.DefaultCellStyle.Format = "dd/MM/yyyy";
            this.cotNgay.FillWeight = 100;
            this.cotSoHoaDon.Name = "cotSoHoaDon";
            this.cotSoHoaDon.HeaderText = "Số hóa đơn";
            this.cotSoHoaDon.DataPropertyName = "SoHoaDon";
            this.cotSoHoaDon.DefaultCellStyle.Format = "N0";
            this.cotSoHoaDon.FillWeight = 85;
            this.cotDoanhThu.Name = "cotDoanhThu";
            this.cotDoanhThu.HeaderText = "Doanh thu (đ)";
            this.cotDoanhThu.DataPropertyName = "DoanhThu";
            this.cotDoanhThu.DefaultCellStyle.Format = "N0";
            this.cotDoanhThu.FillWeight = 120;
            this.cotDoanhThu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.gridBaoCao.Columns.AddRange(new DataGridViewColumn[] { this.cotNgay, this.cotSoHoaDon, this.cotDoanhThu });
            this.Name = "BaoCaoControl";
            ((System.ComponentModel.ISupportInitialize)this.gridBaoCao).EndInit();
            this.ResumeLayout(false);
        }
    }
}
