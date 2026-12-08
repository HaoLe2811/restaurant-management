using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class BanAnBLL
    {
        private readonly BanAnDAL dal = new BanAnDAL();

        private readonly PhienDangNhap phien;

        public BanAnBLL(PhienDangNhap phien)
        {
            this.phien = phien;
        }

        public List<BanAnDTO> LayDanhSachBan()
        {
            phien.KiemTra("Quản lý", "Phục vụ", "Thu ngân");
            return dal.LayDanhSachBan();
        }

        public List<KeyValuePair<int, string>> LayKhuVuc() { return dal.LayKhuVuc(); }

        public bool LuuBan(BanAnDTO ban)
        {
            phien.KiemTra("Quản lý");
            ban.TenBan = ban.TenBan.Trim();
            if (ban.TenBan.Length == 0 || ban.TenBan.Length > 60 || ban.SucChua < 1 || ban.MaKhuVuc < 1)
                throw new System.ArgumentException("Nhập tên bàn, sức chứa dương và chọn khu vực.");
            return dal.LuuBan(ban);
        }

        public bool XoaBan(int maBan) {
            phien.KiemTra("Quản lý");
            return dal.XoaBan(maBan);
        }
    }
}
