-- Thêm dữ liệu mẫu cho báo cáo Tình hình đặt bàn.
-- Có thể chạy lại; không tạo trùng theo tên khách và thời gian hẹn.
USE RestaurantManagement;
GO

DECLARE @Ban TABLE (ThuTu int NOT NULL, MaBan int NOT NULL);
INSERT @Ban(ThuTu, MaBan)
SELECT ROW_NUMBER() OVER (ORDER BY MaBan), MaBan
FROM dbo.BanAn;

DECLARE @SoBan int = (SELECT COUNT(*) FROM @Ban);
IF @SoBan = 0
    THROW 51020, N'Chưa có bàn trong dbo.BanAn. Hãy chạy RestaurantManagement.sql trước.', 1;

DECLARE @Mau TABLE
(
    ThuTu int NOT NULL,
    TenKhach nvarchar(80) NOT NULL,
    SoDienThoai nvarchar(25) NOT NULL,
    SoNgay int NOT NULL,
    Gio int NOT NULL,
    SoKhach int NOT NULL,
    TrangThai nvarchar(20) NOT NULL
);
INSERT @Mau VALUES
(1,N'Nguyễn Minh Anh',N'0900000001',-10,10,2,N'Đã nhận bàn'),
(2,N'Trần Hoàng Nam',N'0900000002',-9,11,4,N'Đã nhận bàn'),
(3,N'Lê Thùy Linh',N'0900000003',-8,12,3,N'Đã hủy'),
(4,N'Phạm Quốc Bảo',N'0900000004',-7,18,6,N'Không đến'),
(5,N'Võ Ngọc Mai',N'0900000005',-6,19,2,N'Đã đặt'),
(6,N'Đặng Minh Khang',N'0900000006',-5,10,4,N'Đã đặt'),
(7,N'Bùi Khánh Ly',N'0900000007',-4,11,5,N'Đã nhận bàn'),
(8,N'Hoàng Gia Hân',N'0900000008',-3,12,2,N'Đã đặt'),
(9,N'Đỗ Thành Long',N'0900000009',-2,18,8,N'Đã hủy'),
(10,N'Nguyễn Hà My',N'0900000010',-1,19,4,N'Đã đặt'),
(11,N'Trương Đức Anh',N'0900000011',0,10,6,N'Đã đặt'),
(12,N'Phan Thảo Vy',N'0900000012',0,11,3,N'Đã đặt'),
(13,N'Lý Quốc Huy',N'0900000013',1,12,8,N'Đã đặt'),
(14,N'Ngô Bảo Châu',N'0900000014',1,18,4,N'Đã đặt'),
(15,N'Đinh Thanh Tâm',N'0900000015',2,19,6,N'Đã đặt'),
(16,N'Huỳnh Mai Phương',N'0900000016',3,10,2,N'Đã đặt'),
(17,N'Phạm Minh Tuấn',N'0900000017',4,11,5,N'Đã đặt'),
(18,N'Vũ Ngọc Hạnh',N'0900000018',5,18,4,N'Đã đặt'),
(19,N'Đoàn Anh Tú',N'0900000019',6,19,8,N'Đã đặt'),
(20,N'Nguyễn Thu Trang',N'0900000020',7,12,3,N'Đã đặt');

INSERT dbo.PhieuDatBan(MaBan, TenKhach, SoDienThoai, GioHen, SoKhach, TrangThai)
SELECT b.MaBan, m.TenKhach, m.SoDienThoai,
       DATEADD(hour, m.Gio, DATEADD(day, m.SoNgay, CAST(CAST(GETDATE() AS date) AS datetime2))),
       m.SoKhach, m.TrangThai
FROM @Mau m
JOIN @Ban b ON b.ThuTu = ((m.ThuTu - 1) % @SoBan) + 1
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.PhieuDatBan p
    WHERE p.TenKhach = m.TenKhach
      AND p.SoDienThoai = m.SoDienThoai
);
GO

SELECT TrangThai, COUNT(*) AS SoPhieu, SUM(SoKhach) AS TongSoKhach
FROM dbo.PhieuDatBan
GROUP BY TrangThai;
