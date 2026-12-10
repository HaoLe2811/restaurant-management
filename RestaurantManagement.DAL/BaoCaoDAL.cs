using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class BaoCaoDAL
    {
        public List<DoanhThuTheoNgayDTO> LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            var ketQua = new List<DoanhThuTheoNgayDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"
                SELECT CAST(h.ThoiDiemThanhToan AS date) AS Ngay,
                       h.MaHoaDon, h.ThoiDiemThanhToan, b.TenBan, h.TongTien
                FROM dbo.HoaDon AS h
                JOIN dbo.DonGoiMon AS d ON d.MaDon = h.MaDon
                JOIN dbo.BanAn AS b ON b.MaBan = d.MaBan
                WHERE h.TrangThai = N'Đã thanh toán'
                  AND h.ThoiDiemThanhToan >= @tuNgay
                  AND h.ThoiDiemThanhToan < @ngaySau
                ORDER BY Ngay, h.ThoiDiemThanhToan, h.MaHoaDon;", ketNoi))
            {
                lenh.Parameters.Add("@tuNgay", SqlDbType.Date).Value = tuNgay;
                lenh.Parameters.Add("@ngaySau", SqlDbType.Date).Value = denNgay.AddDays(1);
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        ketQua.Add(new DoanhThuTheoNgayDTO
                        {
                            Ngay = doc.GetDateTime(0),
                            MaHoaDon = doc.GetInt32(1),
                            ThoiDiemThanhToan = doc.GetDateTime(2),
                            TenBan = doc.GetString(3),
                            TongTien = doc.GetDecimal(4)
                        });
                    }
                }
            }
            return ketQua;
        }
    }
}
