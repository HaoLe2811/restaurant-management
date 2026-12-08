# RestaurantManagement

C# WinForms, .NET Framework 4.8, SQL Server. Mở `RestaurantManagement.sln` bằng Visual Studio 2022 có workload .NET desktop development.

## Chuẩn bị

1. Chạy `database/RestaurantManagement.sql`, rồi `database/002_TaiKhoan.sql` trên SQL Server bằng SSMS. Script bổ sung có thể chạy lại, không xóa dữ liệu cũ.
2. Đặt biến môi trường `RESTAURANT_DB` theo máy, ví dụ `Data Source=localhost;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True`. Mở lại Visual Studio sau khi đổi biến môi trường. Không đưa mật khẩu SQL vào source.
3. Restore NuGet packages trong Visual Studio. BLL dùng BCrypt.Net-Next 4.0.3 (assembly net20, tương thích .NET Framework 4.8, không cần dependency phụ). Nếu dùng CLI: `nuget restore RestaurantManagement.sln`.
4. Build Solution, đặt GUI làm startup project, chạy ứng dụng. Khi database chưa có tài khoản, nhập tên đăng nhập, họ tên, mật khẩu và bấm **Tạo quản lý đầu tiên**, sau đó đăng nhập. Không có mật khẩu mặc định trong source.

## Tài khoản và quyền

Quản lý tạo tài khoản, sửa họ tên/liên hệ/vai trò, khóa/mở khóa, đặt lại mật khẩu sau khi xác minh nhân viên. Tên đăng nhập không đổi khi sửa. Mật khẩu tạm sinh ngẫu nhiên chỉ hiện sau khi tạo/đặt lại; nhân viên phải đổi khi đăng nhập. Mật khẩu từ 8 ký tự đến 72 byte UTF-8; lưu BCrypt cost 12 và salt riêng. Người dùng có thể đổi mật khẩu hiện tại và đăng xuất.

BLL đọc lại trạng thái và vai trò tài khoản mỗi lần kiểm tra quyền, nên khóa hoặc đổi vai trò áp dụng cho phiên đang mở. Không cho tự khóa hoặc tự bỏ quyền Quản lý. Bản nhập môn kiểm tra tên đăng nhập và mật khẩu trực tiếp, không thêm bộ đếm khóa thử sai theo thời gian.

Menu Phục vụ có Bàn ăn, Đặt bàn và Gọi món; Thu ngân có Bàn ăn và Thanh toán; Quản lý có Bàn ăn, Thực đơn, Tài khoản, Báo cáo. Các chức năng do thành viên khác phụ trách vẫn giữ trang chờ. Màn hình bếp dùng chung do phần việc Bếp tích hợp riêng, không cấp quyền qua phiên phục vụ.

## Kiểm tra

`powershell -ExecutionPolicy Bypass -File tests/Run-IntegrationTests.ps1 -Server localhost`

Script tạo database **thử riêng có hậu tố thời gian**, build solution, chạy kiểm tra BLL với SQL Server và khởi tạo các màn hình. Database thử được giữ để kiểm tra, không thay đổi database nhà hàng đang dùng. Cần quyền tạo database. Ảnh kiểm tra giao diện và bin/obj không đưa vào Git.

Phiếu đặt bàn hiện vẫn lưu trong bộ nhớ theo bản khung của nhóm. Đăng nhập/phân quyền kiểm soát thao tác qua BLL; đây là ứng dụng kết nối SQL trực tiếp, tài khoản SQL cần được giới hạn phù hợp khi triển khai thực tế.

## Đọc code phần tài khoản để giải thích trên lớp

Đọc theo thứ tự: `DangNhapForm.buttonDangNhap_Click` → `TaiKhoanBLL.DangNhap` → `TaiKhoanDAL.Tim` → SQL Server. DAL trả tài khoản và mật khẩu đã băm; BLL kiểm tra tài khoản, trạng thái khóa và mật khẩu; GUI nhận kết quả để mở màn hình chính.

Các luồng nên đặt breakpoint:

- **Đăng nhập:** `DangNhapForm.buttonDangNhap_Click` và `TaiKhoanBLL.DangNhap`. Theo dõi biến `taiKhoan`, `matKhauBam`, `dungMatKhau` và `phienMoi`.
- **Tạo/sửa tài khoản:** `TaiKhoanControl.buttonLuu_Click` → `TaiKhoanBLL.Luu` → `TaiKhoanDAL.Luu`. Mã tài khoản bằng 0 thì thêm mới, khác 0 thì cập nhật.
- **Phân quyền:** `PhienDangNhap.KiemTra`. So sánh vai trò tài khoản với các vai trò được phép bằng vòng lặp `foreach`. Không có vai trò phù hợp thì báo lỗi.
- **Đổi mật khẩu:** `DoiMatKhauForm.buttonLuu_Click` → `TaiKhoanBLL.DoiMatKhau` → `TaiKhoanDAL.DatMatKhau`.

Những ý cần hiểu khi thầy hỏi:

- GUI nhận dữ liệu từ control; BLL kiểm tra nghiệp vụ; DAL chạy SQL; DTO mang dữ liệu giữa các lớp.
- `if` kiểm tra điều kiện, `foreach` duyệt danh sách, `return` kết thúc hàm hoặc trả kết quả.
- `try/catch` giúp báo lỗi cho người dùng; `throw` ở BLL báo một thao tác không hợp lệ.
- `using` đóng kết nối và giải phóng tài nguyên sau khi dùng xong, kể cả khi có lỗi.
- `@ten`, `@ma` là tham số SQL. Giá trị nhập được gán qua `Parameters`, không ghép trực tiếp vào câu SQL.
- `out matKhauBam` giúp hàm tìm tài khoản trả thêm chuỗi băm bên cạnh DTO trả về.
- BCrypt là thư viện băm/kiểm tra mật khẩu. Chỉ cần hiểu hai lời gọi `HashPassword` và `Verify`, không cần tự viết thuật toán.
- Phiên đăng nhập giữ thông tin người đang dùng ứng dụng. Kiểm tra quyền ở BLL giúp không chỉ phụ thuộc vào việc ẩn nút trên GUI.
