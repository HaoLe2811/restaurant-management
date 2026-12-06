using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class BanAnBLL
    {
        public List<BanAnDTO> LayDanhSachBan()
        {
            return new BanAnDAL().LayDanhSachBan();
        }
    }
}
