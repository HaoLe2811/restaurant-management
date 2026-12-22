using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public class DatBanBaoCaoControl : UserControl
    {
        private readonly BaoCaoBLL bll;
        private readonly DateTimePicker tu = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Bounds = new Rectangle(100, 17, 137, 26) };
        private readonly DateTimePicker den = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Bounds = new Rectangle(334, 17, 137, 26) };
        private readonly ComboBox khu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(100, 54, 137, 28) };
        private readonly ComboBox trangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(334, 54, 137, 28) };
        private readonly TextBox tim = new TextBox { Bounds = new Rectangle(563, 54, 266, 28) };
        private readonly Button xem = new Button { Text = "Xem báo cáo", Bounds = new Rectangle(489, 15, 134, 32) };
        private readonly Button lui = new Button { Text = "Danh sách báo cáo", Bounds = new Rectangle(641, 15, 188, 32) };
        private readonly ReportViewer viewer = new ReportViewer
        {
            Bounds = new Rectangle(16, 122, 818, 401),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        private readonly Label tong = new Label { Bounds = new Rectangle(16, 94, 650, 24) };
        private List<BaoCaoDatBanDTO> duLieu;
        private string khoangNgay;
        private bool dangTaiKhuVuc;
        public event EventHandler QuayLai;

        public DatBanBaoCaoControl(PhienDangNhap phien)
        {
            bll = new BaoCaoBLL(phien);
            tu.Value = DateTime.Today.AddDays(-6);
            den.Value = DateTime.Today;
            khu.Items.Add("Tất cả khu vực");
            khu.SelectedIndex = 0;
            trangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ xác nhận", "Đã đặt", "Đã nhận bàn", "Đã hủy", "Không đến" });
            trangThai.SelectedIndex = 0;

            Size = new Size(850, 540);
            Controls.AddRange(new Control[]
            {
                new Label { Text = "Từ ngày", AutoSize = true, Location = new Point(16, 20) }, tu,
                new Label { Text = "Đến ngày", AutoSize = true, Location = new Point(250, 20) }, den,
                xem, lui,
                new Label { Text = "Khu vực", AutoSize = true, Location = new Point(16, 58) }, khu,
                new Label { Text = "Trạng thái", AutoSize = true, Location = new Point(250, 58) }, trangThai,
                new Label { Text = "Tìm kiếm", AutoSize = true, Location = new Point(489, 58) }, tim,
                tong, viewer
            });
            xem.Click += Xem_Click;
            lui.Click += (sender, args) => QuayLai?.Invoke(this, EventArgs.Empty);
            khu.SelectedIndexChanged += (sender, args) => HienThi();
            trangThai.SelectedIndexChanged += (sender, args) => HienThi();
            tim.TextChanged += (sender, args) => HienThi();
            Dock = DockStyle.Fill;
        }

        private void Xem_Click(object sender, EventArgs e)
        {
            try
            {
                duLieu = bll.LayDatBan(tu.Value.Date, den.Value.Date);
                khoangNgay = $"Từ ngày {tu.Value:dd/MM/yyyy} đến ngày {den.Value:dd/MM/yyyy}";
                dangTaiKhuVuc = true;
                try
                {
                    khu.Items.Clear();
                    khu.Items.Add("Tất cả khu vực");
                    foreach (var ten in duLieu.Select(a => a.TenKhuVuc).Distinct().OrderBy(a => a))
                        khu.Items.Add(ten);
                    khu.SelectedIndex = 0;
                }
                finally
                {
                    dangTaiKhuVuc = false;
                }
                HienThi();
            }
            catch (Exception ex)
            {
                var loi = ex;
                while (loi.InnerException != null) loi = loi.InnerException;
                MessageBox.Show(this, loi.Message, "Lỗi ReportViewer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void HienThi()
        {
            if (duLieu == null || dangTaiKhuVuc) return;
            string k = Convert.ToString(khu.SelectedItem), t = Convert.ToString(trangThai.SelectedItem), q = tim.Text.Trim();
            var loc = duLieu.Where(x => (k == "Tất cả khu vực" || x.TenKhuVuc == k) && (t == "Tất cả trạng thái" || x.TrangThai == t) && (q.Length == 0 || x.TenKhach.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 || x.SoDienThoai.Contains(q))).ToList();
            tong.Text = string.Format("Tổng: {0} phiếu | {1} khách | Hủy/không đến: {2}", loc.Count, loc.Sum(x => x.SoKhachDat), loc.Count(x => x.TrangThai == "Đã hủy" || x.TrangThai == "Không đến"));
            viewer.ProcessingMode = ProcessingMode.Local; viewer.LocalReport.ReportEmbeddedResource = "RestaurantManagement.GUI.ReportDatBan.rdlc"; viewer.LocalReport.DataSources.Clear();
            viewer.LocalReport.SetParameters(new ReportParameter("KhoangNgay", khoangNgay));
            viewer.LocalReport.DataSources.Add(new ReportDataSource("BaoCaoDatBan", loc)); viewer.RefreshReport();
        }
    }
}
