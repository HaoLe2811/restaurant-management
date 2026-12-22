-- Chạy trên SQL Server bằng SSMS. Có thể chạy lại nếu lần trước chưa hoàn tất.
IF DB_ID(N'RestaurantManagement') IS NULL
    CREATE DATABASE RestaurantManagement;
GO
USE RestaurantManagement;
GO

IF OBJECT_ID(N'dbo.VaiTro', N'U') IS NULL
CREATE TABLE dbo.VaiTro
(
    MaVaiTro int IDENTITY PRIMARY KEY,
    TenVaiTro nvarchar(50) NOT NULL UNIQUE
);

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
CREATE TABLE dbo.TaiKhoan
(
    MaTaiKhoan int IDENTITY PRIMARY KEY,
    MaVaiTro int NOT NULL REFERENCES dbo.VaiTro(MaVaiTro),
    TenDangNhap nvarchar(50) NOT NULL UNIQUE,
    MatKhauBam nvarchar(255) NOT NULL,
    HoTen nvarchar(100) NOT NULL,
    DangHoatDong bit NOT NULL DEFAULT 1
);

IF OBJECT_ID(N'dbo.KhuVuc', N'U') IS NULL
CREATE TABLE dbo.KhuVuc
(
    MaKhuVuc int IDENTITY PRIMARY KEY,
    TenKhuVuc nvarchar(60) NOT NULL UNIQUE
);

IF OBJECT_ID(N'dbo.BanAn', N'U') IS NULL
CREATE TABLE dbo.BanAn
(
    MaBan int IDENTITY PRIMARY KEY,
    MaKhuVuc int NOT NULL REFERENCES dbo.KhuVuc(MaKhuVuc),
    TenBan nvarchar(60) NOT NULL UNIQUE,
    SucChua int NOT NULL CHECK (SucChua > 0),
    TrangThai nvarchar(30) NOT NULL DEFAULT N'Sẵn sàng'
        CHECK (TrangThai IN (N'Sẵn sàng', N'Đã đặt', N'Đang phục vụ', N'Chờ dọn'))
);

IF OBJECT_ID(N'dbo.PhieuDatBan', N'U') IS NULL
CREATE TABLE dbo.PhieuDatBan
(
    MaPhieu int IDENTITY PRIMARY KEY,
    MaBan int NULL REFERENCES dbo.BanAn(MaBan),
    TenKhach nvarchar(80) NOT NULL,
    SoDienThoai nvarchar(25) NOT NULL,
    GioHen datetime2(0) NOT NULL,
    SoKhach int NOT NULL CHECK (SoKhach > 0),
    TrangThai nvarchar(20) NOT NULL DEFAULT N'Đã đặt'
        CONSTRAINT CK_PhieuDatBan_TrangThai CHECK (TrangThai IN (N'Chờ xác nhận', N'Đã đặt', N'Đã nhận bàn', N'Đã hủy', N'Không đến')),
    CONSTRAINT CK_PhieuDatBan_GanBan CHECK (
        (TrangThai = N'Chờ xác nhận' AND MaBan IS NULL)
        OR (TrangThai IN (N'Đã đặt', N'Đã nhận bàn') AND MaBan IS NOT NULL)
        OR TrangThai IN (N'Đã hủy', N'Không đến'))
);
-- Ghi chú của khách khi đặt bàn.
IF COL_LENGTH(N'dbo.PhieuDatBan', N'GhiChu') IS NULL
    ALTER TABLE dbo.PhieuDatBan ADD GhiChu nvarchar(250) NOT NULL DEFAULT N'';
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PhieuDatBan') AND name = N'IX_PhieuDatBan_Ban_GioHen')
CREATE INDEX IX_PhieuDatBan_Ban_GioHen
    ON dbo.PhieuDatBan(MaBan, GioHen);

IF OBJECT_ID(N'dbo.NhomMon', N'U') IS NULL
CREATE TABLE dbo.NhomMon
(
    MaNhomMon int IDENTITY PRIMARY KEY,
    TenNhom nvarchar(80) NOT NULL UNIQUE
);

-- Phân biệt nhóm thức ăn và nhóm nước uống trên menu gọi món.
IF COL_LENGTH(N'dbo.NhomMon', N'LaNuocUong') IS NULL
    ALTER TABLE dbo.NhomMon ADD LaNuocUong bit NOT NULL DEFAULT 0;

IF OBJECT_ID(N'dbo.MonAn', N'U') IS NULL
CREATE TABLE dbo.MonAn
(
    MaMon int IDENTITY PRIMARY KEY,
    MaNhomMon int NOT NULL REFERENCES dbo.NhomMon(MaNhomMon),
    TenMon nvarchar(100) NOT NULL,
    GiaBan decimal(18,2) NOT NULL CHECK (GiaBan >= 0),
    TinhTrangBan nvarchar(20) NOT NULL DEFAULT N'Đang bán'
        CHECK (TinhTrangBan IN (N'Đang bán', N'Tạm hết', N'Ngừng bán'))
);

IF OBJECT_ID(N'dbo.DonGoiMon', N'U') IS NULL
CREATE TABLE dbo.DonGoiMon
(
    MaDon int IDENTITY PRIMARY KEY,
    MaBan int NOT NULL REFERENCES dbo.BanAn(MaBan),
    MaPhieu int NULL REFERENCES dbo.PhieuDatBan(MaPhieu),
    MaNguoiMoDon int NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
    ThoiDiemMo datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
    ThoiDiemDong datetime2(0) NULL,
    TenKhach nvarchar(80) NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.DonGoiMon') AND name = N'UX_DonGoiMon_BanDangMo')
CREATE UNIQUE INDEX UX_DonGoiMon_BanDangMo
    ON dbo.DonGoiMon(MaBan) WHERE ThoiDiemDong IS NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.DonGoiMon') AND name = N'UX_DonGoiMon_Phieu')
CREATE UNIQUE INDEX UX_DonGoiMon_Phieu
    ON dbo.DonGoiMon(MaPhieu) WHERE MaPhieu IS NOT NULL;

IF OBJECT_ID(N'dbo.ChiTietDon', N'U') IS NULL
CREATE TABLE dbo.ChiTietDon
(
    MaChiTiet int IDENTITY PRIMARY KEY,
    MaDon int NOT NULL REFERENCES dbo.DonGoiMon(MaDon),
    MaMon int NOT NULL REFERENCES dbo.MonAn(MaMon),
    SoLuong int NOT NULL CHECK (SoLuong > 0),
    DonGiaLucGoi decimal(18,2) NOT NULL CHECK (DonGiaLucGoi >= 0),
    GhiChu nvarchar(250) NULL,
    TrangThaiMon nvarchar(30) NOT NULL DEFAULT N'Đã gửi bếp'
        CHECK (TrangThaiMon IN (N'Đã gửi bếp', N'Đang chế biến',
            N'Sẵn sàng phục vụ', N'Đã phục vụ', N'Đã hủy', N'Bị từ chối')),
    ThoiDiemGuiBep datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
    ThoiDiemHuyHoacTuChoi datetime2(0) NULL,
    LyDoTuChoi nvarchar(250) NULL
);

-- Món bếp đã xác nhận xong nhưng phiếu chưa bấm Xong đơn.
IF COL_LENGTH(N'dbo.ChiTietDon', N'ChoTraDon') IS NULL
    ALTER TABLE dbo.ChiTietDon ADD ChoTraDon bit NOT NULL DEFAULT 0;

IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
CREATE TABLE dbo.HoaDon
(
    MaHoaDon int IDENTITY PRIMARY KEY,
    MaDon int NOT NULL UNIQUE REFERENCES dbo.DonGoiMon(MaDon),
    MaThuNgan int NOT NULL REFERENCES dbo.TaiKhoan(MaTaiKhoan),
    ThoiDiemThanhToan datetime2(0) NOT NULL DEFAULT SYSDATETIME(),
    TongTien decimal(18,2) NOT NULL CHECK (TongTien >= 0),
    TienKhachDua decimal(18,2) NOT NULL,
    CONSTRAINT CK_HoaDon_TienKhachDua CHECK (TienKhachDua >= TongTien)
);

-- Dữ liệu mẫu cho màn hình Bàn ăn.
IF NOT EXISTS (SELECT 1 FROM dbo.VaiTro)
INSERT INTO dbo.VaiTro(TenVaiTro)
VALUES (N'Quản lý'), (N'Phục vụ'), (N'Thu ngân'), (N'Bếp');

IF NOT EXISTS (SELECT 1 FROM dbo.KhuVuc)
INSERT INTO dbo.KhuVuc(TenKhuVuc)
VALUES (N'Tầng trệt'), (N'Sân vườn');

IF NOT EXISTS (SELECT 1 FROM dbo.BanAn)
INSERT INTO dbo.BanAn(MaKhuVuc, TenBan, SucChua)
SELECT MaKhuVuc, N'Bàn 01', 4 FROM dbo.KhuVuc WHERE TenKhuVuc = N'Tầng trệt'
UNION ALL
SELECT MaKhuVuc, N'Bàn 02', 6 FROM dbo.KhuVuc WHERE TenKhuVuc = N'Sân vườn';

IF NOT EXISTS (SELECT 1 FROM dbo.NhomMon)
INSERT INTO dbo.NhomMon(TenNhom)
VALUES (N'Món chính'), (N'Đồ uống');
EXEC(N'UPDATE dbo.NhomMon SET LaNuocUong = 1 WHERE TenNhom = N''Đồ uống''');

IF NOT EXISTS (SELECT 1 FROM dbo.MonAn)
INSERT INTO dbo.MonAn(MaNhomMon, TenMon, GiaBan)
SELECT MaNhomMon, N'Cơm gà', 65000 FROM dbo.NhomMon WHERE TenNhom = N'Món chính'
UNION ALL
SELECT MaNhomMon, N'Trà đào', 30000 FROM dbo.NhomMon WHERE TenNhom = N'Đồ uống';

SELECT TenBan, SucChua, TrangThai FROM dbo.BanAn ORDER BY TenBan;
