using System;
using System.Collections.Generic;

using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RestaurantManagement.BLL;

namespace RestaurantManagement.GUI
{
    public partial class LuotPhucVuControl : UserControl
    {
        private readonly PhienDangNhap phien;
        private readonly LuotPhucVuBLL bll;
        public event EventHandler QuayLai;

        public LuotPhucVuControl(PhienDangNhap phien) : this()
        {
            this.phien = phien;
            bll = new LuotPhucVuBLL(phien);
        }

        private void buttonQuayLai_Click(object sender, EventArgs e)
        {
            QuayLai?.Invoke(this, EventArgs.Empty);
        }

        public LuotPhucVuControl()
        {
            InitializeComponent();
            dateTuNgay.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dateDenNgay.Value = DateTime.Today;
        }

        private void LuotPhucVuControl_Load(object sender, EventArgs e)
        {
            if (phien == null) return;
            try
            {
                phien.KiemTra("Quản lý");
                var khuVuc = new BanAnBLL(phien).LayKhuVuc();
                khuVuc.Insert(0, new KeyValuePair<int, string>(0, "Tất cả"));
                comboKhuVuc.DisplayMember = "Value";
                comboKhuVuc.ValueMember = "Key";
                comboKhuVuc.DataSource = khuVuc;
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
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
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
        }
    }
}
