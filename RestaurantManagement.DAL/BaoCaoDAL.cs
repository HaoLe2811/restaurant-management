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
        public List<ThuTienTheoThuNganDTO> LayThuTienTheoThuNgan(DateTime tuNgay, DateTime denNgay, int maThuNgan = 0)
        {
            var ketQua = new List<ThuTienTheoThuNganDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"
                SELECT h.MaThuNgan, t.HoTen,
                       COUNT(*) AS SoHoaDon,
                       SUM(h.TongTien) AS TongTienHoaDon,
                       SUM(h.TongTien - h.TienCoc) AS ThucThu
                FROM dbo.HoaDon AS h
                JOIN dbo.TaiKhoan AS t ON t.MaTaiKhoan = h.MaThuNgan
                WHERE h.TrangThai = N'Đã thanh toán'
                  AND h.ThoiDiemThanhToan >= @tuNgay
                  AND h.ThoiDiemThanhToan < @ngaySau
                  AND (@maThuNgan = 0 OR h.MaThuNgan = @maThuNgan)
                GROUP BY h.MaThuNgan, t.HoTen
                ORDER BY t.HoTen, h.MaThuNgan;", ketNoi))
            {
                lenh.Parameters.Add("@maThuNgan", SqlDbType.Int).Value = maThuNgan;
                lenh.Parameters.Add("@tuNgay", SqlDbType.Date).Value = tuNgay;
                lenh.Parameters.Add("@ngaySau", SqlDbType.Date).Value = denNgay.AddDays(1);
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        ketQua.Add(new ThuTienTheoThuNganDTO
                        {
                            MaThuNgan = doc.GetInt32(0),
                            HoTen = doc.GetString(1),
                            SoHoaDon = doc.GetInt32(2),
                            TongTienHoaDon = doc.GetDecimal(3),
                            ThucThu = doc.GetDecimal(4)
                        });
                    }
                }
            }
            return ketQua;
        }
    }
}
