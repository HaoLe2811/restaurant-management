-- Cài đặt mới trên SQL Server. Mở cả file trong SSMS rồi bấm Execute.
-- Cấu trúc lấy từ cơ sở dữ liệu RestaurantManagement, kèm dữ liệu giả lập.
-- Sau khi chạy xong, mở ứng dụng và dùng nút Khởi tạo để tạo tài khoản Quản lý.
-- Để nạp hóa đơn cho các báo cáo, chạy 005_DuLieuHoaDonHaiTuan.sql sau khi đã tạo tài khoản.
-- Nếu đã có database RestaurantManagement, file sẽ bỏ qua để giữ dữ liệu hiện có.
USE [master];
GO
IF DB_ID(N'RestaurantManagement') IS NOT NULL
BEGIN
    PRINT N'Đã có database RestaurantManagement. File cài đặt mới sẽ bỏ qua.';
    SET NOEXEC ON;
END;
GO
CREATE DATABASE [RestaurantManagement];
GO
USE [RestaurantManagement];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
GO

-- Cấu trúc bảng, chỉ mục, ràng buộc và trigger.

CREATE TABLE [dbo].[VaiTro](
	[MaVaiTro] [int] IDENTITY(1,1) NOT NULL,
	[TenVaiTro] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaVaiTro] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON),
UNIQUE NONCLUSTERED
(
	[TenVaiTro] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[TaiKhoan](
	[MaTaiKhoan] [int] IDENTITY(1,1) NOT NULL,
	[MaVaiTro] [int] NOT NULL,
	[TenDangNhap] [nvarchar](50) NOT NULL,
	[MatKhauBam] [nvarchar](255) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[DangHoatDong] [bit] NOT NULL,
	[LienHe] [nvarchar](100) NOT NULL,
	[PhaiDoiMatKhau] [bit] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaTaiKhoan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON),
UNIQUE NONCLUSTERED
(
	[TenDangNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[KhuVuc](
	[MaKhuVuc] [int] IDENTITY(1,1) NOT NULL,
	[TenKhuVuc] [nvarchar](60) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaKhuVuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON),
UNIQUE NONCLUSTERED
(
	[TenKhuVuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[BanAn](
	[MaBan] [int] IDENTITY(1,1) NOT NULL,
	[MaKhuVuc] [int] NOT NULL,
	[TenBan] [nvarchar](60) NOT NULL,
	[SucChua] [int] NOT NULL,
	[TrangThai] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaBan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON),
UNIQUE NONCLUSTERED
(
	[TenBan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[PhieuDatBan](
	[MaPhieu] [int] IDENTITY(1,1) NOT NULL,
	[MaBan] [int] NULL,
	[TenKhach] [nvarchar](80) NOT NULL,
	[SoDienThoai] [nvarchar](25) NOT NULL,
	[GioHen] [datetime2](0) NOT NULL,
	[SoKhach] [int] NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL,
	[TienCocDaThu] [decimal](18, 2) NOT NULL,
	[GhiChu] [nvarchar](250) NOT NULL DEFAULT (N''),
PRIMARY KEY CLUSTERED
(
	[MaPhieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[NhomMon](
	[MaNhomMon] [int] IDENTITY(1,1) NOT NULL,
	[TenNhom] [nvarchar](80) NOT NULL,
	[LaNuocUong] [bit] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaNhomMon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON),
UNIQUE NONCLUSTERED
(
	[TenNhom] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[MonAn](
	[MaMon] [int] IDENTITY(1,1) NOT NULL,
	[MaNhomMon] [int] NOT NULL,
	[TenMon] [nvarchar](100) NOT NULL,
	[GiaBan] [decimal](18, 2) NOT NULL,
	[TinhTrangBan] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaMon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[DonGoiMon](
	[MaDon] [int] IDENTITY(1,1) NOT NULL,
	[MaBan] [int] NOT NULL,
	[MaPhieu] [int] NULL,
	[MaNguoiMoDon] [int] NOT NULL,
	[ThoiDiemMo] [datetime2](0) NOT NULL,
	[ThoiDiemDong] [datetime2](0) NULL,
	[TenKhach] [nvarchar](80) NULL,
PRIMARY KEY CLUSTERED
(
	[MaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[ChiTietDon](
	[MaChiTiet] [int] IDENTITY(1,1) NOT NULL,
	[MaDon] [int] NOT NULL,
	[MaMon] [int] NOT NULL,
	[SoLuong] [int] NOT NULL,
	[DonGiaLucGoi] [decimal](18, 2) NOT NULL,
	[GhiChu] [nvarchar](250) NULL,
	[TrangThaiMon] [nvarchar](30) NOT NULL,
	[ThoiDiemGuiBep] [datetime2](0) NOT NULL,
	[ThoiDiemHuyHoacTuChoi] [datetime2](0) NULL,
	[LyDoTuChoi] [nvarchar](250) NULL,
	[ChoTraDon] [bit] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaChiTiet] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[HoaDon](
	[MaHoaDon] [int] IDENTITY(1,1) NOT NULL,
	[MaDon] [int] NOT NULL,
	[MaThuNgan] [int] NOT NULL,
	[ThoiDiemThanhToan] [datetime2](0) NULL,
	[TongTien] [decimal](18, 2) NOT NULL,
	[TienKhachDua] [decimal](18, 2) NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL,
	[TienCoc] [decimal](18, 2) NOT NULL,
	[TienTraCoc] [decimal](18, 2) NOT NULL,
	[PhuongThuc] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED
(
	[MaHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON),
UNIQUE NONCLUSTERED
(
	[MaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[CaiDatThanhToan](
	[Ma] [int] NOT NULL,
	[HanQRPhut] [int] NOT NULL,
PRIMARY KEY CLUSTERED
(
	[Ma] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[CongThanhToanMoPhong](
	[MaGiaoDich] [uniqueidentifier] NOT NULL,
	[MaHoaDon] [int] NOT NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[HetHan] [datetime2](0) NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL,
	[ThoiDiemKetQua] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED
(
	[MaGiaoDich] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE TABLE [dbo].[GiaoDichThanhToan](
	[MaGiaoDich] [uniqueidentifier] NOT NULL,
	[MaHoaDon] [int] NOT NULL,
	[SoTien] [decimal](18, 2) NOT NULL,
	[ThoiDiemTao] [datetime2](0) NOT NULL,
	[HetHan] [datetime2](0) NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL,
	[DangMo] [bit] NOT NULL,
	[ThoiDiemKetQua] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED
(
	[MaGiaoDich] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
)

GO

CREATE NONCLUSTERED INDEX [IX_PhieuDatBan_Ban_GioHen] ON [dbo].[PhieuDatBan]
(
	[MaBan] ASC,
	[GioHen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_DonGoiMon_BanDangMo] ON [dbo].[DonGoiMon]
(
	[MaBan] ASC
)
WHERE ([ThoiDiemDong] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_DonGoiMon_Phieu] ON [dbo].[DonGoiMon]
(
	[MaPhieu] ASC
)
WHERE ([MaPhieu] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_GiaoDichThanhToan_Mo] ON [dbo].[GiaoDichThanhToan]
(
	[MaHoaDon] ASC
)
WHERE ([DangMo]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
GO

ALTER TABLE [dbo].[TaiKhoan] ADD  DEFAULT ((1)) FOR [DangHoatDong]
GO

ALTER TABLE [dbo].[TaiKhoan] ADD  CONSTRAINT [DF_TaiKhoan_LienHe]  DEFAULT (N'') FOR [LienHe]
GO

ALTER TABLE [dbo].[TaiKhoan] ADD  CONSTRAINT [DF_TaiKhoan_DoiMatKhau]  DEFAULT ((0)) FOR [PhaiDoiMatKhau]
GO

ALTER TABLE [dbo].[BanAn] ADD  DEFAULT (N'Sẵn sàng') FOR [TrangThai]
GO

ALTER TABLE [dbo].[PhieuDatBan] ADD  DEFAULT (N'Đã đặt') FOR [TrangThai]
GO

ALTER TABLE [dbo].[PhieuDatBan] ADD  DEFAULT ((0)) FOR [TienCocDaThu]
GO

ALTER TABLE [dbo].[NhomMon] ADD  DEFAULT ((0)) FOR [LaNuocUong]
GO

ALTER TABLE [dbo].[MonAn] ADD  DEFAULT (N'Đang bán') FOR [TinhTrangBan]
GO

ALTER TABLE [dbo].[DonGoiMon] ADD  DEFAULT (sysdatetime()) FOR [ThoiDiemMo]
GO

ALTER TABLE [dbo].[ChiTietDon] ADD  DEFAULT (N'Đã gửi bếp') FOR [TrangThaiMon]
GO

ALTER TABLE [dbo].[ChiTietDon] ADD  DEFAULT (sysdatetime()) FOR [ThoiDiemGuiBep]
GO

ALTER TABLE [dbo].[ChiTietDon] ADD  DEFAULT ((0)) FOR [ChoTraDon]
GO

ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT (sysdatetime()) FOR [ThoiDiemThanhToan]
GO

ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT (N'Đã thanh toán') FOR [TrangThai]
GO

ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT ((0)) FOR [TienCoc]
GO

ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT ((0)) FOR [TienTraCoc]
GO

ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT (N'Tiền mặt') FOR [PhuongThuc]
GO

ALTER TABLE [dbo].[CongThanhToanMoPhong] ADD  DEFAULT (N'Đang chờ') FOR [TrangThai]
GO

ALTER TABLE [dbo].[TaiKhoan]  WITH CHECK ADD FOREIGN KEY([MaVaiTro])
REFERENCES [dbo].[VaiTro] ([MaVaiTro])
GO

ALTER TABLE [dbo].[BanAn]  WITH CHECK ADD FOREIGN KEY([MaKhuVuc])
REFERENCES [dbo].[KhuVuc] ([MaKhuVuc])
GO

ALTER TABLE [dbo].[PhieuDatBan]  WITH CHECK ADD FOREIGN KEY([MaBan])
REFERENCES [dbo].[BanAn] ([MaBan])
GO

ALTER TABLE [dbo].[MonAn]  WITH CHECK ADD FOREIGN KEY([MaNhomMon])
REFERENCES [dbo].[NhomMon] ([MaNhomMon])
GO

ALTER TABLE [dbo].[DonGoiMon]  WITH CHECK ADD FOREIGN KEY([MaBan])
REFERENCES [dbo].[BanAn] ([MaBan])
GO

ALTER TABLE [dbo].[DonGoiMon]  WITH CHECK ADD FOREIGN KEY([MaNguoiMoDon])
REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan])
GO

ALTER TABLE [dbo].[DonGoiMon]  WITH CHECK ADD FOREIGN KEY([MaPhieu])
REFERENCES [dbo].[PhieuDatBan] ([MaPhieu])
GO

ALTER TABLE [dbo].[ChiTietDon]  WITH CHECK ADD FOREIGN KEY([MaDon])
REFERENCES [dbo].[DonGoiMon] ([MaDon])
GO

ALTER TABLE [dbo].[ChiTietDon]  WITH CHECK ADD FOREIGN KEY([MaMon])
REFERENCES [dbo].[MonAn] ([MaMon])
GO

ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD FOREIGN KEY([MaDon])
REFERENCES [dbo].[DonGoiMon] ([MaDon])
GO

ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD FOREIGN KEY([MaThuNgan])
REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan])
GO

ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD FOREIGN KEY([MaHoaDon])
REFERENCES [dbo].[HoaDon] ([MaHoaDon])
GO

ALTER TABLE [dbo].[BanAn]  WITH CHECK ADD CHECK  (([SucChua]>(0)))
GO

ALTER TABLE [dbo].[BanAn]  WITH CHECK ADD CHECK  (([TrangThai]=N'Chờ dọn' OR [TrangThai]=N'Đang phục vụ' OR [TrangThai]=N'Đã đặt' OR [TrangThai]=N'Sẵn sàng'))
GO

ALTER TABLE [dbo].[PhieuDatBan]  WITH CHECK ADD CHECK  (([SoKhach]>(0)))
GO

ALTER TABLE [dbo].[PhieuDatBan]  WITH CHECK ADD CHECK  (([TienCocDaThu]>=(0)))
GO

ALTER TABLE [dbo].[PhieuDatBan]  WITH CHECK ADD  CONSTRAINT [CK_PhieuDatBan_GanBan] CHECK  (([TrangThai]=N'Chờ xác nhận' AND [MaBan] IS NULL OR ([TrangThai]=N'Đã nhận bàn' OR [TrangThai]=N'Đã đặt') AND [MaBan] IS NOT NULL OR ([TrangThai]=N'Không đến' OR [TrangThai]=N'Đã hủy')))
GO

ALTER TABLE [dbo].[PhieuDatBan] CHECK CONSTRAINT [CK_PhieuDatBan_GanBan]
GO

ALTER TABLE [dbo].[PhieuDatBan]  WITH CHECK ADD  CONSTRAINT [CK_PhieuDatBan_TrangThai] CHECK  (([TrangThai]=N'Không đến' OR [TrangThai]=N'Đã hủy' OR [TrangThai]=N'Đã nhận bàn' OR [TrangThai]=N'Đã đặt' OR [TrangThai]=N'Chờ xác nhận'))
GO

ALTER TABLE [dbo].[PhieuDatBan] CHECK CONSTRAINT [CK_PhieuDatBan_TrangThai]
GO

ALTER TABLE [dbo].[MonAn]  WITH CHECK ADD CHECK  (([GiaBan]>=(0)))
GO

ALTER TABLE [dbo].[MonAn]  WITH CHECK ADD CHECK  (([TinhTrangBan]=N'Ngừng bán' OR [TinhTrangBan]=N'Tạm hết' OR [TinhTrangBan]=N'Đang bán'))
GO

ALTER TABLE [dbo].[ChiTietDon]  WITH CHECK ADD CHECK  (([DonGiaLucGoi]>=(0)))
GO

ALTER TABLE [dbo].[ChiTietDon]  WITH CHECK ADD CHECK  (([SoLuong]>(0)))
GO

ALTER TABLE [dbo].[ChiTietDon]  WITH CHECK ADD CHECK  (([TrangThaiMon]=N'Bị từ chối' OR [TrangThaiMon]=N'Đã hủy' OR [TrangThaiMon]=N'Đã phục vụ' OR [TrangThaiMon]=N'Sẵn sàng phục vụ' OR [TrangThaiMon]=N'Đang chế biến' OR [TrangThaiMon]=N'Đã gửi bếp'))
GO

ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD CHECK  (([TongTien]>=(0)))
GO

ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD  CONSTRAINT [CK_HoaDon_ThanhToan] CHECK  (([TienCoc]>=(0) AND [TienTraCoc]>=(0) AND [TienKhachDua]>=(0) AND ([PhuongThuc]=N'Tiền cọc' OR [PhuongThuc]=N'Ví điện tử' OR [PhuongThuc]=N'Tiền mặt') AND ([TrangThai]=N'Chưa thanh toán' AND [ThoiDiemThanhToan] IS NULL AND [TienKhachDua]=(0) AND [TienTraCoc]=(0) OR [TrangThai]=N'Đã thanh toán' AND [ThoiDiemThanhToan] IS NOT NULL AND [TienKhachDua]>=case when [TongTien]>[TienCoc] then [TongTien]-[TienCoc] else (0) end AND [TienTraCoc]=case when [TienCoc]>[TongTien] then [TienCoc]-[TongTien] else (0) end)))
GO

ALTER TABLE [dbo].[HoaDon] CHECK CONSTRAINT [CK_HoaDon_ThanhToan]
GO

ALTER TABLE [dbo].[CaiDatThanhToan]  WITH CHECK ADD CHECK  (([HanQRPhut]>=(1) AND [HanQRPhut]<=(60)))
GO

ALTER TABLE [dbo].[CaiDatThanhToan]  WITH CHECK ADD CHECK  (([Ma]=(1)))
GO

ALTER TABLE [dbo].[CongThanhToanMoPhong]  WITH CHECK ADD CHECK  (([TrangThai]=N'Hết hạn' OR [TrangThai]=N'Thất bại' OR [TrangThai]=N'Thành công' OR [TrangThai]=N'Đang chờ'))
GO

ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD CHECK  (([SoTien]>(0)))
GO

ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD CHECK  (([TrangThai]=N'Hết hạn' OR [TrangThai]=N'Thất bại' OR [TrangThai]=N'Thành công' OR [TrangThai]=N'Đang chờ'))
GO

ALTER TABLE [dbo].[GiaoDichThanhToan]  WITH CHECK ADD CHECK  (([DangMo]=(1) AND ([TrangThai]=N'Thành công' OR [TrangThai]=N'Đang chờ') OR [DangMo]=(0) AND ([TrangThai]=N'Hết hạn' OR [TrangThai]=N'Thất bại')))
GO


-- Tiền cọc của đơn đã thanh toán hoặc đang chờ ví phải giữ nguyên để đối soát.
EXEC(N'CREATE   TRIGGER [dbo].[TR_PhieuDatBan_KhoaCocThanhToan] ON [dbo].[PhieuDatBan] AFTER UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN deleted old ON old.MaPhieu=i.MaPhieu
 JOIN dbo.DonGoiMon d ON d.MaPhieu=i.MaPhieu
 WHERE (i.TienCocDaThu<>old.TienCocDaThu OR i.TrangThai<>old.TrangThai)
 AND (d.ThoiDiemDong IS NOT NULL OR EXISTS (SELECT 1 FROM dbo.HoaDon h JOIN dbo.GiaoDichThanhToan g ON g.MaHoaDon=h.MaHoaDon WHERE h.MaDon=d.MaDon AND g.DangMo=1)))
 THROW 51003,N''Không thay đổi tiền cọc/trạng thái phiếu đã thanh toán hoặc đang chờ ví.'',1;
END;');

GO

ALTER TABLE [dbo].[PhieuDatBan] ENABLE TRIGGER [TR_PhieuDatBan_KhoaCocThanhToan]
GO


-- Ngăn sửa món khi đã chốt đơn hoặc còn giao dịch ví chưa được xử lý.
-- Cần nhóm gọi món phối hợp: kiểm tra đơn mở trước khi ghi, xử lý lỗi SQL này.
EXEC(N'CREATE   TRIGGER [dbo].[TR_ChiTietDon_KhoaThanhToan] ON [dbo].[ChiTietDon] AFTER INSERT, UPDATE, DELETE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM (SELECT MaDon FROM inserted UNION SELECT MaDon FROM deleted) x
 JOIN dbo.DonGoiMon d ON d.MaDon=x.MaDon
 WHERE d.ThoiDiemDong IS NOT NULL OR EXISTS (SELECT 1 FROM dbo.HoaDon h JOIN dbo.GiaoDichThanhToan g ON g.MaHoaDon=h.MaHoaDon WHERE h.MaDon=d.MaDon AND g.DangMo=1))
 THROW 51001, N''Đơn đã đóng hoặc đang chờ thanh toán ví. Không được sửa món.'', 1;
END;');

GO

ALTER TABLE [dbo].[ChiTietDon] ENABLE TRIGGER [TR_ChiTietDon_KhoaThanhToan]
GO

-- Vai trò và cấu hình hệ thống.
INSERT dbo.VaiTro(TenVaiTro)
VALUES (N'Quản lý'), (N'Phục vụ'), (N'Thu ngân'), (N'Bếp');

INSERT dbo.CaiDatThanhToan(Ma, HanQRPhut)
VALUES (1, 5);
GO

-- Dữ liệu bàn, khu vực và thực đơn.

INSERT dbo.KhuVuc (TenKhuVuc)
SELECT x.TenKhuVuc
FROM (VALUES (N'Tầng trệt'), (N'Tầng lầu'), (N'Phòng VIP'), (N'Sân vườn')) x(TenKhuVuc)
WHERE NOT EXISTS (SELECT 1 FROM dbo.KhuVuc k WHERE k.TenKhuVuc = x.TenKhuVuc);
GO

DECLARE @Ban TABLE (TenKhuVuc nvarchar(60), TenBan nvarchar(60), SucChua int);
INSERT @Ban VALUES
(N'Tầng trệt',N'Bàn 01',4),(N'Tầng trệt',N'Bàn 02',4),(N'Tầng trệt',N'Bàn 03',4),(N'Tầng trệt',N'Bàn 04',4),(N'Tầng trệt',N'Bàn 05',6),
(N'Tầng lầu',N'Bàn 06',4),(N'Tầng lầu',N'Bàn 07',4),(N'Tầng lầu',N'Bàn 08',6),(N'Tầng lầu',N'Bàn 09',6),(N'Tầng lầu',N'Bàn 10',8),
(N'Phòng VIP',N'Bàn 11',8),(N'Phòng VIP',N'Bàn 12',8),(N'Phòng VIP',N'Bàn 13',10),(N'Phòng VIP',N'Bàn 14',10),(N'Phòng VIP',N'Bàn 15',12),
(N'Sân vườn',N'Bàn 16',4),(N'Sân vườn',N'Bàn 17',6),(N'Sân vườn',N'Bàn 18',6),(N'Sân vườn',N'Bàn 19',6),(N'Sân vườn',N'Bàn 20',8),(N'Sân vườn',N'Bàn 21',8);

INSERT dbo.BanAn (MaKhuVuc, TenBan, SucChua)
SELECT k.MaKhuVuc, m.TenBan, m.SucChua
FROM @Ban m
JOIN dbo.KhuVuc k ON k.TenKhuVuc = m.TenKhuVuc
WHERE NOT EXISTS (SELECT 1 FROM dbo.BanAn b WHERE b.TenBan = m.TenBan);
GO

DECLARE @Nhom TABLE (TenNhom nvarchar(80), LaNuocUong bit);
INSERT @Nhom VALUES
(N'Đồ nướng',0),(N'Đồ hấp',0),(N'Món xào',0),(N'Món chính',0),
(N'Đồ uống',1),(N'Nước ngọt',1),(N'Bia',1);

INSERT dbo.NhomMon (TenNhom, LaNuocUong)
SELECT n.TenNhom, n.LaNuocUong FROM @Nhom n
WHERE NOT EXISTS (SELECT 1 FROM dbo.NhomMon x WHERE x.TenNhom = n.TenNhom);

GO

DECLARE @Mon TABLE (TenNhom nvarchar(80), TenMon nvarchar(100), GiaBan decimal(18,2));
INSERT @Mon VALUES
(N'Đồ nướng',N'Sườn nướng',95000),(N'Đồ nướng',N'Gà nướng',180000),(N'Đồ nướng',N'Bò nướng',150000),(N'Đồ nướng',N'Mực nướng',120000),
(N'Đồ hấp',N'Cá hấp',160000),(N'Đồ hấp',N'Tôm hấp',140000),(N'Đồ hấp',N'Há cảo',55000),
(N'Món xào',N'Mì xào',60000),(N'Món xào',N'Rau xào',40000),(N'Món xào',N'Bò lúc lắc',135000),
(N'Món chính',N'Cơm gà',55000),(N'Món chính',N'Cơm chiên',50000),(N'Món chính',N'Lẩu thái',250000),
(N'Nước ngọt',N'Coca',20000),(N'Nước ngọt',N'7Up',20000),
(N'Đồ uống',N'Trà đào',35000),(N'Đồ uống',N'Nước cam',40000),(N'Đồ uống',N'Trà đá',5000),
(N'Bia',N'Bia Tiger',25000),(N'Bia',N'Bia Heineken',30000);

-- Món trùng tên đã có thì giữ nguyên giá cũ.
INSERT dbo.MonAn (MaNhomMon, TenMon, GiaBan)
SELECT n.MaNhomMon, m.TenMon, m.GiaBan
FROM @Mon m
JOIN dbo.NhomMon n ON n.TenNhom = m.TenNhom
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonAn x WHERE x.TenMon = m.TenMon);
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

-- Phiếu đặt bàn mẫu. Giờ hẹn tính theo ngày chạy script nên có thể thử khi mới cài.
DECLARE @homNay datetime2 = CAST(CAST(SYSDATETIME() AS date) AS datetime2);
DECLARE @Phieu TABLE (TenKhach nvarchar(80), SoDienThoai nvarchar(25), Ngay int, Gio int,
                      SoKhach int, TenBan nvarchar(60), TrangThai nvarchar(20));
INSERT @Phieu VALUES
(N'Trần Thu Hà',     '0000000001',  0, 19, 4, N'Bàn 03', N'Đã đặt'),
(N'Lê Quốc Bảo',     '0000000002',  0, 20, 6, N'Bàn 08', N'Đã đặt'),
(N'Nguyễn Minh Anh', '0000000003',  1, 18, 2, N'Bàn 23', N'Đã đặt'),
(N'Võ Minh Khang',   '0000000004',  1, 12, 4, N'Bàn 16', N'Đã đặt'),
(N'Phạm Ngọc Lan',   '0000000005',  1, 20, 8, NULL,      N'Chờ xác nhận'),
(N'Đặng Thanh Trúc', '0000000006', -1, 18, 10, N'Bàn 14', N'Đã hủy');

INSERT dbo.PhieuDatBan (MaBan, TenKhach, SoDienThoai, GioHen, SoKhach, TrangThai)
SELECT b.MaBan, p.TenKhach, p.SoDienThoai,
       DATEADD(hour, p.Gio, DATEADD(day, p.Ngay, @homNay)), p.SoKhach, p.TrangThai
FROM @Phieu p
LEFT JOIN dbo.BanAn b ON b.TenBan = p.TenBan
WHERE NOT EXISTS (SELECT 1 FROM dbo.PhieuDatBan x
                  WHERE x.TenKhach = p.TenKhach AND x.SoDienThoai = p.SoDienThoai);
GO

COMMIT;
PRINT N'Đã tạo database RestaurantManagement. Hãy mở ứng dụng để khởi tạo tài khoản Quản lý.';
GO
SET NOEXEC OFF;
GO
