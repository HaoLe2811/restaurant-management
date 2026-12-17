using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public class DatBanBaoCaoControl : UserControl
    {
        private readonly BaoCaoBLL bll;
        private readonly DateTimePicker tu = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly DateTimePicker den = new DateTimePicker { Format = DateTimePickerFormat.Short };
        private readonly ComboBox khu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        private readonly ComboBox trangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
        private readonly TextBox tim = new TextBox { Width = 130 };
        private readonly Button xem = new Button { Text = "Xem báo cáo", AutoSize = true };
        private readonly Button lui = new Button { Text = "Danh sách báo cáo", AutoSize = true };
        private readonly ReportViewer viewer = new ReportViewer { Dock = DockStyle.Fill };
        private readonly Label tong = new Label { Dock = DockStyle.Bottom, Height = 28, Padding = new Padding(8) };
        private List<BaoCaoDatBanDTO> duLieu;
        public event EventHandler QuayLai;

        public DatBanBaoCaoControl(PhienDangNhap phien)
        {
            bll = new BaoCaoBLL(phien); tu.Value = DateTime.Today.AddDays(-6); den.Value = DateTime.Today;
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 92, Padding = new Padding(8), WrapContents = true };
            top.Controls.Add(new Label { Text = "Từ ngày", AutoSize = true }); top.Controls.Add(tu);
            top.Controls.Add(new Label { Text = "Đến ngày", AutoSize = true }); top.Controls.Add(den);
            khu.Items.Add("Tất cả khu vực"); khu.SelectedIndex = 0; top.Controls.Add(khu);
            trangThai.Items.Add("Tất cả trạng thái"); trangThai.Items.AddRange(new object[] { "Chờ xác nhận", "Đã đặt", "Đã nhận bàn", "Đã hủy", "Không đến" }); trangThai.SelectedIndex = 0; top.Controls.Add(trangThai);
            var cumTimKiem = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(8, 0, 0, 0) };
            cumTimKiem.Controls.Add(new Label { Text = "Tìm kiếm", AutoSize = true, Padding = new Padding(0, 7, 4, 0) });
            cumTimKiem.Controls.Add(tim);
            top.Controls.Add(cumTimKiem); top.Controls.Add(xem); top.Controls.Add(lui);
            xem.Click += Xem_Click; lui.Click += (s,e) => QuayLai?.Invoke(this, EventArgs.Empty);
            khu.SelectedIndexChanged += (s,e) => HienThi(); trangThai.SelectedIndexChanged += (s,e) => HienThi(); tim.TextChanged += (s,e) => HienThi();
            Controls.Add(viewer); Controls.Add(tong); Controls.Add(top); Dock = DockStyle.Fill;
        }

        private void Xem_Click(object sender, EventArgs e)
        {
            try { duLieu = bll.LayDatBan(tu.Value.Date, den.Value.Date); khu.Items.Clear(); khu.Items.Add("Tất cả khu vực"); foreach (var x in duLieu.Select(a => a.TenKhuVuc).Distinct().OrderBy(a => a)) khu.Items.Add(x); khu.SelectedIndex = 0; HienThi(); }
            catch (Exception ex)
            {
                var loi = ex;
                while (loi.InnerException != null) loi = loi.InnerException;
                MessageBox.Show(this, loi.Message, "Lỗi ReportViewer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HienThi()
        {
            if (duLieu == null) return;
            string k = Convert.ToString(khu.SelectedItem), t = Convert.ToString(trangThai.SelectedItem), q = tim.Text.Trim();
            var loc = duLieu.Where(x => (k == "Tất cả khu vực" || x.TenKhuVuc == k) && (t == "Tất cả trạng thái" || x.TrangThai == t) && (q.Length == 0 || x.TenKhach.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || x.SoDienThoai.Contains(q))).ToList();
            tong.Text = string.Format("Tổng: {0} phiếu | {1} khách | Hủy/không đến: {2}", loc.Count, loc.Sum(x => x.SoKhachDat), loc.Count(x => x.TrangThai == "Đã hủy" || x.TrangThai == "Không đến"));
            viewer.ProcessingMode = ProcessingMode.Local; viewer.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.BaoCaoDatBan.rdlc"; viewer.LocalReport.DataSources.Clear();
            viewer.LocalReport.SetParameters(new ReportParameter("KhoangNgay", tu.Value.ToString("dd/MM/yyyy") + " - " + den.Value.ToString("dd/MM/yyyy")));
            viewer.LocalReport.DataSources.Add(new ReportDataSource("BaoCaoDatBan", loc)); viewer.RefreshReport();
        }
    }
}
