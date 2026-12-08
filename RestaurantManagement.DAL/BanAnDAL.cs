using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL
{
    public class BanAnDAL
    {
        public List<BanAnDTO> LayDanhSachBan()
        {
            var danhSach = new List<BanAnDTO>();
            using (var ketNoi = KetNoi.Tao())
            using (var lenh = new SqlCommand("SELECT TenBan, SucChua, TrangThai, MaBan FROM dbo.BanAn ORDER BY TenBan", ketNoi))
            {
                ketNoi.Open();
                using (var doc = lenh.ExecuteReader())
                {
                    while (doc.Read())
                    {
                        danhSach.Add(new BanAnDTO
                        {
                            TenBan = doc.GetString(0),
                            SucChua = doc.GetInt32(1),
                            TrangThai = doc.GetString(2),
                            MaBan = doc.GetInt32(3)
                        });
                    }
                }
            }
            return danhSach;
        }
    }
}
