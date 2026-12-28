# QuanLyNhanVien 3-Tier (.NET 10) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Chuyển bài tập WinForms Quản lý Nhân viên sang Solution 3 tầng `QuanLyNhanVien.sln` (`.DAL`, `.BLL`, `.UI`) trên `.NET 10` và `EF Core 10.0.9` khớp cấu trúc ảnh bài giảng.

**Architecture:** Solution gồm đúng 3 project theo chiều phụ thuộc một chiều `QuanLyNhanVien.UI` -> `QuanLyNhanVien.BLL` -> `QuanLyNhanVien.DAL`. Tầng `DAL` quản lý `AppDbContext` (EF Core SQL Server + `EnsureCreated()`) và `EmployeeRepository`; tầng `BLL` kiểm tra toàn bộ ràng buộc dữ liệu trong `EmployeeService`; tầng `UI` giữ nguyên giao diện `Form1` (`ListView`) và `Form2` (nhập/sửa) nhưng thao tác dữ liệu hoàn toàn qua `EmployeeService`.

**Tech Stack:** C#, .NET 10 (`net10.0` / `net10.0-windows`), Windows Forms, `Microsoft.EntityFrameworkCore.SqlServer` `10.0.9`, `Microsoft.EntityFrameworkCore.Tools` `10.0.9`.

**Spec:** `c:\Users\ADMIN\Downloads\Buoi4-master\Buoi4-master\WindowsFormsApp3\docs\superpowers\specs\2026-12-22-quan-ly-nhan-vien-3-tier-design.md`

## Global Constraints

- Solution `QuanLyNhanVien.sln` đặt tại thư mục gốc workspace `c:\Users\ADMIN\Downloads\Buoi4-master\Buoi4-master\WindowsFormsApp3`, chứa **đúng 3 project** (`3 of 3 projects`): `QuanLyNhanVien.DAL`, `QuanLyNhanVien.BLL`, `QuanLyNhanVien.UI` (mọi project kiểm thử tự động đặt tại thư mục tạm `C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner`, không đưa vào `.sln`).
- Target Framework: `net10.0` cho `.DAL` và `.BLL`; `net10.0-windows` (`<UseWindowsForms>true</UseWindowsForms>`) cho `.UI`.
- Gói NuGet chỉ cài ở `QuanLyNhanVien.DAL`: `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.9`) và `Microsoft.EntityFrameworkCore.Tools` (`10.0.9`).
- Không tạo thư mục `Migrations/`; dùng `Database.EnsureCreated()`.
- Dọn thư mục trống `WindowsFormsApp3.UI` cũ và cất các file `.NET 4.7.2` gốc ở ngoài vào `_backup_net472/` để không lẫn với 3 project mới.
- Thư mục hiện không phải kho Git (`.git` không tồn tại), nên bỏ qua bước `git commit`.

## Review Focus

1. **Nhập `MSNV` có khoảng trắng thừa hoặc khác chữ hoa/thường (`" nv01 "` khi đã có `"NV01"`):** `BLL` phải `Trim()` và kiểm tra trùng không phân biệt hoa/thường để không lỗi khóa chính dưới SQL Server.
2. **Nhập `LuongCB` không phải số, rỗng, hoặc số âm (`"abc"`, `""`, `"-1000"`):** `BLL` phải từ chối và trả thông báo tiếng Việt rõ ràng thay vì văng `FormatException`.
3. **Sửa nhân viên từ `ListView` khi cột lương đã format phân cách hàng nghìn (`"15,000,000"`):** `Form2` / `EmployeeService` phải đọc và cập nhật lại đúng giá trị số mà không báo lỗi định dạng.
4. **Sửa hoặc Xóa nhân viên không còn tồn tại trong CSDL:** `EmployeeRepository` / `EmployeeService` không được văng `NullReferenceException`, phải báo `"Không tìm thấy nhân viên!"`.
5. **Dịch vụ SQL Server trên máy đang tắt hoặc sai tên instance khi mở app:** `Form1` bắt ngoại lệ kết nối và hiện `MessageBox` hướng dẫn kiểm tra SQL Server / chuỗi kết nối trong `AppDbContext.cs` thay vì crash ứng dụng.

---

### Task 1: Khởi tạo Solution 3 tầng & Cài đặt `QuanLyNhanVien.DAL`

**Files:**
- Create: `QuanLyNhanVien.sln`
- Create: `QuanLyNhanVien.DAL/QuanLyNhanVien.DAL.csproj`
- Create: `QuanLyNhanVien.DAL/Entities/Employee.cs`
- Create: `QuanLyNhanVien.DAL/AppDbContext.cs`
- Create: `QuanLyNhanVien.DAL/EmployeeRepository.cs`
- Create: `QuanLyNhanVien.BLL/QuanLyNhanVien.BLL.csproj`
- Create: `QuanLyNhanVien.UI/QuanLyNhanVien.UI.csproj`
- Test (scratch, ngoài `.sln`): `C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner\Program.cs`

**Interfaces:**
- Produces:
  - `QuanLyNhanVien.DAL.Entities.Employee` (`string MSNV` `[Key, MaxLength(20)]`, `string TenNV` `[Required, MaxLength(100)]`, `decimal LuongCB` `[Column(TypeName = "decimal(18,2)")]`)
  - `QuanLyNhanVien.DAL.AppDbContext : DbContext` (`AppDbContext()`, `AppDbContext(DbContextOptions<AppDbContext> options)`, `DbSet<Employee> Employees`)
  - `QuanLyNhanVien.DAL.EmployeeRepository` (`EmployeeRepository()`, `EmployeeRepository(Func<AppDbContext> contextFactory)`, `void EnsureCreated()`, `List<Employee> GetAll()`, `Employee? GetById(string msnv)`, `void Add(Employee employee)`, `void Update(Employee employee)`, `bool Delete(string msnv)`)

- [x] **Step 1: Dọn workspace và tạo khung Solution 3 project**

Xóa thư mục trống `WindowsFormsApp3.UI`; chuyển các file `.NET 4.7.2` cũ ở gốc (`WindowsFormsApp3.csproj`, `Form1.*`, `Form2.*`, `Program.cs`, `App.config`, `Properties/`, `bin/`, `obj/`) vào `_backup_net472/`. Dùng `dotnet new` tạo `QuanLyNhanVien.sln`, `QuanLyNhanVien.DAL` (`classlib -f net10.0`), `QuanLyNhanVien.BLL` (`classlib -f net10.0`), `QuanLyNhanVien.UI` (`winforms -f net10.0`), xóa `Class1.cs` mặc định, gắn `ProjectReference` (`BLL -> DAL`, `UI -> BLL`), và thêm `PackageReference` `Microsoft.EntityFrameworkCore.SqlServer` `10.0.9` + `Microsoft.EntityFrameworkCore.Tools` `10.0.9` vào `QuanLyNhanVien.DAL.csproj`.

- [x] **Step 2: Viết script kiểm thử đỏ cho `DAL` tại `scratch/VerifyRunner`**

Tạo console project `net10.0` tại `scratch/VerifyRunner` tham chiếu `QuanLyNhanVien.DAL` và `Microsoft.EntityFrameworkCore.Sqlite` (`10.0.9`, sẵn trong local NuGet cache) kiểm tra:
```csharp
repo.EnsureCreated();
repo.Add(new Employee { MSNV = "NV01", TenNV = "Nguyen Van A", LuongCB = 12000000m });
Debug.Assert(repo.GetAll().Count == 1);
Debug.Assert(repo.GetById("nv01")?.TenNV == "Nguyen Van A");
repo.Update(new Employee { MSNV = "NV01", TenNV = "Nguyen Van B", LuongCB = 15000000m });
Debug.Assert(repo.GetById("NV01")?.LuongCB == 15000000m);
Debug.Assert(repo.Delete("NV01") == true);
Debug.Assert(repo.Delete("NV99") == false);
```

- [x] **Step 3: Chạy `VerifyRunner` để xác nhận fail (chưa có class `Employee`, `AppDbContext`, `EmployeeRepository`)**

Run: `dotnet run --project "C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner\VerifyRunner.csproj"`
Expected: FAIL biên dịch vì chưa định nghĩa các lớp `QuanLyNhanVien.DAL`.

- [x] **Step 4: Cài đặt `Entities/Employee.cs`, `AppDbContext.cs`, `EmployeeRepository.cs`**

- `AppDbContext.OnConfiguring`: chỉ gọi `optionsBuilder.UseSqlServer("Server=localhost;Database=QuanLyNhanVienDb;Trusted_Connection=True;TrustServerCertificate=True;")` khi `!optionsBuilder.IsConfigured`, kèm comment hướng dẫn đổi `localhost` sang `.\SQLEXPRESS` hoặc `.\SQLEXPRESS01`.
- `EmployeeRepository`: mỗi thao tác mở `using var db = _contextFactory();` để không bị lỗi tracking entity cũ giữa các lần bấm nút trên WinForms; `GetById` so khớp mã đã `Trim()` không phân biệt hoa/thường; `Update` tìm bản ghi hiện có rồi gán `TenNV` và `LuongCB`; `Delete` trả `false` nếu không tìm thấy.

- [x] **Step 5: Chạy lại `VerifyRunner` xác nhận PASS**

Run: `dotnet run --project "C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner\VerifyRunner.csproj"`
Expected: PASS (`DAL_TESTS_PASSED`).

---

### Task 2: Cài đặt tầng Nghiệp vụ `QuanLyNhanVien.BLL` (`EmployeeService.cs`)

**Files:**
- Create: `QuanLyNhanVien.BLL/EmployeeService.cs`
- Modify (test): `C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner\Program.cs`

**Interfaces:**
- Consumes: `QuanLyNhanVien.DAL.EmployeeRepository`, `QuanLyNhanVien.DAL.Entities.Employee`
- Produces:
  - `QuanLyNhanVien.BLL.EmployeeService`:
    - `EmployeeService()` và `EmployeeService(EmployeeRepository repository)`
    - `void InitializeDatabase()`
    - `List<Employee> GetAll()`
    - `(bool Success, string Message) Add(string msnv, string tenNv, string luongText)`
    - `(bool Success, string Message) Update(string msnv, string tenNv, string luongText)`
    - `(bool Success, string Message) Delete(string msnv)`

- [x] **Step 1: Bổ sung các ca kiểm thử nghiệp vụ đỏ vào `scratch/VerifyRunner`**

Thêm tham chiếu `QuanLyNhanVien.BLL` vào `VerifyRunner` và kiểm tra đủ các ca từ `Review Focus`:
```csharp
Debug.Assert(!svc.Add(" ", "Ten", "1000").Success);
Debug.Assert(!svc.Add("NV01", "", "1000").Success);
Debug.Assert(!svc.Add("NV01", "Ten", "abc").Success);
Debug.Assert(!svc.Add("NV01", "Ten", "-1").Success);
Debug.Assert(svc.Add(" NV01 ", " Nguyen Van A ", "15,000,000").Success);
Debug.Assert(!svc.Add("nv01", "Trung Ma", "5000").Success); // trùng mã khác hoa/thường
Debug.Assert(svc.Update("NV01", "Nguyen Van B", "18,500,000").Success);
Debug.Assert(svc.GetAll().Single().LuongCB == 18500000m);
Debug.Assert(!svc.Update("NV99", "Khong Co", "1000").Success);
Debug.Assert(!svc.Delete("NV99").Success);
Debug.Assert(svc.Delete("NV01").Success);
```

- [x] **Step 2: Chạy `VerifyRunner` để xác nhận fail**

Run: `dotnet run --project "C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner\VerifyRunner.csproj"`
Expected: FAIL biên dịch vì chưa có `EmployeeService`.

- [x] **Step 3: Cài đặt `QuanLyNhanVien.BLL/EmployeeService.cs`**

- `Trim()` cả `msnv` và `tenNv`; kiểm tra rỗng -> `"Vui lòng nhập đầy đủ Mã số và Tên nhân viên!"`.
- Parse `luongText` (cho phép dấu phẩy/chấm phân tách hàng nghìn bằng `NumberStyles.Number` với `CultureInfo.InvariantCulture` sau khi chuẩn hóa, và đảm bảo `luong >= 0`) -> nếu sai trả `"Lương cơ bản phải là số hợp lệ lớn hơn hoặc bằng 0!"`.
- `Add`: kiểm tra `_repository.GetById(msnv) != null` -> trả `"Mã số nhân viên đã tồn tại!"`.
- `Update` / `Delete`: kiểm tra tồn tại trước -> nếu không có trả `"Không tìm thấy nhân viên cần thao tác!"`.

- [x] **Step 4: Chạy `VerifyRunner` xác nhận toàn bộ test `DAL` + `BLL` PASS**

Run: `dotnet run --project "C:\Users\ADMIN\.gemini\antigravity\brain\4aa14ce8-2025-4dfe-917f-afd5317a1ba0\scratch\VerifyRunner\VerifyRunner.csproj"`
Expected: PASS (`DAL_TESTS_PASSED` và `BLL_TESTS_PASSED`).

---

### Task 3: Cài đặt tầng Giao diện `QuanLyNhanVien.UI` (`Form1`, `Form2`, `Program`)

**Files:**
- Modify: `QuanLyNhanVien.UI/Program.cs`
- Modify: `QuanLyNhanVien.UI/Form1.cs`
- Modify: `QuanLyNhanVien.UI/Form1.Designer.cs`
- Create: `QuanLyNhanVien.UI/Form2.cs`
- Create: `QuanLyNhanVien.UI/Form2.Designer.cs`

**Interfaces:**
- Consumes: `QuanLyNhanVien.BLL.EmployeeService`, `QuanLyNhanVien.DAL.Entities.Employee`
- Produces: Ứng dụng WinForms `QuanLyNhanVien.UI.exe` giữ nguyên bố cục gốc của bài tập nhưng hoạt động 100% qua `EmployeeService`.

- [x] **Step 1: Cài đặt `Form2.Designer.cs` và `Form2.cs`**

Giữ đúng giao diện gốc (3 ô `MSNV`, `TenNV`, `LuongCB` và 2 nút `Đồng ý`, `Bỏ qua`). Hỗ trợ 2 constructor:
- `Form2(EmployeeService service)` cho chế độ Thêm.
- `Form2(EmployeeService service, string msnv, string tenNv, string luongCb)` cho chế độ Sửa (`MSNV.ReadOnly = true`).
Khi bấm `Đồng ý`, gọi `_service.Add(...)` hoặc `_service.Update(...)` trong khối `try/catch`; nếu `!result.Success` thì hiện `MessageBox.Show(result.Message)` và giữ form mở để người dùng sửa lại; nếu `result.Success` thì gán `DialogResult = DialogResult.OK` và đóng form.

- [x] **Step 2: Cài đặt `Form1.Designer.cs`, `Form1.cs`, và `Program.cs`**

- Giữ đúng bố cục `ListView` 3 cột (`MSNV`, `Tên NV`, `Lương CB`, `FullRowSelect = true`, `View = View.Details`) và 4 nút (`Thêm`, `Sửa`, `Xóa`, `Thoát`).
- Trong sự kiện `Form1_Load`: gọi `_service.InitializeDatabase()` và `LoadEmployees()` trong `try/catch`; nếu SQL Server chưa bật thì hiện `MessageBox` hướng dẫn kiểm tra SQL Server / chuỗi kết nối trong `AppDbContext.cs`.
- `LoadEmployees()`: xóa `listView1.Items`, nạp danh sách từ `_service.GetAll()`, format cột lương `emp.LuongCB.ToString("N0", CultureInfo.InvariantCulture)` và lưu `Tag = emp` trên mỗi `ListViewItem`.
- Các nút `Thêm`, `Sửa`, `Xóa`: mở `Form2` hoặc xác nhận `YesNo` rồi gọi `_service.Delete(msnv)`, sau đó gọi lại `LoadEmployees()`.

- [x] **Step 3: Build toàn bộ Solution `QuanLyNhanVien.sln` và kiểm tra cấu trúc file**

Run: `dotnet build "c:\Users\ADMIN\Downloads\Buoi4-master\Buoi4-master\WindowsFormsApp3\QuanLyNhanVien.sln" --no-incremental`
Expected: `Build succeeded. 0 Warning(s), 0 Error(s)` và `dotnet sln QuanLyNhanVien.sln list` hiển thị đúng 3 project (`QuanLyNhanVien.BLL`, `QuanLyNhanVien.DAL`, `QuanLyNhanVien.UI`).

### Kết quả kiểm tra

- `dotnet build QuanLyNhanVien.sln --no-incremental` thành công với 0 cảnh báo và 0 lỗi. Solution có đúng 3 project.
- `VerifyRunner` chạy thành công cho DAL và BLL trên SQLite in-memory. Chạy thêm trên SQL Server LocalDB với cơ sở dữ liệu tạm để kiểm tra lưu dữ liệu, mã trùng khác hoa thường và thao tác trên nhân viên đã xóa.
- Kiểm tra WinForms trên LocalDB qua các nút Thêm, Sửa, Bỏ qua và Thoát, gồm giữ nguyên phần thập phân của lương khi chỉ sửa tên.
- Giữ EF Core 10.0.9 và ghim thêm bản vá `System.Security.Cryptography.Pkcs` 9.0.21 tại DAL để thay phiên bản phụ thuộc gián tiếp bị NuGet cảnh báo.
- Bản WinForms .NET Framework 4.7.2 nằm trong `_backup_net472`.
