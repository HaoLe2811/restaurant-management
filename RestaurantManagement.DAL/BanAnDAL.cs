using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class BanAnDAL
    {
        public List<BanAnDTO> LayDanhSachBan()
        {
            var danhSach = new List<BanAnDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"SELECT b.TenBan, b.SucChua, b.TrangThai, b.MaBan, b.MaKhuVuc, k.TenKhuVuc
                FROM dbo.BanAn b JOIN dbo.KhuVuc k ON k.MaKhuVuc = b.MaKhuVuc
                ORDER BY b.TenBan", ketNoi))
            {
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        danhSach.Add(new BanAnDTO
                        {
                            TenBan = doc.GetString(0),
                            SucChua = doc.GetInt32(1),
                            TrangThai = doc.GetString(2),
                            MaBan = doc.GetInt32(3),
                            MaKhuVuc = doc.GetInt32(4),
                            TenKhuVuc = doc.GetString(5)
                        });
                    }
                }
            }
            return danhSach;
        }

        public List<KeyValuePair<int, string>> LayKhuVuc()
        {
            var danhSach = new List<KeyValuePair<int, string>>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("SELECT MaKhuVuc, TenKhuVuc FROM dbo.KhuVuc ORDER BY TenKhuVuc", ketNoi))
            {
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                    while (doc.Read())
                        danhSach.Add(new KeyValuePair<int, string>(doc.GetInt32(0), doc.GetString(1)));
            }
            return danhSach;
        }

        public bool LuuBan(BanAnDTO ban)
        {
            string sql = ban.MaBan == 0
                ? "INSERT dbo.BanAn (TenBan, SucChua, MaKhuVuc) VALUES (@TenBan, @SucChua, @MaKhuVuc)"
                : "UPDATE dbo.BanAn SET TenBan = @TenBan, SucChua = @SucChua, MaKhuVuc = @MaKhuVuc WHERE MaBan = @MaBan AND TrangThai = N'Sẵn sàng' AND NOT EXISTS (SELECT 1 FROM dbo.PhieuDatBan WHERE MaBan=@MaBan AND TrangThai=N'Đã đặt' AND SoKhach>@SucChua)";
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@TenBan", System.Data.SqlDbType.NVarChar, 60).Value = ban.TenBan;
                lenh.Parameters.Add("@SucChua", System.Data.SqlDbType.Int).Value = ban.SucChua;
                lenh.Parameters.Add("@MaKhuVuc", System.Data.SqlDbType.Int).Value = ban.MaKhuVuc;
                lenh.Parameters.Add("@MaBan", System.Data.SqlDbType.Int).Value = ban.MaBan;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }

        public bool LuuKhuVuc(int maKhuVuc, string tenKhuVuc)
        {
            string sql = maKhuVuc == 0
                ? "INSERT dbo.KhuVuc (TenKhuVuc) VALUES (@TenKhuVuc)"
                : "UPDATE dbo.KhuVuc SET TenKhuVuc = @TenKhuVuc WHERE MaKhuVuc = @MaKhuVuc";
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@MaKhuVuc", System.Data.SqlDbType.Int).Value = maKhuVuc;
                lenh.Parameters.Add("@TenKhuVuc", System.Data.SqlDbType.NVarChar, 60).Value = tenKhuVuc;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }

        public bool XoaKhuVuc(int maKhuVuc)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("DELETE dbo.KhuVuc WHERE MaKhuVuc = @MaKhuVuc", ketNoi))
            {
                lenh.Parameters.Add("@MaKhuVuc", System.Data.SqlDbType.Int).Value = maKhuVuc;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }

        public string XacNhanDaDon(int maBan)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"
                DECLARE @hienTai datetime2 = SYSDATETIME();
                UPDATE b SET TrangThai = CASE
                    WHEN EXISTS (SELECT 1 FROM dbo.PhieuDatBan p WITH (UPDLOCK,HOLDLOCK)
                                 WHERE p.MaBan = b.MaBan AND p.TrangThai = N'Đã đặt'
                                   AND p.GioHen >= DATEADD(minute,-15,@hienTai)
                                   AND p.GioHen <= DATEADD(minute,30,@hienTai))
                    THEN N'Đã đặt' ELSE N'Sẵn sàng' END
                OUTPUT inserted.TrangThai
                FROM dbo.BanAn b WITH (UPDLOCK,HOLDLOCK)
                WHERE b.MaBan = @ban AND b.TrangThai = N'Chờ dọn'
                  AND NOT EXISTS (SELECT 1 FROM dbo.DonGoiMon WHERE MaBan = @ban AND ThoiDiemDong IS NULL);", ketNoi))
            {
                lenh.Parameters.Add("@ban", System.Data.SqlDbType.Int).Value = maBan;
                ketNoi.Open();
                return lenh.ExecuteScalar() as string;
            }
        }

        public bool XoaBan(int maBan)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("DELETE dbo.BanAn WHERE MaBan = @MaBan AND TrangThai = N'Sẵn sàng'", ketNoi))
            {
                lenh.Parameters.Add("@MaBan", System.Data.SqlDbType.Int).Value = maBan;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }
    }
}
