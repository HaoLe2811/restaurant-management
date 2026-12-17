using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class GoiMonBLL
    {
        private readonly PhienDangNhap phien;
        private readonly GoiMonDAL goiMonDAL = new GoiMonDAL();
        public GoiMonBLL(PhienDangNhap phien)
        {
            this.phien = phien;
        }
        private void QuyenGhi()
        {
            if (phien == null)
                throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            phien.KiemTra("Phục vụ", "Quản lý");
        }
        private void QuyenDoc()
        {
            if (phien == null)
                throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            phien.KiemTra("Phục vụ", "Thu ngân", "Quản lý");
        }
        // Màn hình gọi món hiện tất cả bàn theo khu vực.
        public List<BanAnDTO> LayTatCaBan()
        {
            QuyenDoc();
            return new BanAnDAL().LayDanhSachBan();
        }
        // Database không đổi trạng thái bàn lúc khách đặt, nên phải xét các phiếu đặt:
        // bàn đang trống mà có phiếu còn hiệu lực thì hiện là Đã đặt.
        // Trả về giờ hẹn sớm nhất của từng bàn.
        public Dictionary<int, DateTime> DanhDauBanDaDat(List<BanAnDTO> danhSach)
        {
            QuyenDoc();
            var gioDat = new Dictionary<int, DateTime>();
            foreach (PhieuDatBanDTO phieu in new DatBanDAL().LayDanhSach())
            {
                if (!PhieuConHieuLuc(phieu)) continue;
                int maBan = phieu.MaBan.Value;
                if (!gioDat.ContainsKey(maBan) || phieu.GioHen < gioDat[maBan])
                    gioDat[maBan] = phieu.GioHen;
            }
            foreach (BanAnDTO ban in danhSach)
            {
                if (ban.TrangThai == "Sẵn sàng" && gioDat.ContainsKey(ban.MaBan))
                    ban.TrangThai = "Đã đặt";
            }
            return gioDat;
        }
        private bool PhieuConHieuLuc(PhieuDatBanDTO phieu)
        {
            DateTime bayGio = DateTime.Now;
            bool daGiuBan = phieu.TrangThai == "Đã đặt" && phieu.MaBan.HasValue;
            bool chuaTreQua15Phut = phieu.GioHen >= bayGio.AddMinutes(-15);
            bool homNayHoacSapToi = phieu.GioHen.Date == bayGio.Date || phieu.GioHen < bayGio.AddHours(2);
            return daGiuBan && chuaTreQua15Phut && homNayHoacSapToi;
        }
        public List<BanAnDTO> LayBanDeMoDon()
        {
            QuyenGhi();
            return new BanAnDAL().LayDanhSachBan()
                .FindAll(ban => ban.TrangThai == "Đang phục vụ" || ban.TrangThai == "Sẵn sàng");
        }

        public DonGoiMonDTO MoLuotMoi(int maBan, int soKhach, string tenKhach = null)
        {
            QuyenGhi();
            if (soKhach < 1) throw new ArgumentException("Số khách phải lớn hơn 0.");
            tenKhach = tenKhach?.Trim();
            if (tenKhach?.Length > 80) throw new ArgumentException("Tên khách tối đa 80 ký tự.");
            return goiMonDAL.MoDon(maBan, phien.Ma, soKhach, tenKhach);
        }

        public List<MonAnDTO> LayMon()
        {
            QuyenDoc();
            return goiMonDAL.LayMon();
        }
        public DonGoiMonDTO MoDon(int maBan)
        {
            QuyenGhi();
            return goiMonDAL.MoDon(maBan, phien.TaiKhoan.MaTaiKhoan);
        }
        public DonGoiMonDTO TimDonMo(int maBan)
        {
            QuyenDoc();
            return goiMonDAL.TimDonMo(maBan);
        }

        public DonGoiMonDTO LayDon(int maDon)
        {
            QuyenDoc();
            return goiMonDAL.LayDon(maDon);
        }
        public List<ChiTietDonDTO> LayChiTiet(int maDon)
        {
            QuyenDoc();
            return goiMonDAL.LayChiTiet(maDon);
        }
        public void GuiBep(int maDon, IList<ChiTietDonDTO> luot)
        {
            QuyenGhi();
            if (luot == null || luot.Count == 0)
                throw new InvalidOperationException("Chưa chọn món để gửi bếp.");
            foreach (var dong in luot)
            {
                if (dong == null || dong.MaMon <= 0 || dong.SoLuong <= 0 || (dong.GhiChu ?? "").Length > 250)
                    throw new InvalidOperationException("Chọn món hợp lệ, số lượng nguyên dương và ghi chú tối đa 250 ký tự.");
            }
            goiMonDAL.GuiBep(maDon, luot);
        }
        public void SuaSoLuong(int maDon, int maChiTiet, int soLuong)
        {
            QuyenGhi();
            if (soLuong <= 0)
                throw new InvalidOperationException("Số lượng phải là số nguyên dương.");
            goiMonDAL.SuaSoLuong(maDon, maChiTiet, soLuong);
        }
        public void HuyMon(int maDon, int maChiTiet)
        {
            QuyenGhi();
            goiMonDAL.HuyMon(maDon, maChiTiet);
        }
        public void XacNhanPhucVu(int maDon, int maChiTiet)
        {
            QuyenGhi();
            goiMonDAL.XacNhanPhucVu(maDon, maChiTiet);
        }
        public decimal TongTamTinh(IEnumerable<ChiTietDonDTO> ds)
        {
            QuyenDoc();
            decimal tongTien = 0;
            foreach (ChiTietDonDTO chiTiet in ds)
            {
                if (chiTiet.TrangThaiMon != "Đã hủy" && chiTiet.TrangThaiMon != "Bị từ chối")
                {
                    tongTien = tongTien + chiTiet.ThanhTien;
                }
            }
            return tongTien;
        }
    }
}
