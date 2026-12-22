using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class ThucDonDAL
    {
        public List<NhomMonDTO> LayDanhSachNhomMon()
        {
            var ketQua = new List<NhomMonDTO>();
            const string sql = "SELECT MaNhomMon, TenNhom, LaNuocUong FROM dbo.NhomMon ORDER BY TenNhom";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ketQua.Add(new NhomMonDTO
                        {
                            MaNhomMon = reader.GetInt32(0),
                            TenNhom = reader.GetString(1),
                            LaNuocUong = reader.GetBoolean(2)
                        });
                    }
                }
            }

            return ketQua;
        }

        public bool KiemTraTenNhomTonTai(string tenNhom, int? maNhomBoQua = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.NhomMon
                WHERE LOWER(LTRIM(RTRIM(TenNhom))) = LOWER(LTRIM(RTRIM(@TenNhom)))
                  AND (@MaNhomBoQua IS NULL OR MaNhomMon <> @MaNhomBoQua)";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenNhom", tenNhom);
                cmd.Parameters.AddWithValue("@MaNhomBoQua", (object)maNhomBoQua ?? DBNull.Value);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void ThemNhomMon(string tenNhom, bool laNuocUong)
        {
            const string sql = "INSERT INTO dbo.NhomMon (TenNhom, LaNuocUong) VALUES (@TenNhom, @LaNuocUong)";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenNhom", tenNhom);
                cmd.Parameters.AddWithValue("@LaNuocUong", laNuocUong);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SuaNhomMon(int maNhomMon, string tenNhom, bool laNuocUong)
        {
            const string sql = "UPDATE dbo.NhomMon SET TenNhom = @TenNhom, LaNuocUong = @LaNuocUong WHERE MaNhomMon = @MaNhomMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenNhom", tenNhom);
                cmd.Parameters.AddWithValue("@LaNuocUong", laNuocUong);
                cmd.Parameters.AddWithValue("@MaNhomMon", maNhomMon);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public int DemSoMonTrongNhom(int maNhomMon)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.MonAn WHERE MaNhomMon = @MaNhomMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNhomMon", maNhomMon);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void XoaNhomMon(int maNhomMon)
        {
            const string sql = "DELETE FROM dbo.NhomMon WHERE MaNhomMon = @MaNhomMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNhomMon", maNhomMon);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<MonAnDTO> LayDanhSachMonAn(string tuKhoa = null, int? maNhomMon = null)
        {
            var ketQua = new List<MonAnDTO>();
            const string sql = @"
                SELECT m.MaMon, m.MaNhomMon, n.TenNhom, m.TenMon, m.GiaBan, m.TinhTrangBan
                FROM dbo.MonAn m
                INNER JOIN dbo.NhomMon n ON m.MaNhomMon = n.MaNhomMon
                WHERE (@TuKhoa IS NULL OR CHARINDEX(@TuKhoa, m.TenMon) > 0)
                  AND (@MaNhomMon IS NULL OR m.MaNhomMon = @MaNhomMon)
                ORDER BY n.TenNhom, m.TenMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                string khoa = string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim();
                cmd.Parameters.AddWithValue("@TuKhoa", (object)khoa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaNhomMon", (object)maNhomMon ?? DBNull.Value);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ketQua.Add(new MonAnDTO
                        {
                            MaMon = reader.GetInt32(0),
                            MaNhomMon = reader.GetInt32(1),
                            TenNhom = reader.GetString(2),
                            TenMon = reader.GetString(3),
                            GiaBan = reader.GetDecimal(4),
                            TinhTrangBan = reader.GetString(5)
                        });
                    }
                }
            }

            return ketQua;
        }

        // Một nhóm không có hai món trùng tên. Khi sửa thì bỏ qua chính món đang sửa.
        public bool KiemTraTenMonTonTai(MonAnDTO mon)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.MonAn
                WHERE MaNhomMon = @MaNhomMon AND TenMon = @TenMon AND MaMon <> @MaMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNhomMon", mon.MaNhomMon);
                cmd.Parameters.AddWithValue("@TenMon", mon.TenMon);
                cmd.Parameters.AddWithValue("@MaMon", mon.MaMon);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void ThemMonAn(MonAnDTO mon)
        {
            const string sql = @"
                INSERT INTO dbo.MonAn (MaNhomMon, TenMon, GiaBan, TinhTrangBan)
                VALUES (@MaNhomMon, @TenMon, @GiaBan, @TinhTrangBan)";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNhomMon", mon.MaNhomMon);
                cmd.Parameters.AddWithValue("@TenMon", mon.TenMon);
                cmd.Parameters.AddWithValue("@GiaBan", mon.GiaBan);
                cmd.Parameters.AddWithValue("@TinhTrangBan", mon.TinhTrangBan);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SuaMonAn(MonAnDTO mon)
        {
            const string sql = @"
                UPDATE dbo.MonAn
                SET MaNhomMon = @MaNhomMon,
                    TenMon = @TenMon,
                    GiaBan = @GiaBan,
                    TinhTrangBan = @TinhTrangBan
                WHERE MaMon = @MaMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNhomMon", mon.MaNhomMon);
                cmd.Parameters.AddWithValue("@TenMon", mon.TenMon);
                cmd.Parameters.AddWithValue("@GiaBan", mon.GiaBan);
                cmd.Parameters.AddWithValue("@TinhTrangBan", mon.TinhTrangBan);
                cmd.Parameters.AddWithValue("@MaMon", mon.MaMon);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool KiemTraMonDaCoTrongDon(int maMon)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.ChiTietDon WHERE MaMon = @MaMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaMon", maMon);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void XoaMonAn(int maMon)
        {
            const string sql = "DELETE FROM dbo.MonAn WHERE MaMon = @MaMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaMon", maMon);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void CapNhatTinhTrangBan(int maMon, string tinhTrangBan)
        {
            const string sql = "UPDATE dbo.MonAn SET TinhTrangBan = @TinhTrangBan WHERE MaMon = @MaMon";

            using (var conn = KetNoi.Tao())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TinhTrangBan", tinhTrangBan);
                cmd.Parameters.AddWithValue("@MaMon", maMon);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
