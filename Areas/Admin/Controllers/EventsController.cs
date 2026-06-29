// =============================================================================
// File: Areas/Admin/Controllers/EventsController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;

namespace SportsClubMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
// -----------------------------------------------------------------------------
// Lớp/Class: EventsController
// Controller xử lý sự kiện: hiển thị cho người dùng hoặc quản lý CRUD trong khu vực Admin.
// -----------------------------------------------------------------------------
public class EventsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    // -----------------------------------------------------------------------------
    // Constructor: EventsController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public EventsController(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị danh sách dữ liệu chính của chức năng hiện tại.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
        => View(await _db.Events.OrderByDescending(e => e.EventDate).ToListAsync());

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create
    // Hiển thị form thêm mới hoặc xử lý lưu dữ liệu thêm mới vào database.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public IActionResult Create()
        => View(new ClubEvent
        {
            EventDate = DateTime.Today.AddDays(1),
            StartTime = new TimeSpan(8, 0, 0),
            MaxParticipants = 20,
            FeeVnd = 0
        });

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Create
    // Hiển thị form thêm mới hoặc xử lý lưu dữ liệu thêm mới vào database.
    // Tham số:
    //   - evt: Đối tượng sự kiện được gửi từ form.
    //   - imageFile: File ảnh người dùng tải lên cho sự kiện.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Create(ClubEvent evt, IFormFile? imageFile)
    {
        if (evt.EventDate.Date < DateTime.Today)
            ModelState.AddModelError(nameof(evt.EventDate), "Ngày sự kiện phải ≥ hôm nay.");

        if (!ModelState.IsValid) return View(evt);

        // Upload ảnh (nếu có)
        if (imageFile != null && imageFile.Length > 0)
        {
            var url = await SaveEventImageAsync(imageFile);
            evt.ImageUrl = url;
        }

        _db.Events.Add(evt);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã thêm sự kiện.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit
    // Hiển thị form chỉnh sửa hoặc xử lý cập nhật dữ liệu vào database.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(int id)
    {
        var evt = await _db.Events.FindAsync(id);
        if (evt == null) return NotFound();
        return View(evt);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Edit
    // Hiển thị form chỉnh sửa hoặc xử lý cập nhật dữ liệu vào database.
    // Tham số:
    //   - evt: Đối tượng sự kiện được gửi từ form.
    //   - imageFile: File ảnh người dùng tải lên cho sự kiện.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Edit(ClubEvent evt, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(evt);

        var existing = await _db.Events.AsNoTracking().FirstOrDefaultAsync(x => x.EventId == evt.EventId);
        if (existing == null) return NotFound();

        // Nếu không upload ảnh mới, giữ ảnh cũ
        if (imageFile == null || imageFile.Length == 0)
        {
            evt.ImageUrl ??= existing.ImageUrl;
        }
        else
        {
            var url = await SaveEventImageAsync(imageFile);
            evt.ImageUrl = url;
        }

        _db.Events.Update(evt);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật sự kiện.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: Delete
    // Hiển thị màn hình xác nhận xóa dữ liệu.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Delete(int id)
    {
        var evt = await _db.Events.FindAsync(id);
        if (evt == null) return NotFound();
        return View(evt);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    // -----------------------------------------------------------------------------
    // Hàm/Method: DeleteConfirmed
    // Xử lý xóa dữ liệu sau khi người dùng xác nhận.
    // Tham số:
    //   - id: Mã định danh của bản ghi cần xử lý.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var evt = await _db.Events.FindAsync(id);
        if (evt == null) return NotFound();

        _db.Events.Remove(evt);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sự kiện.";
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: SaveEventImageAsync
    // Lưu file ảnh sự kiện vào thư mục wwwroot và trả về đường dẫn ảnh.
    // Tham số:
    //   - file: File được tải lên từ form.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    private async Task<string> SaveEventImageAsync(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowed = new HashSet<string> { ".png", ".jpg", ".jpeg", ".webp", ".gif" };
        if (!allowed.Contains(ext))
            throw new InvalidOperationException("Chỉ hỗ trợ ảnh: png, jpg, jpeg, webp, gif");

        var folder = Path.Combine(_env.WebRootPath, "uploads", "events");
        Directory.CreateDirectory(folder);

        var name = $"ev_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(folder, name);
        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream);

        return $"/uploads/events/{name}";
    }
}
