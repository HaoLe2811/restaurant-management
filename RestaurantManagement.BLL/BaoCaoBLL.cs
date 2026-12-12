using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class BaoCaoBLL
    {
        private readonly PhienDangNhap phien;
        private readonly BaoCaoDAL baoCaoDAL = new BaoCaoDAL();

        public BaoCaoBLL(PhienDangNhap phien)
        {
            this.phien = phien;
        }

        public List<DoanhThuTheoNgayDTO> LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            phien.KiemTra("Quản lý");
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");

            return baoCaoDAL.LayDoanhThuTheoNgay(tuNgay.Date, denNgay.Date);
        }

        public List<ThuTienTheoThuNganDTO> LayThuTienTheoThuNgan(DateTime tuNgay, DateTime denNgay, int maThuNgan = 0)
        {
            phien.KiemTra("Quản lý");
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");

            return baoCaoDAL.LayThuTienTheoThuNgan(tuNgay.Date, denNgay.Date, maThuNgan);
        }

        public List<MonBanChayDTO> LayMonBanChay(DateTime tuNgay, DateTime denNgay, int maNhomMon = 0)
        {
            phien.KiemTra("Quản lý");
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");

            return baoCaoDAL.LayMonBanChay(tuNgay.Date, denNgay.Date, maNhomMon);
        }

        public List<BaoCaoDatBanDTO> LayDatBan(DateTime tuNgay, DateTime denNgay)
        {
            phien.KiemTra("Quản lý");
            if (tuNgay.Date > denNgay.Date) throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
            return baoCaoDAL.LayDatBan(tuNgay.Date, denNgay.Date);
        }
    }
}
