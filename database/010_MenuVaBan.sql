-- Chạy sau RestaurantManagement.sql (và sau 006_Them20Ban.sql nếu đã chạy).
-- Sắp bàn theo số trong từng khu vực và thêm thực đơn mẫu. Có thể chạy lại.
USE RestaurantManagement;
GO

IF COL_LENGTH(N'dbo.NhomMon', N'LaNuocUong') IS NULL
    ALTER TABLE dbo.NhomMon ADD LaNuocUong bit NOT NULL DEFAULT 0;
GO

INSERT dbo.KhuVuc (TenKhuVuc)
SELECT x.TenKhuVuc
FROM (VALUES (N'Tầng trệt'), (N'Tầng lầu'), (N'Phòng VIP'), (N'Sân vườn')) x(TenKhuVuc)
WHERE NOT EXISTS (SELECT 1 FROM dbo.KhuVuc k WHERE k.TenKhuVuc = x.TenKhuVuc);
GO

DECLARE @Ban TABLE (TenKhuVuc nvarchar(60), TenBan nvarchar(60), SucChua int);
INSERT @Ban VALUES
(N'Tầng trệt',N'Bàn 01',4),(N'Tầng trệt',N'Bàn 02',4),(N'Tầng trệt',N'Bàn 03',4),(N'Tầng trệt',N'Bàn 04',4),(N'Tầng trệt',N'Bàn 05',6),
(N'Tầng lầu',N'Bàn 06',4),(N'Tầng lầu',N'Bàn 07',4),(N'Tầng lầu',N'Bàn 08',6),(N'Tầng lầu',N'Bàn 09',6),(N'Tầng lầu',N'Bàn 10',8),
(N'Phòng VIP',N'Bàn 11',8),(N'Phòng VIP',N'Bàn 12',8),(N'Phòng VIP',N'Bàn 13',10),(N'Phòng VIP',N'Bàn 14',10),(N'Phòng VIP',N'Bàn 15',12),
(N'Sân vườn',N'Bàn 16',4),(N'Sân vườn',N'Bàn 17',6),(N'Sân vườn',N'Bàn 18',6),(N'Sân vườn',N'Bàn 19',6),(N'Sân vườn',N'Bàn 20',8),(N'Sân vườn',N'Bàn 21',8);

-- Bàn đã có thì chuyển về đúng khu vực.
UPDATE b SET MaKhuVuc = k.MaKhuVuc, SucChua = m.SucChua
FROM dbo.BanAn b
JOIN @Ban m ON m.TenBan = b.TenBan
JOIN dbo.KhuVuc k ON k.TenKhuVuc = m.TenKhuVuc;

INSERT dbo.BanAn (MaKhuVuc, TenBan, SucChua)
SELECT k.MaKhuVuc, m.TenBan, m.SucChua
FROM @Ban m
JOIN dbo.KhuVuc k ON k.TenKhuVuc = m.TenKhuVuc
WHERE NOT EXISTS (SELECT 1 FROM dbo.BanAn b WHERE b.TenBan = m.TenBan);
GO

DECLARE @Nhom TABLE (TenNhom nvarchar(80), LaNuocUong bit);
INSERT @Nhom VALUES
(N'Đồ nướng',0),(N'Đồ hấp',0),(N'Món xào',0),(N'Món chính',0),
(N'Đồ uống',1),(N'Nước ngọt',1),(N'Bia',1);

INSERT dbo.NhomMon (TenNhom, LaNuocUong)
SELECT n.TenNhom, n.LaNuocUong FROM @Nhom n
WHERE NOT EXISTS (SELECT 1 FROM dbo.NhomMon x WHERE x.TenNhom = n.TenNhom);

UPDATE x SET LaNuocUong = n.LaNuocUong
FROM dbo.NhomMon x JOIN @Nhom n ON n.TenNhom = x.TenNhom;
GO

DECLARE @Mon TABLE (TenNhom nvarchar(80), TenMon nvarchar(100), GiaBan decimal(18,2));
INSERT @Mon VALUES
(N'Đồ nướng',N'Sườn nướng',95000),(N'Đồ nướng',N'Gà nướng',180000),(N'Đồ nướng',N'Bò nướng',150000),(N'Đồ nướng',N'Mực nướng',120000),
(N'Đồ hấp',N'Cá hấp',160000),(N'Đồ hấp',N'Tôm hấp',140000),(N'Đồ hấp',N'Há cảo',55000),
(N'Món xào',N'Mì xào',60000),(N'Món xào',N'Rau xào',40000),(N'Món xào',N'Bò lúc lắc',135000),
(N'Món chính',N'Cơm gà',55000),(N'Món chính',N'Cơm chiên',50000),(N'Món chính',N'Lẩu thái',250000),
(N'Nước ngọt',N'Coca',20000),(N'Nước ngọt',N'7Up',20000),
(N'Đồ uống',N'Trà đào',35000),(N'Đồ uống',N'Nước cam',40000),(N'Đồ uống',N'Trà đá',5000),
(N'Bia',N'Bia Tiger',25000),(N'Bia',N'Bia Heineken',30000);

-- Món trùng tên đã có thì giữ nguyên giá cũ.
INSERT dbo.MonAn (MaNhomMon, TenMon, GiaBan)
SELECT n.MaNhomMon, m.TenMon, m.GiaBan
FROM @Mon m
JOIN dbo.NhomMon n ON n.TenNhom = m.TenNhom
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonAn x WHERE x.TenMon = m.TenMon);
GO
