-- Dữ liệu demo cho cả nhóm. Chạy sau 010_MenuVaBan.sql. Có thể chạy lại.
-- Không có tài khoản: mỗi máy tự tạo Quản lý ở lần mở ứng dụng đầu tiên.
-- Tên khách và số điện thoại là dữ liệu bịa để thử.
USE RestaurantManagement;
GO

-- Thêm bàn 22 đến 31 (bàn 01-21 đã có trong 010).
INSERT dbo.BanAn (MaKhuVuc, TenBan, SucChua)
SELECT k.MaKhuVuc, m.TenBan, 4
FROM (VALUES
    (N'Phòng VIP', N'Bàn 22'), (N'Phòng VIP', N'Bàn 23'), (N'Phòng VIP', N'Bàn 24'),
    (N'Phòng VIP', N'Bàn 25'), (N'Phòng VIP', N'Bàn 26'), (N'Phòng VIP', N'Bàn 27'),
    (N'Phòng VIP', N'Bàn 28'), (N'Phòng VIP', N'Bàn 29'), (N'Phòng VIP', N'Bàn 30'),
    (N'Sân vườn', N'Bàn 31')) m(TenKhuVuc, TenBan)
JOIN dbo.KhuVuc k ON k.TenKhuVuc = m.TenKhuVuc
WHERE NOT EXISTS (SELECT 1 FROM dbo.BanAn b WHERE b.TenBan = m.TenBan);
GO

-- Nhóm "Món nhà hàng".
INSERT dbo.NhomMon (TenNhom, LaNuocUong)
SELECT N'Món nhà hàng', 0
WHERE NOT EXISTS (SELECT 1 FROM dbo.NhomMon WHERE TenNhom = N'Món nhà hàng');
GO

INSERT dbo.MonAn (MaNhomMon, TenMon, GiaBan, TinhTrangBan)
SELECT n.MaNhomMon, m.TenMon, m.GiaBan, m.TinhTrang
FROM (VALUES
    (N'Cơm gà', 55000, N'Đang bán'), (N'Trà đào', 30000, N'Đang bán'),
    (N'Canh chua', 45000, N'Đang bán'), (N'Bánh flan', 20000, N'Tạm hết')) m(TenMon, GiaBan, TinhTrang)
JOIN dbo.NhomMon n ON n.TenNhom = N'Món nhà hàng'
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonAn x WHERE x.MaNhomMon = n.MaNhomMon AND x.TenMon = m.TenMon);
GO

-- Phiếu đặt bàn mẫu. Giờ hẹn tính theo ngày chạy script nên demo ngày nào cũng dùng được.
DECLARE @homNay datetime2 = CAST(CAST(SYSDATETIME() AS date) AS datetime2);
DECLARE @Phieu TABLE (TenKhach nvarchar(80), SoDienThoai nvarchar(25), Ngay int, Gio int,
                      SoKhach int, TenBan nvarchar(60), TrangThai nvarchar(20));
INSERT @Phieu VALUES
(N'Trần Thu Hà',     '0912468035',  0, 19, 4, N'Bàn 03', N'Đã đặt'),
(N'Lê Quốc Bảo',     '0938572614',  0, 20, 6, N'Bàn 08', N'Đã đặt'),
(N'Nguyễn Minh Anh', '0907315248',  1, 18, 2, N'Bàn 23', N'Đã đặt'),
(N'Võ Minh Khang',   '0905827391',  1, 12, 4, N'Bàn 16', N'Đã đặt'),
(N'Phạm Ngọc Lan',   '0983046127',  1, 20, 8, NULL,      N'Chờ xác nhận'),
(N'Đặng Thanh Trúc', '0976134820', -1, 18, 10, N'Bàn 14', N'Đã hủy');

INSERT dbo.PhieuDatBan (MaBan, TenKhach, SoDienThoai, GioHen, SoKhach, TrangThai)
SELECT b.MaBan, p.TenKhach, p.SoDienThoai,
       DATEADD(hour, p.Gio, DATEADD(day, p.Ngay, @homNay)), p.SoKhach, p.TrangThai
FROM @Phieu p
LEFT JOIN dbo.BanAn b ON b.TenBan = p.TenBan
WHERE NOT EXISTS (SELECT 1 FROM dbo.PhieuDatBan x
                  WHERE x.TenKhach = p.TenKhach AND x.SoDienThoai = p.SoDienThoai);
GO
