using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class BanAnBLL
    {
        private readonly BanAnDAL dal = new BanAnDAL();

        public List<BanAnDTO> LayDanhSachBan()
        {
            return dal.LayDanhSachBan();
        }

        public List<KeyValuePair<int, string>> LayKhuVuc() { return dal.LayKhuVuc(); }

        public bool LuuBan(BanAnDTO ban)
        {
            ban.TenBan = ban.TenBan.Trim();
            if (ban.TenBan.Length == 0 || ban.TenBan.Length > 60 || ban.SucChua < 1 || ban.MaKhuVuc < 1)
                throw new System.ArgumentException("Nhập tên bàn, sức chứa dương và chọn khu vực.");
            return dal.LuuBan(ban);
        }

        public bool XoaBan(int maBan) { return dal.XoaBan(maBan); }
    }
}
