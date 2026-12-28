using System.Diagnostics;
using QuanLyNhanVien.BLL;

namespace QuanLyNhanVien.UI;

public partial class Form2 : Form
{
    private readonly EmployeeService _service;

    public Form2() : this(new EmployeeService()) { }

    public Form2(EmployeeService service)
    {
        _service = service;
        InitializeComponent();
    }

    public Form2(EmployeeService service, string msnv, string tenNv, string luongCb) : this(service)
    {
        MSNV.Text = msnv;
        MSNV.ReadOnly = true;
        TenNV.Text = tenNv;
        LuongCB.Text = luongCb;
    }

    private void button1_Click(object? sender, EventArgs e)
    {
        try
        {
            var result = MSNV.ReadOnly
                ? _service.Update(MSNV.Text, TenNV.Text, LuongCB.Text)
                : _service.Add(MSNV.Text, TenNV.Text, LuongCB.Text);

            if (!result.Success)
            {
                MessageBox.Show(this, result.Message, "Thông tin nhân viên",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            MessageBox.Show(this,
                "Không thể lưu nhân viên. Hãy kiểm tra dịch vụ SQL Server và chuỗi kết nối trong AppDbContext.cs.",
                "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
