// =============================================================================
// File: Areas/Admin/Controllers/RegistrationsController.cs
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
// Lớp/Class: RegistrationsController
// Controller xử lý đăng ký sự kiện: thành viên đăng ký/hủy sự kiện hoặc Admin xem danh sách đăng ký.
// -----------------------------------------------------------------------------
public class RegistrationsController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: RegistrationsController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public RegistrationsController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách dữ liệu chính của chức năng hiện tại.
    // Tham số:
    //   - eventId: Mã sự kiện cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index(int? eventId)
    {
        ViewBag.Events = await _db.Events.OrderByDescending(e => e.EventDate).ToListAsync();

        if (eventId == null) return View(new List<EventRegistration>());

        var regs = await _db.EventRegistrations
            .Include(r => r.Member)
            .Include(r => r.Event)
            .Where(r => r.EventId == eventId && r.Status == RegistrationStatus.Registered)
            .OrderBy(r => r.Member!.FullName)
            .ToListAsync();

        ViewBag.SelectedEventId = eventId;
        return View(regs);
    }
}
