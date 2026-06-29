// =============================================================================
// File: Controllers/RegistrationsController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;
using SportsClubMVC.Services;

namespace SportsClubMVC.Controllers;

[Authorize(Roles = "Member")]
// -----------------------------------------------------------------------------
// Lớp/Class: RegistrationsController
// Controller xử lý đăng ký sự kiện: thành viên đăng ký/hủy sự kiện hoặc Admin xem danh sách đăng ký.
// -----------------------------------------------------------------------------
public class RegistrationsController : Controller
{
    private readonly IRegistrationService _service;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: RegistrationsController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public RegistrationsController(IRegistrationService service, UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        _service = service;
        _userManager = userManager;
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Register
    // Xử lý chức năng đăng ký tài khoản hoặc đăng ký tham gia sự kiện.
    // Tham số:
    //   - eventId: Mã sự kiện cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Register(int eventId)
    {
        var userId = _userManager.GetUserId(User)!;
        var (ok, message) = await _service.RegisterAsync(userId, eventId);
        TempData[ok ? "Success" : "Error"] = message;
        return RedirectToAction("Details", "Events", new { id = eventId });
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: MyEvents
    // Hiển thị danh sách sự kiện mà thành viên hiện tại đã đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> MyEvents()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _db.EventRegistrations
            .Include(r => r.Event)
            .Where(r => r.MemberId == userId && r.Status == RegistrationStatus.Registered)
            .OrderBy(r => r.Event!.EventDate)
            .ToListAsync();

        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Cancel
    // Xử lý chức năng hủy đăng ký sự kiện hoặc hủy đăng ký lớp tập.
    // Tham số:
    //   - eventId: Mã sự kiện cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Cancel(int eventId)
    {
        var userId = _userManager.GetUserId(User)!;
        var (ok, message) = await _service.CancelAsync(userId, eventId);
        TempData[ok ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(MyEvents));
    }
}
