# RestaurantManagement

C# WinForms, .NET Framework 4.8, SQL Server. Mở `RestaurantManagement.sln` bằng Visual Studio 2022 có workload .NET desktop development.

## Chuẩn bị

1. Chạy `database/RestaurantManagement.sql`, rồi `database/002_TaiKhoan.sql` trên SQL Server bằng SSMS. Script bổ sung có thể chạy lại, không xóa dữ liệu cũ.
2. Đặt biến môi trường `RESTAURANT_DB` theo máy, ví dụ `Data Source=localhost;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True`. Mở lại Visual Studio sau khi đổi biến môi trường. Không đưa mật khẩu SQL vào source.
3. Restore NuGet packages trong Visual Studio. BLL dùng BCrypt.Net-Next 4.0.3 (assembly net20, tương thích .NET Framework 4.8, không cần dependency phụ). Nếu dùng CLI: `nuget restore RestaurantManagement.sln`.
4. Build Solution, đặt GUI làm startup project, chạy ứng dụng. Khi database chưa có tài khoản, nhập tên đăng nhập, họ tên, mật khẩu và bấm **Tạo quản lý đầu tiên**, sau đó đăng nhập. Không có mật khẩu mặc định trong source.

## Tài khoản và quyền

Quản lý tạo tài khoản, sửa họ tên/liên hệ/vai trò, khóa/mở khóa, đặt lại mật khẩu sau khi xác minh nhân viên. Tên đăng nhập không đổi khi sửa. Mật khẩu tạm sinh ngẫu nhiên chỉ hiện sau khi tạo/đặt lại; nhân viên phải đổi khi đăng nhập. Mật khẩu từ 8 ký tự đến 72 byte UTF-8; lưu BCrypt cost 12 và salt riêng. Người dùng có thể đổi mật khẩu hiện tại và đăng xuất.

BLL đọc lại trạng thái và vai trò tài khoản mỗi lần kiểm tra quyền, nên khóa hoặc đổi vai trò áp dụng cho phiên đang mở. Không cho tự khóa hoặc tự bỏ quyền Quản lý. Sau 5 lần đăng nhập sai, tiến trình tạm chặn thử lại trong 1 phút. Đây là giới hạn trong ứng dụng desktop, không phải cơ chế chống tấn công qua truy cập SQL trực tiếp.

Menu Phục vụ có Bàn ăn, Đặt bàn và Gọi món; Thu ngân có Bàn ăn và Thanh toán; Quản lý có Bàn ăn, Thực đơn, Tài khoản, Báo cáo. Các chức năng do thành viên khác phụ trách vẫn giữ trang chờ. Màn hình bếp dùng chung do phần việc Bếp tích hợp riêng, không cấp quyền qua phiên phục vụ.

## Kiểm tra

`powershell -ExecutionPolicy Bypass -File tests/Run-IntegrationTests.ps1 -Server localhost`

Script tạo database **thử riêng có hậu tố thời gian**, build solution, chạy kiểm tra BLL với SQL Server và khởi tạo các màn hình. Database thử được giữ để kiểm tra, không thay đổi database nhà hàng đang dùng. Cần quyền tạo database. Ảnh kiểm tra giao diện và bin/obj không đưa vào Git.

Phiếu đặt bàn hiện vẫn lưu trong bộ nhớ theo bản khung của nhóm. Đăng nhập/phân quyền kiểm soát thao tác qua BLL; đây là ứng dụng kết nối SQL trực tiếp, tài khoản SQL cần được giới hạn phù hợp khi triển khai thực tế.

## Gọi món

Đăng nhập vai trò Phục vụ, chọn **Gọi món**. Chỉ chọn được bàn **Đang phục vụ**; bước bố trí bàn thuộc màn hình Bàn ăn của thành viên phụ trách. Bấm **Mở / Tiếp tục đơn**, tìm món theo tên hoặc nhóm, nhập số lượng/ghi chú và thêm vào lượt. Kiểm tra các dòng rồi **Gửi bếp**. Lượt đang chọn được giữ khi chuyển menu trong cùng phiên, mất khi đăng xuất/đóng ứng dụng; món đã gửi lưu SQL Server.

Mỗi bàn có tối đa một đơn mở. Gọi thêm lưu dòng mới trong cùng đơn và lấy giá hiện hành từ database; các dòng cũ giữ giá lúc gọi. Nếu bất kỳ món nào tạm hết/ngừng bán, cả lượt không được lưu, nhân viên bỏ/đổi món rồi gửi lại. Sửa số lượng/hủy chỉ áp dụng khi dòng còn **Đã gửi bếp**. Hủy giữ lịch sử và thời điểm hủy. Chỉ xác nhận đã phục vụ khi bếp đã chuyển sang **Sẵn sàng phục vụ**. Bấm **Tải lại trạng thái** để nhận cập nhật từ bếp và đơn đã đóng; đây chưa phải thông báo tự động.

Tạm tính không gồm món hủy/từ chối; màn hình thanh toán cần tính các món Đã phục vụ và xử lý hết món đang chờ trước khi đóng đơn. Các câu lệnh cập nhật kiểm tra lại trạng thái ngay tại SQL để tránh ghi đè thay đổi từ bếp. Không sửa/gửi thêm vào đơn đã đóng.

Nhánh `tinhnanggoimon` dựa trên `tinhnangtaikhoan` để dùng phiên đăng nhập. Khi review, xem commit gọi món riêng; tích hợp PR tài khoản trước rồi PR gọi món. Không cần thay đổi schema gọi món so với script gốc.
