using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI
{
    public partial class BepControl : UserControl
    {
        private readonly BepBLL bep;
        private string duLieuDangHien;
        private int maMonDangChon;

        public BepControl()
        {
            InitializeComponent();
        }

        public BepControl(PhienDangNhap phien) : this()
        {
            bep = new BepBLL(phien);
        }

        private void BepControl_Load(object sender, EventArgs e)
        {
            if (bep == null) return;
            TaiDanhSach();
            timerCapNhat.Start();
        }

        // Cứ 3 giây đọc lại SQL Server nên đơn mới tự hiện lên.
        private void timerCapNhat_Tick(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                List<MonBepDTO> danhSach = bep.LayDanhSach();

                // Ghép dữ liệu thành một chuỗi, chỉ vẽ lại khi chuỗi thay đổi để màn hình không nháy.
                string duLieuMoi = "";
                foreach (MonBepDTO mon in danhSach)
                    duLieuMoi += mon.MaChiTiet + ":" + mon.SoLuong + ":" + mon.TrangThaiMon + ":" + mon.GhiChu + ":" + mon.TenBan + "|";

                if (duLieuMoi != duLieuDangHien)
                {
                    duLieuDangHien = duLieuMoi;
                    VeDon(danhSach);
                }
                labelTieuDe.Text = flowDon.Controls.Count == 0 ? "Chưa có đơn cần chế biến" : "Đang chờ: " + flowDon.Controls.Count + " đơn";
            }
            catch (Exception loi)
            {
                // Không hiện hộp thoại ở đây vì Timer sẽ gọi lại liên tục.
                labelTieuDe.Text = "Chưa tải được đơn: " + loi.Message;
            }
        }

        private void VeDon(List<MonBepDTO> danhSach)
        {
            Point viTriCuon = flowDon.AutoScrollPosition;
            while (flowDon.Controls.Count > 0)
                flowDon.Controls[0].Dispose();

            // Danh sách đã xếp theo đơn, gặp mã đơn khác thì sang phiếu mới.
            List<MonBepDTO> monCuaDon = new List<MonBepDTO>();
            foreach (MonBepDTO mon in danhSach)
            {
                if (monCuaDon.Count > 0 && monCuaDon[0].MaDon != mon.MaDon)
                {
                    flowDon.Controls.Add(TaoPhieu(monCuaDon));
                    monCuaDon = new List<MonBepDTO>();
                }
                monCuaDon.Add(mon);
            }
            if (monCuaDon.Count > 0)
                flowDon.Controls.Add(TaoPhieu(monCuaDon));

            flowDon.AutoScrollPosition = new Point(-viTriCuon.X, -viTriCuon.Y);
        }

        // Số phiếu thay đổi theo số đơn nên phải tạo bằng code, không kéo thả được.
        private FlowLayoutPanel TaoPhieu(List<MonBepDTO> monCuaDon)
        {
            FlowLayoutPanel phieu = new FlowLayoutPanel();
            phieu.FlowDirection = FlowDirection.TopDown;
            phieu.WrapContents = false;
            phieu.AutoSize = true;
            phieu.BorderStyle = BorderStyle.FixedSingle;
            phieu.Margin = new Padding(0, 0, 12, 12);
            phieu.Padding = new Padding(6);

            Label labelBan = new Label();
            labelBan.Font = new Font(Font, FontStyle.Bold);
            labelBan.Size = new Size(260, 32);
            phieu.Controls.Add(labelBan);

            List<MonBepDTO> monChuaXong = new List<MonBepDTO>();
            foreach (MonBepDTO mon in monCuaDon)
            {
                Button buttonMon = new Button();
                buttonMon.Text = mon.SoLuong + " × " + mon.TenMon;
                if (mon.GhiChu != "")
                    buttonMon.Text += " (" + mon.GhiChu + ")";
                buttonMon.AutoSize = true;
                buttonMon.MinimumSize = new Size(260, 40);
                buttonMon.MaximumSize = new Size(260, 0);
                buttonMon.TextAlign = ContentAlignment.MiddleLeft;

                if (mon.TrangThaiMon == "Sẵn sàng phục vụ")
                {
                    // Món đã xong: tô tối.
                    buttonMon.FlatStyle = FlatStyle.Flat;
                    buttonMon.BackColor = Color.DimGray;
                    buttonMon.ForeColor = Color.Gainsboro;
                }
                else
                {
                    buttonMon.Tag = mon;
                    buttonMon.Click += buttonMon_Click;
                    monChuaXong.Add(mon);
                }
                phieu.Controls.Add(buttonMon);

                // Món đang được chọn thì hiện nút đỏ để xác nhận, tránh bấm nhầm.
                if (mon.MaChiTiet == maMonDangChon && mon.TrangThaiMon != "Sẵn sàng phục vụ")
                {
                    Button buttonBung = new Button();
                    buttonBung.Text = "Bung";
                    buttonBung.Size = new Size(80, 32);
                    buttonBung.FlatStyle = FlatStyle.Flat;
                    buttonBung.BackColor = Color.Red;
                    buttonBung.ForeColor = Color.White;
                    buttonBung.Tag = mon;
                    buttonBung.Click += buttonBung_Click;
                    phieu.Controls.Add(buttonBung);
                }
            }

            // Danh sách đã xếp theo giờ gửi nên món chưa xong đầu tiên là món gửi sớm nhất.
            labelBan.Text = monCuaDon[0].TenBan + "   " + monChuaXong[0].ThoiDiemGuiBep.ToString("HH:mm");

            Button buttonXongDon = new Button();
            buttonXongDon.Text = "XONG ĐƠN";
            buttonXongDon.Font = new Font(Font, FontStyle.Bold);
            buttonXongDon.Size = new Size(260, 44);
            buttonXongDon.Tag = monChuaXong;
            buttonXongDon.Click += buttonXongDon_Click;
            phieu.Controls.Add(buttonXongDon);
            return phieu;
        }

        // Bấm vào món chỉ để chọn, bấm lại lần nữa thì bỏ chọn.
        private void buttonMon_Click(object sender, EventArgs e)
        {
            MonBepDTO mon = (MonBepDTO)((Button)sender).Tag;
            maMonDangChon = maMonDangChon == mon.MaChiTiet ? 0 : mon.MaChiTiet;
            duLieuDangHien = null; // vẽ lại để hiện hoặc ẩn nút Bung
            TaiDanhSach();
        }

        private void buttonBung_Click(object sender, EventArgs e)
        {
            List<MonBepDTO> cacMon = new List<MonBepDTO>();
            cacMon.Add((MonBepDTO)((Button)sender).Tag);
            BaoXong(cacMon);
        }

        private void buttonXongDon_Click(object sender, EventArgs e)
        {
            BaoXong((List<MonBepDTO>)((Button)sender).Tag);
        }

        private void BaoXong(List<MonBepDTO> cacMon)
        {
            try
            {
                bool thanhCong = true;
                foreach (MonBepDTO mon in cacMon)
                    if (!bep.HoanThanh(mon)) thanhCong = false;
                if (!thanhCong)
                    MessageBox.Show(this, "Có món đã bị sửa hoặc hủy. Vui lòng kiểm tra lại đơn.", "Bếp");
            }
            catch (Exception loi)
            {
                ThongBao.HienThiLoi(this, loi);
            }
            TaiDanhSach();
        }
    }
}
