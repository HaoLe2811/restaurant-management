using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class DatBanDAL
    {
        public List<PhieuDatBanDTO> LayDanhSach()
        {
            var danhSach = new List<PhieuDatBanDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"
                SELECT p.MaPhieu, p.MaBan, p.TenKhach, p.SoDienThoai, p.GioHen,
                       p.SoKhach, b.TenBan, p.TrangThai, p.GhiChu
                FROM dbo.PhieuDatBan p LEFT JOIN dbo.BanAn b ON b.MaBan = p.MaBan
                -- Phiếu chờ xác nhận, rồi phiếu đã đặt (ai đến sớm đứng trước), cuối cùng là phiếu đã xong.
                ORDER BY CASE p.TrangThai WHEN N'Chờ xác nhận' THEN 0 WHEN N'Đã đặt' THEN 1 ELSE 2 END,
                         CASE WHEN p.TrangThai IN (N'Chờ xác nhận',N'Đã đặt') THEN p.GioHen END,
                         p.GioHen DESC, p.MaPhieu DESC", ketNoi))
            {
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                        danhSach.Add(new PhieuDatBanDTO
                        {
                            MaPhieu = doc.GetInt32(0),
                            MaBan = doc.IsDBNull(1) ? (int?)null : doc.GetInt32(1),
                            TenKhach = doc.GetString(2),
                            SoDienThoai = doc.GetString(3),
                            GioHen = doc.GetDateTime(4),
                            SoKhach = doc.GetInt32(5),
                            TenBan = doc.IsDBNull(6) ? "Chưa gán bàn" : doc.GetString(6),
                            TrangThai = doc.GetString(7),
                            GhiChu = doc.GetString(8)
                        });
                }
            }
            return danhSach;
        }

        public void Luu(PhieuDatBanDTO phieu)
        {
            using (var ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (var giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(@"
                    IF NOT EXISTS (SELECT 1 FROM dbo.BanAn WITH (UPDLOCK, HOLDLOCK)
                                   WHERE MaBan=@ban AND SucChua>=@soKhach)
                        THROW 51010, N'Bàn không còn đủ chỗ hoặc đã bị xóa.', 1;
                    IF EXISTS (SELECT 1 FROM dbo.PhieuDatBan WITH (UPDLOCK, HOLDLOCK)
                               WHERE MaBan=@ban AND TrangThai=N'Đã đặt'
                                 AND GioHen>DATEADD(hour,-2,@gio) AND GioHen<DATEADD(hour,2,@gio))
                        THROW 51011, N'Bàn đã có phiếu đặt trùng giờ.', 1;
                    INSERT dbo.PhieuDatBan (MaBan,TenKhach,SoDienThoai,GioHen,SoKhach,TrangThai,GhiChu)
                    VALUES (@ban,@ten,@dienThoai,@gio,@soKhach,N'Đã đặt',@ghiChu);", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@ban", SqlDbType.Int).Value = phieu.MaBan.Value;
                    lenh.Parameters.Add("@ten", SqlDbType.NVarChar, 80).Value = phieu.TenKhach;
                    lenh.Parameters.Add("@dienThoai", SqlDbType.NVarChar, 25).Value = phieu.SoDienThoai;
                    lenh.Parameters.Add("@gio", SqlDbType.DateTime2).Value = phieu.GioHen;
                    lenh.Parameters.Add("@soKhach", SqlDbType.Int).Value = phieu.SoKhach;
                    lenh.Parameters.Add("@ghiChu", SqlDbType.NVarChar, 250).Value = phieu.GhiChu;
                    lenh.ExecuteNonQuery();
                    giaoDich.Commit();
                }
            }
        }

        public void XacNhanPhieu(int maPhieu, int maBan)
        {
            using (var ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (var giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(@"
                    DECLARE @sucChua int, @soKhach int, @gio datetime2;
                    SELECT @sucChua=SucChua FROM dbo.BanAn WITH (UPDLOCK,HOLDLOCK) WHERE MaBan=@ban;
                    SELECT @soKhach=SoKhach, @gio=GioHen FROM dbo.PhieuDatBan WITH (UPDLOCK,HOLDLOCK)
                        WHERE MaPhieu=@phieu AND MaBan IS NULL AND TrangThai=N'Chờ xác nhận';
                    IF @gio IS NULL
                        THROW 51014, N'Phiếu đã được xử lý. Hãy tải lại danh sách.', 1;
                    IF @gio <= SYSDATETIME()
                        THROW 51015, N'Giờ hẹn đã qua.', 1;
                    IF @sucChua IS NULL OR @sucChua < @soKhach
                        THROW 51010, N'Bàn không còn đủ chỗ hoặc đã bị xóa.', 1;
                    IF EXISTS (SELECT 1 FROM dbo.PhieuDatBan WITH (UPDLOCK,HOLDLOCK)
                               WHERE MaBan=@ban AND TrangThai=N'Đã đặt'
                                 AND GioHen>DATEADD(hour,-2,@gio) AND GioHen<DATEADD(hour,2,@gio))
                        THROW 51011, N'Bàn đã có phiếu đặt trùng giờ.', 1;
                    UPDATE dbo.PhieuDatBan SET MaBan=@ban, TrangThai=N'Đã đặt' WHERE MaPhieu=@phieu;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@phieu", SqlDbType.Int).Value = maPhieu;
                    lenh.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                    lenh.ExecuteNonQuery();
                    giaoDich.Commit();
                }
            }
        }

        // Đóng phiếu chưa nhận bàn: trangThaiMoi là "Đã hủy" hoặc "Không đến".
        public void DongPhieu(int maPhieu, string trangThaiMoi)
        {
            using (var ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (var giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(@"
                    UPDATE dbo.PhieuDatBan SET TrangThai=@trangThai
                    WHERE MaPhieu=@phieu AND TrangThai IN (N'Chờ xác nhận',N'Đã đặt');
                    IF @@ROWCOUNT<>1
                        THROW 51016, N'Phiếu đã được xử lý. Hãy tải lại danh sách.', 1;
                    -- Trả bàn đã giữ. Bàn chỉ giữ tiếp khi còn phiếu khác gần giờ hẹn.
                    UPDATE b SET TrangThai=" + BanAnDAL.TrangThaiKhiTrong + @"
                    FROM dbo.BanAn b JOIN dbo.PhieuDatBan daDong ON daDong.MaBan=b.MaBan
                    WHERE daDong.MaPhieu=@phieu AND b.TrangThai=N'Đã đặt';", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@phieu", SqlDbType.Int).Value = maPhieu;
                    lenh.Parameters.Add("@trangThai", SqlDbType.NVarChar, 20).Value = trangThaiMoi;
                    lenh.ExecuteNonQuery();
                    giaoDich.Commit();
                }
            }
        }

        public void NhanBan(int maPhieu, int maBan)
        {
            using (var ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (var giaoDich = ketNoi.BeginTransaction())
                using (var lenh = new SqlCommand(@"
                    UPDATE dbo.BanAn SET TrangThai=N'Đang phục vụ'
                    WHERE MaBan=@ban AND TrangThai IN (N'Sẵn sàng',N'Đã đặt')
                      AND NOT EXISTS (SELECT 1 FROM dbo.DonGoiMon WHERE MaBan=@ban AND ThoiDiemDong IS NULL);
                    IF @@ROWCOUNT<>1
                        THROW 51012, N'Bàn hiện chưa sẵn sàng để nhận khách.', 1;
                    UPDATE p SET TrangThai=N'Đã nhận bàn'
                    FROM dbo.PhieuDatBan p JOIN dbo.BanAn b ON b.MaBan=p.MaBan
                    WHERE p.MaPhieu=@phieu AND p.MaBan=@ban AND p.TrangThai=N'Đã đặt'
                      AND b.SucChua>=p.SoKhach;
                    IF @@ROWCOUNT<>1
                        THROW 51013, N'Phiếu không còn chờ nhận bàn hoặc bàn không đủ chỗ.', 1;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                    lenh.Parameters.Add("@phieu", SqlDbType.Int).Value = maPhieu;
                    lenh.ExecuteNonQuery();
                    giaoDich.Commit();
                }
            }
        }
    }
}
