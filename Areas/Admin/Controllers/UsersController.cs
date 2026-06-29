// =============================================================================
// File: Areas/Admin/Controllers/UsersController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Models;
using SportsClubMVC.ViewModels;

namespace SportsClubMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
// -----------------------------------------------------------------------------
// Lớp/Class: UsersController
// Controller quản lý tài khoản người dùng và phân quyền trong khu vực Admin.
// -----------------------------------------------------------------------------
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    // -----------------------------------------------------------------------------
    // Constructor: UsersController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách dữ liệu chính của chức năng hiện tại.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.UserName).ToListAsync();
        return View(users);
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create
    // Hiển thị form thêm mới hoặc xử lý lưu dữ liệu thêm mới vào database.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public IActionResult Create() => View(new AdminUserEditViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create
    // Hiển thị form thêm mới hoặc xử lý lưu dữ liệu thêm mới vào database.
    // Tham số:
    //   - vm: Dữ liệu ViewModel được gửi từ form trên giao diện.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Create(AdminUserEditViewModel vm)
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

        var password = string.IsNullOrWhiteSpace(vm.Password) ? "Member@123" : vm.Password;
        var result = await _userManager.CreateAsync(user, password!);

        if (result.Succeeded)
        {
            if (!await _roleManager.RoleExistsAsync(vm.Role))
                await _roleManager.CreateAsync(new IdentityRole(vm.Role));

            await _userManager.AddToRoleAsync(user, vm.Role);
            return RedirectToAction(nameof(Index));
        }

        foreach (var e in result.Errors)
            ModelState.AddModelError(string.Empty, e.Description);

        return View(vm);
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit
    // Hiển thị form chỉnh sửa hoặc xử lý cập nhật dữ liệu vào database.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);

        return View(new AdminUserEditViewModel
        {
            Id = user.Id,
            UserName = user.UserName ?? "",
            Email = user.Email ?? "",
            FullName = user.FullName,
            DateOfBirth = user.DateOfBirth,
            PhoneNumber = user.PhoneNumber,
            Role = roles.FirstOrDefault() ?? "Member"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit
    // Hiển thị form chỉnh sửa hoặc xử lý cập nhật dữ liệu vào database.
    // Tham số:
    //   - vm: Dữ liệu ViewModel được gửi từ form trên giao diện.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(AdminUserEditViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var user = await _userManager.FindByIdAsync(vm.Id);
        if (user == null) return NotFound();

        user.UserName = vm.UserName;
        user.Email = vm.Email;
        user.FullName = vm.FullName;
        user.DateOfBirth = vm.DateOfBirth;
        user.PhoneNumber = vm.PhoneNumber;

        var update = await _userManager.UpdateAsync(user);
        if (!update.Succeeded)
        {
            foreach (var e in update.Errors)
                ModelState.AddModelError(string.Empty, e.Description);
            return View(vm);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any())
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

        await _userManager.AddToRoleAsync(user, vm.Role);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Delete
    // Hiển thị màn hình xác nhận xóa dữ liệu.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: DeleteConfirmed
    // Xử lý xóa dữ liệu sau khi người dùng xác nhận.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        await _userManager.DeleteAsync(user);
        return RedirectToAction(nameof(Index));
    }
}
