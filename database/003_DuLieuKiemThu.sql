-- Chạy sau RestaurantManagement.sql, 002_TaiKhoan.sql và ThanhToan.sql.
-- Dữ liệu mẫu cho các kịch bản kiểm thử. Chạy lại giữ nguyên các kịch bản đã tạo.
USE RestaurantManagement;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRAN;

-- Đổi tên dữ liệu do bản cũ tạo, giữ nguyên mã và các liên kết hóa đơn.
DECLARE @doiTenBan table (TenCu nvarchar(60), TenMoi nvarchar(60));
INSERT @doiTenBan VALUES
    (N'DEMO 01 - Bàn trống', N'Bàn phòng riêng 01'),
    (N'DEMO 02 - Khách đặt', N'Bàn phòng riêng 02'),
    (N'DEMO 03 - Vừa gửi bếp', N'Bàn phòng riêng 03'),
    (N'DEMO 04 - Đang chế biến', N'Bàn phòng riêng 04'),
    (N'DEMO 05 - Chờ mang món', N'Bàn phòng riêng 05'),
    (N'DEMO 06 - Chờ thanh toán', N'Bàn phòng riêng 06'),
    (N'DEMO 07 - Đã thanh toán', N'Bàn phòng riêng 07'),
    (N'DEMO 08 - Thử từ chối', N'Bàn phòng riêng 08'),
    (N'DEMO 09 - Lịch sử report', N'Bàn phòng riêng 09');

IF EXISTS (
    SELECT 1 FROM @doiTenBan t
    JOIN dbo.BanAn cu ON cu.TenBan = t.TenCu
    JOIN dbo.BanAn moi ON moi.TenBan = t.TenMoi
)
    THROW 51053, N'Tên bàn mới đã được sử dụng. Kiểm tra trước khi đổi tên.', 1;

UPDATE p SET TenKhach = N'Nguyễn Minh Anh'
FROM dbo.PhieuDatBan p JOIN dbo.BanAn b ON b.MaBan = p.MaBan
WHERE p.TenKhach = N'Khách DEMO' AND p.SoDienThoai = N'0000000000'
  AND b.TenBan IN (N'DEMO 02 - Khách đặt', N'Bàn phòng riêng 02');

UPDATE b SET TenBan = t.TenMoi
FROM dbo.BanAn b JOIN @doiTenBan t ON b.TenBan = t.TenCu;

UPDATE dbo.KhuVuc SET TenKhuVuc = N'Khu phòng riêng'
WHERE TenKhuVuc = N'DEMO - Khu thử';

UPDATE dbo.NhomMon SET TenNhom = N'Món nhà hàng'
WHERE TenNhom = N'DEMO - Thực đơn';

UPDATE m SET TenMon = t.TenMoi
FROM dbo.MonAn m
JOIN (VALUES
    (N'DEMO - Cơm gà', N'Cơm gà'),
    (N'DEMO - Trà đào', N'Trà đào'),
    (N'DEMO - Canh chua', N'Canh chua'),
    (N'DEMO - Bánh flan', N'Bánh flan')
) t(TenCu, TenMoi) ON m.TenMon = t.TenCu;

DECLARE @nguoi int = (SELECT TOP (1) t.MaTaiKhoan FROM dbo.TaiKhoan t
    JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro
    WHERE v.TenVaiTro=N'Quản lý' AND t.DangHoatDong=1 ORDER BY t.MaTaiKhoan);
IF @nguoi IS NULL
    THROW 51050, N'Hãy tạo tài khoản Quản lý trong ứng dụng trước khi nạp dữ liệu mẫu.', 1;

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVuc WITH (UPDLOCK,HOLDLOCK) WHERE TenKhuVuc=N'Khu phòng riêng')
    INSERT dbo.KhuVuc(TenKhuVuc) VALUES(N'Khu phòng riêng');
DECLARE @khu int = (SELECT MaKhuVuc FROM dbo.KhuVuc WHERE TenKhuVuc=N'Khu phòng riêng');

IF NOT EXISTS (SELECT 1 FROM dbo.NhomMon WHERE TenNhom=N'Món nhà hàng')
    INSERT dbo.NhomMon(TenNhom) VALUES(N'Món nhà hàng');
DECLARE @nhom int = (SELECT MaNhomMon FROM dbo.NhomMon WHERE TenNhom=N'Món nhà hàng');

INSERT dbo.MonAn(MaNhomMon,TenMon,GiaBan,TinhTrangBan)
SELECT @nhom, m.TenMon,m.GiaBan,m.TrangThai
FROM (VALUES
    (N'Cơm gà',55000,N'Đang bán'),
    (N'Trà đào',30000,N'Đang bán'),
    (N'Canh chua',45000,N'Đang bán'),
    (N'Bánh flan',20000,N'Tạm hết')
) m(TenMon,GiaBan,TrangThai)
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonAn x WHERE x.MaNhomMon=@nhom AND x.TenMon=m.TenMon);

DECLARE @kichBan table (TenBan nvarchar(60), TrangThaiBan nvarchar(30), TrangThaiMon nvarchar(30), DaDong bit);
INSERT @kichBan VALUES
    (N'Bàn phòng riêng 01',N'Sẵn sàng',NULL,0),
    (N'Bàn phòng riêng 02',N'Sẵn sàng',NULL,0),
    (N'Bàn phòng riêng 03',N'Đang phục vụ',N'Đang chế biến',0),
    (N'Bàn phòng riêng 04',N'Đang phục vụ',N'Đang chế biến',0),
    (N'Bàn phòng riêng 05',N'Đang phục vụ',N'Sẵn sàng phục vụ',0),
    (N'Bàn phòng riêng 06',N'Đang phục vụ',N'Đã phục vụ',0),
    (N'Bàn phòng riêng 07',N'Chờ dọn',N'Đã phục vụ',1),
    (N'Bàn phòng riêng 08',N'Đang phục vụ',N'Đang chế biến',0);

DECLARE @banMoi table (MaBan int,TenBan nvarchar(60));
INSERT dbo.BanAn(MaKhuVuc,TenBan,SucChua,TrangThai)
OUTPUT inserted.MaBan,inserted.TenBan INTO @banMoi
SELECT @khu,k.TenBan,4,k.TrangThaiBan FROM @kichBan k
WHERE NOT EXISTS (SELECT 1 FROM dbo.BanAn b WHERE b.TenBan=k.TenBan);

INSERT dbo.PhieuDatBan(MaBan,TenKhach,SoDienThoai,GioHen,SoKhach,TrangThai)
SELECT MaBan,N'Nguyễn Minh Anh',N'0000000000',DATEADD(hour,1,SYSDATETIME()),2,N'Đã đặt'
FROM @banMoi WHERE TenBan=N'Bàn phòng riêng 02';

DECLARE @donMoi table (MaDon int,MaBan int);
INSERT dbo.DonGoiMon(MaBan,MaNguoiMoDon,ThoiDiemMo)
OUTPUT inserted.MaDon,inserted.MaBan INTO @donMoi
SELECT b.MaBan,@nguoi,DATEADD(minute,-30,SYSDATETIME())
FROM @banMoi b JOIN @kichBan k ON k.TenBan=b.TenBan
WHERE k.TrangThaiMon IS NOT NULL;

INSERT dbo.ChiTietDon(MaDon,MaMon,SoLuong,DonGiaLucGoi,GhiChu,TrangThaiMon)
SELECT d.MaDon,m.MaMon,CASE WHEN m.TenMon=N'Cơm gà' THEN 2 ELSE 1 END,m.GiaBan,
    CASE WHEN m.TenMon=N'Trà đào' THEN N'Ít đá' END,k.TrangThaiMon
FROM @donMoi d JOIN @banMoi b ON b.MaBan=d.MaBan JOIN @kichBan k ON k.TenBan=b.TenBan
JOIN dbo.MonAn m ON m.MaNhomMon=@nhom AND m.TenMon IN (N'Cơm gà',N'Trà đào');

UPDATE d SET ThoiDiemDong=SYSDATETIME()
FROM dbo.DonGoiMon d JOIN @donMoi x ON x.MaDon=d.MaDon
JOIN @banMoi b ON b.MaBan=x.MaBan JOIN @kichBan k ON k.TenBan=b.TenBan
WHERE k.DaDong=1;

INSERT dbo.HoaDon (MaDon,MaThuNgan,ThoiDiemThanhToan,TongTien,TienKhachDua,TrangThai,PhuongThuc)
SELECT d.MaDon,@nguoi,d.ThoiDiemDong,SUM(c.SoLuong*c.DonGiaLucGoi),
    SUM(c.SoLuong*c.DonGiaLucGoi),N'Đã thanh toán',N'Tiền mặt'
FROM dbo.DonGoiMon d JOIN @donMoi x ON x.MaDon=d.MaDon JOIN dbo.ChiTietDon c ON c.MaDon=d.MaDon
WHERE d.ThoiDiemDong IS NOT NULL GROUP BY d.MaDon,d.ThoiDiemDong;


-- Dữ liệu lịch sử để đối chiếu report theo ngày. Mã kịch bản nằm trong ghi chú món.
IF NOT EXISTS (SELECT 1 FROM dbo.BanAn WHERE TenBan=N'Bàn phòng riêng 09')
    INSERT dbo.BanAn(MaKhuVuc,TenBan,SucChua) VALUES(@khu,N'Bàn phòng riêng 09',4);
DECLARE @banLichSu int = (SELECT MaBan FROM dbo.BanAn WHERE TenBan=N'Bàn phòng riêng 09');
DECLARE @ga int = (SELECT MIN(MaMon) FROM dbo.MonAn WHERE MaNhomMon=@nhom AND TenMon=N'Cơm gà');
DECLARE @tra int = (SELECT MIN(MaMon) FROM dbo.MonAn WHERE MaNhomMon=@nhom AND TenMon=N'Trà đào');
DECLARE @homNay datetime2(0) = CONVERT(date,SYSDATETIME());
DECLARE @lichSu table
(
    MaMau nvarchar(40) PRIMARY KEY,
    ThanhToanLuc datetime2(0) UNIQUE,
    SoPhanGa int,
    SoLyTra int
);
INSERT @lichSu VALUES
    (N'LICH-SU-01',DATEADD(hour,11,DATEADD(day,-6,@homNay)),2,1),
    (N'LICH-SU-02',DATEADD(hour,19,DATEADD(day,-6,@homNay)),1,2),
    (N'LICH-SU-03',DATEADD(hour,12,DATEADD(day,-5,@homNay)),3,0),
    (N'LICH-SU-04',DATEADD(hour,18,DATEADD(day,-4,@homNay)),1,1),
    (N'LICH-SU-05',DATEADD(hour,12,DATEADD(day,-2,@homNay)),2,2),
    (N'LICH-SU-06',DATEADD(hour,18,DATEADD(day,-2,@homNay)),4,1),
    (N'LICH-SU-07',DATEADD(hour,17,DATEADD(day,-1,@homNay)),2,0),
    (N'LICH-SU-08',DATEADD(hour,20,DATEADD(day,-1,@homNay)),3,2);


-- Mỗi lượt tạo một đơn và đóng ngay để giữ ràng buộc mỗi bàn chỉ có một đơn mở.
DECLARE @maMau nvarchar(40), @thanhToanLuc datetime2(0), @soGa int, @soTra int, @maDonLichSu int;
DECLARE donMau CURSOR LOCAL FAST_FORWARD FOR
    SELECT l.MaMau,l.ThanhToanLuc,l.SoPhanGa,l.SoLyTra FROM @lichSu l
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.ChiTietDon c JOIN dbo.DonGoiMon d ON d.MaDon=c.MaDon
        WHERE d.MaBan=@banLichSu
          AND c.GhiChu IN (l.MaMau, REPLACE(l.MaMau, N'LICH-SU-', N'DEMO-REPORT-'))
    );
OPEN donMau;
FETCH NEXT FROM donMau INTO @maMau,@thanhToanLuc,@soGa,@soTra;
WHILE @@FETCH_STATUS=0
BEGIN
    INSERT dbo.DonGoiMon(MaBan,MaNguoiMoDon,ThoiDiemMo)
    VALUES(@banLichSu,@nguoi,DATEADD(minute,-40,@thanhToanLuc));
    SET @maDonLichSu = CONVERT(int,SCOPE_IDENTITY());

    INSERT dbo.ChiTietDon(MaDon,MaMon,SoLuong,DonGiaLucGoi,GhiChu,TrangThaiMon,ThoiDiemGuiBep)
    VALUES(@maDonLichSu,@ga,@soGa,55000,@maMau,N'Đã phục vụ',DATEADD(minute,-35,@thanhToanLuc));
    IF @soTra>0
        INSERT dbo.ChiTietDon(MaDon,MaMon,SoLuong,DonGiaLucGoi,TrangThaiMon,ThoiDiemGuiBep)
        VALUES(@maDonLichSu,@tra,@soTra,30000,N'Đã phục vụ',DATEADD(minute,-30,@thanhToanLuc));

    UPDATE dbo.DonGoiMon SET ThoiDiemDong=@thanhToanLuc WHERE MaDon=@maDonLichSu;
    DECLARE @tongMau decimal(18,2) = @soGa*55000 + @soTra*30000;
    INSERT dbo.HoaDon(MaDon,MaThuNgan,ThoiDiemThanhToan,TongTien,TienKhachDua,TrangThai,PhuongThuc)
    VALUES(@maDonLichSu,@nguoi,@thanhToanLuc,@tongMau,@tongMau,N'Đã thanh toán',N'Tiền mặt');

    FETCH NEXT FROM donMau INTO @maMau,@thanhToanLuc,@soGa,@soTra;
END;
CLOSE donMau;
DEALLOCATE donMau;

COMMIT;
GO
SELECT b.TenBan,b.TrangThai,p.MaPhieu,d.MaDon,h.MaHoaDon
FROM dbo.BanAn b LEFT JOIN dbo.PhieuDatBan p ON p.MaBan=b.MaBan
LEFT JOIN dbo.DonGoiMon d ON d.MaBan=b.MaBan LEFT JOIN dbo.HoaDon h ON h.MaDon=d.MaDon
WHERE b.TenBan LIKE N'Bàn phòng riêng 0%' ORDER BY b.TenBan,d.MaDon;
