// =============================================================================
// File: Controllers/HomeController.cs
// Controller xử lý trang chủ và trang lỗi chung của website.
// =============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;

namespace SportsClubMVC.Controllers;

// -----------------------------------------------------------------------------
// Lớp/Class: HomeController
// Controller xử lý trang chủ và trang lỗi chung của website.
// -----------------------------------------------------------------------------
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: HomeController
    // Nhận ApplicationDbContext qua Dependency Injection để truy xuất dữ liệu cho trang chủ.
    // -----------------------------------------------------------------------------
    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị trang chủ với dữ liệu thống kê sự kiện và lớp tập sắp diễn ra.
    // Kết quả trả về:
    //   - IActionResult trả về View trang chủ kèm dữ liệu.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        // Lấy 3 sự kiện sắp diễn ra gần nhất để hiển thị trên trang chủ
        ViewBag.UpcomingEvents = await _db.Events
            .Where(e => e.EventDate.Date >= DateTime.Today)
            .OrderBy(e => e.EventDate)
            .Take(3)
            .ToListAsync();

        // Lấy 3 lớp tập đang hoạt động để hiển thị trên trang chủ
        ViewBag.ActiveClasses = await _db.TrainingClasses
            .Include(c => c.Coach)
            .Where(c => c.IsActive)
            .OrderBy(c => c.DayOfWeek)
            .Take(3)
            .ToListAsync();

        return View();
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Error
    // Hiển thị trang lỗi chung của website.
    // Kết quả trả về:
    //   - IActionResult trả về View trang lỗi.
    // -----------------------------------------------------------------------------
    public IActionResult Error()
    {
        return View();
    }
}
