// =============================================================================
// File: Areas/Admin/Controllers/ClassEnrollmentsController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;

namespace SportsClubMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
// -----------------------------------------------------------------------------
// Lớp/Class: ClassEnrollmentsController
// Controller xử lý danh sách và thao tác đăng ký lớp tập. Trong khu vực Admin dùng để xem đăng ký lớp; ngoài Admin dùng cho thành viên đăng ký/hủy lớp.
// -----------------------------------------------------------------------------
public class ClassEnrollmentsController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: ClassEnrollmentsController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public ClassEnrollmentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách dữ liệu chính của chức năng hiện tại.
    // Tham số:
    //   - classId: Mã lớp tập cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index(int? classId = null)
    {
        var q = _db.ClassEnrollments
            .Include(e => e.Member)
            .Include(e => e.Class)!.ThenInclude(c => c!.Coach)
            .Include(e => e.Class)!.ThenInclude(c => c!.Facility)
            .AsQueryable();

        if (classId.HasValue)
            q = q.Where(e => e.ClassId == classId.Value);

        var list = await q
            .OrderByDescending(e => e.Status == EnrollmentStatus.Enrolled)
            .ThenByDescending(e => e.EnrolledAt)
            .ToListAsync();

        ViewBag.ClassId = classId;
        ViewBag.Classes = await _db.TrainingClasses.OrderBy(c => c.Name).ToListAsync();
        return View(list);
    }
}
