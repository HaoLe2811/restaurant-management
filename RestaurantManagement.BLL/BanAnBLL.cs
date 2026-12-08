using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class BanAnBLL
    {
        private readonly PhienDangNhap phien;
        public BanAnBLL() { }
        public BanAnBLL(PhienDangNhap phien) { this.phien = phien; }
        public List<BanAnDTO> LayDanhSachBan()
        {
            if (phien == null) throw new System.UnauthorizedAccessException("Vui lòng đăng nhập.");
            phien.KiemTra("Quản lý", "Phục vụ", "Thu ngân");
            return new BanAnDAL().LayDanhSachBan();
        }
    }
}
