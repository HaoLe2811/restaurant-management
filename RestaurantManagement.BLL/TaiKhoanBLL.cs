using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    public class TaiKhoanBLL
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();
        private readonly PhienDangNhap phien;
        // Giới hạn thử sai trong tiến trình desktop, không ghi mật khẩu vào log.
        private static int soLanSai;
        private static DateTime thuLaiSau;
        private static readonly object khoa = new object();
        public TaiKhoanBLL() { }
        public TaiKhoanBLL(PhienDangNhap phien) { this.phien = phien; }

        private void QuanLy() { if (phien == null) throw new UnauthorizedAccessException("Vui lòng đăng nhập."); phien.KiemTra("Quản lý"); }
        public bool CoTaiKhoan() { return dal.CoTaiKhoan(); }

        public PhienDangNhap DangNhap(string ten, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 50 || string.IsNullOrEmpty(matKhau))
                throw new InvalidOperationException("Vui lòng nhập tên đăng nhập (tối đa 50 ký tự) và mật khẩu.");
            lock (khoa)
            {
                if (DateTime.UtcNow < thuLaiSau) throw new InvalidOperationException("Bạn đã thử quá nhiều lần. Vui lòng chờ một phút.");
                string bam;
                var tk = dal.Tim((ten ?? "").Trim(), out bam);
                bool dung = false;
                if (tk != null && matKhau != null && Encoding.UTF8.GetByteCount(matKhau) <= 72)
                {
                    try { dung = BCrypt.Net.BCrypt.Verify(matKhau, bam); }
                    catch (BCrypt.Net.SaltParseException) { dung = false; }
                }
                if (!dung || !tk.DangHoatDong)
                {
                    soLanSai++;
                    if (soLanSai >= 5) { thuLaiSau = DateTime.UtcNow.AddMinutes(1); soLanSai = 0; }
                    Trace.TraceWarning("Dang nhap that bai");
                    throw new InvalidOperationException("Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản bị khóa.");
                }
                soLanSai = 0;
                return new PhienDangNhap(tk);
            }
        }

        public void TaoQuanLyDauTien(string ten, string hoTen, string matKhau)
        {
            KiemTraThongTin(ten, hoTen, "", "Quản lý");
            KiemTraMatKhau(matKhau);
            dal.TaoQuanLyDauTien(ten.Trim(), hoTen.Trim(), Bam(matKhau));
        }

        public List<TaiKhoanDTO> LayDanhSach() { QuanLy(); return dal.LayDanhSach(); }

        public string Luu(TaiKhoanDTO tk)
        {
            QuanLy();
            KiemTraThongTin(tk.TenDangNhap, tk.HoTen, tk.LienHe, tk.TenVaiTro);
            if (tk.MaTaiKhoan == phien.Ma && tk.TenVaiTro != "Quản lý")
                throw new InvalidOperationException("Không được tự bỏ quyền Quản lý của mình.");
            string tam = tk.MaTaiKhoan == 0 ? TaoMatKhauTam() : null;
            dal.Luu(tk, tam == null ? null : Bam(tam));
            return tam;
        }

        public void DatHoatDong(int ma, bool hoatDong)
        {
            QuanLy();
            if (ma == phien.Ma) throw new InvalidOperationException("Không được tự khóa tài khoản đang đăng nhập.");
            dal.DatHoatDong(ma, hoatDong);
        }

        public string DatLaiMatKhau(int ma)
        {
            QuanLy();
            string tam = TaoMatKhauTam();
            dal.DatMatKhau(ma, Bam(tam), true);
            return tam;
        }

        public void DoiMatKhau(string cu, string moi, string xacNhan)
        {
            if (phien == null) throw new UnauthorizedAccessException("Vui lòng đăng nhập.");
            KiemTraMatKhau(moi);
            if (moi != xacNhan) throw new InvalidOperationException("Hai lần nhập mật khẩu mới không trùng nhau.");
            if (cu == moi) throw new InvalidOperationException("Mật khẩu mới phải khác mật khẩu hiện tại.");
            var tk = dal.TimTheoMa(phien.Ma);
            if (tk == null || !tk.DangHoatDong) throw new UnauthorizedAccessException("Tài khoản đã bị khóa.");
            string bam;
            dal.Tim(tk.TenDangNhap, out bam);
            if (cu == null || Encoding.UTF8.GetByteCount(cu) > 72 || !BCrypt.Net.BCrypt.Verify(cu, bam))
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng.");
            dal.DatMatKhau(tk.MaTaiKhoan, Bam(moi), false, bam);
        }

        private static void KiemTraThongTin(string ten, string hoTen, string lienHe, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 50 ||
                string.IsNullOrWhiteSpace(hoTen) || hoTen.Trim().Length > 100 || (lienHe ?? "").Length > 100)
                throw new InvalidOperationException("Nhập tên đăng nhập (tối đa 50), họ tên và liên hệ (tối đa 100 ký tự).");
            if (vaiTro != "Quản lý" && vaiTro != "Phục vụ" && vaiTro != "Thu ngân")
                throw new InvalidOperationException("Vai trò không hợp lệ.");
        }

        private static void KiemTraMatKhau(string mk)
        {
            if (string.IsNullOrEmpty(mk) || mk.Length < 8 || Encoding.UTF8.GetByteCount(mk) > 72)
                throw new InvalidOperationException("Mật khẩu cần ít nhất 8 ký tự và tối đa 72 byte UTF-8.");
        }
        private static string Bam(string mk) { return BCrypt.Net.BCrypt.HashPassword(mk, 12); }
        private static string TaoMatKhauTam()
        {
            var bytes = new byte[15];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
