-- Chạy trên cơ sở dữ liệu RestaurantManagement đã có.
-- Website ghi phiếu mới với MaBan = NULL và TrangThai = N'Chờ xác nhận'.
USE RestaurantManagement;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COLUMNPROPERTY(OBJECT_ID(N'dbo.PhieuDatBan'), N'MaBan', 'AllowsNull') = 0
BEGIN
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.PhieuDatBan')
               AND name = N'IX_PhieuDatBan_Ban_GioHen')
        DROP INDEX IX_PhieuDatBan_Ban_GioHen ON dbo.PhieuDatBan;

    ALTER TABLE dbo.PhieuDatBan ALTER COLUMN MaBan int NULL;
    CREATE INDEX IX_PhieuDatBan_Ban_GioHen ON dbo.PhieuDatBan(MaBan, GioHen);
END;

IF OBJECT_ID(N'dbo.CK_PhieuDatBan_TrangThai', N'C') IS NULL
BEGIN
    DECLARE @rangBuocCu sysname;
    SELECT @rangBuocCu = name
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.PhieuDatBan')
      AND parent_column_id = COLUMNPROPERTY(parent_object_id, N'TrangThai', 'ColumnId')
      AND definition LIKE N'%Đã nhận bàn%' AND definition LIKE N'%Không đến%';
    IF @rangBuocCu IS NOT NULL
    BEGIN
        DECLARE @sql nvarchar(max) = N'ALTER TABLE dbo.PhieuDatBan DROP CONSTRAINT ' + QUOTENAME(@rangBuocCu);
        EXEC sys.sp_executesql @sql;
    END;

    ALTER TABLE dbo.PhieuDatBan ADD CONSTRAINT CK_PhieuDatBan_TrangThai
        CHECK (TrangThai IN (N'Chờ xác nhận', N'Đã đặt', N'Đã nhận bàn', N'Đã hủy', N'Không đến'));
END;

IF OBJECT_ID(N'dbo.CK_PhieuDatBan_GanBan', N'C') IS NULL
    ALTER TABLE dbo.PhieuDatBan ADD CONSTRAINT CK_PhieuDatBan_GanBan CHECK (
        (TrangThai = N'Chờ xác nhận' AND MaBan IS NULL)
        OR (TrangThai IN (N'Đã đặt', N'Đã nhận bàn') AND MaBan IS NOT NULL)
        OR TrangThai IN (N'Đã hủy', N'Không đến'));

-- Đồng bộ cột trạng thái phiếu bếp khi cập nhật từ bản cũ.
IF COL_LENGTH(N'dbo.ChiTietDon', N'ChoTraDon') IS NULL
    ALTER TABLE dbo.ChiTietDon ADD ChoTraDon bit NOT NULL DEFAULT 0;

COMMIT;
GO
