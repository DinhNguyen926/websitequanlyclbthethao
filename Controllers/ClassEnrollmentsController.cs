// =============================================================================
// File: Controllers/ClassEnrollmentsController.cs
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
// Lớp/Class: ClassEnrollmentsController
// Controller xử lý danh sách và thao tác đăng ký lớp tập. Trong khu vực Admin dùng để xem đăng ký lớp; ngoài Admin dùng cho thành viên đăng ký/hủy lớp.
// -----------------------------------------------------------------------------
public class ClassEnrollmentsController : Controller
{
    private readonly IClassEnrollmentService _service;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: ClassEnrollmentsController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public ClassEnrollmentsController(IClassEnrollmentService service, UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        _service = service;
        _userManager = userManager;
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Enroll
    // Xử lý chức năng thành viên đăng ký lớp tập.
    // Tham số:
    //   - classId: Mã lớp tập cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Enroll(int classId)
    {
        var userId = _userManager.GetUserId(User)!;
        var (ok, message) = await _service.EnrollAsync(userId, classId);
        TempData[ok ? "Success" : "Error"] = message;
        return RedirectToAction("Details", "Classes", new { id = classId });
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: MyClasses
    // Hiển thị danh sách lớp tập mà thành viên hiện tại đã đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> MyClasses()
    {
        var userId = _userManager.GetUserId(User)!;

        var list = await _db.ClassEnrollments
            .Include(e => e.Class)!.ThenInclude(c => c!.Coach)
            .Include(e => e.Class)!.ThenInclude(c => c!.Facility)
            .Where(e => e.MemberId == userId && e.Status == EnrollmentStatus.Enrolled)
            .OrderBy(e => e.Class!.DayOfWeek)
            .ThenBy(e => e.Class!.StartTime)
            .ToListAsync();

        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Cancel
    // Xử lý chức năng hủy đăng ký sự kiện hoặc hủy đăng ký lớp tập.
    // Tham số:
    //   - classId: Mã lớp tập cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Cancel(int classId)
    {
        var userId = _userManager.GetUserId(User)!;
        var (ok, message) = await _service.CancelAsync(userId, classId);
        TempData[ok ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(MyClasses));
    }
}
