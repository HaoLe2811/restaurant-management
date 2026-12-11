using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class LuotPhucVuBLL
    {
        private readonly LuotPhucVuDAL dal = new LuotPhucVuDAL();

        public List<LuotPhucVuDTO> LayBaoCao(DateTime tuNgay, DateTime denNgay, int? maKhuVuc)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày không được sau đến ngày.");
            return dal.LayBaoCao(tuNgay.Date, denNgay.Date.AddDays(1), maKhuVuc);
        }
    }
}
