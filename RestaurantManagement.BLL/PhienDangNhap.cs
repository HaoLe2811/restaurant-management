using System;
using System.Diagnostics;
using System.Linq;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.BLL
{
    // Không nhận mã người dùng từ control. Phiên chỉ được tạo sau khi xác thực mật khẩu.
    public sealed class PhienDangNhap
    {
        public TaiKhoanDTO TaiKhoan { get; private set; }
        private readonly int ma;
        private bool daKetThuc;
        internal PhienDangNhap(TaiKhoanDTO taiKhoan) { ma = taiKhoan.MaTaiKhoan; TaiKhoan = taiKhoan; }

        public void KiemTra(params string[] vaiTro)
        {
            var hienTai = new TaiKhoanDAL().TimTheoMa(ma);
            if (daKetThuc || hienTai == null || !hienTai.DangHoatDong)
                throw new UnauthorizedAccessException("Phiên đã kết thúc hoặc tài khoản bị khóa. Hãy đăng nhập lại.");
            TaiKhoan = hienTai;
            if (hienTai.PhaiDoiMatKhau) throw new UnauthorizedAccessException("Bạn phải đổi mật khẩu tạm trước khi sử dụng.");
            if (vaiTro.Length > 0 && !vaiTro.Contains(hienTai.TenVaiTro))
            {
                Trace.TraceWarning("Tu choi quyen tai khoan {0}", ma);
                throw new UnauthorizedAccessException("Bạn không có quyền thực hiện thao tác này.");
            }
        }

        internal int Ma { get { if (daKetThuc) throw new UnauthorizedAccessException("Phiên đã kết thúc."); return ma; } }
        public void DangXuat() { daKetThuc = true; }
    }
}
