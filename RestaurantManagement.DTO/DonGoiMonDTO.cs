using System;
namespace RestaurantManagement.DTO
{
    public class DonGoiMonDTO
    {
        public string TenKhach { get; set; }
        public int MaDon { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public int MaNguoiMoDon { get; set; }
        public DateTime ThoiDiemMo { get; set; }
        public DateTime? ThoiDiemDong { get; set; }
    }
}
