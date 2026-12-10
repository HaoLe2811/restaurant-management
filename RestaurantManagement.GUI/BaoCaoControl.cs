using System;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    public partial class BaoCaoControl : UserControl
    {
        public event EventHandler QuayLai;

        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            QuayLai?.Invoke(this, EventArgs.Empty);
        }

        public BaoCaoControl()
        {
            InitializeComponent();
            dateTuNgay.Value = DateTime.Today.AddDays(-6);
            dateDenNgay.Value = DateTime.Today;
        }

        private void buttonXemBaoCao_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dateTuNgay.Value.Date;
            DateTime denNgay = dateDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                labelKetQua.Text = "Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.";
                dateTuNgay.Focus();
                return;
            }

            // Gọi BLL để lấy doanh thu theo ngày và gán kết quả vào gridBaoCao.DataSource.
            labelKetQua.Text = "Chưa kết nối dữ liệu báo cáo.";
        }
    }
}
