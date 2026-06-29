// =============================================================================
// File: Services/IRegistrationService.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using SportsClubMVC.Models;

namespace SportsClubMVC.Services;

// -----------------------------------------------------------------------------
// Interface: IRegistrationService
// Interface định nghĩa các hàm nghiệp vụ liên quan đến đăng ký sự kiện.
// -----------------------------------------------------------------------------
public interface IRegistrationService
{
    Task<(bool ok, string message)> RegisterAsync(string memberId, int eventId);
    Task<(bool ok, string message)> CancelAsync(string memberId, int eventId);

    Task<int> CountMembersAsync();
    Task<int> CountUpcomingEventsWithinDaysAsync(int days);
    Task<List<(ClubEvent evt, int count)>> TopEventsByRegistrationsAsync(int top);
    Task<List<ClubEvent>> FullEventsAsync();
}
