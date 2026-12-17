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

        public bool BatDau(MonBepDTO mon)
        {
            phien.KiemTra("Quản lý", "Bếp");
            KiemTra(mon, "Đã gửi bếp");
            return bep.BatDau(mon);
        }

        public bool HoanThanh(MonBepDTO mon)
        {
            phien.KiemTra("Quản lý", "Bếp");
            KiemTra(mon, "Đang chế biến");
            return bep.HoanThanh(mon);
        }

        private void KiemTra(MonBepDTO mon, string trangThai)
        {
            if (mon == null || mon.TrangThaiMon != trangThai)
                throw new InvalidOperationException("Chọn món có trạng thái " + trangThai + ".");
        }
    }
}
