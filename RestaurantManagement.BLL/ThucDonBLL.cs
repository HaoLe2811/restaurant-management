using System;
using System.Collections.Generic;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class ThucDonBLL
    {
        private static readonly HashSet<string> TrangThaiHopLe = new HashSet<string>
        {
            "Đang bán",
            "Tạm hết",
            "Ngừng bán"
        };

        private readonly ThucDonDAL dal = new ThucDonDAL();
        private readonly PhienDangNhap phien;

        public ThucDonBLL(PhienDangNhap phien)
        {
            this.phien = phien;
        }

        public List<NhomMonDTO> LayDanhSachNhomMon()
        {
            phien.KiemTra("Quản lý");
            return dal.LayDanhSachNhomMon();
        }

        public string ThemNhomMon(string tenNhom, bool laNuocUong)
        {
            phien.KiemTra("Quản lý");
            if (string.IsNullOrWhiteSpace(tenNhom))
                return "Tên nhóm món không được để trống.";

            string tenSach = tenNhom.Trim();
            if (dal.KiemTraTenNhomTonTai(tenSach))
                return "Tên nhóm món đã tồn tại.";

            dal.ThemNhomMon(tenSach, laNuocUong);
            return string.Empty;
        }

        public string SuaNhomMon(int maNhomMon, string tenNhom, bool laNuocUong)
        {
            phien.KiemTra("Quản lý");
            if (maNhomMon <= 0)
                return "Vui lòng chọn nhóm món cần sửa.";
            if (string.IsNullOrWhiteSpace(tenNhom))
                return "Tên nhóm món không được để trống.";

            string tenSach = tenNhom.Trim();
            if (dal.KiemTraTenNhomTonTai(tenSach, maNhomMon))
                return "Tên nhóm món đã tồn tại.";

            dal.SuaNhomMon(maNhomMon, tenSach, laNuocUong);
            return string.Empty;
        }

        public string XoaNhomMon(int maNhomMon)
        {
            phien.KiemTra("Quản lý");
            if (maNhomMon <= 0)
                return "Vui lòng chọn nhóm món cần xóa.";

            if (dal.DemSoMonTrongNhom(maNhomMon) > 0)
                return "Nhóm đang có món, vui lòng chuyển món sang nhóm khác trước khi xóa.";

            dal.XoaNhomMon(maNhomMon);
            return string.Empty;
        }

        public List<MonAnDTO> LayDanhSachMonAn(string tuKhoa = null, int? maNhomMon = null)
        {
            phien.KiemTra("Quản lý");
            return dal.LayDanhSachMonAn(tuKhoa, maNhomMon);
        }

        public string ThemMonAn(MonAnDTO mon)
        {
            phien.KiemTra("Quản lý");
            string loi = KiemTraMonAn(mon, kiemTraMaMon: false);
            if (!string.IsNullOrEmpty(loi))
                return loi;

            mon.TenMon = mon.TenMon.Trim();
            if (dal.KiemTraTenMonTonTai(mon))
                return "Nhóm này đã có món " + mon.TenMon + ".";
            dal.ThemMonAn(mon);
            return string.Empty;
        }

        public string SuaMonAn(MonAnDTO mon)
        {
            phien.KiemTra("Quản lý");
            string loi = KiemTraMonAn(mon, kiemTraMaMon: true);
            if (!string.IsNullOrEmpty(loi))
                return loi;

            mon.TenMon = mon.TenMon.Trim();
            if (dal.KiemTraTenMonTonTai(mon))
                return "Nhóm này đã có món " + mon.TenMon + ".";
            dal.SuaMonAn(mon);
            return string.Empty;
        }

        public string XoaHoacNgungBanMon(int maMon, out bool daChuyenNgungBan)
        {
            phien.KiemTra("Quản lý");
            daChuyenNgungBan = false;
            if (maMon <= 0)
                return "Vui lòng chọn món ăn cần xóa.";

            if (dal.KiemTraMonDaCoTrongDon(maMon))
            {
                dal.CapNhatTinhTrangBan(maMon, "Ngừng bán");
                daChuyenNgungBan = true;
                return string.Empty;
            }

            dal.XoaMonAn(maMon);
            return string.Empty;
        }

        private static string KiemTraMonAn(MonAnDTO mon, bool kiemTraMaMon)
        {
            if (mon == null)
                return "Dữ liệu món ăn không hợp lệ.";
            if (kiemTraMaMon && mon.MaMon <= 0)
                return "Vui lòng chọn món ăn cần sửa.";
            if (string.IsNullOrWhiteSpace(mon.TenMon))
                return "Tên món ăn không được để trống.";
            if (mon.MaNhomMon <= 0)
                return "Vui lòng chọn nhóm món.";
            if (mon.GiaBan < 0)
                return "Giá bán không được âm.";
            if (!TrangThaiHopLe.Contains(mon.TinhTrangBan))
                return "Tình trạng bán không hợp lệ.";

            return string.Empty;
        }
    }
}
