// =============================================================================
// File: Services/ClassEnrollmentService.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Data;
using SportsClubMVC.Models;

namespace SportsClubMVC.Services;

// -----------------------------------------------------------------------------
// Lớp/Class: ClassEnrollmentService
// Service xử lý nghiệp vụ đăng ký lớp tập, hủy đăng ký lớp và thống kê lớp tập.
// -----------------------------------------------------------------------------
public class ClassEnrollmentService : IClassEnrollmentService
{
    private readonly ApplicationDbContext _db;

    // -----------------------------------------------------------------------------
    // Constructor: ClassEnrollmentService
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public ClassEnrollmentService(ApplicationDbContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: EnrollAsync
    // Xử lý nghiệp vụ đăng ký lớp tập cho thành viên.
    // Tham số:
    //   - memberId: Mã người dùng/thành viên đang thực hiện thao tác.
    //   - classId: Mã lớp tập cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<(bool ok, string message)> EnrollAsync(string memberId, int classId)
    {
        var cls = await _db.TrainingClasses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.ClassId == classId);

        if (cls == null) return (false, "Lớp tập không tồn tại.");
        if (!cls.IsActive) return (false, "Lớp tập đã tạm ngưng.");

        var existing = await _db.ClassEnrollments
            .FirstOrDefaultAsync(x => x.MemberId == memberId && x.ClassId == classId);

        var enrolledCount = await _db.ClassEnrollments
            .CountAsync(x => x.ClassId == classId && x.Status == EnrollmentStatus.Enrolled);

        if (enrolledCount >= cls.Capacity)
            return (false, "Lớp tập đã đủ số lượng.");

        if (existing != null)
        {
            if (existing.Status == EnrollmentStatus.Enrolled)
                return (false, "Bạn đã đăng ký lớp này trước đó.");

            existing.Status = EnrollmentStatus.Enrolled;
            existing.EnrolledAt = DateTime.Now;
            await _db.SaveChangesAsync();
            return (true, "Đăng ký lại thành công.");
        }

        _db.ClassEnrollments.Add(new ClassEnrollment
        {
            MemberId = memberId,
            ClassId = classId,
            EnrolledAt = DateTime.Now,
            Status = EnrollmentStatus.Enrolled
        });

        try
        {
            await _db.SaveChangesAsync();
            return (true, "Đăng ký lớp tập thành công.");
        }
        catch (DbUpdateException)
        {
            return (false, "Bạn đã đăng ký lớp này trước đó.");
        }
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: CancelAsync
    // Xử lý nghiệp vụ hủy đăng ký.
    // Tham số:
    //   - memberId: Mã người dùng/thành viên đang thực hiện thao tác.
    //   - classId: Mã lớp tập cần đăng ký, xem hoặc hủy đăng ký.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<(bool ok, string message)> CancelAsync(string memberId, int classId)
    {
        var enrollment = await _db.ClassEnrollments
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.MemberId == memberId && e.ClassId == classId);

        if (enrollment == null) return (false, "Không tìm thấy đăng ký lớp.");
        if (enrollment.Status == EnrollmentStatus.Cancelled) return (false, "Bạn đã hủy trước đó.");

        var cls = enrollment.Class;
        if (cls == null) return (false, "Lớp tập không tồn tại.");

        // Rule: only allow cancel if next session is at least 1 day away
        var nextSession = GetNextSessionDateTime(cls, DateTime.Now);
        if ((nextSession - DateTime.Now).TotalDays < 1)
            return (false, "Chỉ được hủy khi còn ít nhất 1 ngày trước buổi tập tiếp theo.");

        enrollment.Status = EnrollmentStatus.Cancelled;
        await _db.SaveChangesAsync();
        return (true, "Hủy đăng ký lớp thành công.");
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: CountActiveClassesAsync
    // Đếm số lớp tập đang hoạt động.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<int> CountActiveClassesAsync()
        => await _db.TrainingClasses.CountAsync(c => c.IsActive);

    // -----------------------------------------------------------------------------
    // Hàm/Method: CountCoachesAsync
    // Đếm số huấn luyện viên đang hoạt động.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<int> CountCoachesAsync()
        => await _db.Coaches.CountAsync();

    // -----------------------------------------------------------------------------
    // Hàm/Method: CountFacilitiesAsync
    // Đếm số cơ sở vật chất đang hoạt động.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public async Task<int> CountFacilitiesAsync()
        => await _db.Facilities.CountAsync();

    // -----------------------------------------------------------------------------
    // Hàm/Method: GetNextSessionDateTime
    // Tính thời điểm buổi học tiếp theo của lớp dựa trên ngày học trong tuần và giờ bắt đầu.
    // Tham số:
    //   - cls: Đối tượng lớp tập được gửi từ form.
    //   - now: Thời điểm hiện tại dùng để tính buổi học kế tiếp.
    // Kết quả trả về:
    //   - Giá trị kiểu DateTime.
    // -----------------------------------------------------------------------------
    private static DateTime GetNextSessionDateTime(TrainingClass cls, DateTime now)
    {
        // Build candidate in current week
        var today = now.Date;
        int daysUntil = ((int)cls.DayOfWeek - (int)today.DayOfWeek + 7) % 7;
        var candidateDate = today.AddDays(daysUntil);
        var candidate = candidateDate.Add(cls.StartTime);

        // If it's today but already passed -> next week
        if (candidate <= now)
            candidate = candidate.AddDays(7);

        return candidate;
    }
}
