using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    internal static class ThongBao
    {
        // GUI bắt lỗi bằng try/catch và gọi hàm này để hiện thông báo dễ hiểu.
        public static void HienThiLoi(IWin32Window chu, Exception loi)
        {
            SqlException loiSql = loi as SqlException;
            if (loiSql != null)
            {
                string noiDung;
                if (loiSql.Number == 2601 || loiSql.Number == 2627)
                {
                    noiDung = "Dữ liệu bị trùng. Hãy tải lại và kiểm tra tên đăng nhập hoặc đơn đang mở.";
                }
                else if (loiSql.Number >= 50000)
                {
                    noiDung = loiSql.Message;
                }
                else
                {
                    noiDung = "Không thực hiện được thao tác SQL Server. Kiểm tra kết nối RESTAURANT_DB và chạy script database trước khi thử lại.";
                }
                MessageBox.Show(chu, noiDung, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(chu, loi.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
