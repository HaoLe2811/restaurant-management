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

        public List<BaoCaoDatBanDTO> LayDatBan(DateTime tuNgay, DateTime denNgay)
        {
            var ketQua = new List<BaoCaoDatBanDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"
                SELECT p.GioHen, k.TenKhuVuc, b.TenBan, p.TenKhach,
                       p.SoDienThoai, p.SoKhach, p.TrangThai
                FROM dbo.PhieuDatBan p
                LEFT JOIN dbo.BanAn b ON b.MaBan = p.MaBan
                LEFT JOIN dbo.KhuVuc k ON k.MaKhuVuc = b.MaKhuVuc
                WHERE p.GioHen >= @tuNgay AND p.GioHen < @ngaySau
                ORDER BY p.GioHen, k.TenKhuVuc, b.TenBan", ketNoi))
            {
                lenh.Parameters.Add("@tuNgay", SqlDbType.Date).Value = tuNgay;
                lenh.Parameters.Add("@ngaySau", SqlDbType.Date).Value = denNgay.AddDays(1);
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                    while (doc.Read()) ketQua.Add(new BaoCaoDatBanDTO
                    {
                        GioHen = doc.GetDateTime(0), TenKhuVuc = doc.IsDBNull(1) ? "" : doc.GetString(1),
                        TenBan = doc.IsDBNull(2) ? "Chưa gán bàn" : doc.GetString(2),
                        TenKhach = doc.GetString(3), SoDienThoai = doc.GetString(4), SoKhachDat = doc.GetInt32(5), TrangThai = doc.GetString(6)
                    });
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

        // Cộng số lượng từng món của các hóa đơn đã thanh toán, món bán nhiều nhất đứng đầu.
        // maNhomMon = 0 nghĩa là lấy tất cả nhóm món.
        public List<MonBanChayDTO> LayMonBanChay(DateTime tuNgay, DateTime denNgay, int maNhomMon)
        {
            var ketQua = new List<MonBanChayDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"
                SELECT m.MaMon, m.TenMon, n.TenNhom,
                       SUM(c.SoLuong) AS SoLuong,
                       SUM(c.SoLuong * c.DonGiaLucGoi) AS DoanhThu
                FROM dbo.ChiTietDon AS c
                JOIN dbo.MonAn AS m ON m.MaMon = c.MaMon
                JOIN dbo.NhomMon AS n ON n.MaNhomMon = m.MaNhomMon
                JOIN dbo.HoaDon AS h ON h.MaDon = c.MaDon
                WHERE h.TrangThai = N'Đã thanh toán'
                  AND c.TrangThaiMon IN (N'Đã phục vụ', N'Sẵn sàng phục vụ')
                  AND h.ThoiDiemThanhToan >= @tuNgay
                  AND h.ThoiDiemThanhToan < @ngaySau
                  AND (@maNhomMon = 0 OR m.MaNhomMon = @maNhomMon)
                GROUP BY m.MaMon, m.TenMon, n.TenNhom
                ORDER BY SoLuong DESC, DoanhThu DESC, m.TenMon;", ketNoi))
            {
                lenh.Parameters.Add("@tuNgay", SqlDbType.Date).Value = tuNgay;
                lenh.Parameters.Add("@ngaySau", SqlDbType.Date).Value = denNgay.AddDays(1);
                lenh.Parameters.Add("@maNhomMon", SqlDbType.Int).Value = maNhomMon;
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        ketQua.Add(new MonBanChayDTO
                        {
                            MaMon = doc.GetInt32(0),
                            TenMon = doc.GetString(1),
                            TenNhom = doc.GetString(2),
                            SoLuong = doc.GetInt32(3),
                            DoanhThu = doc.GetDecimal(4)
                        });
                    }
                }
            }
            return ketQua;
        }
    }
}
