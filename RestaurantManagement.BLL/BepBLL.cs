using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class BepBLL
    {
        private readonly BepDAL bep = new BepDAL();

        private readonly PhienDangNhap phien;

        public BepBLL(PhienDangNhap phien)
        {
            this.phien = phien ?? throw new ArgumentNullException(nameof(phien));
        }

        public List<MonBepDTO> LayDanhSach()
        {
            phien.KiemTra("Quản lý", "Bếp");
            return bep.LayDanhSach();
        }

        public List<MonBepDTO> LayMonSanSang()
        {
            phien.KiemTra("Quản lý", "Phục vụ");
            return bep.LayMonSanSang();
        }

        public bool HoanThanh(MonBepDTO mon)
        {
            phien.KiemTra("Quản lý", "Bếp");
            if (mon == null || (mon.TrangThaiMon != "Đã gửi bếp" && mon.TrangThaiMon != "Đang chế biến"))
                throw new InvalidOperationException("Món này không còn chờ chế biến.");
            return bep.HoanThanh(mon);
        }

        public bool TraDon(MonBepDTO mon)
        {
            phien.KiemTra("Quản lý", "Bếp");
            return bep.TraDon(mon);
        }
    }
}
