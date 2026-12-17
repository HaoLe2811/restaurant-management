using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
        private readonly PhienDangNhap phien;
        public TaiKhoanBLL()
        {
        }
        public TaiKhoanBLL(PhienDangNhap phien)
        {
            this.phien = phien;
        }

        private void KiemTraQuyenQuanLy()
        {
            if (phien == null)
                throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            phien.KiemTra("Quản lý");
        }
        public bool CoTaiKhoan()
        {
            return taiKhoanDAL.CoTaiKhoan();
        }

        // Bước 1: tìm tài khoản. Bước 2: kiểm tra mật khẩu. Bước 3: tạo phiên đăng nhập.
        public PhienDangNhap DangNhap(string ten, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrEmpty(matKhau))
            {
                throw new InvalidOperationException("Vui lòng nhập tên đăng nhập và mật khẩu.");
            }
            if (ten.Trim().Length > 50 || Encoding.UTF8.GetByteCount(matKhau) > 72)
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc mật khẩu quá dài.");
            }

            // out trả thêm chuỗi mật khẩu đã băm từ DAL, không phải mật khẩu gốc.
            string matKhauBam;
            TaiKhoanDTO taiKhoan = taiKhoanDAL.Tim(ten.Trim(), out matKhauBam);
            if (taiKhoan == null)
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc mật khẩu không đúng.");
            }
            if (!taiKhoan.DangHoatDong)
            {
                throw new InvalidOperationException("Tài khoản đang bị khóa.");
            }

            bool dungMatKhau;
            try
            {
                dungMatKhau = BCrypt.Net.BCrypt.Verify(matKhau, matKhauBam);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                throw new InvalidOperationException("Mật khẩu lưu trong database không hợp lệ. Hãy nhờ Quản lý đặt lại.");
            }
            if (!dungMatKhau)
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            PhienDangNhap phienMoi = new PhienDangNhap(taiKhoan);
            return phienMoi;
        }

        public void TaoQuanLyDauTien(string ten, string hoTen, string matKhau)
        {
            KiemTraThongTin(ten, hoTen, "", "Quản lý");
            KiemTraMatKhau(matKhau);
            taiKhoanDAL.TaoQuanLyDauTien(ten.Trim(), hoTen.Trim(), BamMatKhau(matKhau));
        }

        public List<TaiKhoanDTO> LayDanhSach()
        {
            KiemTraQuyenQuanLy();
            return taiKhoanDAL.LayDanhSach();
        }

        public void Luu(TaiKhoanDTO taiKhoan, string matKhau = null)
        {
            KiemTraQuyenQuanLy();
            KiemTraThongTin(taiKhoan.TenDangNhap, taiKhoan.HoTen, taiKhoan.LienHe, taiKhoan.TenVaiTro);
            if (taiKhoan.MaTaiKhoan == phien.Ma && taiKhoan.TenVaiTro != "Quản lý")
                throw new InvalidOperationException("Không được tự bỏ quyền Quản lý của mình.");
            // Mã bằng 0 là tạo mới; mã khác 0 là sửa tài khoản có sẵn.
            string matKhauBam = null;
            if (taiKhoan.MaTaiKhoan == 0)
            {
                KiemTraMatKhau(matKhau);
                matKhauBam = BamMatKhau(matKhau);
            }
            taiKhoanDAL.Luu(taiKhoan, matKhauBam);
        }

        public void DatHoatDong(int ma, bool hoatDong)
        {
            KiemTraQuyenQuanLy();
            if (ma == phien.Ma)
                throw new InvalidOperationException("Không được tự khóa tài khoản đang đăng nhập.");
            taiKhoanDAL.DatHoatDong(ma, hoatDong);
        }

        public string DatLaiMatKhau(int ma)
        {
            KiemTraQuyenQuanLy();
            string matKhauTam = TaoMatKhauTam();
            taiKhoanDAL.DatMatKhau(ma, BamMatKhau(matKhauTam), true);
            return matKhauTam;
        }

        public void DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhan)
        {
            if (phien == null)
                throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            KiemTraMatKhau(matKhauMoi);
            if (matKhauMoi != xacNhan)
                throw new InvalidOperationException("Hai lần nhập mật khẩu mới không trùng nhau.");
            if (matKhauCu == matKhauMoi)
                throw new InvalidOperationException("Mật khẩu mới phải khác mật khẩu hiện tại.");
            var taiKhoan = taiKhoanDAL.TimTheoMa(phien.Ma);
            if (taiKhoan == null || !taiKhoan.DangHoatDong)
                throw new UnauthorizedAccessException("Tài khoản đã bị khóa.");
            string matKhauBam;
            taiKhoanDAL.Tim(taiKhoan.TenDangNhap, out matKhauBam);
            if (matKhauCu == null || Encoding.UTF8.GetByteCount(matKhauCu) > 72 || !BCrypt.Net.BCrypt.Verify(matKhauCu, matKhauBam))
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
            taiKhoanDAL.DatMatKhau(taiKhoan.MaTaiKhoan, BamMatKhau(matKhauMoi), false, matKhauBam);
        }

        private static void KiemTraThongTin(string ten, string hoTen, string lienHe, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 50 ||
                string.IsNullOrWhiteSpace(hoTen) || hoTen.Trim().Length > 100 || (lienHe ?? "").Length > 100)
                throw new InvalidOperationException("Nhập tên đăng nhập (tối đa 50), họ tên và liên hệ (tối đa 100 ký tự).");
            if (vaiTro != "Quản lý" && vaiTro != "Phục vụ" && vaiTro != "Thu ngân" && vaiTro != "Bếp")
                throw new InvalidOperationException("Vai trò không hợp lệ.");
        }

        private static void KiemTraMatKhau(string matKhau)
        {
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 8 || Encoding.UTF8.GetByteCount(matKhau) > 72)
                throw new InvalidOperationException("Mật khẩu cần ít nhất 8 ký tự và tối đa 72 byte UTF-8.");
        }
        private static string BamMatKhau(string matKhau)
        {
            return BCrypt.Net.BCrypt.HashPassword(matKhau, 12);
        }
        private static string TaoMatKhauTam()
        {
            var ma = new StringBuilder(10);
            var bytes = new byte[10];
            using (var rng = RandomNumberGenerator.Create())
            {
                while (ma.Length < 10)
                {
                    rng.GetBytes(bytes);
                    foreach (byte b in bytes)
                    {
                        // 0 đến 249 cho mỗi chữ số cùng xác suất.
                        if (b >= 250) continue;
                        ma.Append((char)('0' + b % 10));
                        if (ma.Length == 10) break;
                    }
                }
            }
            return ma.ToString();
        }
    }
}
