-- Chạy sau RestaurantManagement.sql. Không tạo mật khẩu mặc định.
USE RestaurantManagement;
GO
IF COL_LENGTH(N'dbo.TaiKhoan', N'LienHe') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD LienHe nvarchar(100) NOT NULL CONSTRAINT DF_TaiKhoan_LienHe DEFAULT N'';
IF COL_LENGTH(N'dbo.TaiKhoan', N'PhaiDoiMatKhau') IS NULL
    ALTER TABLE dbo.TaiKhoan ADD PhaiDoiMatKhau bit NOT NULL CONSTRAINT DF_TaiKhoan_DoiMatKhau DEFAULT 0;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.VaiTro WHERE TenVaiTro = N'Bếp')
    INSERT dbo.VaiTro(TenVaiTro) VALUES (N'Bếp');
GO
