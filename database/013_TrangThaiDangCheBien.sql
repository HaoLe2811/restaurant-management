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

IF EXISTS (SELECT 1 FROM dbo.ChiTietDon WHERE TrangThaiMon = N'Đã gửi bếp')
BEGIN
    -- Trigger khóa đơn ngăn cả việc đổi tên trạng thái của các dòng lịch sử.
    -- Chỉ tạm tắt trong giao dịch này và giữ nguyên trạng thái bật/tắt ban đầu.
    DECLARE @batLaiTrigger bit = 0;
    IF EXISTS (SELECT 1 FROM sys.triggers
               WHERE object_id = OBJECT_ID(N'dbo.TR_ChiTietDon_KhoaThanhToan') AND is_disabled = 0)
    BEGIN
        DISABLE TRIGGER dbo.TR_ChiTietDon_KhoaThanhToan ON dbo.ChiTietDon;
        SET @batLaiTrigger = 1;
    END;

    UPDATE dbo.ChiTietDon SET TrangThaiMon = N'Đang chế biến' WHERE TrangThaiMon = N'Đã gửi bếp';

    IF @batLaiTrigger = 1
        ENABLE TRIGGER dbo.TR_ChiTietDon_KhoaThanhToan ON dbo.ChiTietDon;
END;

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
