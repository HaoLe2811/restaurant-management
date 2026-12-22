using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class ThuTienTheoThuNganControl : UserControl
    {
        private readonly BaoCaoBLL baoCaoBLL;
        public event EventHandler QuayLai;

        public ThuTienTheoThuNganControl()
        {
            InitializeComponent();
            dateTuNgay.Value = DateTime.Today.AddDays(-6);
            dateDenNgay.Value = DateTime.Today;
        }

        public ThuTienTheoThuNganControl(PhienDangNhap phien) : this()
        {
            baoCaoBLL = new BaoCaoBLL(phien);
            try
            {
                var danhSach = new TaiKhoanBLL(phien).LayDanhSach();
                var theoHoTen = danhSach.ToLookup(nhanVien => nhanVien.HoTen, StringComparer.CurrentCultureIgnoreCase);
                foreach (var nhanVien in danhSach)
                {
                    if (theoHoTen[nhanVien.HoTen].Count() > 1)
                        nhanVien.HoTen += " (#" + nhanVien.MaTaiKhoan + ")";
                }

                danhSach.Insert(0, new TaiKhoanDTO { MaTaiKhoan = 0, HoTen = "Tất cả nhân viên" });
                comboNhanVien.DataSource = danhSach;
                comboNhanVien.SelectedValue = 0;
            }
            catch (Exception loi)
            {
                buttonXemBaoCao.Enabled = false;
                labelKetQua.Text = "Không tải được danh sách nhân viên.";
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonXemBaoCao_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dateTuNgay.Value.Date;
            DateTime denNgay = dateDenNgay.Value.Date;
            labelKetQua.Text = "";
            reportViewer1.Visible = false;

            if (tuNgay > denNgay)
            {
                labelKetQua.Text = "Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.";
                dateTuNgay.Focus();
                return;
            }

            try
            {
                int maThuNgan = (int)comboNhanVien.SelectedValue;
                var duLieu = baoCaoBLL.LayThuTienTheoThuNgan(tuNgay, denNgay, maThuNgan);
                if (duLieu.Count == 0)
                {
                    reportViewer1.Reset();
                    labelKetQua.Text = "Không có dữ liệu phù hợp với bộ lọc đã chọn.";
                    return;
                }

                reportViewer1.ProcessingMode = ProcessingMode.Local;
                reportViewer1.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.ReportThuTienTheoThuNgan.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ThuTienTheoThuNgan", duLieu));
                reportViewer1.LocalReport.SetParameters(new[]
                {
                    new ReportParameter("TuNgay", tuNgay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                    new ReportParameter("DenNgay", denNgay.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture))
                });
                reportViewer1.Visible = true;
                reportViewer1.RefreshReport();
            }
            catch (Exception loi)
            {
                reportViewer1.Visible = false;
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            QuayLai?.Invoke(this, EventArgs.Empty);
        }
    }
}
