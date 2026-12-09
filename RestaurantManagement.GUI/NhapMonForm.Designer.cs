using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    partial class NhapMonForm
    {
        private Label labelMon;
        private ComboBox comboMon;
        private Label labelSoLuong;
        private NumericUpDown numericSoLuong;
        private Label labelGhiChu;
        private TextBox textGhiChu;
        private Button buttonLuu;
        private Button buttonHuy;

        private void InitializeComponent()
        {
            this.labelMon = new Label();
            this.comboMon = new ComboBox();
            this.labelSoLuong = new Label();
            this.numericSoLuong = new NumericUpDown();
            this.labelGhiChu = new Label();
            this.textGhiChu = new TextBox();
            this.buttonLuu = new Button();
            this.buttonHuy = new Button();
            this.SuspendLayout();
            this.labelMon.Name = "labelMon";
            this.labelMon.Location = new Point(16, 20);
            this.labelMon.Size = new Size(90, 24);
            this.labelMon.Text = "Món";
            this.comboMon.Name = "comboMon";
            this.comboMon.Location = new Point(118, 17);
            this.comboMon.Size = new Size(306, 26);
            this.labelSoLuong.Name = "labelSoLuong";
            this.labelSoLuong.Location = new Point(16, 58);
            this.labelSoLuong.Size = new Size(90, 24);
            this.labelSoLuong.Text = "Số lượng";
            this.numericSoLuong.Name = "numericSoLuong";
            this.numericSoLuong.Location = new Point(118, 55);
            this.numericSoLuong.Size = new Size(110, 26);
            this.labelGhiChu.Name = "labelGhiChu";
            this.labelGhiChu.Location = new Point(16, 96);
            this.labelGhiChu.Size = new Size(90, 24);
            this.labelGhiChu.Text = "Ghi chú";
            this.textGhiChu.Name = "textGhiChu";
            this.textGhiChu.Location = new Point(118, 93);
            this.textGhiChu.Size = new Size(306, 72);
            this.buttonLuu.Name = "buttonLuu";
            this.buttonLuu.Location = new Point(252, 181);
            this.buttonLuu.Size = new Size(82, 30);
            this.buttonLuu.Text = "Lưu";
            this.buttonHuy.Name = "buttonHuy";
            this.buttonHuy.Location = new Point(342, 181);
            this.buttonHuy.Size = new Size(82, 30);
            this.buttonHuy.Text = "Hủy";
            this.comboMon.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboMon.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.comboMon.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.numericSoLuong.Minimum = 1;
            this.numericSoLuong.Maximum = int.MaxValue;
            this.numericSoLuong.Value = 1;
            this.textGhiChu.Multiline = true;
            this.textGhiChu.MaxLength = 250;
            this.buttonLuu.DialogResult = DialogResult.OK;
            this.buttonHuy.DialogResult = DialogResult.Cancel;
            this.AcceptButton = this.buttonLuu;
            this.CancelButton = this.buttonHuy;
            this.ClientSize = new Size(442, 227);
            this.Text = "Thêm món";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.ShowInTaskbar = false;
            this.Controls.AddRange(new Control[] { this.labelMon, this.comboMon, this.labelSoLuong, this.numericSoLuong, this.labelGhiChu, this.textGhiChu, this.buttonLuu, this.buttonHuy });
            this.ResumeLayout(false);
        }
    }
}
