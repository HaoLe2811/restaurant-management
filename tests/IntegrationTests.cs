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
        // Kiểm tra giới hạn thử sai cuối cùng để không ảnh hưởng các kiểm tra khác.
        for (int i = 0; i < 5; i++) Chan(() => auth.DangNhap("khongco", "sai"), "Từ chối lần thử sai " + i);
        Chan(() => auth.DangNhap("quanly", mk), "Giới hạn thử sai chặn cả mật khẩu đúng trong thời gian chờ");
        Console.WriteLine("TOTAL PASS: " + soKiemTra);
    }
}
