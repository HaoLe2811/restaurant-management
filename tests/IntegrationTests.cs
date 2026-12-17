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
        using (var dangNhap = new DangNhapForm())
        {
            dangNhap.Show(); Application.DoEvents();
            Dung(dangNhap.Controls.Find("textHoTen", true).Length == 0 &&
                dangNhap.Controls.Find("buttonKhoiTao", true)[0].Visible,
                "Đăng nhập không hỏi họ tên và database trống hiện nút khởi tạo");
            dangNhap.Close();
        }
        using (var tao = new TaoTaiKhoanForm(auth, true))
        {
            tao.Show(); Application.DoEvents();
            tao.Controls.Find("textTen", true)[0].Text = "quanly";
            tao.Controls.Find("textHoTen", true)[0].Text = "Quản lý thử";
            tao.Controls.Find("textMatKhau", true)[0].Text = mk;
            tao.Controls.Find("textXacNhan", true)[0].Text = mk;
            ((Button)tao.Controls.Find("buttonTao", true)[0]).PerformClick();
            Dung(tao.DialogResult == DialogResult.OK && auth.CoTaiKhoan(), "Tạo quản lý từ hộp thoại khởi tạo");
            tao.Close();
        }
        using (var dangNhap = new DangNhapForm())
        {
            dangNhap.Show(); Application.DoEvents();
            Dung(!dangNhap.Controls.Find("buttonKhoiTao", true)[0].Visible,
                "Database đã có tài khoản thì ẩn nút khởi tạo");
            dangNhap.Close();
        }
        Chan(() => auth.TaoQuanLyDauTien("khac", "Khác", mk), "Không khởi tạo quản lý lần hai");
        Chan(() => auth.DangNhap("quanly", "sai"), "Sai mật khẩu bị từ chối");
        Chan(() => auth.DangNhap("' OR 1=1--", mk), "SQL injection không đăng nhập được");
        var admin = auth.DangNhap("quanly", mk);
        var bll = new TaiKhoanBLL(admin);
        string matKhauNhap = Guid.NewGuid().ToString("N");
        using (var tao = new TaoTaiKhoanForm(bll))
        {
            tao.Show(); Application.DoEvents();
            tao.Controls.Find("textTen", true)[0].Text = "phucvu";
            tao.Controls.Find("textHoTen", true)[0].Text = "Phục vụ thử";
            Dung(tao.Controls.Find("textMatKhau", true)[0].Visible &&
                tao.Controls.Find("textXacNhan", true)[0].Visible, "Có hai ô nhập mật khẩu");
            tao.Controls.Find("textMatKhau", true)[0].Text = matKhauNhap;
            tao.Controls.Find("textXacNhan", true)[0].Text = matKhauNhap;
            ((Button)tao.Controls.Find("buttonTao", true)[0]).PerformClick();
            Dung(tao.DialogResult == DialogResult.OK, "Tạo nhân viên bằng mật khẩu nhập tay");
            tao.Close();
        }
        var pv = auth.DangNhap("phucvu", matKhauNhap);
        pv.KiemTra("Phục vụ");
        Chan(() => new TaiKhoanBLL(pv).DoiMatKhau(matKhauNhap, mk, mk + "x"), "Chặn xác nhận mật khẩu không trùng");
        new TaiKhoanBLL(pv).DoiMatKhau(matKhauNhap, mk, mk);
        Dung(true, "Đổi mật khẩu và sử dụng quyền phục vụ");
        Chan(() => new TaiKhoanBLL(pv).LayDanhSach(), "BLL chặn Phục vụ quản lý tài khoản");
        Chan(() => pv.KiemTra("Thu ngân"), "BLL chặn Phục vụ thực hiện quyền Thu ngân");
        Chan(() => bll.DatHoatDong(admin.TaiKhoan.MaTaiKhoan, false), "Không tự khóa quản lý đang đăng nhập");
        int ma = bll.LayDanhSach().Single(t => t.TenDangNhap == "phucvu").MaTaiKhoan;
        bll.DatHoatDong(ma, false);
        Chan(() => pv.KiemTra("Phục vụ"), "Tài khoản bị khóa mất quyền ngay ở phiên đang mở");
        Chan(() => auth.DangNhap("phucvu", mk), "Tài khoản bị khóa không đăng nhập được");
        bll.DatHoatDong(ma, true);
        string moi = bll.DatLaiMatKhau(ma);
        Dung(moi.Length == 10 && moi.All(char.IsDigit), "Mật khẩu tạm gồm 10 chữ số");
        Chan(() => auth.DangNhap("phucvu", mk), "Mật khẩu cũ hết hiệu lực sau khi đặt lại");
        var reset = auth.DangNhap("phucvu", moi);
        Chan(() => reset.KiemTra("Phục vụ"), "Đặt lại mật khẩu yêu cầu đổi lại");
        new TaiKhoanBLL(reset).DoiMatKhau(moi, mk, mk);
        using (var form = new DangNhapForm()) Dung(form.Controls.Count > 0, "Khởi tạo Designer đăng nhập");
        using (var form = new DoiMatKhauForm()) Dung(form.Controls.Count > 0, "Khởi tạo Designer đổi mật khẩu");
        using (var trang = new TaiKhoanControl(admin)) Dung(trang.Controls.Count > 0, "Khởi tạo và tải trang tài khoản");
        using (var form = new MainForm(admin))
        {
            form.Show(); Application.DoEvents();
            ((Button)form.Controls.Find("buttonTaiKhoan", true)[0]).PerformClick();
            Dung(form.Controls.Find("buttonDoiMatKhau", true).Length == 1,
                "Bấm Tài khoản mở trang cá nhân trong MainForm");
            Dung(form.Controls.Find("buttonQuanLy", true)[0].Visible,
                "Quản lý thấy nút quản lý tài khoản");
            form.Close();
        }
        using (var form = new MainForm(reset))
        {
            form.Show(); Application.DoEvents();
            ((Button)form.Controls.Find("buttonTaiKhoan", true)[0]).PerformClick();
            Dung(form.Controls.Find("buttonDoiMatKhau", true)[0].Visible &&
                 !form.Controls.Find("buttonQuanLy", true)[0].Visible,
                "Nhân viên thấy đổi mật khẩu và ẩn nút quản lý");
            form.Close();
        }
        using (var form = new MainForm(admin))
        {
            form.Show(); Application.DoEvents();
            using (var anh = new System.Drawing.Bitmap(form.Width, form.Height))
            { form.DrawToBitmap(anh, form.ClientRectangle); anh.Save("tests/account-preview.png"); }
            form.Close();
            Dung(true, "Mở MainForm bằng tài khoản quản lý");
        }
        bll.Luu(new TaiKhoanDTO { TenDangNhap = "bep", HoTen = "Nhân viên bếp", LienHe = "", TenVaiTro = "Bếp" }, mk);
        var phienBep = auth.DangNhap("bep", mk);
        using (var form = new MainForm(phienBep))
        {
            form.Show();
            Application.DoEvents();
            Dung(form.Controls.OfType<Panel>().Any(panel => panel.Controls.OfType<BepControl>().Any()),
                "Tài khoản Bếp mở thẳng màn hình Bếp");
            Dung(form.Controls.Find("buttonBep", true)[0].Visible &&
                !form.Controls.Find("buttonGoiMon", true)[0].Visible, "Phân quyền menu cho Bếp");
            ((Button)form.Controls.Find("buttonTaiKhoan", true)[0]).PerformClick();
            Dung(form.Controls.Find("buttonDoiMatKhau", true)[0].Visible, "Bếp mở được tài khoản cá nhân");
        }
        Chan(() => new BepBLL(reset).LayDanhSach(), "Phục vụ không có quyền Bếp");
        soKiemTra += GoiMonTests.Run(admin, reset);
        admin.DangXuat();
        Chan(() => bll.LayDanhSach(), "Đăng xuất vô hiệu hóa phiên");
        // Bản nhập môn kiểm tra đúng/sai trực tiếp, không có bộ đếm khóa đăng nhập theo thời gian.
        Chan(() => auth.DangNhap("khongco", "sai"), "Từ chối tài khoản không tồn tại");
        Dung(auth.DangNhap("quanly", mk) != null, "Đăng nhập đúng sau lần nhập sai");
        Console.WriteLine("TOTAL PASS: " + soKiemTra);
    }
}
