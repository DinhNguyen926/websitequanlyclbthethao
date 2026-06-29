// =============================================================================
// File: ViewModels/LoginViewModel.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.ViewModels;

// -----------------------------------------------------------------------------
// Lớp/Class: LoginViewModel
// ViewModel nhận dữ liệu từ form đăng nhập.
// -----------------------------------------------------------------------------
public class LoginViewModel
{
    [Required]
    [Display(Name = "Tên đăng nhập hoặc Email")]
    // Thuộc tính: UserNameOrEmail - Tên đăng nhập hoặc email dùng để đăng nhập.
    public string UserNameOrEmail { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    // Thuộc tính: Password - Mật khẩu dùng khi đăng ký hoặc tạo tài khoản.
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nhớ đăng nhập")]
    // Thuộc tính: RememberMe - Cho biết người dùng có muốn ghi nhớ phiên đăng nhập hay không.
    public bool RememberMe { get; set; }
}
