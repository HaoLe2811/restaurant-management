using System;
using System.Collections.Generic;
using System.ComponentModel;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class DatBanBLL
    {
        private readonly PhienDangNhap phien;
        public DatBanBLL() { }
        public DatBanBLL(PhienDangNhap phien) { this.phien = phien; }
        private readonly BindingList<PhieuDatBanDTO> danhSachPhieu = new BindingList<PhieuDatBanDTO>();

        public BindingList<PhieuDatBanDTO> DanhSachPhieu
        {
            get { return danhSachPhieu; }
        }

        public string DatBan(string tenKhach, string soDienThoai, DateTime gioHen, int soKhach, BanAnDTO ban)
        {
            if (phien == null) return "Vui lòng đăng nhập.";
            phien.KiemTra("Phục vụ", "Quản lý");
            if (string.IsNullOrWhiteSpace(tenKhach) || string.IsNullOrWhiteSpace(soDienThoai))
                return "Vui lòng nhập tên khách và số điện thoại.";

            if (gioHen <= DateTime.Now)
                return "Giờ hẹn phải sau thời điểm hiện tại.";

            if (ban == null || soKhach < 1 || soKhach > ban.SucChua)
                return "Vui lòng chọn bàn đủ chỗ.";

            // Bản thử giữ mỗi bàn trong hai giờ kể từ giờ hẹn.
            foreach (PhieuDatBanDTO phieu in danhSachPhieu)
            {
                if (phieu.TenBan == ban.TenBan &&
                    gioHen < phieu.GioHen.AddHours(2) &&
                    phieu.GioHen < gioHen.AddHours(2))
                    return "Bàn đã có lượt đặt trùng giờ. Hãy chọn bàn hoặc giờ khác.";
            }

            danhSachPhieu.Add(new PhieuDatBanDTO
            {
                TenKhach = tenKhach.Trim(),
                SoDienThoai = soDienThoai.Trim(),
                GioHen = gioHen,
                SoKhach = soKhach,
                TenBan = ban.TenBan
            });
            return null;
        }
    }
}
