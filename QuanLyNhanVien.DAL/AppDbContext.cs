using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.DAL.Entities;

namespace QuanLyNhanVien.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Đổi localhost thành .\SQLEXPRESS hoặc .\SQLEXPRESS01 nếu dùng instance có tên.
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=QuanLyNhanVien;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (Database.IsSqlServer())
        {
            modelBuilder.Entity<Employee>().Property(employee => employee.MSNV)
                .UseCollation("Latin1_General_100_CI_AS");
        }
    }
}
