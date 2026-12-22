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
            var danhSach = dal.LayDanhSachBan();
            // Bàn trống có khách hẹn thì hiện Đã đặt, giống màn hình Gọi món.
            new GoiMonBLL(phien).DanhDauBanDaDat(danhSach);
            return danhSach;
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

        public string XacNhanDaDon(int maBan)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            return dal.XacNhanDaDon(maBan)
                ?? throw new System.InvalidOperationException("Bàn không còn ở trạng thái Chờ dọn hoặc vẫn có đơn đang mở.");
        }

        public string TraBan(int maBan)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            return dal.TraBan(maBan)
                ?? throw new System.InvalidOperationException("Bàn đang có đơn gọi món. Hãy thanh toán thay vì trả bàn.");
        }
        public bool XoaBan(int maBan) {
            phien.KiemTra("Quản lý");
            return dal.XoaBan(maBan);
        }
    }
}
