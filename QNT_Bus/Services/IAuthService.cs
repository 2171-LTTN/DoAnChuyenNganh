using QNT_Bus.Models;

namespace QNT_Bus.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterUserAsync(string email, string password, string fullName, string? phoneNumber);
        Task<(bool success, User? user)> LoginUserAsync(string email, string password);
        Task<bool> LoginEmployeeAsync(string email, string password);
        Task<bool> IsAdminAsync(string email);
        Task LogoutAsync();
        int? GetCurrentUserId();
        int? GetCurrentEmployeeId();
    }
}

