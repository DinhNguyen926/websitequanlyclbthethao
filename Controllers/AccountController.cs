// =============================================================================
// File: Controllers/AccountController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Models;
using SportsClubMVC.ViewModels;

namespace SportsClubMVC.Controllers;

// -----------------------------------------------------------------------------
// Lớp/Class: AccountController
// Controller xử lý tài khoản người dùng: đăng ký, đăng nhập, đăng xuất và trang từ chối truy cập.
// -----------------------------------------------------------------------------
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    // -----------------------------------------------------------------------------
    // Constructor: AccountController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Register
    // Xử lý chức năng đăng ký tài khoản hoặc đăng ký tham gia sự kiện.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Register
    // Xử lý chức năng đăng ký tài khoản hoặc đăng ký tham gia sự kiện.
    // Tham số:
    //   - vm: Dữ liệu ViewModel được gửi từ form trên giao diện.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = new ApplicationUser
        {
            UserName = vm.UserName,
            Email = vm.Email,
            FullName = vm.FullName,
            DateOfBirth = vm.DateOfBirth,
            PhoneNumber = vm.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, vm.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Member");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        foreach (var e in result.Errors)
            ModelState.AddModelError(string.Empty, e.Description);

        return View(vm);
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Login
    // Xử lý chức năng đăng nhập tài khoản.
    // Tham số:
    //   - returnUrl: Đường dẫn cần quay lại sau khi xử lý xong.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Login
    // Xử lý chức năng đăng nhập tài khoản.
    // Tham số:
    //   - vm: Dữ liệu ViewModel được gửi từ form trên giao diện.
    //   - returnUrl: Đường dẫn cần quay lại sau khi xử lý xong.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(vm);

        var userName = vm.UserNameOrEmail;
        if (vm.UserNameOrEmail.Contains('@'))
        {
            var u = await _userManager.Users.FirstOrDefaultAsync(x => x.Email == vm.UserNameOrEmail);
            if (u != null) userName = u.UserName!;
        }

        var result = await _signInManager.PasswordSignInAsync(userName, vm.Password, vm.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            // Redirect by role
            var user = await _userManager.FindByNameAsync(userName);
            if (user != null && await _userManager.IsInRoleAsync(user, "Admin"))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Đăng nhập không thành công. Vui lòng kiểm tra lại thông tin.");
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Logout
    // Xử lý chức năng đăng xuất tài khoản.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: AccessDenied
    // Hiển thị trang thông báo người dùng không có quyền truy cập.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public IActionResult AccessDenied() => View();
}
