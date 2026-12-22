using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class MonBanChayControl : UserControl
    {
        private readonly BaoCaoBLL baoCaoBLL;
        public event EventHandler QuayLai;

        // Constructor không tham số dùng để mở được màn hình trong Designer.
        public MonBanChayControl()
        {
            InitializeComponent();
            dateTuNgay.Value = DateTime.Today.AddDays(-6);
            dateDenNgay.Value = DateTime.Today;
        }

        public MonBanChayControl(PhienDangNhap phien) : this()
        {
            baoCaoBLL = new BaoCaoBLL(phien);
            TaiNhomMon(phien);
        }

        // Đưa danh sách nhóm món lên ComboBox, thêm dòng "Tất cả" ở đầu.
        private void TaiNhomMon(PhienDangNhap phien)
        {
            try
            {
                List<NhomMonDTO> danhSach = new ThucDonBLL(phien).LayDanhSachNhomMon();
                danhSach.Insert(0, new NhomMonDTO { MaNhomMon = 0, TenNhom = "Tất cả nhóm món" });
                comboNhomMon.DataSource = danhSach;
            }
            catch (Exception loi)
            {
                buttonXemBaoCao.Enabled = false;
                ThongBao.HienThiLoi(this, loi);
            }
        }

        private void buttonXemBaoCao_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dateTuNgay.Value.Date;
            DateTime denNgay = dateDenNgay.Value.Date;
            labelKetQua.Text = "";

            if (tuNgay > denNgay)
            {
                reportViewer1.Visible = false;
                labelKetQua.Text = "Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.";
                dateTuNgay.Focus();
                return;
            }

            try
            {
                int maNhomMon = (int)comboNhomMon.SelectedValue;
                List<MonBanChayDTO> duLieu = baoCaoBLL.LayMonBanChay(tuNgay, denNgay, maNhomMon);

                // Chỉ file report, gán nguồn dữ liệu và tham số, sau đó hiển thị.
                reportViewer1.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.ReportMonBanChay.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("MonBanChay", duLieu));
                reportViewer1.LocalReport.SetParameters(new ReportParameter("TuNgay", tuNgay.ToString("dd/MM/yyyy")));
                reportViewer1.LocalReport.SetParameters(new ReportParameter("DenNgay", denNgay.ToString("dd/MM/yyyy")));
                reportViewer1.LocalReport.SetParameters(new ReportParameter("NhomMon", comboNhomMon.Text));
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
