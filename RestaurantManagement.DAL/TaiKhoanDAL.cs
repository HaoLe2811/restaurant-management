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

        private TaiKhoanDTO Doc(SqlDataReader doc)
        {
            return new TaiKhoanDTO
            {
                MaTaiKhoan = doc.GetInt32(0),
                TenDangNhap = doc.GetString(1),
                HoTen = doc.GetString(2),
                LienHe = doc.GetString(3),
                TenVaiTro = doc.GetString(4),
                DangHoatDong = doc.GetBoolean(5),
                PhaiDoiMatKhau = doc.GetBoolean(6)
            };
        }

        public List<TaiKhoanDTO> LayDanhSach()
        {
            var danhSach = new List<TaiKhoanDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("SELECT " + Cot + " FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro ORDER BY t.TenDangNhap", ketNoi))
            {
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                    while (doc.Read())
                        danhSach.Add(Doc(doc));
            }
            return danhSach;
        }

        public TaiKhoanDTO Tim(string ten, out string matKhauBam)
        {
            matKhauBam = null;
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("SELECT " + Cot + ",t.MatKhauBam FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro WHERE t.TenDangNhap=@ten", ketNoi))
            {
                lenh.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = ten;
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    if (!doc.Read())
                        return null;
                    matKhauBam = doc.GetString(7);
                    return Doc(doc);
                }
            }
        }

        public TaiKhoanDTO TimTheoMa(int ma)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("SELECT " + Cot + " FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.MaVaiTro=t.MaVaiTro WHERE t.MaTaiKhoan=@ma", ketNoi))
            {
                lenh.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                    return doc.Read() ? Doc(doc) : null;
            }
        }

        public void TaoQuanLyDauTien(string ten, string hoTen, string matKhauBam)
        {
            using (var ketNoi = KetNoi.Tao())
            {
                ketNoi.Open();
                using (var giaoDich = ketNoi.BeginTransaction(IsolationLevel.Serializable))
                using (var lenh = new SqlCommand(@"IF EXISTS(SELECT 1 FROM dbo.TaiKhoan WITH(UPDLOCK,HOLDLOCK))
                    THROW 50001,N'Đã có tài khoản. Vui lòng đăng nhập.',1;
                    INSERT dbo.TaiKhoan(MaVaiTro,TenDangNhap,HoTen,MatKhauBam)
                    SELECT MaVaiTro,@ten,@hoten,@matKhauBam FROM dbo.VaiTro WHERE TenVaiTro=N'Quản lý';
                    IF @@ROWCOUNT<>1 THROW 50001,N'Chưa có vai trò Quản lý. Hãy chạy script database.',1;", ketNoi, giaoDich))
                {
                    lenh.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = ten;
                    lenh.Parameters.Add("@hoten", SqlDbType.NVarChar, 100).Value = hoTen;
                    lenh.Parameters.Add("@matKhauBam", SqlDbType.NVarChar, 255).Value = matKhauBam;
                    lenh.ExecuteNonQuery();
                    giaoDich.Commit();
                }
            }
        }

        public bool CoTaiKhoan()
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("SELECT COUNT(*) FROM dbo.TaiKhoan", ketNoi))
            {
                ketNoi.Open();
                return (int)lenh.ExecuteScalar() > 0;
            }
        }

        public void Luu(TaiKhoanDTO t, string matKhauBam)
        {
            string cauLenh;
            if (t.MaTaiKhoan == 0)
            {
                cauLenh = @"INSERT dbo.TaiKhoan(MaVaiTro,TenDangNhap,HoTen,LienHe,MatKhauBam,PhaiDoiMatKhau)
                    SELECT MaVaiTro,@ten,@hoten,@lienhe,@matKhauBam,1 FROM dbo.VaiTro WHERE TenVaiTro=@vaitro";
            }
            else
            {
                cauLenh = @"UPDATE dbo.TaiKhoan SET HoTen=@hoten,LienHe=@lienhe,MaVaiTro=v.MaVaiTro
                    FROM dbo.TaiKhoan t JOIN dbo.VaiTro v ON v.TenVaiTro=@vaitro WHERE t.MaTaiKhoan=@ma";
            }
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(cauLenh, ketNoi))
            {
                lenh.Parameters.Add("@ma", SqlDbType.Int).Value = t.MaTaiKhoan;
                lenh.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = t.TenDangNhap;
                lenh.Parameters.Add("@hoten", SqlDbType.NVarChar, 100).Value = t.HoTen;
                lenh.Parameters.Add("@lienhe", SqlDbType.NVarChar, 100).Value = t.LienHe;
                lenh.Parameters.Add("@vaitro", SqlDbType.NVarChar, 50).Value = t.TenVaiTro;
                lenh.Parameters.Add("@matKhauBam", SqlDbType.NVarChar, 255).Value = (object)matKhauBam ?? DBNull.Value;
                ketNoi.Open();
                if (lenh.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Không tìm thấy tài khoản hoặc vai trò.");
            }
        }

        public void DatHoatDong(int ma, bool hoatDong)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("UPDATE dbo.TaiKhoan SET DangHoatDong=@hd WHERE MaTaiKhoan=@ma", ketNoi))
            {
                lenh.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                lenh.Parameters.Add("@hd", SqlDbType.Bit).Value = hoatDong;
                ketNoi.Open();
                if (lenh.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Tài khoản không còn tồn tại.");
            }
        }

        public void DatMatKhau(int ma, string matKhauBam, bool tam, string bamCu = null)
        {
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand(@"UPDATE dbo.TaiKhoan SET MatKhauBam=@matKhauBam,PhaiDoiMatKhau=@tam
                WHERE MaTaiKhoan=@ma AND DangHoatDong=1 AND (@cu IS NULL OR MatKhauBam=@cu)", ketNoi))
            {
                lenh.Parameters.Add("@ma", SqlDbType.Int).Value = ma;
                lenh.Parameters.Add("@matKhauBam", SqlDbType.NVarChar, 255).Value = matKhauBam;
                lenh.Parameters.Add("@tam", SqlDbType.Bit).Value = tam;
                lenh.Parameters.Add("@cu", SqlDbType.NVarChar, 255).Value = (object)bamCu ?? DBNull.Value;
                ketNoi.Open();
                if (lenh.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Tài khoản đã thay đổi hoặc bị khóa. Hãy đăng nhập lại.");
            }
        }
    }
}
