using System;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    // Phiên giữ thông tin của người đang dùng ứng dụng sau khi đăng nhập thành công.
    public class PhienDangNhap
    {
        public TaiKhoanDTO TaiKhoan
        {
            get; private set;
        }
        private readonly int maTaiKhoan;
        private bool daDangXuat;

        internal PhienDangNhap(TaiKhoanDTO taiKhoan)
        {
            maTaiKhoan = taiKhoan.MaTaiKhoan;
            TaiKhoan = taiKhoan;
        }

        // params cho phép truyền một hoặc nhiều vai trò, ví dụ KiemTra("Phục vụ", "Thu ngân").
        public void KiemTra(params string[] cacVaiTro)
        {
            if (daDangXuat)
            {
                throw new UnauthorizedAccessException("Phiên đã kết thúc. Hãy đăng nhập lại.");
            }

            // Đọc lại để nhận thay đổi khi Quản lý khóa tài khoản hoặc đổi vai trò.
            TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
            TaiKhoanDTO taiKhoan = taiKhoanDAL.TimTheoMa(maTaiKhoan);
            if (taiKhoan == null || !taiKhoan.DangHoatDong)
            {
                throw new UnauthorizedAccessException("Tài khoản không tồn tại hoặc bị khóa.");
            }
            TaiKhoan = taiKhoan;
            if (taiKhoan.PhaiDoiMatKhau)
            {
                throw new UnauthorizedAccessException("Bạn phải đổi mật khẩu tạm trước khi sử dụng.");
            }

            if (cacVaiTro.Length == 0)
            {
                return;
            }
            foreach (string vaiTro in cacVaiTro)
            {
                if (taiKhoan.TenVaiTro == vaiTro)
                {
                    return;
                }
            }
            throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
        }

        internal int Ma
        {
            get
            {
                if (daDangXuat)
                {
                    throw new UnauthorizedAccessException("Phiên đã kết thúc.");
                }
                return maTaiKhoan;
            }
        }

        public void DangXuat()
        {
            daDangXuat = true;
        }
    }
}
