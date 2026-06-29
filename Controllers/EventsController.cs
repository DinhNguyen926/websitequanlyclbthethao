// =============================================================================
// File: Controllers/EventsController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;

namespace SportsClubMVC.Controllers;

// -----------------------------------------------------------------------------
// Lớp/Class: EventsController
// Controller xử lý sự kiện: hiển thị cho người dùng hoặc quản lý CRUD trong khu vực Admin.
// -----------------------------------------------------------------------------
public class EventsController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: EventsController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public EventsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách dữ liệu chính của chức năng hiện tại.
    // Tham số:
    //   - filter: Giá trị dùng để lọc danh sách hiển thị.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index(string filter = "upcoming")
    {
        var today = DateTime.Today;

        var query = _db.Events.AsQueryable();

        if (filter == "past")
            query = query.Where(e => e.EventDate.Date < today).OrderByDescending(e => e.EventDate);
        else
            query = query.Where(e => e.EventDate.Date >= today).OrderBy(e => e.EventDate);

        ViewBag.Filter = filter;
        return View(await query.ToListAsync());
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
        var evt = await _db.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.EventId == id);

        if (evt == null) return NotFound();
        return View(evt);
    }
}
