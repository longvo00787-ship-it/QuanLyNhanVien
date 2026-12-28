using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using QuanLyNhanVien.DAL;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.BLL;

public class EmployeeService
{
    private const string MissingEmployee = "Không tìm thấy nhân viên!";
    private const string DuplicateEmployee = "Mã số nhân viên đã tồn tại!";
    private const decimal MaxSalary = 9999999999999999.99m;
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");
    private readonly EmployeeRepository _repository;

    public EmployeeService() : this(new EmployeeRepository()) { }

    public EmployeeService(EmployeeRepository repository)
    {
        _repository = repository;
    }

    public void InitializeDatabase() => _repository.EnsureCreated();

    public List<Employee> GetAll() => _repository.GetAll();

    public (bool Success, string Message) Add(string msnv, string tenNv, string luongText)
    {
        var validation = Validate(msnv, tenNv, luongText, out var employee);
        if (!validation.Success)
            return validation;

        if (_repository.GetById(employee.MSNV) is not null)
            return (false, DuplicateEmployee);

        try
        {
            _repository.Add(employee);
            return (true, string.Empty);
        }
        catch (DuplicateNameException)
        {
            return (false, DuplicateEmployee);
        }
    }

    public (bool Success, string Message) Update(string msnv, string tenNv, string luongText)
    {
        var validation = Validate(msnv, tenNv, luongText, out var employee);
        if (!validation.Success)
            return validation;

        try
        {
            _repository.Update(employee);
            return (true, string.Empty);
        }
        catch (KeyNotFoundException)
        {
            return (false, MissingEmployee);
        }
    }

    public (bool Success, string Message) Delete(string msnv) =>
        _repository.Delete(msnv) ? (true, string.Empty) : (false, MissingEmployee);

    private static (bool Success, string Message) Validate(
        string msnv, string tenNv, string luongText, out Employee employee)
    {
        employee = new Employee { MSNV = msnv.Trim(), TenNV = tenNv.Trim() };

        if (employee.MSNV.Length == 0 || employee.TenNV.Length == 0)
            return (false, "Vui lòng nhập đầy đủ Mã số và Tên nhân viên!");
        if (employee.MSNV.Length > 20)
            return (false, "Mã số nhân viên tối đa 20 ký tự!");
        if (employee.TenNV.Length > 100)
            return (false, "Tên nhân viên tối đa 100 ký tự!");

        if (!TryParseSalary(luongText.Trim(), out var salary))
            return (false, "Lương cơ bản phải là số hợp lệ lớn hơn hoặc bằng 0!");
        if (salary > MaxSalary)
            return (false, "Lương cơ bản vượt quá giới hạn cho phép!");

        employee.LuongCB = salary;
        return (true, string.Empty);
    }

    private static bool TryParseSalary(string text, out decimal salary)
    {
        // NumberStyles.Number cho phép nhóm sai vị trí, nên kiểm tra nhóm trước khi parse.
        if (Regex.IsMatch(text, @"\A\+?(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+)(?:\.[0-9]{1,2})?\z"))
            return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out salary);

        if (Regex.IsMatch(text, @"\A\+?(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?\z"))
            return decimal.TryParse(text, NumberStyles.Number, Vietnamese, out salary);

        salary = 0;
        return false;
    }
}
