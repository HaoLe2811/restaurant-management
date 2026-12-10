using System;
using System.Data;
using Microsoft.Reporting.WinForms;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    public partial class BaoCaoControl : UserControl
    {
        private ReportViewer reportViewer1;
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

            // Thay bảng rỗng này bằng dữ liệu doanh thu lấy từ BLL.
            var duLieu = new DataTable();
            duLieu.Columns.Add("Ngay", typeof(DateTime));
            duLieu.Columns.Add("SoHoaDon", typeof(int));
            duLieu.Columns.Add("DoanhThu", typeof(decimal));

            // Designer chỉ tạo Panel. ReportViewer được tạo khi người dùng yêu cầu xem.
            if (reportViewer1 == null)
            {
                reportViewer1 = new ReportViewer
                {
                    Name = "reportViewer1",
                    Dock = DockStyle.Fill,
                    ProcessingMode = ProcessingMode.Local
                };
                reportViewer1.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.DoanhThuTheoNgay.rdlc";
                panelBaoCao.Controls.Add(reportViewer1);
            }

            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DoanhThuTheoNgay", duLieu));
            reportViewer1.RefreshReport();
            labelKetQua.Text = "Đang xem mẫu báo cáo. Chưa nối dữ liệu doanh thu.";
        }
    }
}
