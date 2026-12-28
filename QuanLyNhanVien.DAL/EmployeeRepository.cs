using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.DAL;

public class EmployeeRepository
{
    private readonly Func<AppDbContext> _contextFactory;

    public EmployeeRepository() : this(() => new AppDbContext()) { }

    public EmployeeRepository(Func<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public void EnsureCreated()
    {
        using var db = _contextFactory();
        db.Database.EnsureCreated();
    }

    public List<Employee> GetAll()
    {
        using var db = _contextFactory();
        return db.Employees.AsNoTracking().OrderBy(employee => employee.MSNV).ToList();
    }

    public Employee? GetById(string msnv)
    {
        using var db = _contextFactory();
        return ById(db, msnv).AsNoTracking().SingleOrDefault();
    }

    public void Add(Employee employee)
    {
        using var db = _contextFactory();
        db.Employees.Add(employee);
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new DuplicateNameException("Mã số nhân viên đã tồn tại!", ex);
        }
    }

    public void Update(Employee employee)
    {
        using var db = _contextFactory();
        var updated = ById(db, employee.MSNV).ExecuteUpdate(setters => setters
            .SetProperty(record => record.TenNV, employee.TenNV)
            .SetProperty(record => record.LuongCB, employee.LuongCB));

        if (updated == 0)
            throw new KeyNotFoundException("Không tìm thấy nhân viên!");
    }

    public bool Delete(string msnv)
    {
        using var db = _contextFactory();
        return ById(db, msnv).ExecuteDelete() > 0;
    }

    private static IQueryable<Employee> ById(AppDbContext db, string msnv)
    {
        var id = msnv.Trim();
        if (db.Database.IsSqlServer())
            return db.Employees.Where(employee => employee.MSNV == id);

        var upperId = id.ToUpperInvariant();
        return db.Employees.Where(employee => employee.MSNV.ToUpper() == upperId);
    }
}
