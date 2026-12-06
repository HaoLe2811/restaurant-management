IF DB_ID(N'RestaurantManagementDemo') IS NULL
    CREATE DATABASE RestaurantManagementDemo;
GO
USE RestaurantManagementDemo;
GO

IF OBJECT_ID(N'dbo.BanAn', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BanAn
    (
        TenBan nvarchar(60) NOT NULL PRIMARY KEY,
        SucChua int NOT NULL CHECK (SucChua > 0),
        TrangThai nvarchar(30) NOT NULL
    );

    INSERT INTO dbo.BanAn (TenBan, SucChua, TrangThai)
    VALUES (N'Bàn 01', 4, N'Sẵn sàng'),
           (N'Bàn 02', 6, N'Đang phục vụ');
END;
