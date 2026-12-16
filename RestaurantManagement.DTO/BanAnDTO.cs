namespace RestaurantManagement.DTO
{
    public class BanAnDTO
    {
        public int MaBan { get; set; }
        public int MaKhuVuc { get; set; }
        public string TenKhuVuc { get; set; }
        public string TenBan { get; set; }
        // Mã hiển thị theo số bàn. Các liên kết dữ liệu luôn dùng MaBan.
        public string MaHienThi
        {
            get
            {
                string ten = (TenBan ?? "").Trim();
                if (ten.StartsWith("Bàn ", System.StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(ten.Substring(4), out int so)
                    && so > 0 && ten.Substring(4) == so.ToString("D2"))
                    return "B" + so.ToString("D3");

                return "BK" + MaBan.ToString("D3");
            }
        }

        public int SucChua { get; set; }
        public string TrangThai { get; set; }
    }
}
