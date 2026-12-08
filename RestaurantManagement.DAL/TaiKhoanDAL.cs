using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class TaiKhoanDAL
    {
        private const string Cot = "t.MaTaiKhoan,t.TenDangNhap,t.HoTen,t.LienHe,v.TenVaiTro,t.DangHoatDong,t.PhaiDoiMatKhau";

        private TaiKhoanDTO Doc(SqlDataReader r)
        {
            return new TaiKhoanDTO { MaTaiKhoan = r.GetInt32(0), TenDangNhap = r.GetString(1),
                HoTen = r.GetString(2), LienHe = r.GetString(3), TenVaiTro = r.GetString(4),
                DangHoatDong = r.GetBoolean(5), PhaiDoiMatKhau = r.GetBoolean(6) };
        }

        public List<TaiKhoanDTO> LayDanhSach()
        {
            var ds = new List<TaiKhoanDTO>();
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand("SELECT " + Cot + " FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro ORDER BY t.TenDangNhap", cn))
            {
                cn.Open();
                using (var r = cmd.ExecuteReader()) while (r.Read()) ds.Add(Doc(r));
            }
            return ds;
        }

        public TaiKhoanDTO Tim(string ten, out string bam)
        {
            bam = null;
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand("SELECT " + Cot + ",t.MatKhauBam FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro WHERE t.TenDangNhap=@ten", cn))
            {
                cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = ten;
                cn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    bam = r.GetString(7);
                    return Doc(r);
                }
            }
        }

        public TaiKhoanDTO TimTheoMa(int ma)
        {
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand("SELECT " + Cot + " FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro WHERE t.MaTaiKhoan=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                cn.Open();
                using (var r = cmd.ExecuteReader()) return r.Read() ? Doc(r) : null;
            }
        }

        public void TaoQuanLyDauTien(string ten, string hoTen, string bam)
        {
            using (var cn = KetNoi.Tao())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
                using (var cmd = new SqlCommand(@"IF EXISTS(SELECT 1 FROM dbo.TaiKhoan WITH(UPDLOCK,HOLDLOCK))
                    THROW 50001,N'Đã có tài khoản. Vui lòng đăng nhập.',1;
                    INSERT dbo.TaiKhoan(MaVaiTro,TenDangNhap,HoTen,MatKhauBam)
                    SELECT MaVaiTro,@ten,@hoten,@bam FROM dbo.VaiTro WHERE TenVaiTro=N'Quản lý';
                    IF @@ROWCOUNT<>1 THROW 50001,N'Chưa có vai trò Quản lý. Hãy chạy script database.',1;", cn, tx))
                {
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = ten;
                    cmd.Parameters.Add("@hoten", SqlDbType.NVarChar, 100).Value = hoTen;
                    cmd.Parameters.Add("@bam", SqlDbType.NVarChar, 255).Value = bam;
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }
            }
        }

        public bool CoTaiKhoan()
        {
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.TaiKhoan", cn))
            { cn.Open(); return (int)cmd.ExecuteScalar() > 0; }
        }

        public void Luu(TaiKhoanDTO t, string bam)
        {
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand(t.MaTaiKhoan == 0
                ? @"INSERT dbo.TaiKhoan(MaVaiTro,TenDangNhap,HoTen,LienHe,MatKhauBam,PhaiDoiMatKhau)
                    SELECT MaVaiTro,@ten,@hoten,@lienhe,@bam,1 FROM dbo.VaiTro WHERE TenVaiTro=@vaitro"
                : @"UPDATE dbo.TaiKhoan SET HoTen=@hoten,LienHe=@lienhe,MaVaiTro=v.MaVaiTro
                    FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.TenVaiTro=@vaitro WHERE t.MaTaiKhoan=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.Int).Value = t.MaTaiKhoan;
                cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = t.TenDangNhap;
                cmd.Parameters.Add("@hoten", SqlDbType.NVarChar, 100).Value = t.HoTen;
                cmd.Parameters.Add("@lienhe", SqlDbType.NVarChar, 100).Value = t.LienHe;
                cmd.Parameters.Add("@vaitro", SqlDbType.NVarChar, 50).Value = t.TenVaiTro;
                cmd.Parameters.Add("@bam", SqlDbType.NVarChar, 255).Value = (object)bam ?? DBNull.Value;
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Không tìm thấy tài khoản hoặc vai trò.");
            }
        }

        public void DatHoatDong(int ma, bool hoatDong)
        {
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand("UPDATE dbo.TaiKhoan SET DangHoatDong=@hd WHERE MaTaiKhoan=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                cmd.Parameters.Add("@hd", SqlDbType.Bit).Value = hoatDong;
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Tài khoản không còn tồn tại.");
            }
        }

        public void DatMatKhau(int ma, string bam, bool tam, string bamCu = null)
        {
            using (var cn = KetNoi.Tao())
            using (var cmd = new SqlCommand(@"UPDATE dbo.TaiKhoan SET MatKhauBam=@bam,PhaiDoiMatKhau=@tam
                WHERE MaTaiKhoan=@ma AND DangHoatDong=1 AND (@cu IS NULL OR MatKhauBam=@cu)", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                cmd.Parameters.Add("@bam", SqlDbType.NVarChar, 255).Value = bam;
                cmd.Parameters.Add("@tam", SqlDbType.Bit).Value = tam;
                cmd.Parameters.Add("@cu", SqlDbType.NVarChar, 255).Value = (object)bamCu ?? DBNull.Value;
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Tài khoản đã thay đổi hoặc bị khóa. Hãy đăng nhập lại.");
            }
        }
    }
}
