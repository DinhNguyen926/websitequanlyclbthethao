// =============================================================================
// File: Areas/Admin/Controllers/FacilitiesController.cs
// Controller quản lý cơ sở vật chất trong khu vực Admin.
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
// Lớp/Class: FacilitiesController
// Controller quản lý cơ sở vật chất trong khu vực Admin.
// -----------------------------------------------------------------------------
public class FacilitiesController : Controller
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: FacilitiesController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // -----------------------------------------------------------------------------
    public FacilitiesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách tất cả cơ sở vật chất.
    // Kết quả trả về:
    //   - IActionResult trả về View danh sách cơ sở vật chất.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
        => View(await _db.Facilities.OrderByDescending(f => f.IsActive).ThenBy(f => f.Name).ToListAsync());

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create (GET)
    // Hiển thị form thêm mới cơ sở vật chất.
    // Kết quả trả về:
    //   - IActionResult trả về View form thêm mới.
    // -----------------------------------------------------------------------------
    public IActionResult Create()
        => View(new Facility { IsActive = true, Capacity = 30 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create (POST)
    // Lưu thông tin cơ sở vật chất mới vào database.
    // Tham số:
    //   - facility: Đối tượng cơ sở vật chất được gửi từ form.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index nếu thành công hoặc trả về form nếu lỗi.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Create(Facility facility)
    {
        if (!ModelState.IsValid) return View(facility);

        _db.Facilities.Add(facility);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm cơ sở vật chất thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit (GET)
    // Hiển thị form chỉnh sửa thông tin cơ sở vật chất.
    // Tham số:
    //   - id: Mã định danh của cơ sở vật chất cần chỉnh sửa.
    // Kết quả trả về:
    //   - IActionResult trả về View form chỉnh sửa.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(int id)
    {
        var facility = await _db.Facilities.FindAsync(id);
        if (facility == null) return NotFound();
        return View(facility);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit (POST)
    // Cập nhật thông tin cơ sở vật chất vào database.
    // Tham số:
    //   - facility: Đối tượng cơ sở vật chất được gửi từ form.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index nếu thành công hoặc trả về form nếu lỗi.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(Facility facility)
    {
        if (!ModelState.IsValid) return View(facility);

        _db.Facilities.Update(facility);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật cơ sở vật chất thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Delete (GET)
    // Hiển thị màn hình xác nhận xóa cơ sở vật chất.
    // Tham số:
    //   - id: Mã định danh của cơ sở vật chất cần xóa.
    // Kết quả trả về:
    //   - IActionResult trả về View xác nhận xóa.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Delete(int id)
    {
        var facility = await _db.Facilities.FindAsync(id);
        if (facility == null) return NotFound();
        return View(facility);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: DeleteConfirmed (POST)
    // Xóa cơ sở vật chất sau khi xác nhận. Kiểm tra ràng buộc lớp tập trước khi xóa.
    // Tham số:
    //   - id: Mã định danh của cơ sở vật chất cần xóa.
    // Kết quả trả về:
    //   - IActionResult chuyển hướng về Index, hoặc báo lỗi nếu đang có lớp sử dụng.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var facility = await _db.Facilities.FindAsync(id);
        if (facility == null) return NotFound();

        // Kiểm tra ràng buộc: không xóa cơ sở vật chất đang được sử dụng bởi lớp tập
        var hasClasses = await _db.TrainingClasses.AnyAsync(c => c.FacilityId == id);
        if (hasClasses)
        {
            TempData["Error"] = "Không thể xóa cơ sở vật chất này vì đang được sử dụng bởi lớp tập. Hãy cập nhật lớp tập trước.";
            return RedirectToAction(nameof(Index));
        }

        _db.Facilities.Remove(facility);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa cơ sở vật chất thành công.";
        return RedirectToAction(nameof(Index));
    }
}
