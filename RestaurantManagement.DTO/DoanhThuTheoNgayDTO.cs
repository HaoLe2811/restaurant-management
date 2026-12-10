using System;

namespace RestaurantManagement.DTO
{
    public class DoanhThuTheoNgayDTO
    {
        public DateTime Ngay { get; set; }
        public int MaHoaDon { get; set; }
        public DateTime ThoiDiemThanhToan { get; set; }
        public string TenBan { get; set; }
        public decimal TongTien { get; set; }
    }
}
