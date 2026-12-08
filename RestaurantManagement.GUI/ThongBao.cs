using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestaurantManagement.GUI
{
    internal static class ThongBao
    {
        public static void ThucHien(IWin32Window chu, Action viec)
        {
            try { viec(); }
            catch (SqlException ex)
            {
                string noiDung = ex.Number == 2601 || ex.Number == 2627
                    ? "Dữ liệu bị trùng. Hãy tải lại và kiểm tra tên đăng nhập hoặc đơn đang mở."
                    : ex.Number >= 50000 ? ex.Message
                    : "Không thực hiện được thao tác SQL Server. Kiểm tra kết nối RESTAURANT_DB và chạy script database trước khi thử lại.";
                MessageBox.Show(chu, noiDung, "SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex) { MessageBox.Show(chu, ex.Message, "Quyền truy cập"); }
            catch (InvalidOperationException ex) { MessageBox.Show(chu, ex.Message, "Kiểm tra dữ liệu"); }
        }
    }
}
