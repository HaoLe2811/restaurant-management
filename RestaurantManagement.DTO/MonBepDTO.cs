using System;

namespace RestaurantManagement.DTO
{
    public class MonBepDTO
    {
        public int MaChiTiet { get; set; }
        public DateTime ThoiDiemGuiBep { get; set; }
        public string TenBan { get; set; }
        public string TenMon { get; set; }
        public int SoLuong { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiMon { get; set; }
    }
}
