using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class BanAnDAL
    {
        private readonly string chuoiKetNoi = Environment.GetEnvironmentVariable("RESTAURANT_DB")
                ?? @"Data Source=DESKTOP-N6KPR6K;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3";

        public List<BanAnDTO> LayDanhSachBan()
        {
            var danhSach = new List<BanAnDTO>();
            using (var ketNoi = new SqlConnection(chuoiKetNoi))
            using (var lenh = new SqlCommand("SELECT TenBan, SucChua, TrangThai, MaBan, MaKhuVuc FROM dbo.BanAn ORDER BY TenBan", ketNoi))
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
                            MaKhuVuc = doc.GetInt32(4)
                        });
                    }
                }
            }
            return danhSach;
        }

        public List<KeyValuePair<int, string>> LayKhuVuc()
        {
            var danhSach = new List<KeyValuePair<int, string>>();
            using (var ketNoi = new SqlConnection(chuoiKetNoi))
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
                : "UPDATE dbo.BanAn SET TenBan = @TenBan, SucChua = @SucChua, MaKhuVuc = @MaKhuVuc WHERE MaBan = @MaBan AND TrangThai = N'Sẵn sàng'";
            using (var ketNoi = new SqlConnection(chuoiKetNoi))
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

        public bool XoaBan(int maBan)
        {
            using (var ketNoi = new SqlConnection(chuoiKetNoi))
            using (var lenh = new SqlCommand("DELETE dbo.BanAn WHERE MaBan = @MaBan AND TrangThai = N'Sẵn sàng'", ketNoi))
            {
                lenh.Parameters.Add("@MaBan", System.Data.SqlDbType.Int).Value = maBan;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }
    }
}
