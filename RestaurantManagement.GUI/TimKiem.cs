using System.Globalization;

namespace RestaurantManagement.GUI
{
    internal static class TimKiem
    {
        // So tên không phân biệt hoa thường và dấu: gõ "tran" vẫn ra "Trần".
        public static bool CoChua(string ten, string tuKhoa)
        {
            CompareOptions boQua = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            ten = ten.Replace('Đ', 'D').Replace('đ', 'd');
            tuKhoa = tuKhoa.Replace('Đ', 'D').Replace('đ', 'd');
            return CultureInfo.InvariantCulture.CompareInfo.IndexOf(ten, tuKhoa, boQua) >= 0;
        }
    }
}
