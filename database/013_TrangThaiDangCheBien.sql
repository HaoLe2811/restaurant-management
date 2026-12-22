-- Món gửi xuống bếp là Đang chế biến, thay cho tên cũ Đã gửi bếp. Có thể chạy lại, không mất dữ liệu cũ.
USE RestaurantManagement;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Tên ràng buộc do SQL Server tự đặt nên phải tìm tên trước khi xóa.
DECLARE @ten sysname, @lenh nvarchar(400);

SELECT @ten = name FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID(N'dbo.ChiTietDon') AND definition LIKE N'%Đã gửi bếp%';
IF @ten IS NOT NULL
BEGIN
    SET @lenh = N'ALTER TABLE dbo.ChiTietDon DROP CONSTRAINT ' + QUOTENAME(@ten);
    EXEC (@lenh);
    ALTER TABLE dbo.ChiTietDon ADD DEFAULT N'Đang chế biến' FOR TrangThaiMon;
END;

UPDATE dbo.ChiTietDon SET TrangThaiMon = N'Đang chế biến' WHERE TrangThaiMon = N'Đã gửi bếp';

SET @ten = NULL;
SELECT @ten = name FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID(N'dbo.ChiTietDon') AND definition LIKE N'%Đã gửi bếp%';
IF @ten IS NOT NULL
BEGIN
    SET @lenh = N'ALTER TABLE dbo.ChiTietDon DROP CONSTRAINT ' + QUOTENAME(@ten);
    EXEC (@lenh);
    ALTER TABLE dbo.ChiTietDon ADD CHECK (TrangThaiMon IN
        (N'Đang chế biến', N'Sẵn sàng phục vụ', N'Đã phục vụ', N'Đã hủy', N'Bị từ chối'));
END;

COMMIT;
GO
