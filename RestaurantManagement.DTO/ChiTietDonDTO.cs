namespace RestaurantManagement.DTO
{
    public class ChiTietDonDTO
    {
        public int MaChiTiet { get; set; }
        public int MaDon { get; set; }
        public int MaMon { get; set; }
        public string TenMon { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaLucGoi { get; set; }
        public string GhiChu { get; set; }
        public string TrangThaiMon { get; set; }
        public string LyDoTuChoi { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGiaLucGoi; } }
    }
}
