// =============================================================================
// File: ViewModels/RegisterViewModel.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.ViewModels;

// -----------------------------------------------------------------------------
// Lớp/Class: RegisterViewModel
// ViewModel nhận dữ liệu từ form đăng ký tài khoản.
// -----------------------------------------------------------------------------
public class RegisterViewModel
{
    [Required, StringLength(50)]
    [Display(Name = "Tên đăng nhập")]
    // Thuộc tính: UserName - Tên đăng nhập của người dùng.
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress]
    [Display(Name = "Email")]
    // Thuộc tính: Email - Email của người dùng.
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Họ tên")]
    // Thuộc tính: FullName - Họ và tên đầy đủ.
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    // Thuộc tính: DateOfBirth - Ngày sinh, có thể để trống.
    public DateTime? DateOfBirth { get; set; }

    [Phone]
    [Display(Name = "Số điện thoại")]
    // Thuộc tính: PhoneNumber - Số điện thoại, có thể để trống.
    public string? PhoneNumber { get; set; }

    [Required, DataType(DataType.Password), MinLength(6)]
    [Display(Name = "Mật khẩu")]
    // Thuộc tính: Password - Mật khẩu dùng khi đăng ký hoặc tạo tài khoản.
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
    [Display(Name = "Xác nhận mật khẩu")]
    // Thuộc tính: ConfirmPassword - Mật khẩu xác nhận, phải khớp với Password.
    public string ConfirmPassword { get; set; } = string.Empty;
}
