using System;
using System.Collections.Generic;

namespace RestaurantManagement.DTO
{
    public class DonThanhToanDTO
    {
        public int MaDon { get; set; }
        public string TenBan { get; set; }
        public string TenKhuVuc { get; set; }
        public string HienThi { get { return TenBan + " - " + TenKhuVuc + " (D" + MaDon.ToString("D3") + ")"; } }
    }
    public class MonThanhToanDTO
    {
        public string TenMon { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public string TrangThai { get; set; }
        // Bếp đã làm xong (hoặc món đã mang ra, đã hủy, bị từ chối) thì mới được thanh toán.
        public bool BepChuaXong { get { return TrangThai != "Sẵn sàng phục vụ" && TrangThai != "Đã phục vụ" && !KhongTinhTien; } }
        private bool KhongTinhTien { get { return TrangThai == "Đã hủy" || TrangThai == "Bị từ chối"; } }
        public decimal ThanhTien { get { return KhongTinhTien ? 0 : SoLuong * DonGia; } }
    }
    public class HoaDonDTO
    {
        public int MaHoaDon { get; set; }
        public int MaDon { get; set; }
        public int MaThuNgan { get; set; }
        public string ThuNgan { get; set; }
        public string TenBan { get; set; }
        public decimal TongTien { get; set; }
        public decimal TienCoc { get; set; }
        public decimal TienTraCoc { get; set; }
        public decimal TienKhachDua { get; set; }
        public string PhuongThuc { get; set; }
        public string TrangThai { get; set; }
        public DateTime? ThoiDiemThanhToan { get; set; }
        public decimal CanThu { get { return Math.Max(0, TongTien - TienCoc); } }
        public decimal CocDu { get { return Math.Max(0, TienCoc - TongTien); } }
        public List<MonThanhToanDTO> DanhSachMon { get; set; } = new List<MonThanhToanDTO>();
    }
    public class GiaoDichThanhToanDTO
    {
        public Guid MaGiaoDich { get; set; }
        public int MaHoaDon { get; set; }
        public decimal SoTien { get; set; }
        public DateTime HetHan { get; set; }
        public string TrangThai { get; set; }
        public DateTime? ThoiDiemKetQua { get; set; }
        public string ChuKy { get; set; }
    }
}
