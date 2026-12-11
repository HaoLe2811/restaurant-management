using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class LuotPhucVuDAL
    {
        private readonly string chuoiKetNoi = Environment.GetEnvironmentVariable("RESTAURANT_DB")
            ?? @"Data Source=DESKTOP-N6KPR6K;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3";

        public List<LuotPhucVuDTO> LayBaoCao(DateTime tuNgay, DateTime denNgay, int? maKhuVuc)
        {
            const string sql = @"
                SELECT b.TenBan, k.TenKhuVuc, b.SucChua, COUNT(h.MaHoaDon) AS SoLuot
                FROM dbo.BanAn b
                JOIN dbo.KhuVuc k ON b.MaKhuVuc = k.MaKhuVuc
                LEFT JOIN dbo.DonGoiMon d ON b.MaBan = d.MaBan
                LEFT JOIN dbo.HoaDon h ON d.MaDon = h.MaDon
                    AND h.ThoiDiemThanhToan >= @TuNgay AND h.ThoiDiemThanhToan < @DenNgay
                WHERE (@MaKhuVuc IS NULL OR b.MaKhuVuc = @MaKhuVuc)
                GROUP BY b.MaBan, b.TenBan, k.TenKhuVuc, b.SucChua
                ORDER BY k.TenKhuVuc, b.TenBan";
            var ketQua = new List<LuotPhucVuDTO>();
            using (var conn = new SqlConnection(chuoiKetNoi))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime2).Value = tuNgay;
                cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime2).Value = denNgay;
                cmd.Parameters.Add("@MaKhuVuc", SqlDbType.Int).Value = (object)maKhuVuc ?? DBNull.Value;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        ketQua.Add(new LuotPhucVuDTO
                        {
                            TenBan = reader.GetString(0),
                            TenKhuVuc = reader.GetString(1),
                            SucChua = reader.GetInt32(2),
                            SoLuot = reader.GetInt32(3)
                        });
            }
            return ketQua;
        }
    }
}
