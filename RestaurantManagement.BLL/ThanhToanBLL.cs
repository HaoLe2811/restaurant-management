using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class ThanhToanBLL
    {
        private readonly ThanhToanDAL dal = new ThanhToanDAL();
        private readonly int maTaiKhoan;
        public ThanhToanBLL(int maTaiKhoan) { this.maTaiKhoan = maTaiKhoan; }
        public string VaiTro { get { return dal.LayVaiTro(maTaiKhoan); } }
        private void KiemTraQuyen()
        {
            string vaiTro = VaiTro;
            if (vaiTro != "Thu ngân" && vaiTro != "Quản lý")
                throw new InvalidOperationException("Cần đăng nhập bằng tài khoản Thu ngân hoặc Quản lý.");
        }
        public List<DonThanhToanDTO> LayDonDangMo() { KiemTraQuyen(); return dal.LayDonDangMo(); }
        public HoaDonDTO MoHoaDon(int maDon) { KiemTraQuyen(); return dal.MoHoaDon(maDon, maTaiKhoan); }
        // Kiểm tra nghiệp vụ trước khi gọi DAL. DAL kiểm tra lại dữ liệu trong transaction.
        private void KiemTraHoaDon(HoaDonDTO h)
        {
            if (h == null || h.MaHoaDon == 0 || h.TrangThai != "Chưa thanh toán")
                throw new InvalidOperationException("Chưa có hóa đơn đủ điều kiện thanh toán.");
            if (h.DanhSachMon.Count == 0) throw new InvalidOperationException("Đơn chưa có món.");
            foreach (var mon in h.DanhSachMon)
                if (mon.BepChuaXong)
                    throw new InvalidOperationException("Còn món bếp chưa làm xong.");
        }
        public decimal TinhTienThua(HoaDonDTO h, decimal tien)
        {
            return h == null || h.CanThu == 0 ? 0 : Math.Max(0, tien - h.CanThu);
        }
        public int ThanhToanTienMat(HoaDonDTO h, decimal tien)
        {
            KiemTraQuyen();
            KiemTraHoaDon(h);
            if (tien < h.CanThu || tien < 0 || tien > 9999999999999999.99m || decimal.Round(tien, 2) != tien)
                throw new InvalidOperationException("Số tiền không hợp lệ hoặc chưa thu đủ.");
            if (h.CanThu == 0 && tien != 0) throw new InvalidOperationException("Không cần thu thêm tiền.");
            return dal.ThanhToanTienMat(h, maTaiKhoan, tien);
        }
        public List<HoaDonDTO> LichSu(DateTime tu, DateTime den, int? ma)
        {
            KiemTraQuyen();
            if (tu.Date > den.Date) throw new InvalidOperationException("Từ ngày phải trước hoặc bằng đến ngày.");
            return dal.LichSu(tu.Date, den.Date.AddDays(1), ma);
        }
    }
}
