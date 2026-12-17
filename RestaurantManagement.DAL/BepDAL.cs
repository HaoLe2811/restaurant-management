using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class BepDAL
    {
        // Phiếu còn trên màn hình khi có món chưa làm, hoặc món đã xác nhận mà chưa bấm Xong đơn.
        // Đơn gửi sớm nhất đứng trước.
        public List<MonBepDTO> LayDanhSach()
        {
            return Doc(@"SELECT c.MaChiTiet, c.ThoiDiemGuiBep, b.TenBan,
                    m.TenMon, c.SoLuong, c.GhiChu, c.TrangThaiMon, d.MaDon, b.MaBan, c.ChoTraDon
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d ON d.MaDon = c.MaDon
                JOIN dbo.BanAn b ON b.MaBan = d.MaBan
                JOIN dbo.MonAn m ON m.MaMon = c.MaMon
                WHERE d.ThoiDiemDong IS NULL
                    AND (c.TrangThaiMon IN (N'Đã gửi bếp', N'Đang chế biến') OR c.ChoTraDon = 1)
                ORDER BY (SELECT MIN(y.ThoiDiemGuiBep) FROM dbo.ChiTietDon y
                        WHERE y.MaDon = d.MaDon
                            AND (y.TrangThaiMon IN (N'Đã gửi bếp', N'Đang chế biến') OR y.ChoTraDon = 1)),
                    d.MaDon, c.ThoiDiemGuiBep, c.MaChiTiet");
        }

        // Món bếp đã làm xong mà phục vụ chưa mang ra.
        public List<MonBepDTO> LayMonSanSang()
        {
            return Doc(@"SELECT c.MaChiTiet, c.ThoiDiemGuiBep, b.TenBan,
                    m.TenMon, c.SoLuong, c.GhiChu, c.TrangThaiMon, d.MaDon, b.MaBan, c.ChoTraDon
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d ON d.MaDon = c.MaDon
                JOIN dbo.BanAn b ON b.MaBan = d.MaBan
                JOIN dbo.MonAn m ON m.MaMon = c.MaMon
                WHERE d.ThoiDiemDong IS NULL AND c.TrangThaiMon = N'Sẵn sàng phục vụ'
                ORDER BY c.ThoiDiemGuiBep, c.MaChiTiet");
        }

        private List<MonBepDTO> Doc(string sql)
        {
            List<MonBepDTO> danhSach = new List<MonBepDTO>();
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
            {
                ketNoi.Open();
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        danhSach.Add(new MonBepDTO
                        {
                            MaChiTiet = doc.GetInt32(0),
                            ThoiDiemGuiBep = doc.IsDBNull(1) ? DateTime.MinValue : doc.GetDateTime(1),
                            TenBan = doc.GetString(2),
                            TenMon = doc.GetString(3),
                            SoLuong = doc.GetInt32(4),
                            GhiChu = doc.IsDBNull(5) ? "" : doc.GetString(5),
                            TrangThaiMon = doc.GetString(6),
                            MaDon = doc.GetInt32(7),
                            MaBan = doc.GetInt32(8),
                            ChoTraDon = doc.GetBoolean(9)
                        });
                    }
                }
            }
            return danhSach;
        }

        public bool HoanThanh(MonBepDTO mon)
        {
            return CapNhat(mon, @"UPDATE c SET TrangThaiMon = N'Sẵn sàng phục vụ', ChoTraDon = 1
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d WITH (UPDLOCK) ON d.MaDon = c.MaDon
                WHERE c.MaChiTiet = @ma AND c.SoLuong = @soLuong
                    AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon IN (N'Đã gửi bếp', N'Đang chế biến')");
        }

        // Bếp bấm Xong đơn thì món rời khỏi phiếu.
        public bool TraDon(MonBepDTO mon)
        {
            return CapNhat(mon, @"UPDATE c SET ChoTraDon = 0
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d WITH (UPDLOCK) ON d.MaDon = c.MaDon
                WHERE c.MaChiTiet = @ma AND c.SoLuong = @soLuong
                    AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon IN (N'Sẵn sàng phục vụ', N'Đã phục vụ')");
        }

        private bool CapNhat(MonBepDTO mon, string sql)
        {
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@ma", SqlDbType.Int).Value = mon.MaChiTiet;
                lenh.Parameters.Add("@soLuong", SqlDbType.Int).Value = mon.SoLuong;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }
    }
}
