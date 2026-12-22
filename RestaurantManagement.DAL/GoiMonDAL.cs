using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class GoiMonDAL
    {
        public List<MonAnDTO> LayMon()
        {
            List<MonAnDTO> danhSach = new List<MonAnDTO>();
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(@"SELECT m.MaMon,m.MaNhomMon,n.TenNhom,m.TenMon,m.GiaBan,m.TinhTrangBan,n.LaNuocUong
                FROM dbo.MonAn m JOIN dbo.NhomMon n ON n.MaNhomMon=m.MaNhomMon ORDER BY n.TenNhom,m.TenMon", ketNoi))
            {
                ketNoi.Open();
                using (SqlDataReader doc = lenh.ExecuteReader())
                    while (doc.Read())
                        danhSach.Add(new MonAnDTO
                        {
                            MaMon = doc.GetInt32(0),
                            MaNhomMon = doc.GetInt32(1),
                            TenNhom = doc.GetString(2),
                            TenMon = doc.GetString(3),
                            GiaBan = doc.GetDecimal(4),
                            TinhTrangBan = doc.GetString(5),
                            LaNuocUong = doc.GetBoolean(6)
                        });
            }
            return danhSach;
        }

        public DonGoiMonDTO MoDon(int maBan, int maNguoi, int? soKhach = null, string tenKhach = null)
        {
            using (SqlConnection ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    if (soKhach.HasValue)
                        BatDauLuotMoi(ketNoi, giaoDich, maBan, soKhach.Value);

                    // Khóa bàn trước khi tìm/tạo đơn, hai nhân viên không tạo hai đơn cho cùng bàn.
                    using (SqlCommand lenh = new SqlCommand("SELECT TrangThai FROM dbo.BanAn WITH(UPDLOCK,HOLDLOCK) WHERE MaBan=@ban", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                        if ((string)lenh.ExecuteScalar() != "Đang phục vụ")
                            throw new InvalidOperationException("Chỉ mở đơn cho bàn Đang phục vụ. Hãy bố trí bàn trước.");
                    }
                    int maDon;
                    using (SqlCommand lenh = new SqlCommand(@"SELECT MaDon FROM dbo.DonGoiMon WHERE MaBan=@ban AND ThoiDiemDong IS NULL;
                        ", ketNoi, giaoDich))
                    {
                        lenh.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                        object ma = lenh.ExecuteScalar();
                        if (ma != null)
                            maDon = (int)ma;
                        else
                        {
                            lenh.CommandText = @"INSERT dbo.DonGoiMon(MaBan,MaNguoiMoDon,MaPhieu,TenKhach) OUTPUT INSERTED.MaDon
                                VALUES(@ban,@nguoi,(SELECT TOP (1) p.MaPhieu
                                    FROM dbo.PhieuDatBan p WHERE @ganPhieu=1 AND p.MaBan=@ban AND p.TrangThai=N'Đã nhận bàn'
                                    AND NOT EXISTS (SELECT 1 FROM dbo.DonGoiMon d WHERE d.MaPhieu=p.MaPhieu)
                                    ORDER BY p.MaPhieu DESC),@tenKhach)";
                            lenh.Parameters.Add("@nguoi", SqlDbType.Int).Value = maNguoi;
                            lenh.Parameters.Add("@ganPhieu", SqlDbType.Bit).Value = !soKhach.HasValue;
                            lenh.Parameters.Add("@tenKhach", SqlDbType.NVarChar, 80).Value =
                                string.IsNullOrWhiteSpace(tenKhach) ? (object)DBNull.Value : tenKhach;
                            maDon = (int)lenh.ExecuteScalar();
                        }
                    }
                    giaoDich.Commit();
                    return LayDon(maDon);
                }
            }
        }

        private static void BatDauLuotMoi(SqlConnection ketNoi, SqlTransaction giaoDich, int maBan, int soKhach)
        {
            using (var lenh = new SqlCommand(@"
                DECLARE @hienTai datetime2 = SYSDATETIME();
                UPDATE b SET TrangThai=N'Đang phục vụ'
                FROM dbo.BanAn b WITH (UPDLOCK, HOLDLOCK)
                WHERE b.MaBan=@ban AND b.TrangThai=N'Sẵn sàng' AND b.SucChua>=@soKhach
                  AND NOT EXISTS (SELECT 1 FROM dbo.DonGoiMon WHERE MaBan=@ban AND ThoiDiemDong IS NULL)
                  AND NOT EXISTS (SELECT 1 FROM dbo.PhieuDatBan WITH (UPDLOCK, HOLDLOCK)
                                  WHERE MaBan=@ban AND TrangThai=N'Đã đặt'
                                    AND GioHen>=DATEADD(minute,-15,@hienTai)
                                    AND GioHen<DATEADD(hour,2,@hienTai));", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                lenh.Parameters.Add("@soKhach", SqlDbType.Int).Value = soKhach;
                if (lenh.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Bàn không còn sẵn sàng, không đủ chỗ hoặc có lịch đặt gần giờ hiện tại. Hãy chọn bàn khác.");
            }
        }

        public DonGoiMonDTO TimDonMo(int maBan)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"SELECT MaDon FROM dbo.DonGoiMon
                WHERE MaBan=@ban AND ThoiDiemDong IS NULL", ketNoi))
            {
                lenh.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                ketNoi.Open();
                object maDon = lenh.ExecuteScalar();
                return maDon is int ma ? LayDon(ma) : null;
            }
        }

        public DonGoiMonDTO LayDon(int maDon)
        {
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(@"SELECT d.MaDon,d.MaBan,b.TenBan,d.MaNguoiMoDon,d.ThoiDiemMo,d.ThoiDiemDong,COALESCE(d.TenKhach,p.TenKhach)
                FROM dbo.DonGoiMon d JOIN dbo.BanAn b ON b.MaBan=d.MaBan
                LEFT JOIN dbo.PhieuDatBan p ON p.MaPhieu=d.MaPhieu WHERE d.MaDon=@don", ketNoi))
            {
                lenh.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                ketNoi.Open();
                using (SqlDataReader doc = lenh.ExecuteReader())
                {
                    if (!doc.Read())
                        throw new InvalidOperationException("Không tìm thấy đơn gọi món.");
                    return new DonGoiMonDTO
                    {
                        MaDon = doc.GetInt32(0),
                        MaBan = doc.GetInt32(1),
                        TenBan = doc.GetString(2),
                        MaNguoiMoDon = doc.GetInt32(3),
                        ThoiDiemMo = doc.GetDateTime(4),
                        ThoiDiemDong = doc.IsDBNull(5) ? (DateTime?)null : doc.GetDateTime(5),
                        TenKhach = doc.IsDBNull(6) ? null : doc.GetString(6)
                    };
                }
            }
        }

        public List<ChiTietDonDTO> LayChiTiet(int maDon)
        {
            List<ChiTietDonDTO> danhSach = new List<ChiTietDonDTO>();
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(@"SELECT c.MaChiTiet,c.MaDon,c.MaMon,m.TenMon,c.SoLuong,c.DonGiaLucGoi,c.GhiChu,c.TrangThaiMon,c.LyDoTuChoi
                FROM dbo.ChiTietDon c JOIN dbo.MonAn m ON m.MaMon=c.MaMon WHERE c.MaDon=@don ORDER BY c.MaChiTiet", ketNoi))
            {
                lenh.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                ketNoi.Open();
                using (SqlDataReader doc = lenh.ExecuteReader())
                    while (doc.Read())
                        danhSach.Add(new ChiTietDonDTO
                        {
                            MaChiTiet = doc.GetInt32(0),
                            MaDon = doc.GetInt32(1),
                            MaMon = doc.GetInt32(2),
                            TenMon = doc.GetString(3),
                            SoLuong = doc.GetInt32(4),
                            DonGiaLucGoi = doc.GetDecimal(5),
                            GhiChu = doc.IsDBNull(6) ? "" : doc.GetString(6),
                            TrangThaiMon = doc.GetString(7),
                            LyDoTuChoi = doc.IsDBNull(8) ? "" : doc.GetString(8)
                        });
            }
            return danhSach;
        }

        private void KhoaDon(SqlConnection ketNoi, SqlTransaction giaoDich, int maDon)
        {
            using (SqlCommand lenh = new SqlCommand(@"SELECT MaDon FROM dbo.DonGoiMon WITH(UPDLOCK,HOLDLOCK)
                WHERE MaDon=@don AND ThoiDiemDong IS NULL", ketNoi, giaoDich))
            {
                lenh.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                if (lenh.ExecuteScalar() == null)
                    throw new InvalidOperationException("Đơn không tồn tại hoặc đã đóng. Hãy tải lại.");
            }
        }

        public void GuiBep(int maDon, IList<ChiTietDonDTO> luot)
        {
            using (SqlConnection ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    KhoaDon(ketNoi, giaoDich, maDon);
                    foreach (var dong in luot)
                    {
                        decimal gia;
                        using (SqlCommand lenh = new SqlCommand("SELECT GiaBan FROM dbo.MonAn WITH(HOLDLOCK) WHERE MaMon=@mon AND TinhTrangBan=N'Đang bán'", ketNoi, giaoDich))
                        {
                            lenh.Parameters.Add("@mon", SqlDbType.Int).Value = dong.MaMon;
                            object value = lenh.ExecuteScalar();
                            if (value == null)
                                throw new InvalidOperationException("Một món vừa tạm hết hoặc ngừng bán. Hãy tải lại thực đơn và sửa lượt gọi.");
                            gia = (decimal)value;
                        }
                        using (SqlCommand lenh = new SqlCommand(@"INSERT dbo.ChiTietDon(MaDon,MaMon,SoLuong,DonGiaLucGoi,GhiChu,TrangThaiMon)
                            VALUES(@don,@mon,@sl,@gia,@ghi,N'Đang chế biến')", ketNoi, giaoDich))
                        {
                            lenh.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                            lenh.Parameters.Add("@mon", SqlDbType.Int).Value = dong.MaMon;
                            lenh.Parameters.Add("@sl", SqlDbType.Int).Value = dong.SoLuong;
                            var thamSoGia = lenh.Parameters.Add("@gia", SqlDbType.Decimal);
                            thamSoGia.Precision = 18;
                            thamSoGia.Scale = 2;
                            thamSoGia.Value = gia;
                            lenh.Parameters.Add("@ghi", SqlDbType.NVarChar, 250).Value = (object)dong.GhiChu ?? DBNull.Value;
                            lenh.ExecuteNonQuery();
                        }
                    }
                    giaoDich.Commit();
                }
            }
        }

        // Một lần sửa chỉ cập nhật một dòng, nên câu UPDATE tự kiểm tra trạng thái hiện tại.
        public void SuaSoLuong(int maDon, int maChiTiet, int soLuong)
        {
            string cauLenh = @"UPDATE c SET SoLuong=@soLuong
                FROM dbo.ChiTietDon c JOIN dbo.DonGoiMon d ON d.MaDon=c.MaDon
                WHERE c.MaDon=@maDon AND c.MaChiTiet=@maChiTiet
                AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon=N'Đang chế biến'";
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
            {
                lenh.Parameters.Add("@maDon", SqlDbType.Int).Value = maDon;
                lenh.Parameters.Add("@maChiTiet", SqlDbType.Int).Value = maChiTiet;
                lenh.Parameters.Add("@soLuong", SqlDbType.Int).Value = soLuong;
                ketNoi.Open();
                int soDong = lenh.ExecuteNonQuery();
                if (soDong == 0)
                {
                    throw new InvalidOperationException("Không sửa được. Đơn đã đóng hoặc món không còn Đang chế biến.");
                }
            }
        }

        public void HuyMon(int maDon, int maChiTiet)
        {
            string cauLenh = @"UPDATE c SET TrangThaiMon=N'Đã hủy',ThoiDiemHuyHoacTuChoi=SYSDATETIME()
                FROM dbo.ChiTietDon c JOIN dbo.DonGoiMon d ON d.MaDon=c.MaDon
                WHERE c.MaDon=@maDon AND c.MaChiTiet=@maChiTiet
                AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon=N'Đang chế biến'";
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
            {
                lenh.Parameters.Add("@maDon", SqlDbType.Int).Value = maDon;
                lenh.Parameters.Add("@maChiTiet", SqlDbType.Int).Value = maChiTiet;
                ketNoi.Open();
                int soDong = lenh.ExecuteNonQuery();
                if (soDong == 0)
                {
                    throw new InvalidOperationException("Không hủy được. Đơn đã đóng hoặc món không còn Đang chế biến.");
                }
            }
        }

        public void XacNhanPhucVu(int maDon, int maChiTiet)
        {
            string cauLenh = @"UPDATE c SET TrangThaiMon=N'Đã phục vụ'
                FROM dbo.ChiTietDon c JOIN dbo.DonGoiMon d ON d.MaDon=c.MaDon
                WHERE c.MaDon=@maDon AND c.MaChiTiet=@maChiTiet
                AND d.ThoiDiemDong IS NULL AND c.TrangThaiMon=N'Sẵn sàng phục vụ'";
            using (SqlConnection ketNoi = KetNoi.Tao())
            using (SqlCommand lenh = new SqlCommand(cauLenh, ketNoi))
            {
                lenh.Parameters.Add("@maDon", SqlDbType.Int).Value = maDon;
                lenh.Parameters.Add("@maChiTiet", SqlDbType.Int).Value = maChiTiet;
                ketNoi.Open();
                int soDong = lenh.ExecuteNonQuery();
                if (soDong == 0)
                {
                    throw new InvalidOperationException("Không xác nhận được. Đơn đã đóng hoặc món chưa Sẵn sàng phục vụ.");
                }
            }
        }
    }
}
