using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QNT_Bus.Data;
using QNT_Bus.Models;
using System.Security.Cryptography;
using System.Text;

namespace QNT_Bus.Controllers
{
    public class AdminSetupController : Controller
    {
        private readonly QNTBusDbContext _context;

        public AdminSetupController(QNTBusDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAdmin(string? confirm)
        {
            try
            {
                // Hash password "Nhan123"
                var password = "Nhan123";
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = SHA256.Create().ComputeHash(bytes);
                var passwordHash = Convert.ToBase64String(hash);

                // Kiểm tra admin đã tồn tại chưa
                var existingAdmin = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Email == "NhanLe21@qntbus.com" || e.EmployeeCode == "ADMIN001");

                if (existingAdmin == null)
                {
                    // Tạo Account mới
                    var account = new Account
                    {
                        Email = "NhanLe21@qntbus.com",
                        PasswordHash = passwordHash,
                        AccountType = "Employee",
                        IsActive = true,
                        EmailConfirmed = true,
                        CreatedAt = DateTime.Now
                    };
                    _context.Accounts.Add(account);
                    await _context.SaveChangesAsync();

                    // Tạo employee
                    var employee = new Employee
                    {
                        AccountId = account.AccountId,
                        EmployeeCode = "ADMIN001",
                        FullName = "Lê Trần Thành Nhân",
                        Email = "NhanLe21@qntbus.com", // Giữ để tương thích
                        PasswordHash = passwordHash, // Giữ để tương thích
                        Position = "Admin",
                        Department = "IT",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    // Cập nhật OwnerId trong Account
                    account.OwnerId = employee.EmployeeId;
                    await _context.SaveChangesAsync();

                    // Gán quyền Admin
                    var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin");
                    if (adminRole != null)
                    {
                        var employeeRole = new EmployeeRole
                        {
                            EmployeeId = employee.EmployeeId,
                            RoleId = adminRole.RoleId,
                            AssignedAt = DateTime.Now
                        };
                        _context.EmployeeRoles.Add(employeeRole);
                        await _context.SaveChangesAsync();
                    }

                    ViewBag.Message = "Tài khoản admin đã được tạo thành công! Email: NhanLe21@qntbus.com, Password: Nhan123";
                }
                else
                {
                    // Tìm hoặc tạo Account
                    var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Email == "NhanLe21@qntbus.com" && a.AccountType == "Employee");
                    if (account == null)
                    {
                        account = new Account
                        {
                            Email = "NhanLe21@qntbus.com",
                            PasswordHash = passwordHash,
                            AccountType = "Employee",
                            OwnerId = existingAdmin.EmployeeId,
                            IsActive = true,
                            EmailConfirmed = true,
                            CreatedAt = DateTime.Now
                        };
                        _context.Accounts.Add(account);
                        await _context.SaveChangesAsync(); // Lưu để có AccountId
                    }
                    else
                    {
                        account.PasswordHash = passwordHash;
                        account.IsActive = true;
                        account.OwnerId = existingAdmin.EmployeeId;
                        await _context.SaveChangesAsync(); // Cập nhật Account trước
                    }
                    
                    // Sau khi có AccountId, mới cập nhật Employee
                    existingAdmin.AccountId = account.AccountId;
                    existingAdmin.PasswordHash = passwordHash; // Giữ để tương thích
                    existingAdmin.IsActive = true;
                    
                    // Kiểm tra và gán role Admin nếu chưa có
                    var hasAdminRole = await _context.EmployeeRoles
                        .Include(er => er.Role)
                        .AnyAsync(er => er.EmployeeId == existingAdmin.EmployeeId && er.Role.RoleName == "Admin");
                    
                    if (!hasAdminRole)
                    {
                        var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin");
                        if (adminRole != null)
                        {
                            var employeeRole = new EmployeeRole
                            {
                                EmployeeId = existingAdmin.EmployeeId,
                                RoleId = adminRole.RoleId,
                                AssignedAt = DateTime.Now
                            };
                            _context.EmployeeRoles.Add(employeeRole);
                        }
                    }
                    
                    await _context.SaveChangesAsync();
                    ViewBag.Message = "Tài khoản admin đã được cập nhật! Email: NhanLe21@qntbus.com, Password: Nhan123";
                }

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Lỗi: {ex.Message}. Chi tiết: {ex.InnerException?.Message}";
                return View();
            }
        }
    }
}

