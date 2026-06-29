// =============================================================================
// File: Services/RegistrationService.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;

namespace SportsClubMVC.Services;

// -----------------------------------------------------------------------------
// Lớp/Class: RegistrationService
// Service xử lý nghiệp vụ đăng ký sự kiện, hủy đăng ký và thống kê sự kiện.
// -----------------------------------------------------------------------------
public class RegistrationService : IRegistrationService
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: RegistrationService
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public RegistrationService(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: RegisterAsync
    // Xử lý nghiệp vụ đăng ký sự kiện cho thành viên.
    // Tham số:
    //   - memberId: Mã người dùng/thành viên đang thực hiện thao tác.
    //   - eventId: Mã sự kiện cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<(bool ok, string message)> RegisterAsync(string memberId, int eventId)
    {
        var evt = await _db.Events.FirstOrDefaultAsync(e => e.EventId == eventId);
        if (evt == null) return (false, "Sự kiện không tồn tại.");

        if (evt.EventDate.Date < DateTime.Today)
            return (false, "Sự kiện đã diễn ra, không thể đăng ký.");

        var existing = await _db.EventRegistrations
            .FirstOrDefaultAsync(r => r.MemberId == memberId && r.EventId == eventId);

        // Capacity check (only Registered)
        var registeredCount = await _db.EventRegistrations
            .CountAsync(r => r.EventId == eventId && r.Status == RegistrationStatus.Registered);

        if (registeredCount >= evt.MaxParticipants)
            return (false, "Sự kiện đã đủ số lượng đăng ký.");

        if (existing != null)
        {
            if (existing.Status == RegistrationStatus.Registered)
                return (false, "Bạn đã đăng ký sự kiện này trước đó.");

            // Re-activate cancelled registration
            existing.Status = RegistrationStatus.Registered;
            existing.RegisteredAt = DateTime.Now;
            await _db.SaveChangesAsync();
            return (true, "Đăng ký lại thành công.");
        }

        _db.EventRegistrations.Add(new EventRegistration
        {
            MemberId = memberId,
            EventId = eventId,
            RegisteredAt = DateTime.Now,
            Status = RegistrationStatus.Registered
        });

        try
        {
            await _db.SaveChangesAsync();
            return (true, "Đăng ký thành công.");
        }
        catch (DbUpdateException)
        {
            // Unique index fallback
            return (false, "Bạn đã đăng ký sự kiện này trước đó.");
        }
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: CancelAsync
    // Xử lý nghiệp vụ hủy đăng ký.
    // Tham số:
    //   - memberId: Mã người dùng/thành viên đang thực hiện thao tác.
    //   - eventId: Mã sự kiện cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<(bool ok, string message)> CancelAsync(string memberId, int eventId)
    {
        var reg = await _db.EventRegistrations
            .Include(r => r.Event)
            .FirstOrDefaultAsync(r => r.MemberId == memberId && r.EventId == eventId);

        if (reg == null) return (false, "Không tìm thấy đăng ký.");
        if (reg.Status == RegistrationStatus.Cancelled) return (false, "Bạn đã hủy đăng ký trước đó.");

        var evtDate = reg.Event?.EventDate.Date;
        if (evtDate == null) return (false, "Sự kiện không tồn tại.");
        var daysDiff = (evtDate.Value - DateTime.Today).TotalDays;

        if (daysDiff < 1) return (false, "Chỉ được hủy khi còn ít nhất 1 ngày trước ngày diễn ra sự kiện.");

        reg.Status = RegistrationStatus.Cancelled;
        await _db.SaveChangesAsync();
        return (true, "Hủy đăng ký thành công.");
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: CountMembersAsync
    // Đếm tổng số thành viên trong hệ thống.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<int> CountMembersAsync()
    {
        var memberRoleId = await _db.Roles
            .Where(r => r.Name == "Member")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        if (memberRoleId == null)
            return 0;

        return await _db.UserRoles.CountAsync(ur => ur.RoleId == memberRoleId);
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: CountUpcomingEventsWithinDaysAsync
    // Đếm số sự kiện sắp diễn ra trong một số ngày nhất định.
    // Tham số:
    //   - days: Số ngày dùng để thống kê sự kiện sắp diễn ra.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<int> CountUpcomingEventsWithinDaysAsync(int days)
    {
        var start = DateTime.Today;
        var end = DateTime.Today.AddDays(days);
        return await _db.Events.CountAsync(e => e.EventDate.Date >= start && e.EventDate.Date <= end);
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: TopEventsByRegistrationsAsync
    // Lấy danh sách sự kiện có số lượt đăng ký cao nhất.
    // Tham số:
    //   - top: Số lượng bản ghi đứng đầu cần lấy.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<List<(ClubEvent evt, int count)>> TopEventsByRegistrationsAsync(int top)
    {
        var q = await _db.Events
            .Select(e => new
            {
                Event = e,
                Count = e.Registrations.Count(r => r.Status == RegistrationStatus.Registered)
            })
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Event.EventDate)
            .Take(top)
            .ToListAsync();

        return q.Select(x => (x.Event, x.Count)).ToList();
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: FullEventsAsync
    // Lấy danh sách sự kiện đã đủ số lượng người tham gia.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<List<ClubEvent>> FullEventsAsync()
    {
        var fullIds = await _db.Events
            .Where(e => _db.EventRegistrations.Count(r => r.EventId == e.EventId && r.Status == RegistrationStatus.Registered) >= e.MaxParticipants)
            .Select(e => e.EventId)
            .ToListAsync();

        return await _db.Events
            .Where(e => fullIds.Contains(e.EventId))
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }
}
