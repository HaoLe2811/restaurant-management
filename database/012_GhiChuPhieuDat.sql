-- Thêm ghi chú của khách vào phiếu đặt bàn. Có thể chạy lại, không mất dữ liệu cũ.
USE RestaurantManagement;
GO

IF COL_LENGTH(N'dbo.PhieuDatBan', N'GhiChu') IS NULL
    ALTER TABLE dbo.PhieuDatBan ADD GhiChu nvarchar(250) NOT NULL DEFAULT N'';
GO
