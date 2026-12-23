# RestaurantManagement

C# WinForms, .NET Framework 4.8, SQL Server. Mở `RestaurantManagement.sln` bằng Visual Studio 2022 có workload .NET desktop development.

## Chuẩn bị

1. Chạy `database/RestaurantManagement.sql`, rồi `database/002_TaiKhoan.sql` trên SQL Server bằng SSMS. Script bổ sung có thể chạy lại, không xóa dữ liệu cũ.
   Để có menu, bàn và phiếu đặt mẫu giống nhau giữa các máy, chạy tiếp theo đúng thứ tự: `ThanhToan.sql`, `008_PhieuDatBanOnline.sql`, `009_TenKhachDonGoiMon.sql`, `010_MenuVaBan.sql`, `011_DuLieuDemo.sql`, `012_GhiChuPhieuDat.sql`, `013_TrangThaiDangCheBien.sql` (đều trong `database/`). Máy đã có database từ trước chỉ cần chạy thêm `012_GhiChuPhieuDat.sql` và `013_TrangThaiDangCheBien.sql`. Tài khoản không nằm trong script: mỗi máy tự tạo Quản lý ở lần mở đầu tiên.
2. Đặt biến môi trường `RESTAURANT_DB` theo máy, ví dụ `Data Source=localhost;Initial Catalog=RestaurantManagement;Integrated Security=True;TrustServerCertificate=True`. Mở lại Visual Studio sau khi đổi biến môi trường. Không đưa mật khẩu SQL vào source.
3. Restore NuGet packages trong Visual Studio. BLL dùng BCrypt.Net-Next 4.0.3 (assembly net20, tương thích .NET Framework 4.8, không cần dependency phụ). Nếu dùng CLI: `nuget restore RestaurantManagement.sln`.
4. Build Solution, đặt GUI làm startup project, chạy ứng dụng. Khi database chưa có tài khoản, chọn **Tạo quản lý đầu tiên** để nhập thông tin trong hộp thoại, sau đó đăng nhập bằng tên đăng nhập và mật khẩu. Không có mật khẩu mặc định trong source.

## Tài khoản và quyền

Quản lý tạo tài khoản, sửa họ tên/liên hệ/vai trò, khóa/mở khóa, đặt lại mật khẩu sau khi xác minh nhân viên. Tên đăng nhập không đổi khi sửa. Mật khẩu tạm sinh ngẫu nhiên chỉ hiện sau khi tạo/đặt lại; nhân viên phải đổi khi đăng nhập. Mật khẩu từ 8 ký tự đến 72 byte UTF-8; lưu BCrypt cost 12 và salt riêng. Người dùng có thể đổi mật khẩu hiện tại và đăng xuất.

BLL đọc lại trạng thái và vai trò tài khoản mỗi lần kiểm tra quyền, nên khóa hoặc đổi vai trò áp dụng cho phiên đang mở. Không cho tự khóa hoặc tự bỏ quyền Quản lý. Bản nhập môn kiểm tra tên đăng nhập và mật khẩu trực tiếp, không thêm bộ đếm khóa thử sai theo thời gian.

Menu Phục vụ có Bàn ăn, Đặt bàn và Gọi món; Thu ngân có Bàn ăn và Thanh toán; Quản lý có Bàn ăn, Thực đơn, Tài khoản, Báo cáo. Các chức năng do thành viên khác phụ trách vẫn giữ trang chờ. Màn hình bếp dùng chung do phần việc Bếp tích hợp riêng, không cấp quyền qua phiên phục vụ.

## Kiểm tra

Trên database kiểm thử, chạy [014_DuLieuKiemThuBaoCao.sql](database/014_DuLieuKiemThuBaoCao.sql) sau khi đã khởi tạo tài khoản Quản lý. Script tạo hóa đơn trong 42 ngày, phiếu đặt ở nhiều trạng thái, món thuộc nhiều nhóm và tài khoản lịch sử ở nhiều vai trò. Tài khoản mẫu được khóa. Khoảng ngày dùng để đối chiếu báo cáo nằm ở dòng kết quả đầu tiên của script.

`powershell -ExecutionPolicy Bypass -File tests/Run-IntegrationTests.ps1 -Server localhost`

Script tạo database **thử riêng có hậu tố thời gian**, build solution, chạy kiểm tra BLL với SQL Server và khởi tạo các màn hình. Database thử được giữ để kiểm tra, không thay đổi database nhà hàng đang dùng. Cần quyền tạo database. Ảnh kiểm tra giao diện và bin/obj không đưa vào Git.

Phiếu đặt bàn được lưu vào SQL Server. Trong Đặt bàn, Lưu đặt bàn tạo phiếu và Nhận bàn chuyển bàn sang Đang phục vụ rồi mở Gọi món. Đăng nhập/phân quyền kiểm soát thao tác qua BLL; đây là ứng dụng kết nối SQL trực tiếp, tài khoản SQL cần được giới hạn phù hợp khi triển khai thực tế.

## Gọi món

Đăng nhập vai trò Phục vụ hoặc Quản lý, chọn **Gọi món**. Danh sách chỉ hiện các bàn **Đang phục vụ**. Khi chuyển từ **Nhận bàn**, bàn tương ứng được chọn sẵn. Bấm **Mở / Tiếp tục đơn**, tìm món theo tên hoặc nhóm, nhập số lượng/ghi chú và thêm vào lượt. Kiểm tra các dòng rồi **Gửi bếp**. Lượt đang chọn được giữ khi chuyển menu trong cùng phiên, mất khi đăng xuất/đóng ứng dụng; món đã gửi lưu SQL Server.

Mỗi bàn có tối đa một đơn mở. Gọi thêm lưu dòng mới trong cùng đơn và lấy giá hiện hành từ database; các dòng cũ giữ giá lúc gọi. Nếu bất kỳ món nào tạm hết/ngừng bán, cả lượt không được lưu, nhân viên bỏ/đổi món rồi gửi lại. Sửa số lượng/hủy chỉ áp dụng khi dòng còn **Đang chế biến** (món vừa gửi bếp). Hủy giữ lịch sử và thời điểm hủy. Chỉ xác nhận đã phục vụ khi bếp đã chuyển sang **Sẵn sàng phục vụ**. Màn hình tự cập nhật trạng thái món sau mỗi 5 giây, không cần bấm tải lại. Màn hình Gọi món hiện bàn theo khu vực; bấm bàn để mở menu thức ăn và nước uống. Màu bàn: xanh là trống, vàng là đã đặt, đỏ là đang phục vụ, xám là chờ dọn (bấm vào để xác nhận đã dọn). Màn hình Thanh toán chọn bàn bằng nút. Màn hình Đặt bàn tra cứu phiếu theo tên khách hoặc số điện thoại, lọc theo trạng thái; Thu ngân chỉ được xem và tra cứu. Bàn trống chuyển sang đang phục vụ khi gửi món đầu tiên. Chạy `database/010_MenuVaBan.sql` để sắp bàn và nạp thực đơn mẫu.

Tạm tính không gồm món hủy/từ chối; màn hình thanh toán chỉ thu tiền khi bếp đã làm xong tất cả món (Sẵn sàng phục vụ hoặc Đã phục vụ). Các câu lệnh cập nhật kiểm tra lại trạng thái ngay tại SQL để tránh ghi đè thay đổi từ bếp. Không sửa/gửi thêm vào đơn đã đóng.

Nhánh `tinhnanggoimon` dựa trên `tinhnangtaikhoan` để dùng phiên đăng nhập. Khi review, xem commit gọi món riêng; tích hợp PR tài khoản trước rồi PR gọi món. Không cần thay đổi schema gọi món so với script gốc.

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

## Đọc code phần gọi món để giải thích trên lớp

Đọc `GoiMonControl.cs` trước, sau đó lần theo hàm cùng tên ở `GoiMonBLL.cs` và `GoiMonDAL.cs`.

| Thao tác trên màn hình | GUI | BLL và DAL |
|---|---|---|
| Mở hoặc tiếp tục đơn | `buttonMoDon_Click` | `MoDon` |
| Thêm vào danh sách tạm | `buttonThem_Click` | Chưa gọi DAL, chưa lưu SQL |
| Gửi bếp | `buttonGui_Click` | `GuiBep` |
| Sửa số lượng đã gửi | `buttonSua_Click` | `SuaSoLuong` |
| Hủy món | `buttonHuy_Click` | `HuyMon` |
| Xác nhận đã mang ra bàn | `buttonPhucVu_Click` | `XacNhanPhucVu` |

Ví dụ giải thích nút **Gửi bếp**: GUI lấy danh sách món đang chọn → BLL kiểm tra quyền, số lượng và ghi chú → DAL đọc lại giá/tình trạng bán, thêm từng dòng vào `ChiTietDon` → GUI xóa danh sách tạm và tải chi tiết đã lưu. Đặt breakpoint ở ba hàm `buttonGui_Click`, `GoiMonBLL.GuiBep`, `GoiMonDAL.GuiBep` để xem lần lượt.

`TongTamTinh` dùng `foreach`: đi qua từng dòng, nếu không bị hủy hoặc từ chối thì cộng số lượng nhân đơn giá. `LocMon` cũng dùng `foreach` để chọn các món đúng nhóm và tên. Không dùng chuỗi LINQ hoặc lambda trong hai luồng này.

`BindingList` là danh sách thông báo cho bảng khi thêm/bỏ món. `Dictionary` ở `MainForm` giữ danh sách món chưa gửi theo mã đơn; khi quay lại trang thì lấy đúng danh sách đó. `as` chuyển đối tượng được chọn trên bảng về kiểu DTO; nếu chưa chọn thì kiểm tra `null` trước khi đọc dữ liệu.

Transaction trong `GuiBep` nghĩa là lưu cả lượt cùng thành công. `Commit` xác nhận lưu; nếu một món lỗi thì thoát khỏi transaction mà chưa Commit, SQL hoàn tác cả lượt. Phần sửa/hủy/phục vụ viết thành ba câu UPDATE riêng, mỗi câu kiểm tra trạng thái bằng WHERE để dễ đọc.
