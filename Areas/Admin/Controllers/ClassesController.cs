// =============================================================================
// File: Areas/Admin/Controllers/ClassesController.cs
// Controller quản lý lớp tập trong khu vực Admin: CRUD đầy đủ.
// =============================================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;

namespace SportsClubMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
// -----------------------------------------------------------------------------
// Lớp/Class: ClassesController
// Controller xử lý CRUD lớp tập trong khu vực Admin.
// -----------------------------------------------------------------------------
public class ClassesController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: ClassesController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // -----------------------------------------------------------------------------
    public ClassesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách tất cả lớp tập.
    // Kết quả trả về:
    //   - IActionResult trả về View danh sách lớp tập.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        var list = await _db.TrainingClasses
            .Include(c => c.Coach)
            .Include(c => c.Facility)
            .OrderByDescending(c => c.IsActive)
            .ThenBy(c => c.DayOfWeek)
            .ThenBy(c => c.StartTime)
            .ToListAsync();

        return View(list);
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create (GET)
    // Hiển thị form thêm mới lớp tập.
    // Kết quả trả về:
    //   - IActionResult trả về View form thêm mới.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Create()
    {
        await FillDropdownsAsync();
        return View(new TrainingClass
        {
            IsActive = true,
            DayOfWeek = DayOfWeek.Monday,
            StartTime = new TimeSpan(18, 0, 0),
            DurationMinutes = 90,
            Capacity = 20,
            FeeVnd = 0
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create (POST)
    // Lưu thông tin lớp tập mới vào database.
    // Tham số:
    //   - cls: Đối tượng lớp tập được gửi từ form.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index nếu thành công hoặc trả về form nếu lỗi.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Create(TrainingClass cls)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync();
            return View(cls);
        }

        _db.TrainingClasses.Add(cls);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm lớp tập thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit (GET)
    // Hiển thị form chỉnh sửa thông tin lớp tập.
    // Tham số:
    //   - id: Mã định danh của lớp tập cần chỉnh sửa.
    // Kết quả trả về:
    //   - IActionResult trả về View form chỉnh sửa.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(int id)
    {
        var cls = await _db.TrainingClasses.FindAsync(id);
        if (cls == null) return NotFound();
        await FillDropdownsAsync();
        return View(cls);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit (POST)
    // Cập nhật thông tin lớp tập vào database.
    // Tham số:
    //   - cls: Đối tượng lớp tập được gửi từ form.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index nếu thành công hoặc trả về form nếu lỗi.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(TrainingClass cls)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync();
            return View(cls);
        }

        _db.TrainingClasses.Update(cls);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật lớp tập thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Delete (GET)
    // Hiển thị màn hình xác nhận xóa lớp tập.
    // Tham số:
    //   - id: Mã định danh của lớp tập cần xóa.
    // Kết quả trả về:
    //   - IActionResult trả về View xác nhận xóa.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Delete(int id)
    {
        var cls = await _db.TrainingClasses
            .Include(c => c.Coach)
            .Include(c => c.Facility)
            .FirstOrDefaultAsync(c => c.ClassId == id);

        if (cls == null) return NotFound();
        return View(cls);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: DeleteConfirmed (POST)
    // Xóa lớp tập sau khi xác nhận. Kiểm tra ràng buộc đăng ký trước khi xóa.
    // Tham số:
    //   - id: Mã định danh của lớp tập cần xóa.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index, hoặc báo lỗi nếu có thành viên đăng ký.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cls = await _db.TrainingClasses.FindAsync(id);
        if (cls == null) return NotFound();

        // Kiểm tra ràng buộc: không xóa lớp có thành viên đang đăng ký
        var hasEnrollments = await _db.ClassEnrollments
            .AnyAsync(e => e.ClassId == id && e.Status == Models.EnrollmentStatus.Enrolled);
        if (hasEnrollments)
        {
            TempData["Error"] = "Không thể xóa lớp tập này vì vẫn còn thành viên đang đăng ký. Hãy tắt hoạt động (IsActive = false) thay vì xóa.";
            return RedirectToAction(nameof(Index));
        }

        _db.TrainingClasses.Remove(cls);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa lớp tập thành công.";
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: FillDropdownsAsync
    // Nạp dữ liệu cho các danh sách chọn trong form: HLV, cơ sở vật chất và ngày học.
    // Kết quả trả về:
    //   - Task thực hiện bất đồng bộ.
    // -----------------------------------------------------------------------------
    private async Task FillDropdownsAsync()
    {
        var coaches = await _db.Coaches.Where(c => c.IsActive).OrderBy(c => c.FullName).ToListAsync();
        var facilities = await _db.Facilities.Where(f => f.IsActive).OrderBy(f => f.Name).ToListAsync();

        ViewBag.Coaches = new SelectList(coaches, nameof(Coach.CoachId), nameof(Coach.FullName));
        ViewBag.Facilities = new SelectList(facilities, nameof(Facility.FacilityId), nameof(Facility.Name));
        ViewBag.Days = Enum.GetValues(typeof(DayOfWeek))
            .Cast<DayOfWeek>()
            .Select(d => new SelectListItem(d.ToString(), ((int)d).ToString()))
            .ToList();
    }
}
