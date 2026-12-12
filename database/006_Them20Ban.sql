-- Chạy sau RestaurantManagement.sql.
-- Có thể chạy lại; các bàn đã tồn tại sẽ không bị tạo trùng.
USE RestaurantManagement;
GO

INSERT dbo.KhuVuc (TenKhuVuc)
SELECT x.TenKhuVuc
FROM (VALUES (N'Tầng trệt'), (N'Tầng lầu'), (N'Phòng VIP'), (N'Sân vườn')) x(TenKhuVuc)
WHERE NOT EXISTS (SELECT 1 FROM dbo.KhuVuc k WHERE k.TenKhuVuc = x.TenKhuVuc);
GO

DECLARE @Ban TABLE (TenKhuVuc nvarchar(60), TenBan nvarchar(60), SucChua int);
INSERT @Ban VALUES
(N'Tầng trệt',N'Bàn 02',4),(N'Tầng trệt',N'Bàn 03',4),(N'Tầng trệt',N'Bàn 04',4),(N'Tầng trệt',N'Bàn 05',6),(N'Tầng trệt',N'Bàn 06',6),
(N'Tầng lầu',N'Bàn 07',4),(N'Tầng lầu',N'Bàn 08',4),(N'Tầng lầu',N'Bàn 09',6),(N'Tầng lầu',N'Bàn 10',6),(N'Tầng lầu',N'Bàn 11',8),
(N'Phòng VIP',N'Bàn 12',8),(N'Phòng VIP',N'Bàn 13',8),(N'Phòng VIP',N'Bàn 14',10),(N'Phòng VIP',N'Bàn 15',10),(N'Phòng VIP',N'Bàn 16',12),
(N'Sân vườn',N'Bàn 17',4),(N'Sân vườn',N'Bàn 18',6),(N'Sân vườn',N'Bàn 19',6),(N'Sân vườn',N'Bàn 20',8),(N'Sân vườn',N'Bàn 21',8);

INSERT dbo.BanAn (MaKhuVuc, TenBan, SucChua, TrangThai)
SELECT k.MaKhuVuc, b.TenBan, b.SucChua, N'Sẵn sàng'
FROM @Ban b
JOIN dbo.KhuVuc k ON k.TenKhuVuc = b.TenKhuVuc
WHERE NOT EXISTS (SELECT 1 FROM dbo.BanAn x WHERE x.TenBan = b.TenBan);
GO

SELECT k.TenKhuVuc, b.TenBan, b.SucChua, b.TrangThai
FROM dbo.BanAn b JOIN dbo.KhuVuc k ON k.MaKhuVuc = b.MaKhuVuc
ORDER BY k.TenKhuVuc, b.TenBan;
