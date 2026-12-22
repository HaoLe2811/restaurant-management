using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class DatBanBLL
    {
        private readonly PhienDangNhap phien;
        private readonly DatBanDAL dal = new DatBanDAL();

        public DatBanBLL(PhienDangNhap phien)
        {
            this.phien = phien;
        }

        public List<PhieuDatBanDTO> LayDanhSach()
        {
            // Thu ngân chỉ được tra cứu, các thao tác ghi bên dưới vẫn không được.
            phien.KiemTra("Phục vụ", "Quản lý", "Thu ngân");
            return dal.LayDanhSach();
        }

        public string DatBan(string tenKhach, string soDienThoai, DateTime gioHen, int soKhach, BanAnDTO ban, string ghiChu = "")
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            if (string.IsNullOrWhiteSpace(tenKhach) || string.IsNullOrWhiteSpace(soDienThoai))
                return "Vui lòng nhập tên khách và số điện thoại.";
            if (tenKhach.Trim().Length > 80 || soDienThoai.Trim().Length > 25)
                return "Tên khách tối đa 80 ký tự và số điện thoại tối đa 25 ký tự.";
            if (ghiChu.Trim().Length > 250)
                return "Ghi chú tối đa 250 ký tự.";
            if (gioHen <= DateTime.Now)
                return "Giờ hẹn phải sau thời điểm hiện tại.";
            if (ban == null || soKhach < 1 || soKhach > ban.SucChua)
                return "Vui lòng chọn bàn đủ chỗ.";

            dal.Luu(new PhieuDatBanDTO
            {
                MaBan = ban.MaBan,
                TenKhach = tenKhach.Trim(),
                SoDienThoai = soDienThoai.Trim(),
                GioHen = gioHen,
                SoKhach = soKhach,
                GhiChu = ghiChu.Trim()
            });
            return null;
        }

        public void XacNhanPhieu(PhieuDatBanDTO phieu, BanAnDTO ban)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            if (phieu == null || phieu.TrangThai != "Chờ xác nhận")
                throw new InvalidOperationException("Hãy chọn phiếu đang chờ xác nhận.");
            if (ban == null || ban.SucChua < phieu.SoKhach)
                throw new InvalidOperationException("Hãy chọn bàn đủ chỗ cho phiếu.");
            dal.XacNhanPhieu(phieu.MaPhieu, ban.MaBan);
        }

        public void HuyPhieu(PhieuDatBanDTO phieu)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            if (phieu == null || (phieu.TrangThai != "Chờ xác nhận" && phieu.TrangThai != "Đã đặt"))
                throw new InvalidOperationException("Chỉ hủy được phiếu chờ xác nhận hoặc đã đặt.");
            dal.DongPhieu(phieu.MaPhieu, "Đã hủy");
        }

        public void DanhDauKhongDen(PhieuDatBanDTO phieu)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            if (phieu == null || phieu.TrangThai != "Đã đặt")
                throw new InvalidOperationException("Hãy chọn một phiếu đang ở trạng thái Đã đặt.");
            if (phieu.GioHen > DateTime.Now)
                throw new InvalidOperationException("Chưa đến giờ hẹn nên chưa thể đánh dấu Không đến.");
            dal.DongPhieu(phieu.MaPhieu, "Không đến");
        }

        public void NhanBan(PhieuDatBanDTO phieuDat)
        {
            phien.KiemTra("Phục vụ", "Quản lý");
            if (phieuDat == null || !phieuDat.MaBan.HasValue || phieuDat.TrangThai != "Đã đặt")
                throw new InvalidOperationException("Hãy chọn một phiếu đang ở trạng thái Đã đặt.");
            if (phieuDat.GioHen.Date != DateTime.Today)
                throw new InvalidOperationException("Phiếu hẹn ngày " + phieuDat.GioHen.ToString("dd/MM/yyyy") + ". Chỉ nhận bàn trong ngày hẹn.");
            dal.NhanBan(phieuDat.MaPhieu, phieuDat.MaBan.Value);
        }
    }
}
