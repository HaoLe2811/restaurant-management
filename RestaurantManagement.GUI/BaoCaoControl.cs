using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class BaoCaoControl : UserControl
    {
        private readonly LuotPhucVuBLL bll = new LuotPhucVuBLL();

        public BaoCaoControl()
        {
            InitializeComponent();
            dateTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dateDenNgay.Value = DateTime.Today;
        }

        private void BaoCaoControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            comboLoaiBaoCao.SelectedIndex = 0;
            try
            {
                var khuVuc = new BanAnBLL().LayKhuVuc();
                khuVuc.Insert(0, new KeyValuePair<int, string>(0, "Tất cả"));
                comboKhuVuc.DisplayMember = "Value";
                comboKhuVuc.ValueMember = "Key";
                comboKhuVuc.DataSource = khuVuc;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không đọc được khu vực: " + ex.Message);
            }
        }

        private void buttonXemBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                int? maKhuVuc = comboKhuVuc.SelectedValue is int ma && ma > 0 ? (int?)ma : null;
                var duLieu = bll.LayBaoCao(dateTuNgay.Value, dateDenNgay.Value, maKhuVuc);
                reportViewer1.LocalReport.ReportEmbeddedResource =
                    "RestaurantManagement.GUI.ReportLuotPhucVuTheoBan.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetLuotPhucVu", duLieu));
                reportViewer1.LocalReport.SetParameters(new ReportParameter("KhoangNgay",
                    dateTuNgay.Value.ToString("dd/MM/yyyy") + " - " + dateDenNgay.Value.ToString("dd/MM/yyyy")));
                reportViewer1.RefreshReport();
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (SqlException ex) { MessageBox.Show("Không đọc được báo cáo: " + ex.Message); }
            catch (LocalProcessingException ex) { MessageBox.Show("Không hiển thị được báo cáo: " + ex.Message); }
        }
    }
}
