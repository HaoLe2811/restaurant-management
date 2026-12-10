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
                SELECT CAST(ThoiDiemThanhToan AS date) AS Ngay,
                       COUNT(*) AS SoHoaDon, SUM(TongTien) AS DoanhThu
                FROM dbo.HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                  AND ThoiDiemThanhToan >= @tuNgay
                  AND ThoiDiemThanhToan < @ngaySau
                GROUP BY CAST(ThoiDiemThanhToan AS date)
                ORDER BY Ngay;", ketNoi))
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
                            SoHoaDon = doc.GetInt32(1),
                            DoanhThu = doc.GetDecimal(2)
                        });
                    }
                }
            }
            return ketQua;
        }
    }
}
