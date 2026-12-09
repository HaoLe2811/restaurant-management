using System;
using System.Linq;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DTO;
using RestaurantManagement.GUI;

internal static class IntegrationTests
{
    private static int soKiemTra;
    private static void Dung(bool dieuKien, string ten)
    { if (!dieuKien) throw new Exception("FAIL: " + ten); Console.WriteLine("PASS: " + ten); soKiemTra++; }
    private static void Chan(Action viec, string ten)
    {
        bool biChan = false;
        try { viec(); }
        catch (InvalidOperationException) { biChan = true; }
        catch (UnauthorizedAccessException) { biChan = true; }
        catch (System.Data.SqlClient.SqlException ex) { if (ex.Number < 50000 && ex.Number != 2601 && ex.Number != 2627) throw; biChan = true; }
        Dung(biChan, ten);
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        string mk = Guid.NewGuid().ToString("N");
        var auth = new TaiKhoanBLL();
        auth.TaoQuanLyDauTien("quanly", "Quản lý thử", mk);
        Chan(() => auth.TaoQuanLyDauTien("khac", "Khác", mk), "Không khởi tạo quản lý lần hai");
        Chan(() => auth.DangNhap("quanly", "sai"), "Sai mật khẩu bị từ chối");
        Chan(() => auth.DangNhap("' OR 1=1--", mk), "SQL injection không đăng nhập được");
        var admin = auth.DangNhap("quanly", mk);
        var bll = new TaiKhoanBLL(admin);
        string tam = bll.Luu(new TaiKhoanDTO { TenDangNhap = "phucvu", HoTen = "Phục vụ thử", LienHe = "", TenVaiTro = "Phục vụ" });
        var pv = auth.DangNhap("phucvu", tam);
        Chan(() => pv.KiemTra("Phục vụ"), "Mật khẩu tạm bắt đổi trước khi vào nghiệp vụ");
        Chan(() => new TaiKhoanBLL(pv).DoiMatKhau(tam, mk, mk + "x"), "Chặn xác nhận mật khẩu không trùng");
        new TaiKhoanBLL(pv).DoiMatKhau(tam, mk, mk);
        pv.KiemTra("Phục vụ");
        Dung(true, "Đổi mật khẩu tạm và sử dụng quyền phục vụ");
        Chan(() => new TaiKhoanBLL(pv).LayDanhSach(), "BLL chặn Phục vụ quản lý tài khoản");
        Chan(() => pv.KiemTra("Thu ngân"), "BLL chặn Phục vụ thực hiện quyền Thu ngân");
        Chan(() => bll.DatHoatDong(admin.TaiKhoan.MaTaiKhoan, false), "Không tự khóa quản lý đang đăng nhập");
        int ma = bll.LayDanhSach().Single(t => t.TenDangNhap == "phucvu").MaTaiKhoan;
        bll.DatHoatDong(ma, false);
        Chan(() => pv.KiemTra("Phục vụ"), "Tài khoản bị khóa mất quyền ngay ở phiên đang mở");
        Chan(() => auth.DangNhap("phucvu", mk), "Tài khoản bị khóa không đăng nhập được");
        bll.DatHoatDong(ma, true);
        string moi = bll.DatLaiMatKhau(ma);
        var reset = auth.DangNhap("phucvu", moi);
        Chan(() => reset.KiemTra("Phục vụ"), "Đặt lại mật khẩu yêu cầu đổi lại");
        new TaiKhoanBLL(reset).DoiMatKhau(moi, mk, mk);
        using (var form = new DangNhapForm()) Dung(form.Controls.Count > 0, "Khởi tạo Designer đăng nhập");
        using (var form = new DoiMatKhauForm()) Dung(form.Controls.Count > 0, "Khởi tạo Designer đổi mật khẩu");
        using (var trang = new TaiKhoanControl(admin)) Dung(trang.Controls.Count > 0, "Khởi tạo và tải trang tài khoản");
        using (var quanLy = new TaiKhoanForm(admin))
        using (var nhanVien = new TaiKhoanForm(reset))
        {
            Dung(((TabControl)quanLy.Controls.Find("tabTaiKhoan", true)[0]).TabCount == 2,
                "Quản lý thấy cả tab cá nhân và tab quản lý tài khoản");
            Dung(((TabControl)nhanVien.Controls.Find("tabTaiKhoan", true)[0]).TabCount == 1,
                "Nhân viên chỉ thấy tab tài khoản cá nhân");
            nhanVien.Show(); Application.DoEvents();
            ((Button)nhanVien.Controls.Find("buttonDoiMatKhau", true)[0]).PerformClick();
            Dung(nhanVien.Controls.Find("panelMatKhau", true)[0].Visible,
                "Đổi mật khẩu mở vùng nhập ngay trong cửa sổ tài khoản");
            var dong = (Button)nhanVien.Controls.Find("buttonDong", true)[0];
            Dung(nhanVien.ClientRectangle.Contains(dong.Bounds),
                "Nút Đóng nằm trong pop-up của nhân viên");
            nhanVien.Close();
        }
        using (var form = new MainForm(admin))
        {
            form.Show(); Application.DoEvents();
            using (var anh = new System.Drawing.Bitmap(form.Width, form.Height))
            { form.DrawToBitmap(anh, form.ClientRectangle); anh.Save("tests/account-preview.png"); }
            form.Close();
            Dung(true, "Mở MainForm bằng tài khoản quản lý");
        }
        soKiemTra += GoiMonTests.Run(admin, reset);
        admin.DangXuat();
        Chan(() => bll.LayDanhSach(), "Đăng xuất vô hiệu hóa phiên");
        // Bản nhập môn kiểm tra đúng/sai trực tiếp, không có bộ đếm khóa đăng nhập theo thời gian.
        Chan(() => auth.DangNhap("khongco", "sai"), "Từ chối tài khoản không tồn tại");
        Dung(auth.DangNhap("quanly", mk) != null, "Đăng nhập đúng sau lần nhập sai");
        Console.WriteLine("TOTAL PASS: " + soKiemTra);
    }
}
