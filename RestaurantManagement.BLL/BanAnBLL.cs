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

        public bool LuuKhuVuc(int maKhuVuc, string tenKhuVuc)
        {
            phien.KiemTra("Quản lý");
            tenKhuVuc = (tenKhuVuc ?? "").Trim();
            if (tenKhuVuc.Length == 0 || tenKhuVuc.Length > 60)
                throw new System.ArgumentException("Tên khu vực phải có từ 1 đến 60 ký tự.");

            return dal.LuuKhuVuc(maKhuVuc, tenKhuVuc);
        }

        public bool XoaKhuVuc(int maKhuVuc)
        {
            phien.KiemTra("Quản lý");
            return dal.XoaKhuVuc(maKhuVuc);
        }

        public bool LuuBan(BanAnDTO ban)
        {
            phien.KiemTra("Quản lý");
            ban.TenBan = ban.TenBan.Trim();
            if (ban.TenBan.Length == 0 || ban.TenBan.Length > 60 || ban.SucChua < 1 || ban.MaKhuVuc < 1)
                throw new System.ArgumentException("Nhập tên bàn, sức chứa dương và chọn khu vực.");
            return dal.LuuBan(ban);
        }

        public void NhanKhachVangLai(int maBan, int soKhach)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            if (soKhach < 1)
                throw new System.ArgumentException("Số khách phải lớn hơn 0.");
            if (!dal.NhanKhachVangLai(maBan, soKhach))
                throw new System.InvalidOperationException("Bàn không còn sẵn sàng, không đủ chỗ hoặc có lịch đặt gần giờ hiện tại. Hãy chọn bàn khác.");
        }

        public bool XoaBan(int maBan) {
            phien.KiemTra("Quản lý");
            return dal.XoaBan(maBan);
        }
    }
}
