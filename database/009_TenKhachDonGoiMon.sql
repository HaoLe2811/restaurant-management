USE RestaurantManagement;
GO
IF COL_LENGTH(N'dbo.DonGoiMon', N'TenKhach') IS NULL
    ALTER TABLE dbo.DonGoiMon ADD TenKhach nvarchar(80) NULL;
GO
