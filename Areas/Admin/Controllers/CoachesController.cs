// =============================================================================
// File: Areas/Admin/Controllers/CoachesController.cs
// Controller quản lý huấn luyện viên trong khu vực Admin.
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
// Lớp/Class: CoachesController
// Controller quản lý huấn luyện viên trong khu vực Admin.
// -----------------------------------------------------------------------------
public class CoachesController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: CoachesController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // -----------------------------------------------------------------------------
    public CoachesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách tất cả huấn luyện viên.
    // Kết quả trả về:
    //   - IActionResult trả về View danh sách huấn luyện viên.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
        => View(await _db.Coaches.OrderByDescending(c => c.IsActive).ThenBy(c => c.FullName).ToListAsync());

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create (GET)
    // Hiển thị form thêm mới huấn luyện viên.
    // Kết quả trả về:
    //   - IActionResult trả về View form thêm mới.
    // -----------------------------------------------------------------------------
    public IActionResult Create()
        => View(new Coach { IsActive = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create (POST)
    // Lưu thông tin huấn luyện viên mới vào database.
    // Tham số:
    //   - coach: Đối tượng huấn luyện viên được gửi từ form.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index nếu thành công hoặc trả về form nếu lỗi.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Create(Coach coach)
    {
        if (!ModelState.IsValid) return View(coach);

        _db.Coaches.Add(coach);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm huấn luyện viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit (GET)
    // Hiển thị form chỉnh sửa thông tin huấn luyện viên.
    // Tham số:
    //   - id: Mã định danh của huấn luyện viên cần chỉnh sửa.
    // Kết quả trả về:
    //   - IActionResult trả về View form chỉnh sửa.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(int id)
    {
        var coach = await _db.Coaches.FindAsync(id);
        if (coach == null) return NotFound();
        return View(coach);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit (POST)
    // Cập nhật thông tin huấn luyện viên vào database.
    // Tham số:
    //   - coach: Đối tượng huấn luyện viên được gửi từ form.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index nếu thành công hoặc trả về form nếu lỗi.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(Coach coach)
    {
        if (!ModelState.IsValid) return View(coach);

        _db.Coaches.Update(coach);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật huấn luyện viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Delete (GET)
    // Hiển thị màn hình xác nhận xóa huấn luyện viên.
    // Tham số:
    //   - id: Mã định danh của huấn luyện viên cần xóa.
    // Kết quả trả về:
    //   - IActionResult trả về View xác nhận xóa.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Delete(int id)
    {
        var coach = await _db.Coaches.FindAsync(id);
        if (coach == null) return NotFound();
        return View(coach);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: DeleteConfirmed (POST)
    // Xóa huấn luyện viên sau khi xác nhận. Kiểm tra ràng buộc lớp tập trước khi xóa.
    // Tham số:
    //   - id: Mã định danh của huấn luyện viên cần xóa.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index, hoặc báo lỗi nếu HLV đang phụ trách lớp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var coach = await _db.Coaches.FindAsync(id);
        if (coach == null) return NotFound();

        // Kiểm tra ràng buộc: không xóa HLV đang phụ trách lớp tập
        var hasClasses = await _db.TrainingClasses.AnyAsync(c => c.CoachId == id);
        if (hasClasses)
        {
            TempData["Error"] = "Không thể xóa huấn luyện viên này vì đang phụ trách lớp tập. Hãy gỡ HLV khỏi lớp tập trước.";
            return RedirectToAction(nameof(Index));
        }

        _db.Coaches.Remove(coach);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa huấn luyện viên thành công.";
        return RedirectToAction(nameof(Index));
    }
}
