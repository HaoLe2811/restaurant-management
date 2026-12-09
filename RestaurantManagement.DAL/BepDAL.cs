using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class BepDAL
    {
        public List<MonBepDTO> LayDanhSach()
        {
            List<MonBepDTO> danhSach = new List<MonBepDTO>();
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(@"SELECT c.MaChiTiet, c.ThoiDiemGuiBep, b.TenBan,
                    m.TenMon, c.SoLuong, c.GhiChu, c.TrangThaiMon
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d ON d.MaDon = c.MaDon
                JOIN dbo.BanAn b ON b.MaBan = d.MaBan
                JOIN dbo.MonAn m ON m.MaMon = c.MaMon
                WHERE d.ThoiDiemDong IS NULL AND c.TrangThaiMon IN (N'Đã gửi bếp', N'Đang chế biến')
                ORDER BY c.ThoiDiemGuiBep, c.MaChiTiet", ketNoi))
            {
                ketNoi.Open();
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        danhSach.Add(new MonBepDTO
                        {
                            MaChiTiet = doc.GetInt32(0),
                            ThoiDiemGuiBep = doc.GetDateTime(1),
                            TenBan = doc.GetString(2),
                            TenMon = doc.GetString(3),
                            SoLuong = doc.GetInt32(4),
                            GhiChu = doc.IsDBNull(5) ? "" : doc.GetString(5),
                            TrangThaiMon = doc.GetString(6)
                        });
                    }
                }
            }
            return danhSach;
        }

        public bool BatDau(MonBepDTO mon)
        {
            return CapNhat(mon, @"UPDATE c SET TrangThaiMon = N'Đang chế biến'
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d WITH (UPDLOCK) ON d.MaDon = c.MaDon
                WHERE c.MaChiTiet = @ma AND c.SoLuong = @soLuong
                    AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon = N'Đã gửi bếp'", null);
        }

        public bool HoanThanh(MonBepDTO mon)
        {
            return CapNhat(mon, @"UPDATE c SET TrangThaiMon = N'Sẵn sàng phục vụ'
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d WITH (UPDLOCK) ON d.MaDon = c.MaDon
                WHERE c.MaChiTiet = @ma AND c.SoLuong = @soLuong
                    AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon = N'Đang chế biến'", null);
        }

        public bool TuChoi(MonBepDTO mon, string lyDo)
        {
            return CapNhat(mon, @"UPDATE c SET TrangThaiMon = N'Bị từ chối',
                    LyDoTuChoi = @lyDo, ThoiDiemHuyHoacTuChoi = SYSDATETIME()
                FROM dbo.ChiTietDon c
                JOIN dbo.DonGoiMon d WITH (UPDLOCK) ON d.MaDon = c.MaDon
                WHERE c.MaChiTiet = @ma AND c.SoLuong = @soLuong
                    AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon = N'Đã gửi bếp'", lyDo);
        }

        private bool CapNhat(MonBepDTO mon, string sql, string lyDo)
        {
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(sql, ketNoi))
            {
                lenh.Parameters.Add("@ma", SqlDbType.Int).Value = mon.MaChiTiet;
                lenh.Parameters.Add("@soLuong", SqlDbType.Int).Value = mon.SoLuong;
                if (lyDo != null)
                    lenh.Parameters.Add("@lyDo", SqlDbType.NVarChar, 250).Value = lyDo;
                ketNoi.Open();
                return lenh.ExecuteNonQuery() == 1;
            }
        }
    }
}
