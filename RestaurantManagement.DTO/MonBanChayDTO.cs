namespace RestaurantManagement.DTO
{
    // Một dòng của báo cáo Món bán chạy.
    public class MonBanChayDTO
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; }
        public string TenNhom { get; set; }
        public int SoLuong { get; set; }
        public decimal DoanhThu { get; set; }
    }
}
