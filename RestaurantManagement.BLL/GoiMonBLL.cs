using System;
using System.Collections.Generic;
using System.Linq;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class GoiMonBLL
    {
        private readonly PhienDangNhap phien;
        private readonly GoiMonDAL dal = new GoiMonDAL();
        public GoiMonBLL(PhienDangNhap phien) { this.phien = phien; }
        private void QuyenGhi()
        {
            if (phien == null) throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            phien.KiemTra("Phục vụ");
        }
        private void QuyenDoc()
        {
            if (phien == null) throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            phien.KiemTra("Phục vụ", "Thu ngân");
        }
        public List<BanAnDTO> LayBan() { QuyenDoc(); return new BanAnDAL().LayDanhSachBan().Where(b => b.TrangThai == "Đang phục vụ").ToList(); }
        public List<MonAnDTO> LayMon() { QuyenDoc(); return dal.LayMon(); }
        public DonGoiMonDTO MoDon(int maBan) { QuyenGhi(); return dal.MoDon(maBan, phien.TaiKhoan.MaTaiKhoan); }
        public DonGoiMonDTO LayDon(int maDon) { QuyenDoc(); return dal.LayDon(maDon); }
        public List<ChiTietDonDTO> LayChiTiet(int maDon) { QuyenDoc(); return dal.LayChiTiet(maDon); }
        public void GuiBep(int maDon, IList<ChiTietDonDTO> luot)
        {
            QuyenGhi();
            if (luot == null || luot.Count == 0) throw new InvalidOperationException("Chưa chọn món để gửi bếp.");
            foreach (var dong in luot)
            {
                if (dong == null || dong.MaMon <= 0 || dong.SoLuong <= 0 || (dong.GhiChu ?? "").Length > 250)
                    throw new InvalidOperationException("Chọn món hợp lệ, số lượng nguyên dương và ghi chú tối đa 250 ký tự.");
            }
            dal.GuiBep(maDon, luot);
        }
        public void SuaSoLuong(int maDon, int maChiTiet, int soLuong)
        {
            QuyenGhi();
            if (soLuong <= 0) throw new InvalidOperationException("Số lượng phải là số nguyên dương.");
            dal.SuaSoLuong(maDon, maChiTiet, soLuong);
        }
        public void HuyMon(int maDon, int maChiTiet) { QuyenGhi(); dal.HuyMon(maDon, maChiTiet); }
        public void XacNhanPhucVu(int maDon, int maChiTiet) { QuyenGhi(); dal.XacNhanPhucVu(maDon, maChiTiet); }
        public decimal TongTamTinh(IEnumerable<ChiTietDonDTO> ds)
        { QuyenDoc(); return ds.Where(c => c.TrangThaiMon != "Đã hủy" && c.TrangThaiMon != "Bị từ chối").Sum(c => c.ThanhTien); }
    }
}
