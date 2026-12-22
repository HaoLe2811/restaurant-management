using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class ThanhToanDAL
    {
        private SqlConnection TaoKetNoi()
        {
            return KetNoi.Tao();
        }
        private SqlCommand Lenh(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] p)
        {
            var cmd = new SqlCommand(sql, c, t);
            cmd.Parameters.AddRange(p);
            return cmd;
        }
        private SqlParameter P(string ten, object giaTri)
        {
            if (giaTri is decimal)
                return new SqlParameter(ten, SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = giaTri };
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }
        private int Ghi(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] p)
        {
            using (var cmd = Lenh(c, t, sql, p)) return cmd.ExecuteNonQuery();
        }
        private object LayMot(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] p)
        {
            using (var cmd = Lenh(c, t, sql, p)) return cmd.ExecuteScalar();
        }
        // SERIALIZABLE giữ dữ liệu đơn ổn định đến khi lưu xong. Lỗi bất kỳ sẽ rollback.
        private T GiaoDich<T>(Func<SqlConnection, SqlTransaction, T> xuLy)
        {
            using (var c = TaoKetNoi())
            {
                c.Open();
                using (var t = c.BeginTransaction(IsolationLevel.Serializable))
                {
                    try { T kq = xuLy(c, t); t.Commit(); return kq; }
                    catch { try { t.Rollback(); } catch (InvalidOperationException) { } catch (SqlException) { } throw; }
                }
            }
        }
        public string LayVaiTro(int ma)
        {
            using (var c = TaoKetNoi())
            {
                c.Open();
                return Convert.ToString(LayMot(c, null, "SELECT v.TenVaiTro FROM dbo.TaiKhoan a JOIN dbo.VaiTro v ON v.MaVaiTro=a.MaVaiTro WHERE a.MaTaiKhoan=@ma AND a.DangHoatDong=1", P("@ma", ma)));
            }
        }
        public List<DonThanhToanDTO> LayDonDangMo()
        {
            var ds = new List<DonThanhToanDTO>();
            using (var c = TaoKetNoi())
            {
                c.Open();
                using (var cmd = Lenh(c, null, @"SELECT d.MaDon,b.TenBan,k.TenKhuVuc FROM dbo.DonGoiMon d
JOIN dbo.BanAn b ON b.MaBan=d.MaBan JOIN dbo.KhuVuc k ON k.MaKhuVuc=b.MaKhuVuc
WHERE d.ThoiDiemDong IS NULL AND b.TrangThai=N'Đang phục vụ' ORDER BY b.TenBan"))
                using (var r = cmd.ExecuteReader()) while (r.Read()) ds.Add(new DonThanhToanDTO { MaDon=r.GetInt32(0), TenBan=r.GetString(1), TenKhuVuc=r.GetString(2) });
            }
            return ds;
        }
        private List<MonThanhToanDTO> LayMon(SqlConnection c, SqlTransaction t, int maDon)
        {
            var ds = new List<MonThanhToanDTO>();
            using (var cmd = Lenh(c,t,@"SELECT m.TenMon,ct.SoLuong,ct.DonGiaLucGoi,ct.TrangThaiMon FROM dbo.ChiTietDon ct JOIN dbo.MonAn m ON m.MaMon=ct.MaMon WHERE ct.MaDon=@don ORDER BY ct.MaChiTiet",P("@don",maDon)))
            using (var r=cmd.ExecuteReader()) while(r.Read()) ds.Add(new MonThanhToanDTO { TenMon=r.GetString(0),SoLuong=r.GetInt32(1),DonGia=r.GetDecimal(2),TrangThai=r.GetString(3) });
            return ds;
        }
        private HoaDonDTO LayHoaDon(SqlConnection c, SqlTransaction t, int maDon)
        {
            HoaDonDTO h=null;
            using(var cmd=Lenh(c,t,@"SELECT h.MaHoaDon,h.MaDon,h.MaThuNgan,a.HoTen,b.TenBan,h.TongTien,h.TienCoc,h.TienTraCoc,h.TienKhachDua,h.PhuongThuc,h.TrangThai,h.ThoiDiemThanhToan
FROM dbo.HoaDon h JOIN dbo.TaiKhoan a ON a.MaTaiKhoan=h.MaThuNgan JOIN dbo.DonGoiMon d ON d.MaDon=h.MaDon JOIN dbo.BanAn b ON b.MaBan=d.MaBan WHERE h.MaDon=@don",P("@don",maDon)))
            using(var r=cmd.ExecuteReader()) if(r.Read()) h=new HoaDonDTO { MaHoaDon=r.GetInt32(0),MaDon=r.GetInt32(1),MaThuNgan=r.GetInt32(2),ThuNgan=r.GetString(3),TenBan=r.GetString(4),TongTien=r.GetDecimal(5),TienCoc=r.GetDecimal(6),TienTraCoc=r.GetDecimal(7),TienKhachDua=r.GetDecimal(8),PhuongThuc=r.GetString(9),TrangThai=r.GetString(10),ThoiDiemThanhToan=r.IsDBNull(11)?(DateTime?)null:r.GetDateTime(11) };
            if(h!=null) h.DanhSachMon=LayMon(c,t,maDon);
            return h;
        }
        private HoaDonDTO DocDon(SqlConnection c, SqlTransaction t,int maDon)
        {
            HoaDonDTO h=null;
            using(var cmd=Lenh(c,t,@"SELECT b.TenBan
FROM dbo.DonGoiMon d WITH (UPDLOCK,HOLDLOCK) JOIN dbo.BanAn b ON b.MaBan=d.MaBan
WHERE d.MaDon=@don AND d.ThoiDiemDong IS NULL AND b.TrangThai=N'Đang phục vụ'",P("@don",maDon)))
            using(var r=cmd.ExecuteReader()) if(r.Read()) h=new HoaDonDTO{MaDon=maDon,TenBan=r.GetString(0),TrangThai="Chưa thanh toán"};
            if(h==null) throw new InvalidOperationException("Đơn không còn mở hoặc bàn không đang phục vụ.");
            h.DanhSachMon=LayMon(c,t,maDon);
            foreach(var m in h.DanhSachMon) h.TongTien+=m.ThanhTien;
            return h;
        }
        private void KiemTraMon(HoaDonDTO h)
        {
            if(h.DanhSachMon.Count==0) throw new InvalidOperationException("Đơn chưa có món.");
            foreach(var m in h.DanhSachMon)
                if(m.BepChuaXong)
                    throw new InvalidOperationException("Còn món bếp chưa làm xong.");
        }
        public HoaDonDTO MoHoaDon(int maDon,int maThuNgan)
        {
            return GiaoDich((c,t)=>{
                var h=DocDon(c,t,maDon);
                var cu=LayHoaDon(c,t,maDon);
                if(cu!=null && cu.TrangThai=="Đã thanh toán") throw new InvalidOperationException("Đơn đã thanh toán.");
                // Chỉ tạo hóa đơn nháp khi tất cả món đã ở trạng thái kết thúc.
                try { KiemTraMon(h); } catch(InvalidOperationException) { return h; }
                if(cu==null)
                    Ghi(c,t,@"INSERT dbo.HoaDon(MaDon,MaThuNgan,TongTien,TienCoc,TienKhachDua,ThoiDiemThanhToan,TrangThai) VALUES(@don,@nv,@tong,@coc,0,NULL,N'Chưa thanh toán')",P("@don",maDon),P("@nv",maThuNgan),P("@tong",h.TongTien),P("@coc",h.TienCoc));
                else
                    Ghi(c,t,"UPDATE dbo.HoaDon SET TongTien=@tong,TienCoc=@coc,MaThuNgan=@nv WHERE MaDon=@don",P("@tong",h.TongTien),P("@coc",h.TienCoc),P("@nv",maThuNgan),P("@don",maDon));
                return LayHoaDon(c,t,maDon);
            });
        }
        private HoaDonDTO KiemTraLai(SqlConnection c,SqlTransaction t,HoaDonDTO hienThi)
        {
            var h=DocDon(c,t,hienThi.MaDon); KiemTraMon(h);
            var cu=LayHoaDon(c,t,hienThi.MaDon);
            if(cu==null || cu.MaHoaDon!=hienThi.MaHoaDon || cu.TrangThai!="Chưa thanh toán") throw new InvalidOperationException("Hóa đơn không còn hợp lệ. Hãy tải lại.");
            if(h.TongTien!=hienThi.TongTien || h.TienCoc!=hienThi.TienCoc || cu.TongTien!=h.TongTien || cu.TienCoc!=h.TienCoc)
                throw new InvalidOperationException("Tiền món đã thay đổi. Hãy tải lại hóa đơn.");
            return cu;
        }
        private void DongDon(SqlConnection c,SqlTransaction t,HoaDonDTO h,int nv,decimal tien,string phuongThuc)
        {
            if(tien<h.CanThu) throw new InvalidOperationException("Chưa thu đủ tiền.");
            int n=Ghi(c,t,@"UPDATE dbo.HoaDon SET MaThuNgan=@nv,TienKhachDua=@tien,TienTraCoc=@tra,PhuongThuc=@pt,TrangThai=N'Đã thanh toán',ThoiDiemThanhToan=SYSDATETIME() WHERE MaHoaDon=@hd AND TrangThai=N'Chưa thanh toán'",P("@nv",nv),P("@tien",tien),P("@tra",h.CocDu),P("@pt",phuongThuc),P("@hd",h.MaHoaDon));
            if(n!=1) throw new InvalidOperationException("Hóa đơn đã được xử lý.");
            n=Ghi(c,t,"UPDATE dbo.DonGoiMon SET ThoiDiemDong=SYSDATETIME() WHERE MaDon=@don AND ThoiDiemDong IS NULL",P("@don",h.MaDon));
            if(n!=1) throw new InvalidOperationException("Đơn đã đóng.");
            n=Ghi(c,t,"UPDATE dbo.BanAn SET TrangThai=N'Chờ dọn' WHERE MaBan=(SELECT MaBan FROM dbo.DonGoiMon WHERE MaDon=@don) AND TrangThai=N'Đang phục vụ'",P("@don",h.MaDon));
            if(n!=1) throw new InvalidOperationException("Trạng thái bàn đã thay đổi.");
        }
        public int ThanhToanTienMat(HoaDonDTO h,int nv,decimal tien)
        {
            return GiaoDich((c,t)=>{
                var cu=KiemTraLai(c,t,h);
                DongDon(c,t,cu,nv,tien,"Tiền mặt");return cu.MaHoaDon;
            });
        }
        public List<HoaDonDTO> LichSu(DateTime tu,DateTime den,int? ma)
        {
            var ds=new List<HoaDonDTO>();var ids=new List<int>();
            using(var c=TaoKetNoi()){
                c.Open();
                using(var cmd=Lenh(c,null,@"SELECT MaDon FROM dbo.HoaDon WHERE TrangThai=N'Đã thanh toán' AND ((@ma IS NOT NULL AND MaHoaDon=@ma) OR (@ma IS NULL AND ThoiDiemThanhToan>=@tu AND ThoiDiemThanhToan<@den)) ORDER BY ThoiDiemThanhToan DESC",new SqlParameter("@ma",SqlDbType.Int){Value=(object)ma??DBNull.Value},P("@tu",tu),P("@den",den)))
                using(var r=cmd.ExecuteReader()) while(r.Read()) ids.Add(r.GetInt32(0));
                foreach(int id in ids) ds.Add(LayHoaDon(c,null,id));
            }return ds;
        }
    }
}
