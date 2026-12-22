using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantManagement.BLL;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;
using RestaurantManagement.GUI;

internal static class GoiMonTests
{
    private static int count;
    private static void Dung(bool ok, string ten)
    { if (!ok) throw new Exception("FAIL: " + ten); count++; Console.WriteLine("PASS: " + ten); }
    private static void Chan(Action viec, string ten)
    {
        bool blocked = false;
        try { viec(); }
        catch (InvalidOperationException) { blocked = true; }
        catch (UnauthorizedAccessException) { blocked = true; }
        Dung(blocked, ten);
    }
    // Chỉ dùng cho fixture kiểm thử trên database có hậu tố Test, giả lập màn hình Bàn/Bếp/Thanh toán của nhóm.
    private static object Sql(string sql, int ma = 0)
    {
        var cs = Environment.GetEnvironmentVariable("RESTAURANT_DB");
        if (!new SqlConnectionStringBuilder(cs).InitialCatalog.StartsWith("RestaurantManagement_Test_"))
            throw new Exception("Chỉ chạy fixture trên database thử riêng.");
        using (var cn = new SqlConnection(cs))
        using (var cmd = new SqlCommand(sql, cn))
        { cmd.Parameters.AddWithValue("@ma", ma); cn.Open(); return cmd.ExecuteScalar(); }
    }
    private static ChiTietDonDTO Dong(int mon, int sl = 1)
    { return new ChiTietDonDTO { MaMon = mon, SoLuong = sl, GhiChu = "ít cay", DonGiaLucGoi = 0 }; }

    internal static int Run(PhienDangNhap admin, PhienDangNhap phucVu)
    {
        var bll = new GoiMonBLL(phucVu);
        int ban = new BanAnDAL().LayDanhSachBan().First().MaBan;
        var datBan = new DatBanBLL(phucVu);
        var banBLL = new BanAnBLL(phucVu);
        Chan(() => banBLL.XacNhanDaDon(ban), "Không dọn bàn khi bàn chưa chờ dọn");
        Sql("UPDATE dbo.BanAn SET TrangThai=N'Chờ dọn' WHERE MaBan=@ma", ban);
        Dung(banBLL.XacNhanDaDon(ban) == "Sẵn sàng", "Dọn xong bàn không có lịch gần thì trả về Sẵn sàng");
        int phieuGanGio = (int)Sql(@"INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach)
            OUTPUT inserted.MaPhieu VALUES(@ma,N'Khách sắp đến',N'0000000000',DATEADD(minute,20,SYSDATETIME()),1)", ban);
        Sql("UPDATE dbo.BanAn SET TrangThai=N'Chờ dọn' WHERE MaBan=@ma", ban);
        Dung(banBLL.XacNhanDaDon(ban) == "Đã đặt", "Dọn xong giữ bàn cho phiếu có hẹn trong 30 phút");
        Chan(() => bll.MoLuotMoi(ban, 1), "Bàn giữ cho phiếu không nhận lượt vãng lai");
        datBan.NhanBan(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuGanGio));
        Dung((string)Sql("SELECT TrangThai FROM dbo.BanAn WHERE MaBan=@ma", ban) == "Đang phục vụ",
            "Khách đã đặt vẫn nhận được bàn vừa giữ");
        Sql("DELETE dbo.PhieuDatBan WHERE MaPhieu=@ma", phieuGanGio);
        Sql("UPDATE dbo.BanAn SET TrangThai=N'Sẵn sàng' WHERE MaBan=@ma", ban);
        int phieuOnline = (int)Sql(@"INSERT dbo.PhieuDatBan(TenKhach,SoDienThoai,GioHen,SoKhach,TrangThai)
            OUTPUT inserted.MaPhieu VALUES(N'Khách online thử',N'0900000000',DATEADD(day,2,SYSDATETIME()),1,N'Chờ xác nhận')");
        var dangCho = datBan.LayDanhSach().Single(p => p.MaPhieu == phieuOnline);
        Dung(dangCho.MaBan == null && dangCho.TenBan == "Chưa gán bàn", "App đọc được phiếu online chưa gán bàn");
        var banXacNhan = new BanAnDAL().LayDanhSachBan().First(b => b.MaBan == ban);
        datBan.XacNhanPhieu(dangCho, banXacNhan);
        var daXacNhan = datBan.LayDanhSach().Single(p => p.MaPhieu == phieuOnline);
        Dung(daXacNhan.MaBan == ban && daXacNhan.TrangThai == "Đã đặt", "Xác nhận phiếu online gán bàn đã chọn");
        bool biChanXacNhanLai = false;
        try { datBan.XacNhanPhieu(dangCho, banXacNhan); }
        catch (SqlException loi)
        {
            if (loi.Number != 51014) throw;
            biChanXacNhanLai = true;
        }
        Dung(biChanXacNhanLai, "Chặn xác nhận lại phiếu từ màn hình chưa tải lại");
        Chan(() => datBan.DanhDauKhongDen(daXacNhan), "Chưa đến giờ hẹn thì không đánh dấu Không đến");
        datBan.HuyPhieu(daXacNhan);
        var daHuy = datBan.LayDanhSach().Single(p => p.MaPhieu == phieuOnline);
        Dung(daHuy.TrangThai == "Đã hủy", "Hủy được phiếu đã đặt");
        Chan(() => datBan.HuyPhieu(daHuy), "Phiếu đã hủy không hủy lại");
        Sql("UPDATE dbo.PhieuDatBan SET TrangThai=N'Đã đặt', GioHen=DATEADD(hour,-1,SYSDATETIME()) WHERE MaPhieu=@ma", phieuOnline);
        Sql("UPDATE dbo.BanAn SET TrangThai=N'Đã đặt' WHERE MaBan=@ma", ban);
        datBan.DanhDauKhongDen(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuOnline));
        Dung(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuOnline).TrangThai == "Không đến", "Đánh dấu khách không đến");
        Dung((string)Sql("SELECT TrangThai FROM dbo.BanAn WHERE MaBan=@ma", ban) == "Sẵn sàng",
            "Khách không đến thì trả lại bàn");
        Sql("DELETE dbo.PhieuDatBan WHERE MaPhieu=@ma", phieuOnline);
        // Hủy phiếu gần giờ khi bàn còn phiếu tuần sau: bàn không bị kẹt ở Đã đặt.
        int phieuGan = (int)Sql(@"INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach)
            OUTPUT inserted.MaPhieu VALUES(@ma,N'Khách gần',N'0900000000',DATEADD(minute,20,SYSDATETIME()),1)", ban);
        int phieuXa = (int)Sql(@"INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach)
            OUTPUT inserted.MaPhieu VALUES(@ma,N'Khách tuần sau',N'0900000000',DATEADD(day,7,SYSDATETIME()),1)", ban);
        Sql("UPDATE dbo.BanAn SET TrangThai=N'Đã đặt' WHERE MaBan=@ma", ban);
        datBan.HuyPhieu(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuXa));
        Dung((string)Sql("SELECT TrangThai FROM dbo.BanAn WHERE MaBan=@ma", ban) == "Đã đặt", "Hủy phiếu tuần sau vẫn giữ bàn cho khách sắp đến");
        Sql("UPDATE dbo.PhieuDatBan SET TrangThai=N'Đã đặt' WHERE MaPhieu=@ma", phieuXa);
        datBan.HuyPhieu(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuGan));
        Dung((string)Sql("SELECT TrangThai FROM dbo.BanAn WHERE MaBan=@ma", ban) == "Sẵn sàng", "Hủy phiếu gần giờ thì trả bàn dù còn phiếu tuần sau");
        Chan(() => datBan.NhanBan(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuXa)), "Không nhận bàn khi chưa đến ngày hẹn");
        Sql("UPDATE dbo.PhieuDatBan SET GioHen=SYSDATETIME() WHERE MaPhieu=@ma", phieuXa);
        Dung(banBLL.LayDanhSachBan().Single(b => b.MaBan == ban).TrangThai == "Đã đặt", "Màn hình Bàn ăn hiện Đã đặt như màn hình Gọi món");
        datBan.NhanBan(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuXa));
        Dung(banBLL.TraBan(ban) == "Sẵn sàng", "Khách về không gọi món thì trả bàn");
        Dung(datBan.LayDanhSach().Single(p => p.MaPhieu == phieuXa).TrangThai == "Đã hủy", "Trả bàn thì phiếu chuyển Đã hủy");
        Chan(() => banBLL.TraBan(ban), "Không trả bàn đang trống");
        Dung(datBan.DatBan("Khách ghi chú", "0900000000", DateTime.Now.AddDays(3), 1, banXacNhan, "Có trẻ em") == null &&
            datBan.LayDanhSach().Single(p => p.TenKhach == "Khách ghi chú").GhiChu == "Có trẻ em", "Lưu ghi chú của khách trên phiếu");
        var choXacNhan = datBan.LayDanhSach().Where(p => p.TrangThai == "Đã đặt").Select(p => p.GioHen).ToList();
        Dung(choXacNhan.SequenceEqual(choXacNhan.OrderBy(g => g)), "Phiếu đã đặt xếp theo giờ đến");
        Sql("DELETE dbo.PhieuDatBan WHERE MaBan=@ma", ban);

        var thucDon = new ThucDonBLL(admin);
        Chan(() => new ThucDonBLL(phucVu).ThemNhomMon("Lén thêm", false), "BLL chặn Phục vụ sửa thực đơn");
        Dung(thucDon.ThemNhomMon("Sinh tố", true) == "", "Thêm nhóm nước uống");
        var sinhTo = new MonAnDTO { MaNhomMon = thucDon.LayDanhSachNhomMon().Single(n => n.TenNhom == "Sinh tố").MaNhomMon, TenMon = "Sinh tố bơ", GiaBan = 30000, TinhTrangBan = "Đang bán" };
        Dung(thucDon.ThemMonAn(sinhTo) == "" && bll.LayMon().Single(m => m.TenMon == "Sinh tố bơ").LaNuocUong, "Món của nhóm nước uống nằm ở phần Nước uống");
        Dung(thucDon.ThemMonAn(sinhTo) != "", "Chặn món trùng tên trong cùng nhóm");

        var mon = bll.LayMon().First(m => m.TenMon == "Cơm gà");
        Dung(bll.TimDonMo(ban) == null, "Xem bàn trống không tạo đơn");
        Chan(() => bll.MoDon(ban), "Không mở đơn khi bàn còn Sẵn sàng");
        int sucChua = (int)Sql("SELECT SucChua FROM dbo.BanAn WHERE MaBan=@ma", ban);
        Chan(() => bll.MoLuotMoi(ban, sucChua + 1), "Chặn nhận khách vượt sức chứa");
        int phieu = (int)Sql(@"INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach)
            OUTPUT inserted.MaPhieu
            VALUES (@ma,N'Khách thử',N'0900000000',DATEADD(minute,30,SYSDATETIME()),1)", ban);
        Chan(() => bll.MoLuotMoi(ban, 1), "Giữ bàn cho phiếu đặt gần giờ");
        Sql("DELETE dbo.PhieuDatBan WHERE MaPhieu=@ma", phieu);
        int donMoi = bll.MoLuotMoi(ban, 1).MaDon;
        Dung((string)Sql("SELECT TrangThai FROM dbo.BanAn WHERE MaBan=@ma", ban) == "Đang phục vụ",
            "Nhận khách vãng lai chuyển bàn sang Đang phục vụ");
        Chan(() => banBLL.TraBan(ban), "Không trả bàn đang có đơn");
        Chan(() => bll.MoLuotMoi(ban, 1), "Chặn nhận khách lần hai tại bàn đang phục vụ");
        var tasks = Enumerable.Range(0, 6).Select(i => Task.Run(() => new GoiMonBLL(phucVu).MoDon(ban).MaDon)).ToArray();
        Task.WaitAll(tasks);
        int don = tasks[0].Result;
        Dung(donMoi == don && tasks.All(t => t.Result == don), "Sáu lượt mở đồng thời dùng cùng một đơn");
        Dung(bll.LayDon(don).MaNguoiMoDon == phucVu.TaiKhoan.MaTaiKhoan, "Người mở đơn lấy từ phiên đăng nhập");
        Chan(() => bll.GuiBep(don, new List<ChiTietDonDTO>()), "Chặn gửi lượt rỗng");
        Chan(() => bll.GuiBep(don, new[] { Dong(mon.MaMon, 0) }), "Chặn số lượng bằng 0");
        var ghiDai = Dong(mon.MaMon); ghiDai.GhiChu = new string('a', 251);
        Chan(() => bll.GuiBep(don, new[] { ghiDai }), "Chặn ghi chú quá 250 ký tự");
        Chan(() => bll.GuiBep(don, new[] { Dong(mon.MaMon), Dong(int.MaxValue) }), "Lỗi giữa lượt gửi được báo");
        Dung(bll.LayChiTiet(don).Count == 0, "Transaction hoàn tác cả lượt khi một món không hợp lệ");
        Sql("UPDATE dbo.MonAn SET TinhTrangBan=N'Tạm hết' WHERE MaMon=@ma", mon.MaMon);
        Chan(() => bll.GuiBep(don, new[] { Dong(mon.MaMon) }), "Kiểm tra lại món Tạm hết tại lúc gửi");
        Sql("UPDATE dbo.MonAn SET TinhTrangBan=N'Ngừng bán' WHERE MaMon=@ma", mon.MaMon);
        Chan(() => bll.GuiBep(don, new[] { Dong(mon.MaMon) }), "Chặn món Ngừng bán");
        Sql("UPDATE dbo.MonAn SET TinhTrangBan=N'Đang bán' WHERE MaMon=@ma", mon.MaMon);
        bll.GuiBep(don, new[] { Dong(mon.MaMon, 2) });
        var ct = bll.LayChiTiet(don).Single();
        Dung(ct.DonGiaLucGoi == mon.GiaBan && ct.SoLuong == 2 && ct.TrangThaiMon == "Đang chế biến", "Lưu đúng số lượng, trạng thái và giá SQL thay vì giá từ GUI");
        bll.SuaSoLuong(don, ct.MaChiTiet, 3);
        Dung(bll.LayChiTiet(don).Single().SoLuong == 3, "Sửa số lượng khi bếp chưa làm xong");
        Sql("UPDATE dbo.MonAn SET GiaBan=70000 WHERE MaMon=@ma", mon.MaMon);
        bll.GuiBep(don, new[] { Dong(mon.MaMon) });
        var ds = bll.LayChiTiet(don);
        Dung(ds.Count == 2 && ds[0].DonGiaLucGoi == mon.GiaBan && ds[1].DonGiaLucGoi == 70000, "Gọi thêm cùng đơn giữ giá cũ, lấy giá mới cho lượt mới");
        int ctHuy = ds[1].MaChiTiet;
        bll.HuyMon(don, ctHuy);
        Dung(bll.LayChiTiet(don)[1].TrangThaiMon == "Đã hủy", "Hủy giữ lại dòng lịch sử");
        Dung((int)Sql("SELECT COUNT(*) FROM dbo.ChiTietDon WHERE MaChiTiet=@ma AND ThoiDiemHuyHoacTuChoi IS NOT NULL", ctHuy) == 1, "Ghi thời điểm hủy phục vụ báo cáo");
        Dung(bll.TongTamTinh(bll.LayChiTiet(don)) == 3 * mon.GiaBan, "Tổng tạm tính loại món hủy");
        Chan(() => bll.XacNhanPhucVu(don, ct.MaChiTiet), "Không xác nhận phục vụ khi chưa sẵn sàng");
        var bepBLL = new BepBLL(admin);
        Dung(bepBLL.HoanThanh(bepBLL.LayDanhSach().Single(m => m.MaChiTiet == ct.MaChiTiet)), "Bếp thấy món vừa gửi và xác nhận xong");
        Dung(bll.LayChiTiet(don)[0].TrangThaiMon == "Sẵn sàng phục vụ", "Bếp làm xong thì món sang Sẵn sàng phục vụ");
        Chan(() => bll.SuaSoLuong(don, ct.MaChiTiet, 4), "Không sửa khi bếp đã làm xong");
        Chan(() => bll.HuyMon(don, ct.MaChiTiet), "Không hủy khi bếp đã làm xong");
        bll.XacNhanPhucVu(don, ct.MaChiTiet);
        Dung(bll.LayChiTiet(don)[0].TrangThaiMon == "Đã phục vụ", "Xác nhận món đã mang ra bàn");
        Chan(() => bll.XacNhanPhucVu(don, ct.MaChiTiet), "Không xác nhận phục vụ hai lần");
        bll.GuiBep(don, new[] { Dong(mon.MaMon) });
        int tuChoi = bll.LayChiTiet(don).Last().MaChiTiet;
        Sql("UPDATE dbo.ChiTietDon SET TrangThaiMon=N'Bị từ chối',LyDoTuChoi=N'Hết nguyên liệu',ThoiDiemHuyHoacTuChoi=SYSDATETIME() WHERE MaChiTiet=@ma", tuChoi);
        Dung(bll.LayChiTiet(don).Last().LyDoTuChoi == "Hết nguyên liệu" && bll.TongTamTinh(bll.LayChiTiet(don)) == 3 * mon.GiaBan, "Hiện lý do từ chối và loại khỏi tạm tính");
        int ban2 = new BanAnDAL().LayDanhSachBan().Last().MaBan;
        int don2;
        using (var form = new MoDonForm(bll, ban))
        {
            form.Show();
            ((RadioButton)form.Controls.Find("radioBanTrong", true)[0]).Checked = true;
            var combo = (ComboBox)form.Controls.Find("comboBan", true)[0];
            combo.SelectedItem = combo.Items.Cast<BanAnDTO>().Single(b => b.MaBan == ban2);
            form.Controls.Find("textTenKhach", true)[0].Text = "Khách tại bàn thử";
            ((Button)form.Controls.Find("buttonXacNhan", true)[0]).PerformClick();
            Dung(form.DialogResult == DialogResult.OK && form.Don.MaBan == ban2,
                "Popup mở lượt mới cho bàn trống đã chọn");
            don2 = form.Don.MaDon;
            Dung(bll.LayDon(don2).TenKhach == "Khách tại bàn thử", "Lưu tên khách tùy chọn trên đơn");
        }
        Chan(() => bll.HuyMon(don2, ct.MaChiTiet), "Không cập nhật dòng của đơn khác");
        // Giả lập hai thao tác cạnh tranh trên cùng dòng, cả hai đều phải có điều kiện trạng thái.
        bll.GuiBep(don, new[] { Dong(mon.MaMon) });
        int tranhChap = bll.LayChiTiet(don).Last().MaChiTiet;
        var bep = Task.Run(() => Sql("UPDATE dbo.ChiTietDon SET TrangThaiMon=N'Sẵn sàng phục vụ' WHERE MaChiTiet=@ma AND TrangThaiMon=N'Đang chế biến'", tranhChap));
        var huy = Task.Run(() => { try { bll.HuyMon(don, tranhChap); } catch (InvalidOperationException) { } });
        Task.WaitAll(bep, huy);
        string trangThai = bll.LayChiTiet(don).Last().TrangThaiMon;
        Dung(trangThai == "Sẵn sàng phục vụ" || trangThai == "Đã hủy", "Bếp và hủy đồng thời không ghi đè trạng thái đã đổi");
        var nhap = new Dictionary<int, BindingList<ChiTietDonDTO>>();
        using (var trang = new GoiMonControl(phucVu, nhap, ban))
        using (var host = new Form())
        {
            host.ClientSize = new System.Drawing.Size(950, 770); trang.Dock = DockStyle.Fill; host.Controls.Add(trang);
            host.Show(); Application.DoEvents();
            Dung(((DataGridView)trang.Controls.Find("gridChiTiet", true)[0]).Rows.Count > 0,
                "Chọn bàn hiện ngay các món đã gửi");
            var nutMon = (Button)trang.Controls.Find("buttonMon" + mon.MaMon, true)[0];
            nutMon.PerformClick();
            nutMon.PerformClick();
            Dung(nhap[don][0].SoLuong == 2, "Bấm món hai lần thì tăng số lượng");
            Dung(nhap[don].Count == 1 && nhap[don][0].TrangThaiMon == "Chưa gửi",
                "Bấm món trên menu thêm đúng một dòng chưa gửi");
            var oTim = trang.Controls.Find("textTimMon", true)[0];
            oTim.Text = "com ga";
            Dung(trang.Controls.Find("buttonMon" + mon.MaMon, true).Length == 1 &&
                trang.Controls.Find("flowMenu", true)[0].Controls.Find("buttonMon" + bll.LayMon().Single(m => m.TenMon == "Sinh tố bơ").MaMon, true).Length == 0,
                "Tìm món không dấu trên màn hình Gọi món");
            oTim.Text = "";
            using (var anh = new System.Drawing.Bitmap(host.Width, host.Height))
            { host.DrawToBitmap(anh, new System.Drawing.Rectangle(0, 0, host.Width, host.Height)); anh.Save("tests/order-preview.png"); }
            Dung(((Label)trang.Controls.Find("labelDon", true)[0]).Text.Contains("Đơn"), "Mở trang Gọi món, chọn bàn và tải chi tiết thực tế");
            host.Close();
        }
        using (var trang = new GoiMonControl(phucVu, nhap, ban))
        using (var host = new Form())
        {
            host.Controls.Add(trang); host.Show(); Application.DoEvents();
            Dung(((DataGridView)trang.Controls.Find("gridChiTiet", true)[0]).Rows.Cast<DataGridViewRow>().Count(r => ((ChiTietDonDTO)r.DataBoundItem).TrangThaiMon == "Chưa gửi") == 1, "Quay lại trang vẫn giữ lượt chưa gửi của đúng đơn");
            host.Close();
        }
        Sql("UPDATE dbo.DonGoiMon SET ThoiDiemDong=SYSDATETIME() WHERE MaDon=@ma", don);
        Chan(() => bll.GuiBep(don, new[] { Dong(mon.MaMon) }), "Không gọi thêm vào đơn đã đóng");
        Chan(() => bll.SuaSoLuong(don, ct.MaChiTiet, 1), "Không sửa đơn đã đóng");
        Chan(() => bll.HuyMon(don, ctHuy), "Không hủy món của đơn đã đóng");
        Dung(new GoiMonBLL(admin).TimDonMo(ban) == null, "Quản lý xem được bàn có đơn đã đóng");
        Chan(() => new GoiMonBLL(null).LayMon(), "Không có phiên đăng nhập không đọc nghiệp vụ");
        return count;
    }
}
