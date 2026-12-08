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
            var ds = new List<MonAnDTO>();
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand(@"SELECT m.MaMon,m.MaNhomMon,n.TenNhom,m.TenMon,m.GiaBan,m.TinhTrangBan
                FROM dbo.MonAn m JOIN dbo.NhomMon n ON n.MaNhomMon=m.MaNhomMon ORDER BY n.TenNhom,m.TenMon", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader()) while (r.Read())
                    ds.Add(new MonAnDTO { MaMon = r.GetInt32(0), MaNhomMon = r.GetInt32(1), TenNhom = r.GetString(2),
                        TenMon = r.GetString(3), GiaBan = r.GetDecimal(4), TinhTrangBan = r.GetString(5) });
            }
            return ds;
        }

        public DonGoiMonDTO MoDon(int maBan, int maNguoi)
        {
            using (var cn = KetNoi.Tao())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    // Khóa bàn trước khi tìm/tạo đơn, hai nhân viên không tạo hai đơn cho cùng bàn.
                    using (var cmd = new SqlCommand("SELECT TrangThai FROM dbo.BanAn WITH(UPDLOCK,HOLDLOCK) WHERE MaBan=@ban", cn, tx))
                    {
                        cmd.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                        if ((string)cmd.ExecuteScalar() != "Đang phục vụ")
                            throw new InvalidOperationException("Chỉ mở đơn cho bàn Đang phục vụ. Hãy bố trí bàn trước.");
                    }
                    int maDon;
                    using (var cmd = new SqlCommand(@"SELECT MaDon FROM dbo.DonGoiMon WHERE MaBan=@ban AND ThoiDiemDong IS NULL;
                        ", cn, tx))
                    {
                        cmd.Parameters.Add("@ban", SqlDbType.Int).Value = maBan;
                        object ma = cmd.ExecuteScalar();
                        if (ma != null) maDon = (int)ma;
                        else
                        {
                            cmd.CommandText = @"INSERT dbo.DonGoiMon(MaBan,MaNguoiMoDon) OUTPUT INSERTED.MaDon VALUES(@ban,@nguoi)";
                            cmd.Parameters.Add("@nguoi", SqlDbType.Int).Value = maNguoi;
                            maDon = (int)cmd.ExecuteScalar();
                        }
                    }
                    tx.Commit();
                    return LayDon(maDon);
                }
            }
        }

        public DonGoiMonDTO LayDon(int maDon)
        {
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand(@"SELECT d.MaDon,d.MaBan,b.TenBan,d.MaNguoiMoDon,d.ThoiDiemMo,d.ThoiDiemDong
                FROM dbo.DonGoiMon d JOIN dbo.BanAn b ON b.MaBan=d.MaBan WHERE d.MaDon=@don", cn))
            {
                cmd.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                cn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new InvalidOperationException("Không tìm thấy đơn gọi món.");
                    return new DonGoiMonDTO { MaDon = r.GetInt32(0), MaBan = r.GetInt32(1), TenBan = r.GetString(2),
                        MaNguoiMoDon = r.GetInt32(3), ThoiDiemMo = r.GetDateTime(4), ThoiDiemDong = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5) };
                }
            }
        }

        public List<ChiTietDonDTO> LayChiTiet(int maDon)
        {
            var ds = new List<ChiTietDonDTO>();
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand(@"SELECT c.MaChiTiet,c.MaDon,c.MaMon,m.TenMon,c.SoLuong,c.DonGiaLucGoi,c.GhiChu,c.TrangThaiMon,c.LyDoTuChoi
                FROM dbo.ChiTietDon c JOIN dbo.MonAn m ON m.MaMon=c.MaMon WHERE c.MaDon=@don ORDER BY c.MaChiTiet", cn))
            {
                cmd.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                cn.Open();
                using (var r = cmd.ExecuteReader()) while (r.Read())
                    ds.Add(new ChiTietDonDTO { MaChiTiet = r.GetInt32(0), MaDon = r.GetInt32(1), MaMon = r.GetInt32(2), TenMon = r.GetString(3),
                        SoLuong = r.GetInt32(4), DonGiaLucGoi = r.GetDecimal(5), GhiChu = r.IsDBNull(6) ? "" : r.GetString(6),
                        TrangThaiMon = r.GetString(7), LyDoTuChoi = r.IsDBNull(8) ? "" : r.GetString(8) });
            }
            return ds;
        }

        private void KhoaDon(SqlConnection cn, SqlTransaction tx, int maDon)
        {
            using (var cmd = new SqlCommand(@"SELECT MaDon FROM dbo.DonGoiMon WITH(UPDLOCK,HOLDLOCK)
                WHERE MaDon=@don AND ThoiDiemDong IS NULL", cn, tx))
            {
                cmd.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("Đơn không tồn tại hoặc đã đóng. Hãy tải lại.");
            }
        }

        public void GuiBep(int maDon, IList<ChiTietDonDTO> luot)
        {
            using (var cn = KetNoi.Tao())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    KhoaDon(cn, tx, maDon);
                    foreach (var dong in luot)
                    {
                        decimal gia;
                        using (var cmd = new SqlCommand("SELECT GiaBan FROM dbo.MonAn WITH(HOLDLOCK) WHERE MaMon=@mon AND TinhTrangBan=N'Đang bán'", cn, tx))
                        {
                            cmd.Parameters.Add("@mon", SqlDbType.Int).Value = dong.MaMon;
                            object value = cmd.ExecuteScalar();
                            if (value == null) throw new InvalidOperationException("Một món vừa tạm hết hoặc ngừng bán. Hãy tải lại thực đơn và sửa lượt gọi.");
                            gia = (decimal)value;
                        }
                        using (var cmd = new SqlCommand(@"INSERT dbo.ChiTietDon(MaDon,MaMon,SoLuong,DonGiaLucGoi,GhiChu)
                            VALUES(@don,@mon,@sl,@gia,@ghi)", cn, tx))
                        {
                            cmd.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                            cmd.Parameters.Add("@mon", SqlDbType.Int).Value = dong.MaMon;
                            cmd.Parameters.Add("@sl", SqlDbType.Int).Value = dong.SoLuong;
                            var p = cmd.Parameters.Add("@gia", SqlDbType.Decimal); p.Precision = 18; p.Scale = 2; p.Value = gia;
                            cmd.Parameters.Add("@ghi", SqlDbType.NVarChar, 250).Value = (object)dong.GhiChu ?? DBNull.Value;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
        }

        public void SuaSoLuong(int maDon, int maChiTiet, int soLuong)
        { CapNhat(maDon, maChiTiet, soLuong, "Đã gửi bếp", "Đã gửi bếp"); }
        public void HuyMon(int maDon, int maChiTiet)
        { CapNhat(maDon, maChiTiet, null, "Đã gửi bếp", "Đã hủy"); }
        public void XacNhanPhucVu(int maDon, int maChiTiet)
        { CapNhat(maDon, maChiTiet, null, "Sẵn sàng phục vụ", "Đã phục vụ"); }

        private void CapNhat(int maDon, int maChiTiet, int? soLuong, string cu, string moi)
        {
            using (var cn = KetNoi.Tao())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    KhoaDon(cn, tx, maDon);
                    using (var cmd = new SqlCommand(@"UPDATE dbo.ChiTietDon SET SoLuong=COALESCE(@sl,SoLuong),TrangThaiMon=@moi,
                        ThoiDiemHuyHoacTuChoi=CASE WHEN @moi=N'Đã hủy' THEN SYSDATETIME() ELSE ThoiDiemHuyHoacTuChoi END
                        WHERE MaChiTiet=@ct AND MaDon=@don AND TrangThaiMon=@cu", cn, tx))
                    {
                        cmd.Parameters.Add("@sl", SqlDbType.Int).Value = (object)soLuong ?? DBNull.Value;
                        cmd.Parameters.Add("@moi", SqlDbType.NVarChar, 30).Value = moi;
                        cmd.Parameters.Add("@cu", SqlDbType.NVarChar, 30).Value = cu;
                        cmd.Parameters.Add("@ct", SqlDbType.Int).Value = maChiTiet;
                        cmd.Parameters.Add("@don", SqlDbType.Int).Value = maDon;
                        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Món đã thay đổi trạng thái hoặc không thuộc đơn này. Hãy tải lại; chỉ sửa/hủy món Đã gửi bếp và xác nhận món Sẵn sàng phục vụ.");
                    }
                    tx.Commit();
                }
            }
        }
    }
}
