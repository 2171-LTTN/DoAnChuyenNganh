using Microsoft.AspNetCore.Mvc;
using QNT_Bus.Services;
using QNT_Bus.ViewModels;

namespace QNT_Bus.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Thử đăng nhập User
            var (userSuccess, user) = await _authService.LoginUserAsync(model.Email, model.Password);
            
            if (userSuccess)
            {
                var returnUrl = model.ReturnUrl ?? Url.Action("Index", "Home");
                return Redirect(returnUrl!);
            }

            // Thử đăng nhập Employee
            var employeeSuccess = await _authService.LoginEmployeeAsync(model.Email, model.Password);
            
            if (employeeSuccess)
            {
                // Kiểm tra nếu là Admin
                if (await _authService.IsAdminAsync(model.Email))
                {
                    return RedirectToAction("Index", "Admin");
                }
                
                // Employee khác redirect về Home hoặc trang quản lý riêng
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var success = await _authService.RegisterUserAsync(
                model.Email, 
                model.Password, 
                model.FullName, 
                model.PhoneNumber);

            if (success)
            {
                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Email đã được sử dụng");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}

