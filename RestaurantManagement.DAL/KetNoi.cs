using System;
using System.Data.SqlClient;

namespace RestaurantManagement.DAL
{
    public static class KetNoi
    {
        public static SqlConnection Tao()
        {
            return new SqlConnection(Environment.GetEnvironmentVariable("RESTAURANT_DB")
                ?? @"Data Source=DESKTOP-N6KPR6K;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3");
        }
    }
}
