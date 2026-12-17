using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class GoiMonControl
    {
        private Label labelBan;
        private ListBox listBan;
        private Label labelDon;
        private Button buttonMoDon;
        private Button buttonTaiLai;
        private DataGridView gridChiTiet;
        private Button buttonThem;
        private Button buttonSua;
        private Button buttonXoa;
        private Button buttonGui;
        private Button buttonPhucVu;
        private Label labelTong;
        private DataGridViewTextBoxColumn cotMon;
        private DataGridViewTextBoxColumn cotSL;
        private DataGridViewTextBoxColumn cotGia;
        private DataGridViewTextBoxColumn cotChu;
        private DataGridViewTextBoxColumn cotTrangThai;
        private DataGridViewTextBoxColumn cotTuChoi;

        private void InitializeComponent()
        {
            this.labelBan = new Label();
            this.listBan = new ListBox();
            this.labelDon = new Label();
            this.buttonMoDon = new Button();
            this.buttonTaiLai = new Button();
            this.gridChiTiet = new DataGridView();
            this.buttonThem = new Button();
            this.buttonSua = new Button();
            this.buttonXoa = new Button();
            this.buttonGui = new Button();
            this.buttonPhucVu = new Button();
            this.labelTong = new Label();
            this.cotMon = new DataGridViewTextBoxColumn();
            this.cotSL = new DataGridViewTextBoxColumn();
            this.cotGia = new DataGridViewTextBoxColumn();
            this.cotChu = new DataGridViewTextBoxColumn();
            this.cotTrangThai = new DataGridViewTextBoxColumn();
            this.cotTuChoi = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this.gridChiTiet).BeginInit();
            this.SuspendLayout();
            this.labelBan.Name = "labelBan";
            this.labelBan.Location = new Point(12, 14);
            this.labelBan.Size = new Size(155, 24);
            this.labelBan.Text = "Bàn đang phục vụ";

            this.listBan.Name = "listBan";
            this.listBan.Location = new Point(12, 44);
            this.listBan.Size = new Size(155, 424);
            this.listBan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            this.labelDon.Name = "labelDon";
            this.labelDon.Location = new Point(181, 14);
            this.labelDon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.labelDon.AutoEllipsis = true;
            this.labelDon.Size = new Size(460, 24);
            this.labelDon.Text = "Chọn bàn để xem đơn";

            this.buttonMoDon.Name = "buttonMoDon";
            this.buttonMoDon.Location = new Point(181, 44);
            this.buttonMoDon.Size = new Size(92, 30);
            this.buttonMoDon.Text = "Mở đơn";
            this.buttonMoDon.Click += this.buttonMoDon_Click;

            this.buttonTaiLai.Name = "buttonTaiLai";
            this.buttonTaiLai.Location = new Point(281, 44);
            this.buttonTaiLai.Size = new Size(105, 30);
            this.buttonTaiLai.Text = "Tải lại";
            this.buttonTaiLai.Click += this.buttonTaiLai_Click;

            this.gridChiTiet.Name = "gridChiTiet";
            this.gridChiTiet.Location = new Point(181, 84);
            this.gridChiTiet.Size = new Size(647, 350);
            this.gridChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            this.buttonThem.Name = "buttonThem";
            this.buttonThem.Location = new Point(181, 444);
            this.buttonThem.Size = new Size(92, 30);
            this.buttonThem.Text = "Thêm món";
            this.buttonThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonThem.Click += this.buttonThem_Click;

            this.buttonSua.Name = "buttonSua";
            this.buttonSua.Location = new Point(281, 444);
            this.buttonSua.Size = new Size(85, 30);
            this.buttonSua.Text = "Sửa món";
            this.buttonSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonSua.Click += this.buttonSua_Click;

            this.buttonXoa.Name = "buttonXoa";
            this.buttonXoa.Location = new Point(374, 444);
            this.buttonXoa.Size = new Size(85, 30);
            this.buttonXoa.Text = "Xóa món";
            this.buttonXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonXoa.Click += this.buttonXoa_Click;

            this.buttonGui.Name = "buttonGui";
            this.buttonGui.Location = new Point(467, 444);
            this.buttonGui.Size = new Size(96, 30);
            this.buttonGui.Text = "Gửi bếp";
            this.buttonGui.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonGui.Click += this.buttonGui_Click;

            this.buttonPhucVu.Name = "buttonPhucVu";
            this.buttonPhucVu.Location = new Point(571, 444);
            this.buttonPhucVu.Size = new Size(152, 30);
            this.buttonPhucVu.Text = "Đã mang món";
            this.buttonPhucVu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonPhucVu.Click += this.buttonPhucVu_Click;

            this.labelTong.Name = "labelTong";
            this.labelTong.Location = new Point(181, 484);
            this.labelTong.Size = new Size(320, 28);
            this.labelTong.Text = "Tạm tính: 0 đ";
            this.labelTong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.listBan.DisplayMember = "TenBan";
            this.listBan.IntegralHeight = false;
            this.listBan.HorizontalScrollbar = true;
            this.listBan.SelectedIndexChanged += this.listBan_SelectedIndexChanged;
            this.gridChiTiet.AutoGenerateColumns = false;
            this.gridChiTiet.AllowUserToAddRows = false;
            this.gridChiTiet.ReadOnly = true;
            this.gridChiTiet.MultiSelect = false;
            this.gridChiTiet.RowHeadersVisible = false;
            this.gridChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridChiTiet.SelectionChanged += this.gridChiTiet_SelectionChanged;
            this.cotMon.Name = "cotMon";
            this.cotMon.DataPropertyName = "TenMon";
            this.cotMon.HeaderText = "Món";
            this.cotMon.FillWeight = 110;
            this.cotSL.Name = "cotSL";
            this.cotSL.DataPropertyName = "SoLuong";
            this.cotSL.HeaderText = "SL";
            this.cotSL.FillWeight = 38;
            this.cotGia.Name = "cotGia";
            this.cotGia.DataPropertyName = "DonGiaLucGoi";
            this.cotGia.HeaderText = "Đơn giá";
            this.cotGia.FillWeight = 65;
            this.cotChu.Name = "cotChu";
            this.cotChu.DataPropertyName = "GhiChu";
            this.cotChu.HeaderText = "Ghi chú";
            this.cotChu.FillWeight = 76;
            this.cotTrangThai.Name = "cotTrangThai";
            this.cotTrangThai.DataPropertyName = "TrangThaiMon";
            this.cotTrangThai.HeaderText = "Trạng thái";
            this.cotTrangThai.FillWeight = 100;
            this.cotTuChoi.Name = "cotTuChoi";
            this.cotTuChoi.DataPropertyName = "LyDoTuChoi";
            this.cotTuChoi.HeaderText = "Lý do từ chối";
            this.cotTuChoi.FillWeight = 74;
            this.cotGia.DefaultCellStyle.Format = "N0";
            this.gridChiTiet.Columns.AddRange(new DataGridViewColumn[] { this.cotMon, this.cotSL, this.cotGia, this.cotChu, this.cotTrangThai, this.cotTuChoi });
            this.Size = new Size(840, 526);
            this.Controls.AddRange(new Control[] { this.labelBan, this.listBan, this.labelDon, this.buttonMoDon, this.buttonTaiLai, this.gridChiTiet, this.buttonThem, this.buttonSua, this.buttonXoa, this.buttonGui, this.buttonPhucVu, this.labelTong });
            ((System.ComponentModel.ISupportInitialize)this.gridChiTiet).EndInit();
            this.ResumeLayout(false);
        }
    }
}
