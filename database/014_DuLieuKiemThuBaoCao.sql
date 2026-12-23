-- Chạy trên database dùng để kiểm thử sau khi đã cập nhật 012 và 013.
-- Tạo dữ liệu giả lập cho cả 5 báo cáo. Chạy lại cùng ngày chốt giữ nguyên số dòng.
-- Muốn đối chiếu giữa các máy, đặt @DenNgay thành cùng một ngày cố định.
USE RestaurantManagement;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @DenNgay date = DATEADD(day, -1, CONVERT(date, SYSDATETIME()));
DECLARE @TuNgay date = DATEADD(day, -41, @DenNgay);
DECLARE @PhieuDenNgay date = DATEADD(day, 10, @DenNgay);
DECLARE @DauMau nvarchar(24) = N'KTBCR42-';

IF COL_LENGTH(N'dbo.PhieuDatBan', N'GhiChu') IS NULL
   OR COL_LENGTH(N'dbo.HoaDon', N'PhuongThuc') IS NULL
   OR COL_LENGTH(N'dbo.NhomMon', N'LaNuocUong') IS NULL
   OR COL_LENGTH(N'dbo.TaiKhoan', N'PhaiDoiMatKhau') IS NULL
    THROW 51120, N'Cần cài cấu trúc bản tích hợp và cập nhật database trước khi nạp dữ liệu kiểm thử.', 1;

BEGIN TRANSACTION;

DECLARE @Khoa int;
EXEC @Khoa = sys.sp_getapplock @Resource = N'NapDuLieuKiemThuBaoCao42Ngay', @LockMode = N'Exclusive',
    @LockOwner = N'Transaction', @LockTimeout = 10000;
IF @Khoa < 0
    THROW 51121, N'Đang có lần nạp dữ liệu kiểm thử khác. Hãy chờ rồi chạy lại.', 1;

-- Giữ luồng tạo Quản lý đầu tiên của ứng dụng.
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro = t.MaVaiTro
               WHERE v.TenVaiTro = N'Quản lý' AND t.DangHoatDong = 1)
    THROW 51122, N'Hãy tạo một tài khoản Quản lý trong ứng dụng rồi chạy lại.', 1;

-- Tài khoản lịch sử để báo cáo có nhiều người thu tiền và người mở đơn.
-- Các tài khoản này được tạo ở trạng thái khóa.
DECLARE @NhanVien TABLE (TenDangNhap nvarchar(50) PRIMARY KEY, HoTen nvarchar(100), VaiTro nvarchar(50));
INSERT @NhanVien VALUES
    (N'ktbcr_tn1', N'Mai Linh', N'Thu ngân'),
    (N'ktbcr_tn2', N'Quốc Bảo', N'Thu ngân'),
    (N'ktbcr_tn3', N'Thảo Vy', N'Thu ngân'),
    (N'ktbcr_pv1', N'Minh Anh', N'Phục vụ'),
    (N'ktbcr_pv2', N'Gia Huy', N'Phục vụ'),
    (N'ktbcr_bep1', N'Thanh Tùng', N'Bếp'),
    (N'ktbcr_bep2', N'Ngọc Hân', N'Bếp'),
    (N'ktbcr_ql1', N'Hoàng Nam', N'Quản lý');

IF EXISTS (SELECT 1 FROM dbo.TaiKhoan t JOIN @NhanVien n ON n.TenDangNhap = t.TenDangNhap
           WHERE ISNULL(t.LienHe, N'') <> N'KTBCR42' OR NOT EXISTS (
               SELECT 1 FROM dbo.VaiTro v WHERE v.MaVaiTro = t.MaVaiTro AND v.TenVaiTro = n.VaiTro))
    THROW 51123, N'Tên đăng nhập dành cho dữ liệu kiểm thử đang được dùng bởi tài khoản khác.', 1;

INSERT dbo.TaiKhoan(MaVaiTro, TenDangNhap, MatKhauBam, HoTen, LienHe, DangHoatDong, PhaiDoiMatKhau)
SELECT v.MaVaiTro, n.TenDangNhap, CONVERT(nvarchar(36), NEWID()), n.HoTen, N'KTBCR42', 0, 1
FROM @NhanVien n
JOIN dbo.VaiTro v ON v.TenVaiTro = n.VaiTro
WHERE NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t WHERE t.TenDangNhap = n.TenDangNhap);

IF EXISTS (SELECT 1 FROM @NhanVien n WHERE NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan t WHERE t.TenDangNhap = n.TenDangNhap))
    THROW 51124, N'Thiếu vai trò cần thiết cho dữ liệu kiểm thử.', 1;

DECLARE @Ban TABLE (STT int PRIMARY KEY, TenBan nvarchar(60), KhuVuc nvarchar(60), SucChua int);
INSERT @Ban VALUES
    (1,N'Bàn mẫu 01',N'Sảnh chính',2),(2,N'Bàn mẫu 02',N'Sảnh chính',4),(3,N'Bàn mẫu 03',N'Sảnh chính',6),
    (4,N'Bàn mẫu 04',N'Sân hiên',4),(5,N'Bàn mẫu 05',N'Sân hiên',6),(6,N'Bàn mẫu 06',N'Sân hiên',8),
    (7,N'Bàn mẫu 07',N'Phòng tiệc',4),(8,N'Bàn mẫu 08',N'Phòng tiệc',8),(9,N'Bàn mẫu 09',N'Phòng tiệc',12);

INSERT dbo.KhuVuc(TenKhuVuc)
SELECT DISTINCT m.KhuVuc FROM @Ban m
WHERE NOT EXISTS (SELECT 1 FROM dbo.KhuVuc k WHERE k.TenKhuVuc = m.KhuVuc);

IF EXISTS (SELECT 1 FROM dbo.BanAn b JOIN @Ban m ON m.TenBan = b.TenBan JOIN dbo.KhuVuc k ON k.MaKhuVuc=b.MaKhuVuc
           WHERE k.TenKhuVuc <> m.KhuVuc OR b.SucChua <> m.SucChua)
    THROW 51125, N'Có bàn trùng tên với bộ dữ liệu kiểm thử. Hãy dùng database kiểm thử riêng.', 1;

INSERT dbo.BanAn(MaKhuVuc, TenBan, SucChua)
SELECT k.MaKhuVuc, m.TenBan, m.SucChua FROM @Ban m
JOIN dbo.KhuVuc k ON k.TenKhuVuc=m.KhuVuc
WHERE NOT EXISTS (SELECT 1 FROM dbo.BanAn b WHERE b.TenBan=m.TenBan);

DECLARE @Mon TABLE (STT int PRIMARY KEY, TenMon nvarchar(100), Nhom nvarchar(80), Gia decimal(18,2), LaNuocUong bit);
INSERT @Mon VALUES
    (1,N'Gỏi xoài tôm khô',N'Khai vị',65000,0),(2,N'Chả giò hải sản',N'Khai vị',79000,0),
    (3,N'Cá kho tộ',N'Món chính',125000,0),(4,N'Cơm gà sốt gừng',N'Món chính',85000,0),
    (5,N'Bò nướng lá lốt',N'Món nướng',119000,0),(6,N'Tôm nướng muối ớt',N'Món nướng',145000,0),
    (7,N'Lẩu gà lá é',N'Lẩu',249000,0),(8,N'Lẩu cá măng chua',N'Lẩu',229000,0),
    (9,N'Sữa chua nếp cẩm',N'Tráng miệng',29000,0),(10,N'Chè hạt sen',N'Tráng miệng',35000,0),
    (11,N'Trà tắc mật ong',N'Nước giải khát',32000,1),(12,N'Nước ép ổi',N'Nước giải khát',39000,1),
    (13,N'Trà sen lạnh',N'Nước giải khát',36000,1),(14,N'Nước chanh sả',N'Nước giải khát',34000,1);

INSERT dbo.NhomMon(TenNhom, LaNuocUong)
SELECT DISTINCT m.Nhom,m.LaNuocUong FROM @Mon m
WHERE NOT EXISTS (SELECT 1 FROM dbo.NhomMon n WHERE n.TenNhom=m.Nhom);

INSERT dbo.MonAn(MaNhomMon, TenMon, GiaBan)
SELECT n.MaNhomMon,m.TenMon,m.Gia FROM @Mon m JOIN dbo.NhomMon n ON n.TenNhom=m.Nhom
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonAn a WHERE a.MaNhomMon=n.MaNhomMon AND a.TenMon=m.TenMon);

DECLARE @MonBan TABLE (STT int PRIMARY KEY, MaMon int, Gia decimal(18,2));
INSERT @MonBan
SELECT m.STT, a.MaMon, a.GiaBan FROM @Mon m
JOIN dbo.NhomMon n ON n.TenNhom=m.Nhom
CROSS APPLY (SELECT TOP(1) MaMon,GiaBan FROM dbo.MonAn WHERE MaNhomMon=n.MaNhomMon AND TenMon=m.TenMon ORDER BY MaMon) a;

DECLARE @Khach TABLE (STT int PRIMARY KEY, Ten nvarchar(80));
INSERT @Khach VALUES (1,N'Tú Anh'),(2,N'Đức Minh'),(3,N'Bảo Trâm'),(4,N'Khánh Duy'),
    (5,N'Ngọc Mai'),(6,N'Anh Thư'),(7,N'Quang Huy'),(8,N'Yến Nhi'),(9,N'Thanh Phong'),(10,N'Hà My');

DECLARE @Lich TABLE (Ngay date, Luot int, Mau nvarchar(40) PRIMARY KEY);
INSERT @Lich
SELECT DATEADD(day, so.Ngay, @TuNgay), l.Luot,
       @DauMau + CONVERT(char(8), DATEADD(day, so.Ngay, @TuNgay), 112) + N'-' + CONVERT(nvarchar(3),l.Luot)
FROM (VALUES (0),(1),(2),(3),(4)) chuc(So)
CROSS JOIN (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) donvi(So)
CROSS APPLY (VALUES(chuc.So*10+donvi.So)) so(Ngay)
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7)) l(Luot)
WHERE so.Ngay < 42 AND l.Luot <= 3 + ABS(DATEDIFF(day, '20000101', DATEADD(day,so.Ngay,@TuNgay)) % 5);

DECLARE @Ngay date, @Luot int, @Mau nvarchar(40);
DECLARE @MaBan int,@SucChua int,@MaPhieu int,@MaDon int,@ThuNgan int,@PhucVu int,@Nhip int;
DECLARE @TenKhach nvarchar(80),@DienThoai nvarchar(25),@Mo datetime2(0),@Tra datetime2(0),@Tong decimal(18,2);
DECLARE lich CURSOR LOCAL FAST_FORWARD FOR
    SELECT Ngay,Luot,Mau FROM @Lich l
    WHERE NOT EXISTS (SELECT 1 FROM dbo.ChiTietDon c WHERE c.GhiChu=l.Mau)
    ORDER BY Ngay,Luot;
OPEN lich;
FETCH NEXT FROM lich INTO @Ngay,@Luot,@Mau;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Nhip = ABS(DATEDIFF(day,'20000101',@Ngay));
    SELECT @MaBan=b.MaBan,@SucChua=b.SucChua FROM @Ban m JOIN dbo.BanAn b ON b.TenBan=m.TenBan
    WHERE m.STT=1+(@Nhip+@Luot*2)%9;
    SELECT @TenKhach=Ten FROM @Khach WHERE STT=1+(@Nhip+@Luot)%10;
    SELECT @ThuNgan=MaTaiKhoan FROM dbo.TaiKhoan WHERE TenDangNhap=CONCAT(N'ktbcr_tn',1+(@Nhip+@Luot)%3);
    SELECT @PhucVu=MaTaiKhoan FROM dbo.TaiKhoan WHERE TenDangNhap=CONCAT(N'ktbcr_pv',1+(@Nhip+@Luot)%2);
    SET @Mo=DATEADD(minute, 570+@Luot*95, CONVERT(datetime2(0),@Ngay));
    SET @Tra=DATEADD(minute, 35+(@Nhip+@Luot)%40, @Mo);
    SET @MaPhieu=NULL;

    IF @Luot IN (1,4,7)
    BEGIN
        SET @DienThoai=CONCAT(N'0004',CONVERT(char(8),@Ngay,112),@Luot);
        INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach,TrangThai,GhiChu)
        VALUES (@MaBan,@TenKhach,@DienThoai,@Mo,1+(@Nhip+@Luot)%@SucChua,N'Đã nhận bàn',N'Khách đến theo lịch');
        SET @MaPhieu=CONVERT(int,SCOPE_IDENTITY());
    END;

    INSERT dbo.DonGoiMon(MaBan,MaPhieu,MaNguoiMoDon,ThoiDiemMo,TenKhach)
    VALUES (@MaBan,@MaPhieu,@PhucVu,@Mo,@TenKhach);
    SET @MaDon=CONVERT(int,SCOPE_IDENTITY());

    INSERT dbo.ChiTietDon(MaDon,MaMon,SoLuong,DonGiaLucGoi,GhiChu,TrangThaiMon,ThoiDiemGuiBep)
    SELECT @MaDon,m.MaMon,l.SoLuong,m.Gia,l.GhiChu,N'Đã phục vụ',DATEADD(minute,8,@Mo)
    FROM (VALUES (1+(@Nhip+@Luot)%10,1+(@Nhip+@Luot)%3,@Mau),
                 (1+(@Nhip+@Luot+3)%10,1+@Luot%2,NULL),
                 (11+(@Nhip+2*@Luot)%4,2+(@Nhip+@Luot)%4,NULL)) l(STT,SoLuong,GhiChu)
    JOIN @MonBan m ON m.STT=l.STT;

    SELECT @Tong=SUM(SoLuong*DonGiaLucGoi) FROM dbo.ChiTietDon WHERE MaDon=@MaDon;
    UPDATE dbo.DonGoiMon SET ThoiDiemDong=@Tra WHERE MaDon=@MaDon;
    INSERT dbo.HoaDon(MaDon,MaThuNgan,ThoiDiemThanhToan,TongTien,TienKhachDua,TrangThai,PhuongThuc)
    VALUES (@MaDon,@ThuNgan,@Tra,@Tong,CEILING(@Tong/50000)*50000,N'Đã thanh toán',N'Tiền mặt');

    FETCH NEXT FROM lich INTO @Ngay,@Luot,@Mau;
END;

CLOSE lich;
DEALLOCATE lich;

-- Bổ sung phiếu hủy, không đến, phiếu đã gán và phiếu online chưa gán bàn.
DECLARE @Loai TABLE (Ma int, TrangThai nvarchar(20), GhiChu nvarchar(250));
INSERT @Loai VALUES (1,N'Đã hủy',N'Khách báo hủy'),(2,N'Không đến',N'Quá giờ hẹn'),
    (3,N'Đã đặt',N'Ưu tiên bàn gần cửa sổ'),(4,N'Chờ xác nhận',N'Phiếu online chưa gán bàn');
INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach,TrangThai,GhiChu)
SELECT CASE WHEN l.Ma=4 THEN NULL ELSE b.MaBan END, k.Ten, so.DienThoai,
       DATEADD(hour,16+l.Ma,CONVERT(datetime2(0),n.Ngay)),
       CASE WHEN l.Ma=4 THEN 8 ELSE 1+(j.So+l.Ma)%b.SucChua END, l.TrangThai,
       CONCAT(l.GhiChu,N' [',@DauMau,N']')
FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) j(So)
CROSS JOIN @Loai l
CROSS APPLY (VALUES (DATEADD(day,CASE WHEN l.Ma IN (1,2) THEN -j.So*4 ELSE j.So+1 END,@DenNgay))) n(Ngay)
CROSS APPLY (VALUES (CONCAT(N'0005',CONVERT(char(8),n.Ngay,112),l.Ma))) so(DienThoai)
JOIN @Khach k ON k.STT=1+(j.So+l.Ma)%10
JOIN @Ban m ON m.STT=1+(j.So+l.Ma)%9
JOIN dbo.BanAn b ON b.TenBan=m.TenBan
WHERE NOT EXISTS (SELECT 1 FROM dbo.PhieuDatBan p WHERE p.SoDienThoai=so.DienThoai);

COMMIT;

SELECT @TuNgay AS TuNgayHoaDon,@DenNgay AS DenNgayHoaDon,@PhieuDenNgay AS DenNgayPhieuDat;
SELECT l.Ngay,COUNT(*) AS SoHoaDon,SUM(h.TongTien) AS DoanhThu
FROM @Lich l JOIN dbo.ChiTietDon c ON c.GhiChu=l.Mau JOIN dbo.HoaDon h ON h.MaDon=c.MaDon
GROUP BY l.Ngay ORDER BY l.Ngay;
SELECT TrangThai,COUNT(*) AS SoPhieu FROM dbo.PhieuDatBan
WHERE (SoDienThoai LIKE N'0004%' OR SoDienThoai LIKE N'0005%')
  AND GioHen>=@TuNgay AND GioHen<DATEADD(day,1,@PhieuDenNgay)
GROUP BY TrangThai ORDER BY TrangThai;
GO
