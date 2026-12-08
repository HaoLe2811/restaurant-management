-- Chạy SAU RestaurantManagement.sql. Sao lưu DB chung trước khi áp dụng.
USE RestaurantManagement;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
IF COL_LENGTH('dbo.PhieuDatBan','TienCocDaThu') IS NULL
    ALTER TABLE dbo.PhieuDatBan ADD TienCocDaThu decimal(18,2) NOT NULL DEFAULT 0 CHECK (TienCocDaThu >= 0);
IF COL_LENGTH('dbo.HoaDon','TrangThai') IS NULL
BEGIN
    ALTER TABLE dbo.HoaDon ADD TrangThai nvarchar(20) NOT NULL DEFAULT N'Đã thanh toán',
        TienCoc decimal(18,2) NOT NULL DEFAULT 0, TienTraCoc decimal(18,2) NOT NULL DEFAULT 0,
        PhuongThuc nvarchar(20) NOT NULL DEFAULT N'Tiền mặt';
    ALTER TABLE dbo.HoaDon DROP CONSTRAINT CK_HoaDon_TienKhachDua;
    ALTER TABLE dbo.HoaDon ALTER COLUMN ThoiDiemThanhToan datetime2(0) NULL;
END;
COMMIT;
GO
IF OBJECT_ID('dbo.CK_HoaDon_ThanhToan','C') IS NULL
ALTER TABLE dbo.HoaDon ADD CONSTRAINT CK_HoaDon_ThanhToan CHECK (
 TienCoc >= 0 AND TienTraCoc >= 0 AND TienKhachDua >= 0 AND
 PhuongThuc IN (N'Tiền mặt',N'Ví điện tử',N'Tiền cọc') AND
 ((TrangThai=N'Chưa thanh toán' AND ThoiDiemThanhToan IS NULL AND TienKhachDua=0 AND TienTraCoc=0) OR
  (TrangThai=N'Đã thanh toán' AND ThoiDiemThanhToan IS NOT NULL AND
   TienKhachDua >= CASE WHEN TongTien>TienCoc THEN TongTien-TienCoc ELSE 0 END AND
   TienTraCoc=CASE WHEN TienCoc>TongTien THEN TienCoc-TongTien ELSE 0 END)));
GO
IF OBJECT_ID('dbo.GiaoDichThanhToan','U') IS NULL
CREATE TABLE dbo.GiaoDichThanhToan (
 MaGiaoDich uniqueidentifier PRIMARY KEY, MaHoaDon int NOT NULL REFERENCES dbo.HoaDon(MaHoaDon),
 SoTien decimal(18,2) NOT NULL CHECK (SoTien>0), ThoiDiemTao datetime2(0) NOT NULL,
 HetHan datetime2(0) NOT NULL, TrangThai nvarchar(20) NOT NULL CHECK (TrangThai IN (N'Đang chờ',N'Thành công',N'Thất bại',N'Hết hạn')),
 DangMo bit NOT NULL, ThoiDiemKetQua datetime2(0) NULL,
 CHECK ((DangMo=1 AND TrangThai IN (N'Đang chờ',N'Thành công')) OR (DangMo=0 AND TrangThai IN (N'Thất bại',N'Hết hạn')))
);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.GiaoDichThanhToan') AND name='UX_GiaoDichThanhToan_Mo')
 CREATE UNIQUE INDEX UX_GiaoDichThanhToan_Mo ON dbo.GiaoDichThanhToan(MaHoaDon) WHERE DangMo=1;
GO
-- Kho dữ liệu riêng của cổng MÔ PHỎNG, không phải giao dịch ngân hàng thật.
IF OBJECT_ID('dbo.CongThanhToanMoPhong','U') IS NULL
CREATE TABLE dbo.CongThanhToanMoPhong (
 MaGiaoDich uniqueidentifier PRIMARY KEY, MaHoaDon int NOT NULL, SoTien decimal(18,2) NOT NULL,
 HetHan datetime2(0) NOT NULL, TrangThai nvarchar(20) NOT NULL DEFAULT N'Đang chờ',
 ThoiDiemKetQua datetime2(0) NULL,
 CHECK (TrangThai IN (N'Đang chờ',N'Thành công',N'Thất bại',N'Hết hạn'))
);
GO
IF OBJECT_ID('dbo.CaiDatThanhToan','U') IS NULL
BEGIN
 CREATE TABLE dbo.CaiDatThanhToan (Ma int PRIMARY KEY CHECK(Ma=1), HanQRPhut int NOT NULL CHECK(HanQRPhut BETWEEN 1 AND 60));
 INSERT dbo.CaiDatThanhToan VALUES(1,5);
END;
GO
-- Ngăn sửa món khi đã chốt đơn hoặc còn giao dịch ví chưa được xử lý.
-- Cần nhóm gọi món phối hợp: kiểm tra đơn mở trước khi ghi, xử lý lỗi SQL này.
CREATE OR ALTER TRIGGER dbo.TR_ChiTietDon_KhoaThanhToan ON dbo.ChiTietDon AFTER INSERT, UPDATE, DELETE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM (SELECT MaDon FROM inserted UNION SELECT MaDon FROM deleted) x
 JOIN dbo.DonGoiMon d ON d.MaDon=x.MaDon
 WHERE d.ThoiDiemDong IS NOT NULL OR EXISTS (SELECT 1 FROM dbo.HoaDon h JOIN dbo.GiaoDichThanhToan g ON g.MaHoaDon=h.MaHoaDon WHERE h.MaDon=d.MaDon AND g.DangMo=1))
 THROW 51001, N'Đơn đã đóng hoặc đang chờ thanh toán ví. Không được sửa món.', 1;
END;
GO
-- Tiền cọc của đơn đã thanh toán hoặc đang chờ ví phải giữ nguyên để đối soát.
CREATE OR ALTER TRIGGER dbo.TR_PhieuDatBan_KhoaCocThanhToan ON dbo.PhieuDatBan AFTER UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN deleted old ON old.MaPhieu=i.MaPhieu
 JOIN dbo.DonGoiMon d ON d.MaPhieu=i.MaPhieu
 WHERE (i.TienCocDaThu<>old.TienCocDaThu OR i.TrangThai<>old.TrangThai)
 AND (d.ThoiDiemDong IS NOT NULL OR EXISTS (SELECT 1 FROM dbo.HoaDon h JOIN dbo.GiaoDichThanhToan g ON g.MaHoaDon=h.MaHoaDon WHERE h.MaDon=d.MaDon AND g.DangMo=1)))
 THROW 51003,N'Không thay đổi tiền cọc/trạng thái phiếu đã thanh toán hoặc đang chờ ví.',1;
END;
GO
