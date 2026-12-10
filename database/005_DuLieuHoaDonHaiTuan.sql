-- Chạy sau RestaurantManagement.sql, 002_TaiKhoan.sql và ThanhToan.sql.
-- Tạo 2–8 hóa đơn đã thanh toán mỗi ngày trong 14 ngày kết thúc tại @DenNgay.
-- Chạy độc lập với 003 và 004. Chạy lại không nhân đôi hóa đơn do file này tạo.
-- Dùng cho cơ sở dữ liệu kiểm thử.
USE RestaurantManagement;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRAN;

DECLARE @nguoi int = (
    SELECT TOP (1) t.MaTaiKhoan
    FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro = t.MaVaiTro
    WHERE t.DangHoatDong = 1 AND v.TenVaiTro IN (N'Thu ngân', N'Quản lý', N'Admin')
    ORDER BY CASE WHEN v.TenVaiTro = N'Thu ngân' THEN 0 ELSE 1 END, t.MaTaiKhoan
);
IF @nguoi IS NULL
    THROW 51051, N'Cần một tài khoản Thu ngân, Quản lý hoặc Admin đang hoạt động.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVuc WITH (UPDLOCK, HOLDLOCK) WHERE TenKhuVuc = N'Khu sân vườn')
    INSERT dbo.KhuVuc(TenKhuVuc) VALUES (N'Khu sân vườn');
DECLARE @khu int = (SELECT MaKhuVuc FROM dbo.KhuVuc WHERE TenKhuVuc = N'Khu sân vườn');

DECLARE @ban int = (SELECT MaBan FROM dbo.BanAn WITH (UPDLOCK, HOLDLOCK) WHERE TenBan = N'Bàn sân vườn 02');
IF @ban IS NULL
BEGIN
    INSERT dbo.BanAn(MaKhuVuc, TenBan, SucChua) VALUES (@khu, N'Bàn sân vườn 02', 4);
    SET @ban = CONVERT(int, SCOPE_IDENTITY());
END;

IF EXISTS (SELECT 1 FROM dbo.DonGoiMon WHERE MaBan = @ban AND ThoiDiemDong IS NULL)
    THROW 51052, N'Bàn sân vườn 02 đang có đơn mở. Hãy hoàn tất đơn rồi chạy lại.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.NhomMon WHERE TenNhom = N'Món chính')
    INSERT dbo.NhomMon(TenNhom) VALUES (N'Món chính');
DECLARE @nhomGa int = (SELECT MaNhomMon FROM dbo.NhomMon WHERE TenNhom = N'Món chính');

IF NOT EXISTS (SELECT 1 FROM dbo.NhomMon WHERE TenNhom = N'Đồ uống')
    INSERT dbo.NhomMon(TenNhom) VALUES (N'Đồ uống');
DECLARE @nhomTra int = (SELECT MaNhomMon FROM dbo.NhomMon WHERE TenNhom = N'Đồ uống');

IF NOT EXISTS (SELECT 1 FROM dbo.MonAn WHERE MaNhomMon = @nhomGa AND TenMon = N'Cơm gà')
    INSERT dbo.MonAn(MaNhomMon, TenMon, GiaBan) VALUES (@nhomGa, N'Cơm gà', 55000);
IF NOT EXISTS (SELECT 1 FROM dbo.MonAn WHERE MaNhomMon = @nhomTra AND TenMon = N'Trà đào')
    INSERT dbo.MonAn(MaNhomMon, TenMon, GiaBan) VALUES (@nhomTra, N'Trà đào', 30000);

DECLARE @ga int, @tra int, @giaGa decimal(18,2), @giaTra decimal(18,2);
SELECT TOP (1) @ga = MaMon, @giaGa = GiaBan FROM dbo.MonAn
WHERE MaNhomMon = @nhomGa AND TenMon = N'Cơm gà' ORDER BY MaMon;
SELECT TOP (1) @tra = MaMon, @giaTra = GiaBan FROM dbo.MonAn
WHERE MaNhomMon = @nhomTra AND TenMon = N'Trà đào' ORDER BY MaMon;

-- Mặc định lấy đến hôm qua. Có thể thay bằng một ngày cố định, ví dụ '20261209'.
DECLARE @DenNgay date = DATEADD(day, -1, CONVERT(date, SYSDATETIME()));
DECLARE @TuNgay date = DATEADD(day, -13, @DenNgay);
DECLARE @lichSu table
(
    ThanhToanLuc datetime2(0) PRIMARY KEY,
    MaMau nvarchar(40),
    SoPhanGa int,
    SoLyTra int
);
INSERT @lichSu
SELECT DATEADD(minute, 600 + 85 * hd.ThuTu, CONVERT(datetime2(0), ngay.Ngay)),
       CONCAT(N'HOA-DON-HAI-TUAN-', CONVERT(char(8), ngay.Ngay, 112), N'-', hd.ThuTu),
       1 + (DAY(ngay.Ngay) + hd.ThuTu) % 4,
       1 + hd.ThuTu % 3
FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9), (10), (11), (12), (13)) khoang(SoNgaySau)
CROSS APPLY (VALUES (DATEADD(day, khoang.SoNgaySau, @TuNgay))) ngay(Ngay)
CROSS JOIN (VALUES (1), (2), (3), (4), (5), (6), (7), (8)) hd(ThuTu)
WHERE hd.ThuTu <= 2 + ABS(DATEDIFF(day, '20000101', ngay.Ngay) % 7);

DECLARE @luc datetime2(0), @maMau nvarchar(40), @soGa int, @soTra int, @maDon int;
DECLARE @tong decimal(18,2);
DECLARE donMau CURSOR LOCAL FAST_FORWARD FOR
    SELECT l.ThanhToanLuc, l.MaMau, l.SoPhanGa, l.SoLyTra
    FROM @lichSu l
    WHERE NOT EXISTS (SELECT 1 FROM dbo.ChiTietDon c WHERE c.GhiChu = l.MaMau)
    ORDER BY l.ThanhToanLuc;
OPEN donMau;
FETCH NEXT FROM donMau INTO @luc, @maMau, @soGa, @soTra;
WHILE @@FETCH_STATUS = 0
BEGIN
    INSERT dbo.DonGoiMon(MaBan, MaNguoiMoDon, ThoiDiemMo)
    VALUES (@ban, @nguoi, DATEADD(minute, -40, @luc));
    SET @maDon = CONVERT(int, SCOPE_IDENTITY());

    INSERT dbo.ChiTietDon(MaDon, MaMon, SoLuong, DonGiaLucGoi, GhiChu, TrangThaiMon, ThoiDiemGuiBep)
    VALUES (@maDon, @ga, @soGa, @giaGa, @maMau, N'Đã phục vụ', DATEADD(minute, -35, @luc)),
           (@maDon, @tra, @soTra, @giaTra, NULL, N'Đã phục vụ', DATEADD(minute, -35, @luc));

    UPDATE dbo.DonGoiMon SET ThoiDiemDong = @luc WHERE MaDon = @maDon;
    SET @tong = @soGa * @giaGa + @soTra * @giaTra;
    INSERT dbo.HoaDon(MaDon, MaThuNgan, ThoiDiemThanhToan, TongTien, TienKhachDua, TrangThai, PhuongThuc)
    VALUES (@maDon, @nguoi, @luc, @tong, @tong, N'Đã thanh toán', N'Tiền mặt');

    FETCH NEXT FROM donMau INTO @luc, @maMau, @soGa, @soTra;
END;
CLOSE donMau;
DEALLOCATE donMau;
COMMIT;

SELECT @TuNgay AS TuNgay, @DenNgay AS DenNgay;

SELECT CONVERT(date, h.ThoiDiemThanhToan) AS Ngay, COUNT(*) AS SoHoaDonMau, SUM(h.TongTien) AS DoanhThuMau
FROM dbo.HoaDon h
WHERE h.TrangThai = N'Đã thanh toán'
  AND EXISTS (
      SELECT 1 FROM dbo.ChiTietDon c JOIN @lichSu l ON l.MaMau = c.GhiChu WHERE c.MaDon = h.MaDon
  )
GROUP BY CONVERT(date, h.ThoiDiemThanhToan)
ORDER BY Ngay;