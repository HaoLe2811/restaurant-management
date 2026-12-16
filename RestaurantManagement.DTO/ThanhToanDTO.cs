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
        public decimal ThanhTien { get { return TrangThai == "Đã phục vụ" ? SoLuong * DonGia : 0; } }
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
