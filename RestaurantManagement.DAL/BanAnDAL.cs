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
            string chuoiKetNoi = Environment.GetEnvironmentVariable("RESTAURANT_DB")
                ?? @"Data Source=DESKTOP-N6KPR6K;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3";
            var danhSach = new List<BanAnDTO>();
            using (var ketNoi = new SqlConnection(chuoiKetNoi))
            using (var lenh = new SqlCommand("SELECT TenBan, SucChua, TrangThai FROM dbo.BanAn ORDER BY TenBan", ketNoi))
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
                            TrangThai = doc.GetString(2)
                        });
                    }
                }
            }
            return danhSach;
        }
    }
}
