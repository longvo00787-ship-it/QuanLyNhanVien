# Thiết kế chuyển đổi bài Quản lý Nhân viên sang Kiến trúc 3 tầng (.NET 10)

## 1. Mục đích (Intent & Why)
Chuyển bài tập WinForms Quản lý Nhân viên hiện tại (`.NET Framework 4.7.2`, lưu tạm trên `ListView`) sang Solution 3 tầng trên `.NET 10` dùng `Entity Framework Core 10.0.9` theo đúng mẫu bài giảng trên Visual Studio, giúp tách bạch giao diện (`UI`), nghiệp vụ (`BLL`) và truy xuất CSDL (`DAL`), đồng thời lưu dữ liệu thật xuống SQL Server.

## 2. Mục tiêu & Giới hạn (Goals, Non-goals, Anti-goals)
- **Mục tiêu:** Dựng Solution `QuanLyNhanVien.sln` gồm đúng 3 project (`QuanLyNhanVien.DAL`, `QuanLyNhanVien.BLL`, `QuanLyNhanVien.UI`), đúng cây phụ thuộc `UI -> BLL -> DAL`, giữ nguyên giao diện và luồng `Form1` + `Form2` (Thêm, Sửa, Xóa, Thoát).
- **Không nằm trong phạm vi:** Không đổi nghiệp vụ sang Quản lý Sinh viên; không thêm chức năng ngoài bài gốc.
- **Tránh tuyệt đối:** Không để `UI` gọi trực tiếp `AppDbContext`/`EmployeeRepository`; không sinh thêm thư mục `Migrations` hay file cấu hình thừa làm lệch cấu trúc ảnh mẫu.

## 3. Ràng buộc kỹ thuật (Constraints)
- **Framework:** `net10.0` cho `.DAL` và `.BLL`; `net10.0-windows` (`UseWindowsForms=true`) cho `.UI`.
- **NuGet Packages (chỉ cài tại `.DAL`):**
  - `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.9`)
  - `Microsoft.EntityFrameworkCore.Tools` (`10.0.9`)
- **Vị trí:** Đặt `QuanLyNhanVien.sln` và 3 thư mục project trong thư mục workspace `WindowsFormsApp3` (xóa thư mục rỗng `WindowsFormsApp3.UI` cũ đang dở dang).

## 4. Các phương án đã cân nhắc (Approaches)
- **Hướng 1 (Đã chọn):** Tổ chức file gọn y hệt ảnh mẫu + dùng `Database.EnsureCreated()` tự tạo bảng SQL Server ngay lần chạy đầu tiên. Cây Solution khớp 100% ảnh bài giảng, chạy ngay không cần lệnh migration thủ công.
- **Hướng 2 (Loại):** Dùng EF Core Migrations + file cấu hình riêng — làm phát sinh thư mục `Migrations/` và các file ngoài mẫu trên lớp.

## 5. Thiết kế chi tiết từng tầng
- **`QuanLyNhanVien.DAL`**
  - `Entities/Employee.cs`: Thực thể nhân viên gồm `MSNV` (`string`, khóa chính `[Key]`), `TenNV` (`string`, bắt buộc), `LuongCB` (`decimal(18,2)`).
  - `AppDbContext.cs`: Kế thừa `DbContext`, khai báo `DbSet<Employee> Employees`. Cấu hình mặc định *(đề xuất mặc định)*: `Server=localhost;Database=QuanLyNhanVienDb;Trusted_Connection=True;TrustServerCertificate=True;` (kèm ghi chú đổi nhanh sang `.\SQLEXPRESS` hoặc `.\SQLEXPRESS01` nếu cần).
  - `EmployeeRepository.cs`: Các hàm `EnsureCreated()`, `GetAll()`, `GetById(string msnv)`, `Add(Employee)`, `Update(Employee)`, `Delete(string msnv)`.
- **`QuanLyNhanVien.BLL`** *(Projects -> `QuanLyNhanVien.DAL`)*
  - `EmployeeService.cs`: Kiểm tra dữ liệu hợp lệ (`MSNV` và `TenNV` không rỗng, `LuongCB >= 0`, không trùng `MSNV` khi thêm, kiểm tra tồn tại khi sửa/xóa) và ủy quyền xuống `EmployeeRepository`.
- **`QuanLyNhanVien.UI`** *(Projects -> `QuanLyNhanVien.BLL`)*
  - `Form1.cs` / `Form1.Designer.cs`: Hiển thị `ListView` (`MSNV`, `Tên NV`, `Lương CB`), nạp danh sách từ `EmployeeService`, xử lý `Thêm`, `Sửa`, `Xóa`, `Thoát`.
  - `Form2.cs` / `Form2.Designer.cs`: Hộp thoại nhập/sửa nhân viên (`Đồng ý`, `Bỏ qua`); khi Sửa sẽ khóa ô `MSNV` (`ReadOnly = true`) để bảo toàn khóa chính.
  - `Program.cs`: Khởi chạy `Form1`.

## 6. Phần giao cho lúc cài đặt (Builder Calls)
- Bọc `try/catch` hiển thị `MessageBox` rõ ràng nếu dịch vụ SQL Server đang tắt hoặc sai tên instance.
- Định dạng hiển thị cột lương gọn đẹp trên `ListView` và parse lại chính xác khi mở `Form2` để sửa.
