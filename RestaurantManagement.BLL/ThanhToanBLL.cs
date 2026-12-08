using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class ThanhToanBLL
    {
        private readonly ThanhToanDAL dal = new ThanhToanDAL();
        private readonly int maTaiKhoan;
        public ThanhToanBLL(int maTaiKhoan) { this.maTaiKhoan = maTaiKhoan; }
        // Chỉ dùng trong bản demo khi nhóm chưa có đăng nhập. Không dùng trong triển khai thật.
        public static bool CheDoDemo { get { return Environment.GetEnvironmentVariable("RESTAURANT_PAYMENT_DEMO") == "1" || Environment.GetEnvironmentVariable("RESTAURANT_PAYMENT_DEMO") == "manager" || Environment.GetEnvironmentVariable("RESTAURANT_PAYMENT_DEMO") == "staff"; } }
        public static int LayTaiKhoanDemo()
        {
            if (!CheDoDemo) return 0;
            string cheDo = Environment.GetEnvironmentVariable("RESTAURANT_PAYMENT_DEMO");
            string ten = cheDo == "manager" ? "demo_quanly_tt" : cheDo == "staff" ? "demo_phucvu_tt" : "demo_thungan_tt";
            return new ThanhToanDAL().LayTaiKhoanDemo(ten);
        }
        public string VaiTro { get { return dal.LayVaiTro(maTaiKhoan); } }
        private void KiemTraQuyen(bool chiThuNgan)
        {
            string vaiTro = VaiTro;
            if (vaiTro != "Thu ngân" && (chiThuNgan || vaiTro != "Quản lý"))
                throw new InvalidOperationException("Không có quyền. Cần đăng nhập bằng tài khoản " + (chiThuNgan ? "Thu ngân." : "Thu ngân hoặc Quản lý."));
        }
        public List<DonThanhToanDTO> LayDonDangMo() { KiemTraQuyen(true); return dal.LayDonDangMo(); }
        public HoaDonDTO MoHoaDon(int maDon) { KiemTraQuyen(true); return dal.MoHoaDon(maDon, maTaiKhoan); }
        public GiaoDichThanhToanDTO LayGiaoDichMo(HoaDonDTO h) { KiemTraQuyen(true); return h == null || h.MaHoaDon == 0 ? null : dal.LayGiaoDichMo(h.MaHoaDon); }
        // Kiểm tra nghiệp vụ trước khi gọi DAL. DAL kiểm tra lại dữ liệu trong transaction.
        private void KiemTraHoaDon(HoaDonDTO h)
        {
            if (h == null || h.MaHoaDon == 0 || h.TrangThai != "Chưa thanh toán")
                throw new InvalidOperationException("Chưa có hóa đơn đủ điều kiện thanh toán.");
            if (h.DanhSachMon.Count == 0) throw new InvalidOperationException("Đơn chưa có món.");
            foreach (var mon in h.DanhSachMon)
                if (mon.TrangThai != "Đã phục vụ" && mon.TrangThai != "Đã hủy" && mon.TrangThai != "Bị từ chối")
                    throw new InvalidOperationException("Còn món chưa xử lý xong.");
        }
        public decimal TinhTienThua(HoaDonDTO h, decimal tien)
        {
            return h == null || h.CanThu == 0 ? 0 : Math.Max(0, tien - h.CanThu);
        }
        public int ThanhToanTienMat(HoaDonDTO h, decimal tien, bool daTraCoc)
        {
            KiemTraQuyen(true);
            KiemTraHoaDon(h);
            if (tien < h.CanThu || tien < 0 || tien > 9999999999999999.99m || decimal.Round(tien, 2) != tien)
                throw new InvalidOperationException("Số tiền không hợp lệ hoặc chưa thu đủ.");
            if (h.CanThu == 0 && tien != 0) throw new InvalidOperationException("Không cần thu thêm tiền.");
            if (h.CocDu > 0 && !daTraCoc) throw new InvalidOperationException("Hãy xác nhận đã trả lại cọc dư.");
            return dal.ThanhToanTienMat(h, maTaiKhoan, tien, daTraCoc);
        }
        public async Task<GiaoDichThanhToanDTO> TaoGiaoDichAsync(HoaDonDTO h)
        {
            KiemTraQuyen(true);
            if (!CheDoDemo) throw new InvalidOperationException("Chưa tích hợp cổng thật. Chỉ tạo QR trong chế độ demo.");
            KiemTraHoaDon(h);
            if (h.CanThu <= 0) throw new InvalidOperationException("Hóa đơn không có số tiền cần thu qua ví.");
            await CongThanhToanMoPhong.KiemTraKetNoiAsync();
            KiemTraQuyen(true);
            return dal.TaoGiaoDich(h);
        }
        public async Task<GiaoDichThanhToanDTO> KiemTraGiaoDichAsync(HoaDonDTO h, Guid id)
        {
            KiemTraQuyen(true);
            if (h == null) throw new InvalidOperationException("Chưa chọn hóa đơn.");
            await CongThanhToanMoPhong.KiemTraKetNoiAsync();
            var kq = CongThanhToanMoPhong.DocKetQua(id, null);
            XuLyKetQua(h, kq);
            return kq;
        }
        public bool XuLyKetQua(HoaDonDTO h, GiaoDichThanhToanDTO kq)
        {
            KiemTraQuyen(true);
            if (h == null || kq == null || h.MaHoaDon != kq.MaHoaDon || !CongThanhToanMoPhong.ChuKyHopLe(kq))
                throw new InvalidOperationException("Kết quả giao dịch hoặc chữ ký không hợp lệ.");
            return dal.NhanKetQua(h, maTaiKhoan, kq);
        }
        public List<HoaDonDTO> LichSu(DateTime tu, DateTime den, int? ma)
        {
            KiemTraQuyen(false);
            if (tu.Date > den.Date) throw new InvalidOperationException("Từ ngày phải trước hoặc bằng đến ngày.");
            return dal.LichSu(tu.Date, den.Date.AddDays(1), ma);
        }
        public int LayHanQR()
        {
            if (VaiTro != "Quản lý") throw new InvalidOperationException("Chỉ quản lý được xem cài đặt.");
            return dal.LayHanQR();
        }
        public void CaiDatHanQR(int phut)
        {
            if (VaiTro != "Quản lý") throw new InvalidOperationException("Chỉ quản lý được cài đặt hạn QR.");
            if (phut < 1 || phut > 60) throw new InvalidOperationException("Hạn QR từ 1 đến 60 phút.");
            dal.CaiDatHanQR(phut);
        }
    }

    // Cổng giả lập độc lập về trạng thái, không liên kết ngân hàng/ ví thật.
    // Khóa HMAC sinh ngẫu nhiên cho phiên mô phỏng; không lưu bí mật thật trong source.
    public static class CongThanhToanMoPhong
    {
        private static readonly byte[] khoa = TaoKhoa();
        public static bool DangHoatDong { get; set; } = true;
        private static byte[] TaoKhoa()
        {
            byte[] k = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(k);
            return k;
        }
        public static async Task KiemTraKetNoiAsync()
        {
            if (!DangHoatDong)
            {
                await Task.Delay(10000);
                throw new InvalidOperationException("Không kết nối được cổng thanh toán. Vui lòng thử lại hoặc chọn tiền mặt nếu chưa có giao dịch đang chờ.");
            }
        }
        public static GiaoDichThanhToanDTO DocKetQua(Guid id, string ketQua)
        {
            if (!DangHoatDong) throw new InvalidOperationException("Cổng mô phỏng đang tắt.");
            if (ketQua != null && (!ThanhToanBLL.CheDoDemo || (ketQua != "Thành công" && ketQua != "Thất bại")))
                throw new InvalidOperationException("Không được thay đổi kết quả cổng ngoài chế độ demo.");
            var gd = new ThanhToanDAL().DocCongMoPhong(id, ketQua);
            gd.ChuKy = Ky(gd);
            return gd;
        }
        private static string Ky(GiaoDichThanhToanDTO gd)
        {
            string duLieu = gd.MaGiaoDich.ToString("D") + "|" + gd.MaHoaDon.ToString(CultureInfo.InvariantCulture) + "|" + gd.SoTien.ToString("F2", CultureInfo.InvariantCulture) + "|" + gd.HetHan.ToString("O", CultureInfo.InvariantCulture) + "|" + gd.TrangThai + "|" + (gd.ThoiDiemKetQua.HasValue ? gd.ThoiDiemKetQua.Value.ToString("O", CultureInfo.InvariantCulture) : "");
            using (var hmac = new HMACSHA256(khoa)) return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(duLieu)));
        }
        public static bool ChuKyHopLe(GiaoDichThanhToanDTO gd)
        {
            string dung = Ky(gd); string nhan = gd.ChuKy ?? "";
            if (dung.Length != nhan.Length) return false;
            int khac = 0; for (int i = 0; i < dung.Length; i++) khac |= dung[i] ^ nhan[i];
            return khac == 0;
        }
    }
}
