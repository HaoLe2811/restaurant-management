using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class GoiMonControl
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelChonBan;
        private FlowLayoutPanel flowKhu;
        private Panel panelGoiMon;
        private Button buttonQuayLai;
        private Label labelDon;
        private Label labelTimMon;
        private TextBox textTimMon;
        private FlowLayoutPanel flowMenu;
        private DataGridView gridChiTiet;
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
        private Timer timerCapNhat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelChonBan = new Panel();
            this.flowKhu = new FlowLayoutPanel();
            this.panelGoiMon = new Panel();
            this.buttonQuayLai = new Button();
            this.labelDon = new Label();
            this.labelTimMon = new Label();
            this.textTimMon = new TextBox();
            this.flowMenu = new FlowLayoutPanel();
            this.gridChiTiet = new DataGridView();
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
            this.timerCapNhat = new Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)this.gridChiTiet).BeginInit();
            this.panelChonBan.SuspendLayout();
            this.panelGoiMon.SuspendLayout();
            this.SuspendLayout();

            this.panelChonBan.Name = "panelChonBan";
            this.panelChonBan.Dock = DockStyle.Fill;
            this.panelChonBan.Controls.Add(this.flowKhu);

            this.flowKhu.Name = "flowKhu";
            this.flowKhu.Dock = DockStyle.Fill;
            this.flowKhu.AutoScroll = true;
            this.flowKhu.FlowDirection = FlowDirection.TopDown;
            this.flowKhu.WrapContents = false;

            this.panelGoiMon.Name = "panelGoiMon";
            this.panelGoiMon.Size = new Size(840, 526);
            this.panelGoiMon.Dock = DockStyle.Fill;
            this.panelGoiMon.Visible = false;

            this.buttonQuayLai.Name = "buttonQuayLai";
            this.buttonQuayLai.Location = new Point(8, 8);
            this.buttonQuayLai.Size = new Size(150, 32);
            this.buttonQuayLai.Text = "← Danh sách bàn";
            this.buttonQuayLai.Click += this.buttonQuayLai_Click;

            this.labelDon.Name = "labelDon";
            this.labelDon.Location = new Point(170, 13);
            this.labelDon.Size = new Size(660, 24);
            this.labelDon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.labelDon.AutoEllipsis = true;

            this.labelTimMon.Name = "labelTimMon";
            this.labelTimMon.Location = new Point(8, 51);
            this.labelTimMon.Size = new Size(76, 24);
            this.labelTimMon.Text = "Tìm món";

            this.textTimMon.Name = "textTimMon";
            this.textTimMon.Location = new Point(88, 48);
            this.textTimMon.Size = new Size(270, 26);
            this.textTimMon.TextChanged += this.textTimMon_TextChanged;

            this.flowMenu.Name = "flowMenu";
            this.flowMenu.Location = new Point(8, 82);
            this.flowMenu.Size = new Size(350, 436);
            this.flowMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.flowMenu.AutoScroll = true;
            this.flowMenu.FlowDirection = FlowDirection.TopDown;
            this.flowMenu.WrapContents = false;

            this.gridChiTiet.Name = "gridChiTiet";
            this.gridChiTiet.Location = new Point(366, 48);
            this.gridChiTiet.Size = new Size(466, 328);
            this.gridChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            this.cotMon.FillWeight = 120;
            this.cotSL.Name = "cotSL";
            this.cotSL.DataPropertyName = "SoLuong";
            this.cotSL.HeaderText = "SL";
            this.cotSL.FillWeight = 40;
            this.cotGia.Name = "cotGia";
            this.cotGia.DataPropertyName = "DonGiaLucGoi";
            this.cotGia.HeaderText = "Đơn giá";
            this.cotGia.FillWeight = 70;
            this.cotGia.DefaultCellStyle.Format = "N0";
            this.cotChu.Name = "cotChu";
            this.cotChu.DataPropertyName = "GhiChu";
            this.cotChu.HeaderText = "Ghi chú";
            this.cotChu.FillWeight = 70;
            this.cotTrangThai.Name = "cotTrangThai";
            this.cotTrangThai.DataPropertyName = "TrangThaiMon";
            this.cotTrangThai.HeaderText = "Trạng thái";
            this.cotTrangThai.FillWeight = 110;
            this.cotTuChoi.Name = "cotTuChoi";
            this.cotTuChoi.DataPropertyName = "LyDoTuChoi";
            this.cotTuChoi.HeaderText = "Lý do từ chối";
            this.cotTuChoi.FillWeight = 60;
            this.gridChiTiet.Columns.AddRange(new DataGridViewColumn[] { this.cotMon, this.cotSL, this.cotGia, this.cotChu, this.cotTrangThai, this.cotTuChoi });

            this.buttonSua.Name = "buttonSua";
            this.buttonSua.Location = new Point(366, 386);
            this.buttonSua.Size = new Size(100, 32);
            this.buttonSua.Text = "Sửa món";
            this.buttonSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonSua.Click += this.buttonSua_Click;

            this.buttonXoa.Name = "buttonXoa";
            this.buttonXoa.Location = new Point(474, 386);
            this.buttonXoa.Size = new Size(100, 32);
            this.buttonXoa.Text = "Xóa món";
            this.buttonXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonXoa.Click += this.buttonXoa_Click;

            this.buttonPhucVu.Name = "buttonPhucVu";
            this.buttonPhucVu.Location = new Point(582, 386);
            this.buttonPhucVu.Size = new Size(152, 32);
            this.buttonPhucVu.Text = "Đã mang món";
            this.buttonPhucVu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonPhucVu.Click += this.buttonPhucVu_Click;

            this.labelTong.Name = "labelTong";
            this.labelTong.Location = new Point(366, 428);
            this.labelTong.Size = new Size(320, 28);
            this.labelTong.Text = "Tạm tính: 0 đ";
            this.labelTong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.buttonGui.Name = "buttonGui";
            this.buttonGui.Location = new Point(366, 462);
            this.buttonGui.Size = new Size(466, 52);
            this.buttonGui.Text = "XÁC NHẬN GỬI BẾP";
            this.buttonGui.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.buttonGui.Click += this.buttonGui_Click;

            this.panelGoiMon.Controls.AddRange(new Control[] { this.buttonQuayLai, this.labelDon, this.labelTimMon, this.textTimMon, this.flowMenu, this.gridChiTiet, this.buttonSua, this.buttonXoa, this.buttonPhucVu, this.labelTong, this.buttonGui });

            this.timerCapNhat.Interval = 5000;
            this.timerCapNhat.Tick += this.timerCapNhat_Tick;

            this.Size = new Size(840, 526);
            this.Controls.AddRange(new Control[] { this.panelChonBan, this.panelGoiMon });
            ((System.ComponentModel.ISupportInitialize)this.gridChiTiet).EndInit();
            this.panelChonBan.ResumeLayout(false);
            this.panelGoiMon.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
