using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.DAL.Entities;

public class Employee
{
    [Key, MaxLength(20)]
    public string MSNV { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string TenNV { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal LuongCB { get; set; }
}
