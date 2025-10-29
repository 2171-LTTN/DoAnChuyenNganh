using Microsoft.EntityFrameworkCore;
using QNT_Bus.Data;
using QNT_Bus.Models;
using System.Security.Cryptography;
using System.Text;

namespace QNT_Bus.Services
{
    public class AuthService : IAuthService
    {
        private readonly QNTBusDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(QNTBusDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> RegisterUserAsync(string email, string password, string fullName, string? phoneNumber)
        {
            // Kiểm tra email đã tồn tại chưa trong Account
            if (await _context.Accounts.AnyAsync(a => a.Email == email))
            {
                return false;
            }

            // Tạo Account mới
            var account = new Account
            {
                Email = email,
                PasswordHash = HashPassword(password),
                AccountType = "Customer",
                IsActive = true,
                EmailConfirmed = false,
                CreatedAt = DateTime.Now
            };
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            // Tạo user mới
            var user = new User
            {
                AccountId = account.AccountId,
                Email = email, // Giữ để tương thích
                PasswordHash = account.PasswordHash, // Giữ để tương thích
                FullName = fullName,
                PhoneNumber = phoneNumber,
                IsActive = true,
                EmailConfirmed = false,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Cập nhật OwnerId trong Account
            account.OwnerId = user.UserId;
            await _context.SaveChangesAsync();

            // Tạo điểm thưởng mặc định
            var customerPoint = new CustomerPoint
            {
                UserId = user.UserId,
                Points = 0,
                TierId = 1, // Bronze
                TotalSpent = 0,
                LastUpdated = DateTime.Now
            };
            _context.CustomerPoints.Add(customerPoint);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<(bool success, User? user)> LoginUserAsync(string email, string password)
        {
            // Tìm account
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Email == email && a.AccountType == "Customer" && a.IsActive);
            
            if (account == null)
            {
                return (false, null);
            }

            if (!VerifyPassword(password, account.PasswordHash))
            {
                return (false, null);
            }

            // Tìm user tương ứng
            var user = await _context.Users.FirstOrDefaultAsync(u => u.AccountId == account.AccountId);
            if (user == null)
            {
                return (false, null);
            }

            // Lưu session
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Session.SetString("UserId", user.UserId.ToString());
                httpContext.Session.SetString("UserEmail", account.Email);
                httpContext.Session.SetString("UserFullName", user.FullName);
                httpContext.Session.SetString("UserRole", "Customer");
            }

            return (true, user);
        }

        public async Task<bool> LoginEmployeeAsync(string email, string password)
        {
            // Tìm account
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Email == email && a.AccountType == "Employee" && a.IsActive);

            if (account == null)
            {
                return false;
            }

            if (!VerifyPassword(password, account.PasswordHash))
            {
                return false;
            }

            // Tìm employee tương ứng
            var employee = await _context.Employees
                .Include(e => e.EmployeeRoles)
                .ThenInclude(er => er.Role)
                .FirstOrDefaultAsync(e => e.AccountId == account.AccountId && e.IsActive);

            if (employee == null)
            {
                return false;
            }

            // Lưu session
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Session.SetString("EmployeeId", employee.EmployeeId.ToString());
                httpContext.Session.SetString("UserEmail", account.Email);
                httpContext.Session.SetString("UserFullName", employee.FullName);
                
                // Xác định role
                var roles = employee.EmployeeRoles.Select(er => er.Role.RoleName).ToList();
                var role = roles.FirstOrDefault() ?? "TicketStaff";
                httpContext.Session.SetString("UserRole", role);
                httpContext.Session.SetString("EmployeePosition", employee.Position ?? "");
            }

            return true;
        }

        public async Task<bool> IsAdminAsync(string email)
        {
            var employee = await _context.Employees
                .Include(e => e.EmployeeRoles)
                .ThenInclude(er => er.Role)
                .FirstOrDefaultAsync(e => e.Email == email);

            if (employee == null)
            {
                return false;
            }

            return employee.EmployeeRoles.Any(er => er.Role.RoleName == "Admin");
        }

        public async Task LogoutAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Session.Clear();
            }
            await Task.CompletedTask;
        }

        public int? GetCurrentUserId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Session.GetString("UserId") != null)
            {
                return int.Parse(httpContext.Session.GetString("UserId")!);
            }
            return null;
        }

        public int? GetCurrentEmployeeId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.Session.GetString("EmployeeId") != null)
            {
                return int.Parse(httpContext.Session.GetString("EmployeeId")!);
            }
            return null;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string passwordHash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == passwordHash;
        }
    }
}

