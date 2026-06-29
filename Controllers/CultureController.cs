// =============================================================================
// File: Controllers/CultureController.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace SportsClubMVC.Controllers;

// -----------------------------------------------------------------------------
// Lớp/Class: CultureController
// Controller xử lý việc thay đổi ngôn ngữ/văn hóa hiển thị của website bằng cookie.
// -----------------------------------------------------------------------------
public class CultureController : Controller
{
    [HttpGet]
    // -----------------------------------------------------------------------------
    // Hàm/Method: SetCulture
    // Lưu lựa chọn ngôn ngữ/văn hóa vào cookie và điều hướng người dùng về trang phù hợp.
    // Tham số:
    //   - culture: Mã ngôn ngữ/văn hóa được chọn, ví dụ vi-VN hoặc en-US.
    //   - returnUrl: Đường dẫn cần quay lại sau khi xử lý xong.
    // Kết quả trả về:
    //   - IActionResult dùng để trả về View, Redirect hoặc thông báo lỗi phù hợp.
    // -----------------------------------------------------------------------------
    public IActionResult SetCulture(string culture, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(culture))
        {
            culture = "vi-VN";
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true,
                Path = "/"
            });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}
