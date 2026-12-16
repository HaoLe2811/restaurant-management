using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class BanAnControl
    {
        private DataGridView gridBanAn;
        private TextBox textTenBan;
        private NumericUpDown numericSucChua;
        private ComboBox comboKhuVuc;
        private Button buttonThem;
        private Button buttonSua;
        private Button buttonXoa;
        private Button buttonKhuVuc;
        private Label label0;
        private Label label1;
        private Label label2;
        private DataGridViewTextBoxColumn cotMaBan;
        private DataGridViewTextBoxColumn cotTenBan;
        private DataGridViewTextBoxColumn cotSucChua;
        private DataGridViewTextBoxColumn cotTrangThai;

        private void InitializeComponent()
        {
            this.gridBanAn = new DataGridView();
            this.cotMaBan = new DataGridViewTextBoxColumn();
            this.cotTenBan = new DataGridViewTextBoxColumn();
            this.cotSucChua = new DataGridViewTextBoxColumn();
            this.cotTrangThai = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this.gridBanAn).BeginInit();
            this.SuspendLayout();

            this.cotMaBan.Name = "cotMaBan";
            this.cotMaBan.HeaderText = "Mã bàn";
            this.cotMaBan.DataPropertyName = "MaBan";
            this.cotMaBan.ReadOnly = true;
            this.cotMaBan.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            this.cotTenBan.Name = "cotTenBan";
            this.cotTenBan.HeaderText = "Tên bàn";
            this.cotTenBan.DataPropertyName = "TenBan";
            this.cotSucChua.Name = "cotSucChua";
            this.cotSucChua.HeaderText = "Sức chứa";
            this.cotSucChua.DataPropertyName = "SucChua";
            this.cotTrangThai.Name = "cotTrangThai";
            this.cotTrangThai.HeaderText = "Trạng thái";
            this.cotTrangThai.DataPropertyName = "TrangThai";

            this.gridBanAn.Name = "gridBanAn";
            this.gridBanAn.Location = new Point(8, 66);
            this.gridBanAn.Size = new Size(664, 386);
            this.gridBanAn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.gridBanAn.AllowUserToDeleteRows = false;
            this.gridBanAn.SelectionChanged += new System.EventHandler(this.gridBanAn_SelectionChanged);
            this.gridBanAn.ReadOnly = true;
            this.gridBanAn.AllowUserToAddRows = false;
            this.gridBanAn.BackgroundColor = Color.White;
            this.gridBanAn.BorderStyle = BorderStyle.None;
            this.gridBanAn.RowHeadersVisible = false;
            this.gridBanAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridBanAn.MultiSelect = false;
            this.gridBanAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBanAn.Columns.AddRange(new DataGridViewColumn[] {
                this.cotMaBan, this.cotTenBan, this.cotSucChua, this.cotTrangThai
            });

            this.AutoScaleMode = AutoScaleMode.Font;
            this.Name = "BanAnControl";
            this.Size = new Size(680, 460);
            this.Controls.Add(this.gridBanAn);
            this.textTenBan = new TextBox();
            this.textTenBan.Name = "textTenBan";
            this.textTenBan.Location = new Point(8, 28);
            this.textTenBan.Size = new Size(105, 26);
            this.Controls.Add(this.textTenBan);
            this.numericSucChua = new NumericUpDown();
            this.numericSucChua.Name = "numericSucChua";
            this.numericSucChua.Location = new Point(118, 28);
            this.numericSucChua.Size = new Size(75, 26);
            this.Controls.Add(this.numericSucChua);
            this.comboKhuVuc = new ComboBox();
            this.comboKhuVuc.Name = "comboKhuVuc";
            this.comboKhuVuc.Location = new Point(198, 28);
            this.comboKhuVuc.Size = new Size(140, 26);
            this.Controls.Add(this.comboKhuVuc);
            this.buttonThem = new Button();
            this.buttonThem.Name = "buttonThem";
            this.buttonThem.Location = new Point(347, 28);
            this.buttonThem.Size = new Size(65, 26);
            this.buttonThem.Text = "Thêm";
            this.buttonThem.UseVisualStyleBackColor = true;
            this.buttonThem.Click += new System.EventHandler(this.buttonThem_Click);
            this.Controls.Add(this.buttonThem);
            this.buttonSua = new Button();
            this.buttonSua.Name = "buttonSua";
            this.buttonSua.Location = new Point(418, 28);
            this.buttonSua.Size = new Size(65, 26);
            this.buttonSua.Text = "Sửa";
            this.buttonSua.UseVisualStyleBackColor = true;
            this.buttonSua.Click += new System.EventHandler(this.buttonSua_Click);
            this.Controls.Add(this.buttonSua);
            this.buttonXoa = new Button();
            this.buttonXoa.Name = "buttonXoa";
            this.buttonXoa.Location = new Point(489, 28);
            this.buttonXoa.Size = new Size(65, 26);
            this.buttonXoa.Text = "Xóa";
            this.buttonXoa.UseVisualStyleBackColor = true;
            this.buttonXoa.Click += new System.EventHandler(this.buttonXoa_Click);
            this.Controls.Add(this.buttonXoa);
            this.buttonKhuVuc = new Button();
            this.buttonKhuVuc.Name = "buttonKhuVuc";
            this.buttonKhuVuc.Location = new Point(561, 28);
            this.buttonKhuVuc.Size = new Size(110, 26);
            this.buttonKhuVuc.Text = "Khu vực";
            this.buttonKhuVuc.UseVisualStyleBackColor = true;
            this.buttonKhuVuc.Click += this.buttonKhuVuc_Click;
            this.Controls.Add(this.buttonKhuVuc);
            this.label0 = new Label();
            this.label0.Location = new Point(8, 8);
            this.label0.AutoSize = true;
            this.label0.Text = "Tên bàn";
            this.Controls.Add(this.label0);
            this.label1 = new Label();
            this.label1.Location = new Point(118, 8);
            this.label1.AutoSize = true;
            this.label1.Text = "Sức chứa";
            this.Controls.Add(this.label1);
            this.label2 = new Label();
            this.label2.Location = new Point(198, 8);
            this.label2.AutoSize = true;
            this.label2.Text = "Khu vực";
            this.Controls.Add(this.label2);
            this.textTenBan.MaxLength = 60;
            this.numericSucChua.Maximum = int.MaxValue;
            this.numericSucChua.Minimum = 1;
            this.comboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;
            ((System.ComponentModel.ISupportInitialize)this.gridBanAn).EndInit();
            this.ResumeLayout(false);
        }
    }
}
