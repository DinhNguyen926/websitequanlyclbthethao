// =============================================================================
// File: Services/IClassEnrollmentService.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using SportsClubMVC.Models;

namespace SportsClubMVC.Services;

// -----------------------------------------------------------------------------
// Interface: IClassEnrollmentService
// Interface định nghĩa các hàm nghiệp vụ liên quan đến đăng ký lớp tập.
// -----------------------------------------------------------------------------
public interface IClassEnrollmentService
{
    Task<(bool ok, string message)> EnrollAsync(string memberId, int classId);
    Task<(bool ok, string message)> CancelAsync(string memberId, int classId);

    Task<int> CountActiveClassesAsync();
    Task<int> CountCoachesAsync();
    Task<int> CountFacilitiesAsync();
}
