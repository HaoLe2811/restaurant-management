using System;
using RestaurantManagement.BLL;
using Microsoft.Reporting.WinForms;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    public partial class BaoCaoControl : UserControl
    {
        private readonly BaoCaoBLL baoCaoBLL;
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

        public BaoCaoControl(PhienDangNhap phien) : this()
        {
            baoCaoBLL = new BaoCaoBLL(phien);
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

            try
            {
                var duLieu = baoCaoBLL.LayDoanhThuTheoNgay(tuNgay, denNgay);
                reportViewer1.ProcessingMode = ProcessingMode.Local;
                reportViewer1.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.ReportDoanhThuTheoNgay.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DoanhThuTheoNgay", duLieu));
                reportViewer1.LocalReport.SetParameters(new[]
                {
                    new ReportParameter("TuNgay", tuNgay.ToString("dd/MM/yyyy")),
                    new ReportParameter("DenNgay", denNgay.ToString("dd/MM/yyyy"))
                });
                reportViewer1.RefreshReport();
                labelKetQua.Text = duLieu.Count == 0 ? "Không có dữ liệu trong khoảng ngày đã chọn." : "";
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
