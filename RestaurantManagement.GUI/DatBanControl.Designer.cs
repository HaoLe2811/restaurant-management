using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class DatBanControl
    {
        private TextBox textTenKhach;
        private TextBox textSoDienThoai;
        private DateTimePicker dateGioHen;
        private NumericUpDown numericSoKhach;
        private ComboBox comboBan;
        private Button buttonLuu;
        private Button buttonNhanBan;
        private Button buttonXacNhanPhieu;
        private Button buttonHuyPhieu;
        private Button buttonKhongDen;
        private DataGridView gridPhieu;
        private Label nhan0;
        private Label nhan1;
        private Label nhan2;
        private Label nhan3;
        private Label nhan4;
        private Label nhan5;
        private TextBox textGhiChu;
        private Label labelTim;
        private TextBox textTim;
        private System.Windows.Forms.ComboBox comboLoc;

        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Timer timerCapNhat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timerCapNhat = new System.Windows.Forms.Timer(this.components);
            this.timerCapNhat.Interval = 5000;
            this.timerCapNhat.Tick += new System.EventHandler(this.timerCapNhat_Tick);
            this.textTenKhach = new System.Windows.Forms.TextBox();
            this.textSoDienThoai = new System.Windows.Forms.TextBox();
            this.dateGioHen = new System.Windows.Forms.DateTimePicker();
            this.numericSoKhach = new System.Windows.Forms.NumericUpDown();
            this.comboBan = new System.Windows.Forms.ComboBox();
            this.buttonLuu = new System.Windows.Forms.Button();
            this.buttonNhanBan = new Button();
            this.buttonXacNhanPhieu = new Button();
            this.buttonHuyPhieu = new Button();
            this.buttonKhongDen = new Button();
            this.gridPhieu = new System.Windows.Forms.DataGridView();
            this.nhan0 = new System.Windows.Forms.Label();
            this.nhan1 = new System.Windows.Forms.Label();
            this.nhan2 = new System.Windows.Forms.Label();
            this.nhan3 = new System.Windows.Forms.Label();
            this.nhan4 = new System.Windows.Forms.Label();
            this.nhan5 = new System.Windows.Forms.Label();
            this.textGhiChu = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericSoKhach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPhieu)).BeginInit();
            this.labelTim = new Label();
            this.textTim = new TextBox();
            this.comboLoc = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            this.labelTim.Name = "labelTim";
            this.labelTim.Location = new System.Drawing.Point(16, 242);
            this.labelTim.Size = new System.Drawing.Size(132, 24);
            this.labelTim.Text = "Tìm tên / SĐT";
            this.textTim.Name = "textTim";
            this.textTim.Enter += new System.EventHandler(this.OSo_Enter);
            this.textTim.Location = new System.Drawing.Point(150, 239);
            this.textTim.Size = new System.Drawing.Size(220, 26);
            this.textTim.TabIndex = 7;
            this.textTim.TextChanged += this.textTim_TextChanged;
            // 
            // textTenKhach
            // 
            this.textTenKhach.Location = new System.Drawing.Point(150, 24);
            this.textTenKhach.MaxLength = 80;
            this.textTenKhach.Name = "textTenKhach";
            this.textTenKhach.Size = new System.Drawing.Size(220, 26);
            this.textTenKhach.TabIndex = 0;
            // 
            // textSoDienThoai
            // 
            this.textSoDienThoai.Location = new System.Drawing.Point(150, 59);
            this.textSoDienThoai.MaxLength = 25;
            this.textSoDienThoai.Name = "textSoDienThoai";
            this.textSoDienThoai.Enter += new System.EventHandler(this.OSo_Enter);
            this.textSoDienThoai.Size = new System.Drawing.Size(220, 26);
            this.textSoDienThoai.TabIndex = 1;
            // 
            // dateGioHen
            // 
            this.dateGioHen.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dateGioHen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateGioHen.Location = new System.Drawing.Point(150, 94);
            this.dateGioHen.Name = "dateGioHen";
            this.dateGioHen.Size = new System.Drawing.Size(220, 26);
            this.dateGioHen.TabIndex = 2;
            // 
            // numericSoKhach
            // 
            this.numericSoKhach.Location = new System.Drawing.Point(150, 129);
            this.numericSoKhach.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numericSoKhach.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericSoKhach.Name = "numericSoKhach";
            this.numericSoKhach.Enter += new System.EventHandler(this.OSo_Enter);
            this.numericSoKhach.Size = new System.Drawing.Size(220, 26);
            this.numericSoKhach.TabIndex = 3;
            this.numericSoKhach.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // comboBan
            // 
            this.comboBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBan.Location = new System.Drawing.Point(150, 164);
            this.comboBan.Name = "comboBan";
            this.comboBan.Size = new System.Drawing.Size(220, 28);
            this.comboBan.TabIndex = 4;
            // 
            // buttonLuu
            // 
            this.buttonLuu.Location = new System.Drawing.Point(150, 199);
            this.buttonLuu.Name = "buttonLuu";
            this.buttonLuu.Size = new System.Drawing.Size(120, 30);
            this.buttonLuu.TabIndex = 6;
            this.buttonLuu.Text = "Lưu đặt bàn";
            this.buttonLuu.UseVisualStyleBackColor = true;
            this.buttonLuu.Click += new System.EventHandler(this.ButtonLuu_Click);
            // 
            // gridPhieu
            // 
            this.gridPhieu.AllowUserToAddRows = false;
            this.gridPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPhieu.ColumnHeadersHeight = 34;
            this.gridPhieu.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "MaPhieu", HeaderText = "Mã phiếu", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, DefaultCellStyle = new DataGridViewCellStyle { Format = "'P'000" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenKhach", HeaderText = "Tên khách" },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoDienThoai", HeaderText = "Số điện thoại" },
                new DataGridViewTextBoxColumn { DataPropertyName = "GioHen", HeaderText = "Giờ hẹn", FillWeight = 125,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" } },
                new DataGridViewTextBoxColumn { DataPropertyName = "SoKhach", HeaderText = "Số khách", FillWeight = 65 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TenBan", HeaderText = "Bàn", FillWeight = 75 },
                new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái" },
                new DataGridViewTextBoxColumn { DataPropertyName = "GhiChu", HeaderText = "Ghi chú" }
            });
            this.gridPhieu.Location = new System.Drawing.Point(16, 275);
            this.gridPhieu.Name = "gridPhieu";
            this.gridPhieu.ReadOnly = true;
            this.gridPhieu.MultiSelect = false;
            this.gridPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridPhieu.RowHeadersVisible = false;
            this.gridPhieu.RowHeadersWidth = 62;
            this.gridPhieu.Size = new System.Drawing.Size(648, 169);
            this.gridPhieu.TabIndex = 8;
            this.gridPhieu.CurrentCellChanged += this.gridPhieu_CurrentCellChanged;
            // 
            // nhan0
            // 
            this.nhan0.Location = new System.Drawing.Point(16, 24);
            this.nhan0.Name = "nhan0";
            this.nhan0.Size = new System.Drawing.Size(125, 24);
            this.nhan0.TabIndex = 7;
            this.nhan0.Text = "Tên khách";
            // 
            // nhan1
            // 
            this.nhan1.Location = new System.Drawing.Point(16, 59);
            this.nhan1.Name = "nhan1";
            this.nhan1.Size = new System.Drawing.Size(125, 24);
            this.nhan1.TabIndex = 8;
            this.nhan1.Text = "Số điện thoại";
            // 
            // nhan2
            // 
            this.nhan2.Location = new System.Drawing.Point(16, 94);
            this.nhan2.Name = "nhan2";
            this.nhan2.Size = new System.Drawing.Size(125, 24);
            this.nhan2.TabIndex = 9;
            this.nhan2.Text = "Ngày giờ hẹn";
            // 
            // nhan3
            // 
            this.nhan3.Location = new System.Drawing.Point(16, 129);
            this.nhan3.Name = "nhan3";
            this.nhan3.Size = new System.Drawing.Size(125, 24);
            this.nhan3.TabIndex = 10;
            this.nhan3.Text = "Số khách";
            // 
            // nhan4
            // 
            this.nhan4.Location = new System.Drawing.Point(16, 164);
            this.nhan4.Name = "nhan4";
            this.nhan4.Size = new System.Drawing.Size(125, 24);
            this.nhan4.TabIndex = 11;
            this.nhan4.Text = "Bàn";
            //
            // nhan5
            //
            this.nhan5.Location = new System.Drawing.Point(414, 24);
            this.nhan5.Name = "nhan5";
            this.nhan5.Size = new System.Drawing.Size(160, 24);
            this.nhan5.TabIndex = 12;
            this.nhan5.Text = "Ghi chú của khách";
            //
            // textGhiChu
            //
            this.textGhiChu.Location = new System.Drawing.Point(414, 50);
            this.textGhiChu.MaxLength = 250;
            this.textGhiChu.Multiline = true;
            this.textGhiChu.Name = "textGhiChu";
            this.textGhiChu.Size = new System.Drawing.Size(250, 70);
            this.textGhiChu.TabIndex = 5;
            // 
            // DatBanControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textTenKhach);
            this.Controls.Add(this.textSoDienThoai);
            this.Controls.Add(this.dateGioHen);
            this.Controls.Add(this.numericSoKhach);
            this.Controls.Add(this.comboBan);
            this.buttonNhanBan.Name = "buttonNhanBan";
            this.buttonNhanBan.Text = "Nhận bàn";
            this.buttonNhanBan.Location = new System.Drawing.Point(282, 199);
            this.buttonNhanBan.Size = new System.Drawing.Size(120, 30);
            this.buttonNhanBan.Enabled = false;
            this.buttonNhanBan.Click += this.buttonNhanBan_Click;
            this.Controls.Add(this.buttonLuu);
            this.buttonXacNhanPhieu.Name = "buttonXacNhanPhieu";
            this.buttonXacNhanPhieu.Text = "Xác nhận phiếu";
            this.buttonXacNhanPhieu.Location = new Point(414, 199);
            this.buttonXacNhanPhieu.Size = new Size(160, 30);
            this.buttonXacNhanPhieu.Enabled = false;
            this.buttonXacNhanPhieu.Click += this.buttonXacNhanPhieu_Click;
            this.Controls.Add(this.buttonXacNhanPhieu);
            this.Controls.Add(this.buttonNhanBan);
            this.buttonHuyPhieu.Name = "buttonHuyPhieu";
            this.buttonHuyPhieu.Text = "Hủy phiếu";
            this.buttonHuyPhieu.Location = new Point(414, 129);
            this.buttonHuyPhieu.Size = new Size(160, 30);
            this.buttonHuyPhieu.Enabled = false;
            this.buttonHuyPhieu.Click += this.buttonHuyPhieu_Click;
            this.Controls.Add(this.buttonHuyPhieu);
            this.buttonKhongDen.Name = "buttonKhongDen";
            this.buttonKhongDen.Text = "Khách không đến";
            this.buttonKhongDen.Location = new Point(414, 164);
            this.buttonKhongDen.Size = new Size(160, 30);
            this.buttonKhongDen.Enabled = false;
            this.buttonKhongDen.Click += this.buttonKhongDen_Click;
            this.Controls.Add(this.buttonKhongDen);
            this.Controls.Add(this.gridPhieu);
            this.Controls.Add(this.labelTim);
            this.Controls.Add(this.textTim);
            this.comboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLoc.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ xác nhận", "Đã đặt", "Đã nhận bàn", "Đã hủy", "Không đến" });
            this.comboLoc.Location = new System.Drawing.Point(390, 239);
            this.comboLoc.Name = "comboLoc";
            this.comboLoc.Size = new System.Drawing.Size(184, 28);
            this.comboLoc.SelectedIndexChanged += new System.EventHandler(this.comboLoc_SelectedIndexChanged);
            this.Controls.Add(this.comboLoc);
            this.Controls.Add(this.nhan0);
            this.Controls.Add(this.nhan1);
            this.Controls.Add(this.nhan2);
            this.Controls.Add(this.nhan3);
            this.Controls.Add(this.nhan4);
            this.Controls.Add(this.nhan5);
            this.Controls.Add(this.textGhiChu);
            this.Name = "DatBanControl";
            this.Size = new System.Drawing.Size(680, 460);
            this.Load += new System.EventHandler(this.DatBanControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericSoKhach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPhieu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
