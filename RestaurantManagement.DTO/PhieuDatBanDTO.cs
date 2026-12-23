using System;

namespace RestaurantManagement.DTO
{
    public class PhieuDatBanDTO
    {
        public int MaPhieu { get; set; }
        public int? MaBan { get; set; }
        public string TrangThai { get; set; }
        public string TenKhach { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime GioHen { get; set; }
        public int SoKhach { get; set; }
        public string TenBan { get; set; }
        public string GhiChu { get; set; }
    }
}
