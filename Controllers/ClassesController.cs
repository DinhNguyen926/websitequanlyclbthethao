// =============================================================================
// File: Controllers/ClassesController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;

namespace SportsClubMVC.Controllers;

// -----------------------------------------------------------------------------
// Lớp/Class: ClassesController
// Controller xử lý lớp tập: hiển thị cho người dùng hoặc quản lý CRUD trong khu vực Admin.
// -----------------------------------------------------------------------------
public class ClassesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    // -----------------------------------------------------------------------------
    // Constructor: ClassesController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public ClassesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách dữ liệu chính của chức năng hiện tại.
    // Tham số:
    //   - filter: Giá trị dùng để lọc danh sách hiển thị.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index(string filter = "active")
    {
        var q = _db.TrainingClasses
            .Include(c => c.Coach)
            .Include(c => c.Facility)
            .AsQueryable();

        if (filter == "inactive")
            q = q.Where(c => !c.IsActive);
        else
            q = q.Where(c => c.IsActive);

        ViewBag.Filter = filter;

        var list = await q
            .OrderBy(c => c.DayOfWeek)
            .ThenBy(c => c.StartTime)
            .ToListAsync();

        return View(list);
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Details
    // Hiển thị thông tin chi tiết của một bản ghi theo mã id.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Details(int id)
    {
        var cls = await _db.TrainingClasses
            .Include(c => c.Coach)
            .Include(c => c.Facility)
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.ClassId == id);

        if (cls == null) return NotFound();

        if (User.IsInRole("Member"))
        {
            var userId = _userManager.GetUserId(User)!;
            ViewBag.IsEnrolled = cls.Enrollments.Any(e => e.MemberId == userId && e.Status == EnrollmentStatus.Enrolled);
        }
        else
        {
            ViewBag.IsEnrolled = false;
        }

        ViewBag.EnrolledCount = cls.Enrollments.Count(e => e.Status == EnrollmentStatus.Enrolled);
        return View(cls);
    }
}
