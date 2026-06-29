// =============================================================================
// File: Areas/Admin/Controllers/DashboardController.cs
// Controller hiển thị trang tổng quan quản trị cho Admin.
// =============================================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportsClubMVC.Services;

namespace SportsClubMVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
// -----------------------------------------------------------------------------
// Lớp/Class: DashboardController
// Controller hiển thị trang tổng quan quản trị cho Admin.
// -----------------------------------------------------------------------------
public class DashboardController : Controller
{
    private readonly IRegistrationService _registrationService;
    private readonly IClassEnrollmentService _classEnrollmentService;

    // -----------------------------------------------------------------------------
    // Constructor: DashboardController
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // -----------------------------------------------------------------------------
    public DashboardController(IRegistrationService registrationService, IClassEnrollmentService classEnrollmentService)
    {
        _registrationService = registrationService;
        _classEnrollmentService = classEnrollmentService;
    }

    // -----------------------------------------------------------------------------
    // Hàm/Method: Index
    // Hiển thị dashboard thống kê tổng quan cho Admin.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View với dữ liệu thống kê.
    // -----------------------------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        // Thống kê sự kiện
        ViewBag.TotalMembers = await _registrationService.CountMembersAsync();
        ViewBag.Upcoming7Days = await _registrationService.CountUpcomingEventsWithinDaysAsync(7);
        ViewBag.TopEvents = await _registrationService.TopEventsByRegistrationsAsync(5);
        ViewBag.FullEvents = await _registrationService.FullEventsAsync();

        // Thống kê lớp tập
        ViewBag.ActiveClasses = await _classEnrollmentService.CountActiveClassesAsync();
        ViewBag.TotalCoaches = await _classEnrollmentService.CountCoachesAsync();
        ViewBag.TotalFacilities = await _classEnrollmentService.CountFacilitiesAsync();

        return View();
    }
}
