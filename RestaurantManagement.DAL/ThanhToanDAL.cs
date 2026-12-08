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
        public int LayTaiKhoanDemo(string ten)
        {
            using (var c = TaoKetNoi())
            {
                c.Open();
                return Convert.ToInt32(LayMot(c, null, "SELECT MaTaiKhoan FROM dbo.TaiKhoan WHERE TenDangNhap=@ten AND DangHoatDong=1", P("@ten", ten)));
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
            using(var cmd=Lenh(c,t,@"SELECT b.TenBan,CASE WHEN p.TrangThai=N'Đã nhận bàn' THEN p.TienCocDaThu ELSE 0 END
FROM dbo.DonGoiMon d WITH (UPDLOCK,HOLDLOCK) JOIN dbo.BanAn b ON b.MaBan=d.MaBan LEFT JOIN dbo.PhieuDatBan p ON p.MaPhieu=d.MaPhieu
WHERE d.MaDon=@don AND d.ThoiDiemDong IS NULL AND b.TrangThai=N'Đang phục vụ'",P("@don",maDon)))
            using(var r=cmd.ExecuteReader()) if(r.Read()) h=new HoaDonDTO{MaDon=maDon,TenBan=r.GetString(0),TienCoc=r.GetDecimal(1),TrangThai="Chưa thanh toán"};
            if(h==null) throw new InvalidOperationException("Đơn không còn mở hoặc bàn không đang phục vụ.");
            h.DanhSachMon=LayMon(c,t,maDon);
            foreach(var m in h.DanhSachMon) h.TongTien+=m.ThanhTien;
            return h;
        }
        private void KiemTraMon(HoaDonDTO h)
        {
            if(h.DanhSachMon.Count==0) throw new InvalidOperationException("Đơn chưa có món.");
            foreach(var m in h.DanhSachMon)
                if(m.TrangThai!="Đã phục vụ" && m.TrangThai!="Đã hủy" && m.TrangThai!="Bị từ chối")
                    throw new InvalidOperationException("Còn món chưa xử lý xong. Vui lòng liên hệ phục vụ/bếp.");
        }
        private GiaoDichThanhToanDTO LayGiaoDichMo(SqlConnection c,SqlTransaction t,int maHoaDon)
        {
            using(var cmd=Lenh(c,t,"SELECT MaGiaoDich,MaHoaDon,SoTien,HetHan,TrangThai,ThoiDiemKetQua FROM dbo.GiaoDichThanhToan WHERE MaHoaDon=@hd AND DangMo=1",P("@hd",maHoaDon)))
            using(var r=cmd.ExecuteReader()) return r.Read()?DocGiaoDich(r):null;
        }
        private GiaoDichThanhToanDTO DocGiaoDich(SqlDataReader r)
        {
            return new GiaoDichThanhToanDTO{MaGiaoDich=r.GetGuid(0),MaHoaDon=r.GetInt32(1),SoTien=r.GetDecimal(2),HetHan=r.GetDateTime(3),TrangThai=r.GetString(4),ThoiDiemKetQua=r.IsDBNull(5)?(DateTime?)null:r.GetDateTime(5)};
        }
        public GiaoDichThanhToanDTO LayGiaoDichMo(int maHoaDon)
        {
            using(var c=TaoKetNoi()){c.Open();return LayGiaoDichMo(c,null,maHoaDon);}
        }
        public HoaDonDTO MoHoaDon(int maDon,int maThuNgan)
        {
            return GiaoDich((c,t)=>{
                var h=DocDon(c,t,maDon);
                var cu=LayHoaDon(c,t,maDon);
                if(cu!=null && cu.TrangThai=="Đã thanh toán") throw new InvalidOperationException("Đơn đã thanh toán.");
                if(cu!=null && LayGiaoDichMo(c,t,cu.MaHoaDon)!=null) return cu;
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
                throw new InvalidOperationException("Tiền món hoặc tiền cọc đã thay đổi. Hãy tải lại hóa đơn.");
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
        public int ThanhToanTienMat(HoaDonDTO h,int nv,decimal tien,bool daTraCoc)
        {
            return GiaoDich((c,t)=>{
                var cu=KiemTraLai(c,t,h);
                if(LayGiaoDichMo(c,t,cu.MaHoaDon)!=null) throw new InvalidOperationException("Còn giao dịch ví. Kiểm tra kết quả trước khi đổi phương thức.");
                if(cu.CocDu>0 && !daTraCoc) throw new InvalidOperationException("Cần xác nhận đã trả lại tiền cọc dư.");
                DongDon(c,t,cu,nv,tien,cu.CanThu==0 && cu.TienCoc>0?"Tiền cọc":"Tiền mặt");return cu.MaHoaDon;
            });
        }
        public GiaoDichThanhToanDTO TaoGiaoDich(HoaDonDTO h)
        {
            return GiaoDich((c,t)=>{
                var cu=KiemTraLai(c,t,h);
                var gd=LayGiaoDichMo(c,t,cu.MaHoaDon); if(gd!=null) return gd;
                if(cu.CanThu<=0) throw new InvalidOperationException("Không cần thu thêm tiền.");
                var id=Guid.NewGuid();
                Ghi(c,t,@"INSERT dbo.GiaoDichThanhToan(MaGiaoDich,MaHoaDon,SoTien,ThoiDiemTao,HetHan,TrangThai,DangMo)
SELECT @id,@hd,@tien,SYSDATETIME(),DATEADD(minute,HanQRPhut,SYSDATETIME()),N'Đang chờ',1 FROM dbo.CaiDatThanhToan WHERE Ma=1;
INSERT dbo.CongThanhToanMoPhong(MaGiaoDich,MaHoaDon,SoTien,HetHan) SELECT MaGiaoDich,MaHoaDon,SoTien,HetHan FROM dbo.GiaoDichThanhToan WHERE MaGiaoDich=@id;",P("@id",id),P("@hd",cu.MaHoaDon),P("@tien",cu.CanThu));
                return LayGiaoDichMo(c,t,cu.MaHoaDon);
            });
        }
        // Dữ liệu phía cổng mô phỏng, tách khỏi trạng thái hóa đơn của ứng dụng.
        public GiaoDichThanhToanDTO DocCongMoPhong(Guid id,string ketQua)
        {
            return GiaoDich((c,t)=>{
                Ghi(c,t,"UPDATE dbo.CongThanhToanMoPhong SET TrangThai=N'Hết hạn',ThoiDiemKetQua=SYSDATETIME() WHERE MaGiaoDich=@id AND TrangThai=N'Đang chờ' AND HetHan<=SYSDATETIME()",P("@id",id));
                if(ketQua!=null) Ghi(c,t,"UPDATE dbo.CongThanhToanMoPhong SET TrangThai=@kq,ThoiDiemKetQua=SYSDATETIME() WHERE MaGiaoDich=@id AND TrangThai=N'Đang chờ' AND HetHan>SYSDATETIME()",P("@id",id),P("@kq",ketQua));
                using(var cmd=Lenh(c,t,"SELECT MaGiaoDich,MaHoaDon,SoTien,HetHan,TrangThai,ThoiDiemKetQua FROM dbo.CongThanhToanMoPhong WHERE MaGiaoDich=@id",P("@id",id)))
                using(var r=cmd.ExecuteReader()) {if(!r.Read()) throw new InvalidOperationException("Cổng không tìm thấy giao dịch.");return DocGiaoDich(r);}
            });
        }
        public bool NhanKetQua(HoaDonDTO h,int nv,GiaoDichThanhToanDTO kq)
        {
            return GiaoDich((c,t)=>{
                // Khóa đơn trước như luồng tiền mặt và tạo QR, kể cả khi đơn đã đóng.
                LayMot(c,t,"SELECT MaDon FROM dbo.DonGoiMon WITH (UPDLOCK,HOLDLOCK) WHERE MaDon=@don",P("@don",h.MaDon));
                var cu=LayHoaDon(c,t,h.MaDon);
                if(cu==null || cu.MaHoaDon!=kq.MaHoaDon) throw new InvalidOperationException("Sai mã hóa đơn.");
                GiaoDichThanhToanDTO gd;
                using(var cmd=Lenh(c,t,@"SELECT MaGiaoDich,MaHoaDon,SoTien,HetHan,TrangThai,ThoiDiemKetQua
FROM dbo.GiaoDichThanhToan WHERE MaGiaoDich=@id AND MaHoaDon=@hd",P("@id",kq.MaGiaoDich),P("@hd",cu.MaHoaDon)))
                using(var r=cmd.ExecuteReader()) gd=r.Read()?DocGiaoDich(r):null;
                if(gd==null || gd.SoTien!=kq.SoTien || gd.HetHan!=kq.HetHan)
                    throw new InvalidOperationException("Kết quả không khớp giao dịch của hóa đơn.");
                if(gd.TrangThai!="Đang chờ")
                {
                    if(gd.TrangThai!=kq.TrangThai || gd.ThoiDiemKetQua!=kq.ThoiDiemKetQua)
                        throw new InvalidOperationException("Kết quả không khớp trạng thái đã ghi nhận.");
                    return gd.TrangThai=="Thành công";
                }
                if(kq.TrangThai=="Đang chờ") return false;
                if(kq.TrangThai=="Thành công")
                {
                    if(!kq.ThoiDiemKetQua.HasValue || kq.ThoiDiemKetQua.Value>gd.HetHan) throw new InvalidOperationException("Giao dịch thành công ngoài thời hạn; cần đối soát.");
                    cu=KiemTraLai(c,t,h);
                    if(cu.CanThu!=kq.SoTien) throw new InvalidOperationException("Số tiền giao dịch không đúng.");
                    DongDon(c,t,cu,nv,kq.SoTien,"Ví điện tử");
                }
                else if(kq.TrangThai!="Thất bại" && kq.TrangThai!="Hết hạn") throw new InvalidOperationException("Kết quả không hợp lệ.");
                Ghi(c,t,"UPDATE dbo.GiaoDichThanhToan SET TrangThai=@kq,DangMo=@mo,ThoiDiemKetQua=@luc WHERE MaGiaoDich=@id AND TrangThai=N'Đang chờ'",P("@kq",kq.TrangThai),P("@mo",kq.TrangThai=="Thành công"),P("@luc",(object)kq.ThoiDiemKetQua??DBNull.Value),P("@id",kq.MaGiaoDich));
                return kq.TrangThai=="Thành công";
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
        public int LayHanQR()
        {
            using (var c = TaoKetNoi()) { c.Open(); return Convert.ToInt32(LayMot(c,null,"SELECT HanQRPhut FROM dbo.CaiDatThanhToan WHERE Ma=1")); }
        }
        public void CaiDatHanQR(int phut)
        {
            using(var c=TaoKetNoi()){c.Open();Ghi(c,null,"UPDATE dbo.CaiDatThanhToan SET HanQRPhut=@p WHERE Ma=1",P("@p",phut));}
        }
    }
}
