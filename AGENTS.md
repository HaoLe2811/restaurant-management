# Hướng dẫn làm việc với RestaurantManagement

Đây là đồ án C# WinForms trên .NET Framework 4.8. Mở RestaurantManagement.sln bằng Visual Studio. Viết code đơn giản để thành viên mới học có thể đọc, đặt breakpoint và giải thích từng bước.

## Kiến trúc

- GUI chứa màn hình, nhận thao tác và hiển thị dữ liệu. GUI gọi BLL.
- BLL kiểm tra quy tắc nghiệp vụ và gọi DAL khi cần đọc hoặc ghi SQL Server.
- DAL quản lý kết nối và truy vấn SQL Server. Dùng tham số cho dữ liệu người dùng nhập và dùng using để giải phóng kết nối.
- DTO chỉ chứa dữ liệu truyền giữa các project. Dùng tên theo nghiệp vụ như BanAnDTO, DatBanBLL và BanAnDAL.

## WinForms

- Đặt các control và cột bảng trong Designer để thành viên có thể kéo thả và chỉnh trong Properties. File .cs chứa phần xử lý sự kiện và gán dữ liệu.
- Dùng tên theo loại control, ví dụ buttonBanAn, buttonLuu, textTieuDe, textTenKhach, panelNoiDung, gridBanAn và comboBan.
- Dùng hàm sự kiện có tên như buttonBanAn_Click(object sender, System.EventArgs e), nối sự kiện một lần trong Designer. Dùng giao diện nút WinForms mặc định.
- Mỗi trang chính có thể là một UserControl riêng, như BanAnControl và DatBanControl. MainForm đưa các trang vào panelNoiDung qua DoiTrang. Giữ constructor không tham số để mở Designer và truyền dữ liệu khi tạo trang lúc chạy.
- Khi thêm một file C# cho project .NET Framework hiện tại, kiểm tra mục Compile trong .csproj. Với file Designer, giữ DependentUpon trỏ tới file chính.

## Dữ liệu và kiểm tra

- Script database/RestaurantManagement.sql có schema chung và dữ liệu mẫu. Đặt RESTAURANT_DB nếu SQL Server trên máy bạn dùng cấu hình khác. Không commit mật khẩu hoặc dữ liệu khách thật.
- Màn hình Bàn ăn đọc SQL Server. Phiếu đặt bàn lưu trong SQL Server. Món trong lượt chưa gửi vẫn lưu trong bộ nhớ của phiên. Chỉ nối thêm chức năng khi có yêu cầu cụ thể.
- Mỗi thay đổi nên nhỏ và chạy được. Dùng Build Solution rồi kiểm tra màn hình qua nút menu tương ứng. Nếu chỉ xác minh được build, ghi rõ phần chạy thực tế chưa được kiểm tra.
- Làm việc trên nhánh riêng khi phát triển cùng nhóm. Không thêm bin, obj hoặc .vs vào commit.
